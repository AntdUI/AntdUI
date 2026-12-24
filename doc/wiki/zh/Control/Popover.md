[首页](../Home.md)・[更新日志](../UpdateLog.md)・[配置](../Config.md)・[主题](../Theme.md)

## Popover

Popover 气泡卡片

> 弹出气泡式的卡片浮层。

### Popover.Config

> 配置气泡卡片

名称 | 描述 | 类型 | 默认值 |
:--|:--|:--|:--|
**Tag** | 用户定义数据 | object`?` | `null` |
**Title** | 标题 | string |`null`|
**Content** | 控件/内容 | object |`必填`|
||||
**Font** | 字体 | Font |`null`|
||||
**AutoClose** |自动关闭时间（秒）`0等于不关闭` | int |0|
**Focus** | 获取焦点 | bool | true |
||||
**Radius** | 圆角 | int | 6 |
||||
**ArrowAlign** | 箭头方向 | [TAlign](Enum.md#talign) | Bottom |
**ArrowSize** | 箭头大小 | int | 8 |
**Offset** | 偏移量 | Rectangle / RectangleF | `null` |
||||
**Control** | 所属控件 | Form | `必填` |
**CustomPoint** | 自定义位置 | Rectangle`?` |`null`|
**OnControlLoad** | 控件显示后回调 | `Action?` | `null` |

### Popover.TextRow

> 多列文本 `使用 数组/集合 给到 Content` 
> 用于单行显示多个色彩的文本或交互链接 ![TextRow](Popover.TextRow.png)
> ```csharp
> AntdUI.Popover.open(button1, new AntdUI.Popover.TextRow[] {
>     new AntdUI.Popover.TextRow("您有"),
>     new AntdUI.Popover.TextRow("3", 2, AntdUI.Style.Db.Primary),
>     new AntdUI.Popover.TextRow("条新零售待确认订单等待处理"),
>     new AntdUI.Popover.TextRow("查看", 2, AntdUI.Style.Db.Primary) {
>         Call = () => {
>             MessageBox.Show("点击查看");
>         }
>     },
> }, AntdUI.TAlign.BL);
> ```

名称 | 描述 | 类型 | 默认值 |
:--|:--|:--|:--|
**Text** | 文字 | string | `必填` |
||||
**Font** | 字体 | Font`?` | `null` |
**Fore** | 文字颜色 | Color`?` | `null` |
||||
**Gap** | 间距 `左右间距` | int | 0 |
||||
**Call** | 点击回调 `设置后鼠标悬停可点击` | Action | `null` |

***

### ControlEvent 真实加载完成回调

> `AntdUI.ControlEvent` 是 Modal / Drawer / Popover 浮层内容控件用于接收**真实加载完成**通知的接口，回调时机在浮层 UI 完全呈现之后。

Popover 弹出时会经历**离屏渲染、缓存与淡入／位移动画**。在控件构造或 `UserControl.Load` 阶段，浮层尚未真正显示到屏幕上，控件尺寸、位置与 DPI 缩放可能还未稳定；此时启动 `Spin` 加载、动态添加子控件或计算布局，容易出现 **Spin 加载圈错位、内容偏移、尺寸为 0** 等问题。

因此，建议让 `Content` 中的 `UserControl` 实现 `AntdUI.ControlEvent`，把依赖最终布局的逻辑统一放到 `LoadCompleted()` 中执行。该回调由浮层在 UI 完全呈现后触发（已完成离屏绘制与缓存动画），可确保加载与定位基于真实的显示状态：

~~~csharp
public partial class UserControl1 : UserControl, AntdUI.ControlEvent
{
	public void LoadCompleted()
	{
		// UI 已完全呈现，可在此启动 Spin、加载数据或调整布局
		System.Diagnostics.Debug.WriteLine("Load");
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		System.Diagnostics.Debug.WriteLine("Close");
	}
}
~~~

> 说明：`LoadCompleted()` 仅对 `Content` 本身实现 `ControlEvent` 的控件调用；如需在浮层关闭时收到通知并释放资源，可重写 `Dispose(bool disposing)`。

### ControlPopup 嵌套关闭判定

> `AntdUI.ControlPopup` 适用于**多层级 Popover 嵌套**场景，是用于判定当前 Popover 是否可以关闭的接口（抽象约定），成员为 `bool Locked { get; }`。

当 Popover 内再弹出子级 Popover（或打开其他浮层窗口）时，点击外部、自动关闭等动作可能会把外层 Popover 一并关掉，导致多级交互中断。让 `Content` 控件实现 `AntdUI.ControlPopup`，在子级浮层打开期间将 `Locked` 置为 `true`，即可暂停当前 Popover 的关闭判定：

~~~csharp
public partial class UserControl1 : UserControl, AntdUI.ControlPopup
{
	public bool Locked { get; set; }

	private void btnOpenChild_Click(object sender, EventArgs e)
	{
		Locked = true; // 子级 Popover 打开期间禁止当前 Popover 关闭
		// ... 在此弹出子级 Popover
	}

	private void CloseChild()
	{
		Locked = false; // 子级关闭后恢复可关闭
	}
}
~~~

Popover 在 `ICanClose()` 中会检查 `config.Content is ControlPopup controlPopup && controlPopup.Locked`：当 `Locked` 为 `true` 时返回 `false`，从而拦截自动关闭与外部点击关闭。子级浮层全部关闭后，务必将 `Locked` 置回 `false`，否则当前 Popover 将无法关闭。