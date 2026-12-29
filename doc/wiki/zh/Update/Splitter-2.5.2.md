# AntdUI 2.5.2 `Splitter` 升级报告

> 对比对象
> - **旧版（≤ 2.5.1）**：`src/AntdUI/Controls/Splitter.cs`，`public class Splitter : SplitContainer`（依赖 WinForms `SplitContainer` 的 `Panel1/Panel2/Orientation/SplitterDistance/...` 全部继承成员，自身只补了一层 AntdUI 配色与折叠箭头）。
> - **新版（2.5.2，提交 `e5c0f43d`）**：`public class Splitter : IControl, IMessageFilter`，脱离 `SplitContainer`，改为「任意数量 `AntdUI.SplitterPanel` + 字符串尺寸（px/%） + 自绘 + 消息过滤」的独立控件。
> - 源码定位：`src/AntdUI/Controls/Splitter.cs`（2786 行）、`src/AntdUI/Events/Controls/Splitter.cs`、`src/AntdUI/AntdUI.csproj`（`<Version>2.5.2</Version>`）。
> - 注意：`doc/wiki/zh/Control/Splitter.md`、`doc/wiki/en/Control/Splitter.md` 仍是旧版内容（仍写着继承 `SplitContainer`、`SplitPanelState`、`Orientation`），**请以本报告与源码为准**。

---

## 1. 一句话结论

新版不是「改几个属性名」，而是**换了骨架**：

| 维度 | 旧版（≤2.5.1） | 新版（2.5.2） |
|:--|:--|:--|
| 基类 | `System.Windows.Forms.SplitContainer` | `IControl`（`IControl : Control`），并实现 `IMessageFilter` |
| 面板模型 | 固定 2 个：`Panel1` / `Panel2`（`SplitContainer.SplitterPanel`） | 任意 N 个：`AntdUI.SplitterPanel`，由 `Panels`（`SplitterPanelCollection`）管理 |
| 尺寸模型 | 单个整数 `SplitterDistance` + `Panel1MinSize/Panel2MinSize` | 每个面板各自可写 `DefaultSize / PanelSize / MinSize / MaxSize`，值为字符串：`"200"`（px）或 `"40%"`（百分比） |
| 方向 | `Orientation.Vertical / Horizontal` | `Vertical`（`bool`），**语义与旧 `Orientation` 相反**（见 §3.3） |
| 绘制 | 重写 `OnPaint` 自绘分割条 | `IControl.OnDraw` 自绘 + 拖拽/折叠缓存位图 |
| 交互 | 依赖基类鼠标/键盘/Tab/辅助功能 | 自实现鼠标拖拽、`IMessageFilter`（跨子控件命中 `TriggerSize`）、分层窗体折叠按钮；**移除键盘/Tab/焦点/辅助功能** |
| 设计器 | 继承 `SplitContainerDesigner` | 自带 `SplitterDesigner`（拖入自动创建 2 个 `SplitterPanel`，`Splitter.cs:2766`） |

因此：**“一个旧属性 → 一个新属性”多数可以对应，但 `Panel1/Panel2`、`Orientation`、`SplitterDistance`、`IsSplitterFixed`、`FixedPanel`、`BorderStyle` 这 6 类没有 1:1 同名替换**，需要按 §4 的迁移写法改写。

源码里仍保留了 5 个 `[Obsolete]` 兼容别名（`SplitterSize/SplitterBack/SplitterBackMove/SplitterWidth/SplitterDistance`）和 2 个过时事件（`SplitterMoving/SplitterMoved`），**但除 `SplitterDistance` 外都是只读（仅 get）**，旧代码里的 `splitter.SplitterWidth = 6;` 之类赋值语句会直接编译失败（`Splitter.cs:486-527`）。

---

## 2. 破坏性变更清单（按编译失败优先级）

