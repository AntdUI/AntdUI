[Home](../Home.md)・[UpdateLog](../UpdateLog.md)・[Config](../Config.md)・[Theme](../Theme.md)

## Popover

> The floating card pops up when clicking/mouse hovering over an element.

### Popover.Config

> Configure Popover

Name | Description | Type | Default Value |
:--|:--|:--|:--|
**Tag** | User defined data | object`?` | `null` |
**Title** | Title | string`?` | `null` |
**Content** | Control/Content | object | `Required` |
||||
**Font** | Font | Font`?` | `null` |
**Fore** | Text color | Color`?` | `null` |
||||
**Back** | Background color | Color`?` | `null` |
||||
**AutoClose** | Automatic shutdown time(s) `0 equals not closing` | int | 0 |
**OnClosing** | Callback before the control is closed | Action<object, CancelEventArgs>`?` | `null` |
**Focus** | Get Focus | bool | true |
||||
**Radius** | Rounded corners | int | 6 |
||||
**ArrowAlign** | Arrow direction | [TAlign](Enum.md#talign) | Bottom |
**ArrowSize** | Arrow size | float | 8F |
**Gap** | Gap | int | 4 |
**Offset** | Offset | Rectangle`?` | `null` |
**Padding** | Padding | Size | 14, 12 |
||||
**ColorScheme** | Color scheme | [TAMode](Enum.md#tamode) | Auto |
**Control** | Belonging Control | Control | `Required` |
**CustomPoint** | Custom Location | Rectangle`?` | `null` |
**Dpi** | Dpi | float`?` | `null` |
**OnControlLoad** | Callback after the control is displayed | `Action?` | `null` |

### Popover.TextRow

> Multiple column text `Using arrays/collections to give content` 
> Used for displaying text or interactive links of multiple colors in a single line ![TextRow](Popover.TextRow.png)
> ```csharp
> AntdUI.Popover.open(button1, new AntdUI.Popover.TextRow[] {
>     new AntdUI.Popover.TextRow("You have"),
>     new AntdUI.Popover.TextRow("3", 2, AntdUI.Style.Db.Primary),
>     new AntdUI.Popover.TextRow("new retail orders waiting to be confirmed and processed"),
>     new AntdUI.Popover.TextRow("Look", 2, AntdUI.Style.Db.Primary) {
>         Call = () => {
>             MessageBox.Show("Click to look");
>         }
>     },
> }, AntdUI.TAlign.BL);
> ```

Name | Description | Type | Default Value |
:--|:--|:--|:--|
**Tag** | User defined data | object`?` | `null` |
**Text** | Text | string | `Required` |
||||
**Font** | Font | Font`?` | `null` |
**Fore** | Text color | Color`?` | `null` |
||||
**Gap** | Gap `Left and right spacing` | int | 0 |
||||
**Call** | Click on callback `Mouse clickable` | Action`?` | `null` |

***

### ControlEvent Load Completed Callback

> `AntdUI.ControlEvent` is the interface used by content controls in Modal / Drawer / Popover to receive a **true load-completed** notification, fired only after the flyout UI is fully presented.

When a Popover pops up, it goes through **off-screen rendering, caching, and fade/slide animations**. During control construction or `UserControl.Load`, the flyout has not yet been displayed on screen, so control size, position, and DPI scaling may not be stable. Starting a `Spin` loader, dynamically adding child controls, or calculating layout at that point often causes **misaligned Spin indicators, shifted content, or zero sizes**.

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

### ControlPopup Nested Close Lock

> `AntdUI.ControlPopup` is designed for **multi-level Popover nesting**. It is an interface (abstract contract) for deciding whether the current Popover can be closed, exposing `bool Locked { get; }`.

When a child Popover (or another flyout window) is opened from inside a Popover, clicking outside or auto-close may close the parent Popover as well and interrupt the interaction. Implement `AntdUI.ControlPopup` on the `Content` control and set `Locked` to `true` while a child flyout is open to pause closing of the current Popover:

~~~csharp
public partial class UserControl1 : UserControl, AntdUI.ControlPopup
{
	public bool Locked { get; set; }

	private void btnOpenChild_Click(object sender, EventArgs e)
	{
		Locked = true; // Prevent the current Popover from closing while the child is open
		// ... open the child Popover here
	}

	private void CloseChild()
	{
		Locked = false; // Allow closing again once the child is closed
	}
}
~~~

Popover checks `config.Content is ControlPopup controlPopup && controlPopup.Locked` in `ICanClose()`. When `Locked` is `true`, it returns `false` to block auto-close and outside-click close. Remember to reset `Locked` to `false` after all child flyouts are closed, otherwise the current Popover cannot be closed.