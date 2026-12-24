[首页](../Home.md)・[更新日志](../UpdateLog.md)・[配置](../Config.md)・[主题](../Theme.md)

## Modal

Modal 对话框

> 模态对话框。

### Modal.Config

> 配置对话框

#### 属性

名称 | 描述 | 类型 | 默认值 |
:--|:--|:--|:--|
**Tag** | 用户定义数据 | object`?` | `null` |
**Title** | 标题 | string`?` | `null` |
**Content** | 控件/内容 | object | `必填` |
||||
**Font** | 字体 | Font`?` | `null` |
**CancelFont** | 取消按钮字体 | Font`?` | `null` |
**OkFont** | 确认按钮字体 | Font`?` | `null` |
||||
**Icon** | 图标 | [TType](Enum.md#ttype) | None |
**CloseIcon** | 是否显示关闭图标 | bool | false |
**IconCustom** | 自定义图标 | IconInfo`?` | `null` |
**UseIconPadding** | 使用图标边距 | bool | true |
||||
**LoadingDisableCancel** | 加载时禁用取消按钮 | bool | false |
||||
**CancelText** | 取消按钮文字 | string`?` | "取消" |
**Draggable** | 拖拽窗口 | bool | true |
**EnableSound** | 启用声音 | bool | false |
**MaskClosable** | 点击蒙层是否允许关闭 | bool | true |
**DefaultFocus** | 默认是否焦点 | bool | false |
**FitScreen** | 适配屏幕大小 `不超出屏幕区域，超出时裁剪内容` | bool | true |
||||
**BtnHeight** | 按钮栏高度 | int | 38 |
**ContentPadding** | 内容边距 | Size | 0, 0 |
**MaximumSize** | 最大大小 | Size`?` | `null` |
**MinimumSize** | 最小大小 | Size`?` | `null` |
**Padding** | 边距 | Size | 24, 20 |
**Width** | 消息框宽度 | int | 416 |
||||
**Btns** | 自定义按钮 | [Btn[]](#modal.btn) | `null` |
**ColorScheme** | 色彩模式 | [TAMode](Enum.md#tamode) | Auto |
**DefaultAcceptButton** | 默认接受OK按钮 | bool | true |
**Form** | 所属窗口（已废弃，使用 Target） | Form`?` | `为空无法使用Mask` |
**Keyboard** | 是否支持键盘 esc 关闭 | bool | true |
**ManualActivateParent** | 关闭后手动激活父窗口 | bool | false |
**Mask** | 是否展示遮罩 | bool | true |
**OkText** | 确认按钮文字 | string | "确定" |
**OkType** | 确认按钮类型 | [TTypeMini](Enum.md#ttypemini) | Primary |
**OnBtns** | 自定义按钮回调 | `Func<Button, bool>?` | `null` |
**OnButtonStyle** | 自定义按钮样式回调 | Action<string, Button>`?` | `null` |
**OnOk** | 确定回调 | `Func<Config, bool>?` | `null` |
**Resizable** | 是否可调整大小 | bool | false |
**Target** | 所属目标 | Target | `必填` |

#### 方法

名称 | 描述 | 返回值 | 参数 |
:--|:--|:--|:--|
**Close()** | 主动关闭 | void | |
**DialogResult()** | 设置对话框结果 | void | DialogResult result = DialogResult.OK |

### Modal.Btn

> 配置自定义按钮

名称 | 描述 | 类型 | 默认值 |
:--|:--|:--|:--|
**Name** | 按钮名称 | string | `必填` |
**Tag** | 用户定义数据 | object`?` | `null` |
**Text** | 按钮文字 | string | `必填` |
**Type** | 按钮类型 | [TTypeMini](Enum.md#ttypemini) | Default |
||||
**Fore** | 文字颜色 | Color`?` | `null` |
||||
**Back** | 背景颜色 | Color`?` | `null` |
||||
**DialogResult** | 对话框结果 | DialogResult | None |

### Modal.TextLine

> 多行文本

名称 | 描述 | 类型 | 默认值 |
:--|:--|:--|:--|
**Tag** | 用户定义数据 | object`?` | `null` |
**Text** | 文字 | string | `必填` |
||||
**Font** | 字体 | Font`?` | `null` |
**Fore** | 文字颜色 | Color`?` | `null` |
||||
**Gap** | 间距 | int | 0 |

***

### ControlEvent 真实加载完成回调

> `AntdUI.ControlEvent` 是 Modal / Drawer / Popover 浮层内容控件用于接收**真实加载完成**通知的接口，回调时机在浮层 UI 完全呈现之后。

Modal 弹出时会经历**离屏渲染、缓存与淡入／位移动画**。在控件构造或 `UserControl.Load` 阶段，浮层尚未真正显示到屏幕上，控件尺寸、位置与 DPI 缩放可能还未稳定；此时启动 `Spin` 加载、动态添加子控件或计算布局，容易出现 **Spin 加载圈错位、内容偏移、尺寸为 0** 等问题。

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