| # | 旧写法 | 2.5.2 结果 | 新写法 |
|:--|:--|:--|:--|
| 1 | `splitter.SplitterWidth = 6;` `splitter.SplitterSize = 24;` `splitter.SplitterBack = c;` `splitter.SplitterBackMove = c;` | 别名只读 → **编译错误**（CS0200） | `BarSize = 6`、`DraggerSize = 24`、`BarBack = c`、`BarBackActive/BarBackHover = c` |
| 2 | `splitter.Panel1` / `splitter.Panel2` | **属性不存在**（编译错误） | `splitter.Panels[0]` / `splitter.Panels[1]`，或 `splitter.Panels.Add()` |
| 3 | `splitter.Orientation = Orientation.Horizontal;` | **属性/枚举不存在** | `splitter.Vertical = true;`（语义相反，见 §3.3） |
| 4 | `splitter.Panel1MinSize = 100;` `Panel2MinSize` `Panel1Collapsed` `Panel2Collapsed` | **不存在** | `Panels[0].MinSize = "100"`、`Panels[0].Collapsed = true` |
| 5 | `splitter.IsSplitterFixed = true;` | **不存在** | `Panels[0].Resizable = Panels[1].Resizable = false;` |
| 6 | `splitter.FixedPanel` / `BorderStyle` / `TabStop` / `SplitterIncrement` / `SplitterRectangle` | **不存在** | 无直接等价，见 §4 表 B 的替代方案 |
| 7 | `Splitter.ADCollapsePanel.Panel1` | **嵌套枚举改为命名空间顶层** `AntdUI.ADCollapsePanel`（`Splitter.cs:2756`） | `ADCollapsePanel.Panel1` |
| 8 | `SplitContainer.SplitterPanel` 声明 | 类型换成 `AntdUI.SplitterPanel : ScrollableControl`（`Splitter.cs:2429`） | 用 `AntdUI.SplitterPanel`；`Panels.Add()` 直接返回该类型 |
| 9 | `splitter.Collapse();` / `splitter.Expand();` | **无参方法已移除** | `splitter.Collapse(barIndex, start)` / `CollapsePanelAt(idx)` / `ExpandPanel(idx)` |
| 10 | `splitter.BeginInit(); ... splitter.EndInit();` | **已移除**（不再实现 `ISupportInitialize`） | 直接赋值即可 |
| 11 | `splitter.SplitPanelState` / `SplitPanelStateChanged` | **不存在** | `Panels[i].Collapsed` / `CollapseChanged` 事件 |
| 12 | 设计器生成的 `splitter.Panel1.Controls.Add(x)` | 需重新生成/手改 | `splitter.Controls.Add(panel); panel.Controls.Add(x);` |
| 13 | 默认值变化 | `Lazy` 默认 `true → false`；分割条厚度 `4 → 2`；最小尺寸 `25 → 无`；`SplitterDistance` 默认 `50 → 无` | 显式赋值即可 |
| 14 | 默认事件 `SplitterMoved`（继承自 `SplitContainer` 的 `[DefaultEvent]`） | 新版类上**无 `[DefaultEvent]`** | 设计器双击不再自动挂 `SplitterMoved`；请手动挂 `ResizeEnded` |

---

## 3. 属性对应总表

### 3.1 旧 `Splitter` 自有属性（在 `Splitter : SplitContainer` 里定义的）

