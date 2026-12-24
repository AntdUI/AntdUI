[首页](../Home.md)・[更新日志](../UpdateLog.md)・[配置](../Config.md)・[主题](../Theme.md)

## Drawer

Drawer 抽屉

> 屏幕边缘滑出的浮层面板。

### Drawer.Config

> 配置抽屉

名称 | 描述 | 类型 | 默认值 |
:--|:--|:--|:--|
**Tag** | 用户定义数据 | object`?` | `null` |
**Content** | 控件 | Control | `必填` |
||||
**DisplayDelay** | 显示延迟 `加入延迟可有效避免与Mask动画抢占` | int | 100 |
**MaskClosable** | 点击蒙层是否允许关闭 | bool | true |
**OnClose** | 关闭回调 | Action`?` | `null` |
||||
**Align** | 方向 | [TAlignMini](Enum.md#talignmini) | Right |
**Padding** | 边距 | int | 24 |
||||
**ColorScheme** | 色彩模式 | [TAMode](Enum.md#tamode) | Auto |
**Dispose** | 是否释放 | bool | true |
**Form** | 所属窗口 | Form | `必填` |
**ManualActivateParent** | 关闭后手动激活父窗口 | bool | false |
**Mask** | 是否展示遮罩 | bool | true |
**OnLoad** | 加载回调 | Action`?` | `null` |

***

### ControlEvent 真实加载完成回调

> `AntdUI.ControlEvent` 是 Modal / Drawer / Popover 浮层内容控件用于接收**真实加载完成**通知的接口，回调时机在浮层 UI 完全呈现之后。

Drawer 弹出时会经历**离屏渲染、缓存与滑入／位移动画**（`DisplayDelay` 也用于避免与遮罩动画抢占）。在控件构造或 `UserControl.Load` 阶段，浮层尚未真正显示到屏幕上，控件尺寸、位置与 DPI 缩放可能还未稳定；此时启动 `Spin` 加载、动态添加子控件或计算布局，容易出现 **Spin 加载圈错位、内容偏移、尺寸为 0** 等问题。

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

### 堵塞/等待示例

~~~csharp
private async void button1_Click(object sender, EventArgs e)
{
	var usercontrol = new UserControl1(form);
	await AntdUI.Drawer.wait(form, usercontrol, AntdUI.TAlignMini.Left);
	System.Diagnostics.Debug.WriteLine("End：" + usercontrol.ToString());
}
~~~