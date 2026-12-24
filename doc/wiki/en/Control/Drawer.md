[Home](../Home.md)・[UpdateLog](../UpdateLog.md)・[Config](../Config.md)・[Theme](../Theme.md)

## Drawer

> A panel that slides out from the edge of the screen.

### Drawer.Config

> Configure Drawer

Name | Description | Type | Default Value |
:--|:--|:--|:--|
**Tag** | User defined data | object`?` | `null` |
**Content** | Content | Control | `Required` |
||||
**DisplayDelay** | Display Delay `Adding delay can effectively avoid competing with Mask animation` | int | 100 |
**MaskClosable** | Click whether to allow the mask to be closed | bool | true |
**OnClose** | Close callback | Action`?` | `null` |
||||
**Align** | Align | [TAlignMini](Enum.md#talignmini) | Right |
**Padding** | Padding | int | 24 |
||||
**ColorScheme** | Color scheme | [TAMode](Enum.md#tamode) | Auto |
**Dispose** | Should it be released | bool | true |
**Form** | Belonging window | Form | `Required` |
**ManualActivateParent** | Manually activate parent window after closing | bool | false |
**Mask** | Display mask or not | bool | true |
**OnLoad** | Load callback | Action`?` | `null` |

***

### ControlEvent Load Completed Callback

> `AntdUI.ControlEvent` is the interface used by content controls in Modal / Drawer / Popover to receive a **true load-completed** notification, fired only after the flyout UI is fully presented.

When a Drawer slides out, it goes through **off-screen rendering, caching, and slide/position animations** (`DisplayDelay` also helps avoid competing with the mask animation). During control construction or `UserControl.Load`, the flyout has not yet been displayed on screen, so control size, position, and DPI scaling may not be stable. Starting a `Spin` loader, dynamically adding child controls, or calculating layout at that point often causes **misaligned Spin indicators, shifted content, or zero sizes**.

Therefore, have the `UserControl` used as `Content` implement `AntdUI.ControlEvent` and put layout-dependent initialization in `LoadCompleted()`. The flyout invokes this callback after the UI is fully presented (off-screen drawing and caching animations are complete), so loading and positioning are based on the real displayed state:

~~~csharp
public partial class UserControl1 : UserControl, AntdUI.ControlEvent
{
	public void LoadCompleted()
	{
		// UI is fully presented: start Spin, load data, or adjust layout here
		System.Diagnostics.Debug.WriteLine("Load");
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		System.Diagnostics.Debug.WriteLine("Close");
	}
}
~~~

> Note: `LoadCompleted()` is called only when the `Content` control itself implements `ControlEvent`. To be notified when the flyout closes (for cleanup), override `Dispose(bool disposing)`.

### Example of blockage/waiting

~~~csharp
private async void button1_Click(object sender, EventArgs e)
{
	var usercontrol = new UserControl1(form);
	await AntdUI.Drawer.wait(form, usercontrol, AntdUI.TAlignMini.Left);
	System.Diagnostics.Debug.WriteLine("End：" + usercontrol.ToString());
}
~~~