| 旧属性（类型 / 默认值） | 新对应属性（类型 / 默认值） | 差异说明 |
|:--|:--|:--|
| `SplitterSize`（int / 20） | **`DraggerSize`**（int / 20，`Splitter.cs:185`） | 语义相同（拖拽标识/滑块长度）。旧名保留为只读 `[Obsolete]` 别名 `SplitterSize => DraggerSize`（`Splitter.cs:490`） |
| `SplitterWidth`（new int / 4） | **`BarSize`**（int / 2，`Splitter.cs:67`） | 同一含义（分割条粗细），**默认值 4 → 2**。旧名保留为只读别名 `SplitterWidth => BarSize`（`Splitter.cs:508`） |
| `SplitterBack`（Color?） | **`BarBack`**（Color?，`Splitter.cs:293`） | 旧 = 整条分割条底色；新 `BarBack` = 分割线颜色。库内置的过时别名把旧名指向 `DraggerBack`（标识色），**视觉语义上 `BarBack` 才更接近旧 `SplitterBack`**，建议改用 `BarBack` |
| `SplitterBackMove`（Color?） | **`BarBackActive`**（拖动中，`Splitter.cs:329`）/ **`BarBackHover`**（悬浮，`Splitter.cs:311`） | 旧版只有一个“移动中”颜色；新版拆成悬浮/激活两态。过时别名指向 `DraggerBackHover`，同上建议优先 `BarBackActive` |
| `ArrowColor`（Color?） | **`CollapseIconColor`**（Color?，`Splitter.cs:437`） | 折叠箭头前景色 |
| `ArrawColorHover`（Color?，旧拼写 Arraw） | **`CollapseIconHoverColor`**（Color?，`Splitter.cs:455`） | 悬浮箭头前景色；注意旧拼写没有别名，必须改名重拼 |
| `ArrawBackColor`（Color?） | **`CollapseBack`**（Color?，`Splitter.cs:401`） | 箭头背景色 |
| `ArrawBackHover`（Color?） | **`CollapseBackHover`**（Color?，`Splitter.cs:419`） | 悬浮箭头背景色 |
| `CollapsePanel`（`ADCollapsePanel` / None） | **`CollapsePanel`**（同名同值，`Splitter.cs:268`） | 名字、枚举值不变；**语义收窄**：新版是「内嵌滑块折叠模式」，还要求目标 `SplitterPanel.Collapsible = true` 才会把箭头画进滑块（`Splitter.cs:843-849`），`CollapsePanel != None` 本身不再保证出现箭头；另外悬浮折叠按钮由 `Collapsible` + `UseMessageFilter` 控制 |
| `Orientation`（new `Orientation` / `Vertical`） | **`Vertical`**（bool / `false`，`Splitter.cs:49`） | **语义相反**，见 §3.3 |
| `SplitPanelState`（bool / `true`） | **`Panels[i].Collapsed`**（bool / `false`，`Splitter.cs:2547`） | 旧是全局单布尔（配合 `CollapsePanel` 决定折哪一侧）；新是面板级状态，多面板各自独立。`SplitPanelState = false` ⇔ 对 `CollapsePanel` 指向的面板置 `Collapsed = true` |
| `Lazy`（bool / **true**） | **`Lazy`**（bool / **false**，`Splitter.cs:220`） | 含义一致（拖拽中不实时改面板尺寸、松手应用；新版拖拽时额外绘制预览条 `PreviewBack`）。**默认值 true → false**，想保持旧观感需显式 `Lazy = true` |
| `Dpi`（public float 属性） | `IControl.Dpi`（继承） | 保留，且统一走 `IControl` |
| `SetCursor(bool)` / `SetCursor(CursorType)`（public） | `IControl.SetCursor(...)`（`IControl.cs:601`） | 保留 |

### 3.2 旧版从 `SplitContainer` 继承的属性

| 旧继承成员 | 新对应 | 迁移写法 / 说明 |
|:--|:--|:--|
| `Panel1`、`Panel2`（`SplitterPanel`，`DesignerSerializationVisibility.Content`） | **`Panels[0]`、`Panels[1]`**（`SplitterPanelCollection`，`Splitter.cs:474`） | 新 `Splitter` 运行期默认 **0 个面板**（构造里不再预建两个），需 `Panels.Add()`；设计器拖入时由 `SplitterDesigner` 自动建 2 个。集合成员：`Count / this[int] / Add() / Add(p) / Remove(p) / Clear() / Contains / IndexOf / GetEnumerator`（`Splitter.cs:2590-2626`） |
| `Panel1Collapsed` / `Panel2Collapsed`（bool / false） | **`Panels[i].Collapsed`**（bool / false）或 `CollapsePanelAt(i)` / `ExpandPanel(i)` | 旧折叠 = 面板 `Visible=false` + 另一面板撑满；新折叠 = 面板像素尺寸 `0` + 另一面板撑满（**不再隐藏面板**）。依赖 `Panel.Visible` 判断折叠状态的业务代码要改成 `Collapsed` |
| `Panel1MinSize` / `Panel2MinSize`（int / 25） | **`Panels[i].MinSize`**（`string?` / `null`，`Splitter.cs:2483`） | 支持 `"100"`（像素）或 `"20%"`（百分比）；**默认不再有 25px 最小尺寸**，需要旧行为要显式 `= "25"` |
| （无） | **`Panels[i].MaxSize`**（`string?` / `null`，`Splitter.cs:2499`） | 新增能力 |
| `SplitterDistance`（int / 50） | **`Panels[i].DefaultSize`**（初始比例，`Splitter.cs:2450`）/ **`Panels[i].PanelSize`**（受控尺寸，`Splitter.cs:2466`）/ `Splitter.GetSizes()`（`Splitter.cs:538`） | 旧名保留 `[Obsolete]` 且**可读写**（`Splitter.cs:514-527`）：get 返回 `currentPx[0]`，set 等价于 `panels[0].PanelSize = value.ToString()`。二选一规则见 §5.2 |
| `SplitterWidth`（int / 4） | **`BarSize`** | 保留只读过时别名 |
| `SplitterIncrement`（int / 1） | **无对应** | 新版无键盘微调/步进概念 |
| `SplitterRectangle`（Rectangle，Browsable(false)） | **无公开对应** | 用 `Panels[i].Bounds` 或 `GetSizes()` 自行推算分割条区域 |
| `IsSplitterFixed`（bool / false） | **`Panels[i].Resizable`**（bool / true，`Splitter.cs:2515`） | **取反且面板级**：旧 `IsSplitterFixed = true` → `Panels[0].Resizable = false; Panels[1].Resizable = false;`。新版分割条可拖 ⇔ 相邻两块都 `Resizable && 尺寸>0 || 无 MinSize`（`Splitter.cs:995`） |
| `BorderStyle`（BorderStyle / None） | **无对应** | 新版不绘制外边框；靠父容器/外边距或 `OnDraw` 自绘 |
| `FixedPanel`（FixedPanel / None） | **无对应，可仿真** | 见 §5.3 |
| `TabStop`（bool / true） | **无对应** | 新版不参与 Tab 焦点链（无 `Select/ProcessTabKey` 逻辑） |
| `AutoScroll`、`AutoScrollOffset`、`AutoScrollMinSize`、`AutoScrollMargin`、`AutoScrollPosition`、`AutoSize`（旧版均被 `Browsable(false)` 隐藏） | **不存在** | 需要滚动请放到 `SplitterPanel`（`ScrollableControl`）内部并开启其 `AutoScroll` |
| `Padding`（旧版被隐藏，不生效） | **`Padding`**（`IControl : Control`，生效） | 新版 `LayoutCore` 用 `ClientRectangle.DeflateRect(Padding)` 计算内容区（`Splitter.cs:801`） |
| `BackgroundImage` / `BackgroundImageLayout` | 继承自 `Control`，可用 | — |
| `Controls` / `ControlAdded` / `ControlRemoved` | `Controls` 可用；`OnControlAdded` 会把 `SplitterPanel` 自动收进 `Panels`（`Splitter.cs:1233`） | 推荐 `Panels.Add()`；直接 `Controls.Add(splitterPanel)` 也可被识别 |
| `BindingContext` / `IsContainerControl`（旧为容器控件） | 不再实现容器控件语义 | 无对应 |
| `ISupportInitialize.BeginInit()/EndInit()` | **已移除** | 属性赋值不再有“初始化期校验延后”逻辑 |
| `[DefaultEvent(SplitterMoved)]`、`[Docking(AutoDock)]`、`[Designer(SplitContainerDesigner)]`（随类继承） | 仅 `[Designer(typeof(SplitterDesigner))]`、`[ToolboxItem(true)]` | 设计器行为变化：拖入即建 2 个面板；无双击默认事件 |

### 3.3 `Orientation` → `Vertical` 对照（最容易踩坑）

新版 `Vertical` 描述的是**面板的排列方向**，旧版 `Orientation` 描述的是**分割条的方向**，两者正好相反：

| 旧写法 | 画面 | 新写法 |
|:--|:--|:--|
| `Orientation.Vertical`（默认） | 左右分栏，分割条竖直 | **`Vertical = false`（默认）** |
| `Orientation.Horizontal` | 上下分栏，分割条水平 | **`Vertical = true`** |

等价换算：`splitter.Vertical = (orientation == Orientation.Horizontal)`。
证据：新版竖直 `Vertical=false` 时面板按 X 排布、分割条宽 `layoutTrigger` 竖条、光标 `VSplit`；`Vertical=true` 时面板按 Y 堆叠、分割条横条、光标 `HSplit`（`Splitter.cs:900-917`、`1862-1866`、`2296-2322`）。默认值一致（都是“左右分栏”），只写默认值的老代码行为不变。

---

## 4. 事件对应

| 旧事件（类型） | 新事件（类型） | 新事件参数 | 说明 |
|:--|:--|:--|:--|
| `SplitterMoving`（`SplitterCancelEventHandler`，`e.Cancel`） | **`Resizing`**（`SplitterResizeEventHandler`，`Splitter.cs:609`） | `SplitterResizeEventArgs : CancelEventArgs`：`Sizes int[]`、`Percents float[]`、`Index int`（分割条索引）、`Cancel` | 旧名保留为 `[Obsolete("use Resizing")]` 事件（`Splitter.cs:671`），参数按 `Point + 分割条坐标` 组装，可继续用但不建议。新版在拖动每个像素变化时触发（`Lazy=false`）或松手时触发（`Lazy=true`，见 `Splitter.cs:1975/2015`），`Cancel=true` 表示拒绝该次移动 |
| `SplitterMoved`（`SplitterEventHandler`） | **`ResizeEnded`**（`SplitterResizeEventHandler`，`Splitter.cs:623`） | 同上 | 旧名保留 `[Obsolete("use ResizeEnded")]`（`Splitter.cs:686`）。**注意**：新版 `ResizeEnded` 不仅在拖拽结束触发，**折叠/展开（`PerformCollapse`）也会触发**（`Splitter.cs:1518`），旧 `SplitterMoved` 不会 |
| `SplitPanelStateChanged`（`BoolEventHandler`） | **`CollapseChanged`**（`SplitterCollapseEventHandler`，`Splitter.cs:631`） | `SplitterCollapseEventArgs`：`Collapsed bool[]`、`Sizes int[]` | 旧版只在鼠标点击箭头时 `Invoke`（`Collapse()`/`Expand()` 代码调用不会触发）；新版在按钮、内嵌滑块、`Collapse/CollapsePanelAt/ExpandPanel` 所有路径都会触发 |
| — | **`ResizeStarted`**（`Splitter.cs:595`） | `SplitterResizeEventArgs`，`Cancel` 可取消本次拖拽开始 | 新增 |
| — | **`DraggerDoubleClick`**（`Splitter.cs:639`） | `IntEventHandler`，`Value` = 分割条索引 | 新增（双击分割条） |

**子类/外部触发方式变化**：旧版 `SplitContainer` 暴露 `public void OnSplitterMoving(SplitterCancelEventArgs e)`、`public void OnSplitterMoved(SplitterEventArgs e)`，子类可 `override`。新版这两个名字是 `protected virtual bool OnSplitterMoving(Point pt, int[] px, int barIndex)` / `protected virtual void OnSplitterMoved(...)`（`Splitter.cs:673/688`），**是内部桥接，签名不同，外部不能再直接调用**；子类拦截请 `override` `OnResizeStarted / OnResizing / OnResizeEnded / OnCollapseChanged / OnDraggerDoubleClick`。

---

## 5. 方法对应与尺寸模型

### 5.1 方法

| 旧方法 | 新方法 | 说明 |
|:--|:--|:--|
| `Collapse()` | **`Collapse(int barIndex, bool start)`**（`Splitter.cs:549`）/ **`CollapsePanelAt(int panelIndex)`**（`:555`） | 旧无参：折叠 `CollapsePanel` 指定的一侧；新：按分割条或面板索引指定 |
| `Expand()` | **`ExpandPanel(int panelIndex)`**（`:566`） | — |
| （无） | **`GetSizes()`**（`:538`） | 返回各面板当前像素尺寸数组 |
| `SetCursor(bool)` / `SetCursor(CursorType)` | `IControl.SetCursor(...)` | 保留 |
| `BeginInit()` / `EndInit()` | 无 | 已移除 |

### 5.2 尺寸模型（`SplitterDistance` 怎么迁）

新版每个 `SplitterPanel` 的尺寸属性都是 **可空字符串**，解析规则在 `TryParseSize`（`Splitter.cs:1027`）：`"200"` → 200px（按当前可用空间折算成占比）、`"40%"` → 占比 0.4。

- **`DefaultSize`（默认大小 / 初始比例）**：只在不处于受控模式时使用，作为初始占比；**首次拖拽或折叠后会被内部 `innerSizes` 覆盖**（`Splitter.cs:1212-1220`、`1244`）。后续窗口缩放按最后占比等比缩放（= 旧 `FixedPanel.None` 行为）。
- **`PanelSize`（受控大小）**：**只要任意一个面板设置了 `PanelSize`，整个 Splitter 进入受控模式**（`Splitter.cs:957`），布局每帧都以各面板 `PanelSize` 为准（未设置的用 `null` → 由 `AutoPtgSizes` 在 `Min/Max` 约束下分配剩余空间）。
  - ⚠️ 代码证据：`PanelSize` 在整个文件里**没有任何内部写回**（仅 `SplitterDistance` 的 setter 和外部赋值会写它），`EndDrag` 只把拖拽结果写进 `innerSizes`（`Splitter.cs:2031`），而 `LayoutCore → ComputePxSizes` 在受控模式仍取 `PanelSize`（`966`）——即**受控模式下拖拽松手后布局会回到 `PanelSize` 设定的值**。若要让受控面板跟随拖拽，需在 `ResizeEnded` 里把 `args.Sizes[i]` 回写进 `PanelSize`。
- **`SplitterDistance`（过时别名）**：`get` 返回 `currentPx[0]`；`set` = `panels[0].PanelSize = value.ToString()`（即把 0 号面板变成受控像素值，其余面板自动分配剩余）。`value < 0` 会被钳成 0；`panels.Count == 0` 时 set 直接忽略。
- 面板数量：`0` → 空布局；`1` → 该面板铺满（`Splitter.cs:821`）；`≥2` → 生成 `Count-1` 条分割条。

### 5.3 老能力仿真写法

| 旧行为 | 新版写法 |
|:--|:--|
| `SplitterDistance = 200`（固定像素） | 想让 0 号面板恒为 200px：`Panels[0].PanelSize = "200"`（受控；拖拽后需自己在 `ResizeEnded` 回写）；只想初始 200px、之后按比例：`Panels[0].DefaultSize = "200"` |
| `FixedPanel.Panel1`（面板1固定，缩放只动面板2） | `Panels[0].PanelSize = "200"`（受控 0 号，1 号留空即吃剩余） |
| `FixedPanel.Panel2` | 给除最后一块之外的面板设 `PanelSize`（或把最后一块设 `PanelSize`、其余留空视需要） |
| `FixedPanel.None`（等比缩放） | 默认行为，无需设置（拖拽后 `innerSizes` 存百分比） |
| `Panel1MinSize = 100` | `Panels[0].MinSize = "100"`（或 `"20%"`） |
| `IsSplitterFixed = true` | `foreach (var p in splitter.Panels) p.Resizable = false;`（至少覆盖该分割条两侧面板） |
| `Panel1Collapsed = true` | `Panels[0].Collapsed = true;` 或 `splitter.CollapsePanelAt(0);` |
| `CollapsePanel = Panel1` + 点击箭头折叠 | `splitter.CollapsePanel = ADCollapsePanel.Panel1; Panels[0].Collapsible = true;`（内嵌滑块箭头）；或保留悬浮按钮：`Panels[0].Collapsible = true;` + `UseMessageFilter = true`（默认） |
| `SplitPanelState` | 读：`Panels[0].Collapsed`（取反）；写：`Panels[0].Collapsed = !expanded;` |

---

## 6. 迁移示例（Before / After）

**旧版（≤2.5.1）**

```csharp
var split = new Splitter
{
    Dock = DockStyle.Fill,
    Orientation = Orientation.Vertical,      // 左右分栏
    SplitterWidth = 6,
    SplitterDistance = 200,
    Panel1MinSize = 100,
    Panel2MinSize = 80,
    SplitterBack = Color.FromArgb(240, 240, 240),
    SplitterBackMove = Color.FromArgb(22, 119, 255),
    ArrowColor = Color.FromArgb(22, 119, 255),
    ArrawBackColor = Color.FromArgb(230, 244, 255),
    CollapsePanel = Splitter.ADCollapsePanel.Panel1,
    Lazy = true,
    SplitPanelState = true,
};
split.Panel1.Controls.Add(leftView);
split.Panel2.Controls.Add(rightView);
split.SplitterMoved += (s, e) => SaveLayout(split.SplitterDistance);
```

**新版（2.5.2）**

```csharp
var split = new Splitter
{
    Dock = DockStyle.Fill,
    Vertical = false,                         // 等价于旧 Orientation.Vertical（左右分栏）
    BarSize = 6,
    BarBack = Color.FromArgb(240, 240, 240),
    BarBackActive = Color.FromArgb(22, 119, 255),
    BarBackHover = Color.FromArgb(22, 119, 255),
    CollapsePanel = ADCollapsePanel.Panel1,   // 顶层枚举，不再是 Splitter.ADCollapsePanel
    Lazy = true,                              // 显式保持旧默认值（新版默认 false）
};

var p1 = split.Panels.Add();
p1.DefaultSize = "200";                       // 或 p1.PanelSize = "200" 进入受控固定像素
p1.MinSize = "100";
p1.Collapsible = true;                        // 旧版靠 CollapsePanel 即出箭头，新版必须开启
p1.Controls.Add(leftView);

var p2 = split.Panels.Add();
p2.MinSize = "80";
p2.Controls.Add(rightView);

// 旧 CollapsePanel 的箭头颜色拆分到两套颜色属性（旧版箭头 = 新版折叠图标）
split.CollapseIconColor = Color.FromArgb(22, 119, 255);
split.CollapseIconHoverColor = Color.FromArgb(255, 255, 255);
split.CollapseBack = Color.FromArgb(230, 244, 255);

// 旧 SplitterMoved → ResizeEnded（注意折叠也会触发，必要时按 Sizes/是否拖拽过滤）
split.ResizeEnded += (s, e) => SaveLayout(e.Sizes[0]);
```

> 注意旧版 `ArrowColor/ArrawBackColor` 是**分割条上的箭头**（由 `CollapsePanel` 决定显示），新版对应的是**折叠按钮/内嵌箭头**的颜色 `CollapseIconColor / CollapseBack`，不再是整条分割条的颜色；分割条本身用 `BarBack/BarBackHover/BarBackActive`。

---

## 7. 新增能力一览（2.5.2 才有）

- **多面板**：`Panels` 支持 N 个 `SplitterPanel`，任意嵌套 `Splitter`；`SplitterPanel` 是 `ScrollableControl`（可自带滚动条），双缓冲。
- **面板尺寸属性**：`DefaultSize / PanelSize / MinSize / MaxSize`（px 或 %），`Min/Max` 约束下的剩余空间分配算法 `AutoPtgSizes / FitPtgSizes / RoundSizes`（`Splitter.cs:1053-1210`）。
- **行为属性**：`Vertical`、`BarSize`、`TriggerSize`（触发命中区，默认 6）、`ReserveTrigger`（布局是否按 Trigger 预留）、`UseMessageFilter`（跨子控件命中 + 是否显示折叠按钮，默认 true）、`DraggerSize`、`ShowDragger`、`Lazy`、`UseCache`（拖拽/折叠用截图缓存动画，默认 true）、`CollapseMotion`（折叠动画，默认 false）。
- **折叠相关**：`SplitterPanel.Collapsible`、`SplitterPanel.Collapsed`、`ShowCollapsibleIcon`（`SplitterIconMode.Auto/Visible/Hidden`）、`CollapseButtonSize`、`CollapseButtonGap`、`CollapsePanel`（内嵌滑块折叠模式）、悬浮折叠按钮（`SplitterCollapseButton : ILayeredFormOpacity`）。
- **颜色**：`BarBack / BarBackHover / BarBackActive`、`DraggerBack / DraggerBackHover`、`PreviewBack`（`Lazy` 预览条）、`CollapseBack / CollapseBackHover / CollapseIconColor / CollapseIconHoverColor`。
- **事件**：`ResizeStarted / Resizing / ResizeEnded / CollapseChanged / DraggerDoubleClick`。
- **方法**：`GetSizes()`、`Collapse(barIndex,start)`、`CollapsePanelAt(i)`、`ExpandPanel(i)`。
- **其他**：统一 `IControl`（DPI、主题色 `Colour.*.Get(ColorScheme, ...)`、`Config.Animation`）、`IMessageFilter` 让 `TriggerSize` 命中区可跨面板子控件生效。

---

## 8. 风险提示 / 行为差异

1. **受控模式回弹**：任何面板设了 `PanelSize` 后，拖拽结束不会自动改 `PanelSize`，`LayoutCore` 会按 `PanelSize` 重排（§5.2）。做「可拖拽 + 固定某块」请用 `DefaultSize` 起始，或在 `ResizeEnded` 回写 `PanelSize`。
2. **折叠不再隐藏面板**：新版 `Collapsed` 只是尺寸归零，`SplitterPanel.Visible` 仍为 `true`（仅缓存动画期间临时置 false 并在结束/停止时恢复，`Splitter.cs:1587/2053`）。旧代码用 `Panel1.Visible` 判断是否折叠会失效。
3. **`ResizeEnded` 触发面变广**：折叠/展开也走 `OnResizeEnded`（`Splitter.cs:1518`）；不要把「保存布局」逻辑无条件绑到拖拽语义上。
4. **`Lazy` 默认值反转**（true→false）：`Resizing` 会在拖拽过程中高频触发，若事件里有耗时逻辑需自行节流或改 `Lazy = true`。
5. **`UseCache = true`（默认）时拖拽/折叠期间面板被临时隐藏**（`Splitter.cs:1922`、`1587`），带原生句柄/视频/WebView 的面板可能闪烁或黑屏，必要时 `UseCache = false`。
6. **交互能力收敛**：无键盘方向键移动、无 `TabStop`/焦点框/辅助功能、无 `RightToLeft` 镜像处理、无 `AutoScroll`、无 `BorderStyle`、无 `FixedPanel`、无 `SplitterIncrement`、无 `IsContainerControl` 容器语义。
7. **旧版是 `SplitContainer` 子类**：任何 `if (ctrl is SplitContainer)`、`SplitContainer` 类型的参数/字段/反射、`System.Windows.Forms.Design.SplitContainerDesigner` 相关代码，在 2.5.2 都需改为 `Splitter` / `SplitterPanel`。
8. **设计器 `.Designer.cs` 兼容**：旧文件里的 `splitter1.Panel1.Controls.Add(...)`、`splitter1.Orientation = Orientation.Horizontal`、`splitter1.SplitterDistance = 200`、`splitter1.CollapsePanel = Splitter.ADCollapsePanel.Panel1` 均需改写；`.resx` 里若序列化了 `AntdUI.Splitter+ADCollapsePanel` 旧枚举类型名，建议删掉该资源项后在设计器里重新生成。
9. **过时别名是只读的**：`SplitterSize / SplitterBack / SplitterBackMove / SplitterWidth` 只能读不能写；`SplitterDistance` 可读写但走 `PanelSize` 受控通道。
10. **文档滞后**：`doc/wiki/zh/Control/Splitter.md`、`doc/wiki/en/Control/Splitter.md` 与 `UpdateLog.md`（2.5.2 条目只有一句「✍️ 重构 Splitter 分隔面板」）都还没换成新版 API，建议一并更新。

---

## 9. 迁移检查清单

- [ ] `SplitterWidth/SplitterSize/SplitterBack/SplitterBackMove` 赋值 → `BarSize/DraggerSize/BarBack/BarBackActive`
- [ ] `Panel1/Panel2` → `Panels[0]/Panels[1]`（并确认运行期已 `Panels.Add()` 出面板）
- [ ] `Orientation` → `Vertical`（记住取反）
- [ ] `SplitterDistance` → `DefaultSize`（比例）或 `PanelSize`（受控固定）
- [ ] `Panel1MinSize/Panel2MinSize` → `Panels[i].MinSize`
- [ ] `Panel1Collapsed/Panel2Collapsed` → `Panels[i].Collapsed`
- [ ] `IsSplitterFixed` → `Panels[i].Resizable = false`
- [ ] `FixedPanel` → `PanelSize` 受控方案（§5.3）
- [ ] `SplitPanelState/SplitPanelStateChanged` → `Panels[i].Collapsed` / `CollapseChanged`
- [ ] `Collapse()/Expand()` → `CollapsePanelAt/ExpandPanel/Collapse(barIndex,start)`
- [ ] `CollapsePanel` 场景补 `Collapsible = true`；`ArrowColor/ArrawBackColor/ArrawColorHover/ArrawBackHover` → `CollapseIconColor/CollapseBack/CollapseIconHoverColor/CollapseBackHover`
- [ ] `SplitterMoving/SplitterMoved` → `Resizing/ResizeEnded`（可先编译过过时警告）
- [ ] `Splitter.ADCollapsePanel` → `AntdUI.ADCollapsePanel`
- [ ] 设计器 `.Designer.cs` / `.resx` 重新生成；`.Visible` 判断折叠改为 `.Collapsed`
- [ ] 需要旧观感时显式 `Lazy = true`、`MinSize = "25"`、`BarSize = 4`
