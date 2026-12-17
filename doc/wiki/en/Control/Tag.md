[Home](../Home.md)・[UpdateLog](../UpdateLog.md)・[Config](../Config.md)・[Theme](../Theme.md)

## Tag
👚

> Used for marking and categorization. Supports icons, a close button, and checkable interaction.

- DefaultProperty：Text
- DefaultEvent：Click

### Properties

Name | Description | Type | Default Value |
:--|:--|:--|:--|
**Text** | Text | string`?` | `null` |
🌏 **LocalizationText** | International Text | string`?` | `null` |
**Type** | Type | [TTypeMini](Enum.md#ttypemini) | Default |
**TextAlign** | Text position | ContentAlignment | MiddleCenter |
**TextMultiLine** | Multiple lines | bool | false |
**TextCenterHasIcon** | Center text including icon | bool | false |
||||
**ForeColor** | Text color | Color`?` | `null` |
**Color** | Theme color (affects Variant fill/stroke) | Color`?` | `null` |
||||
**BackColor** | Background color | Color`?` | `null` |
**BackgroundImage** | Background image | Image`?` | `null` |
**BackgroundImageLayout** | Background image layout | [TFit](Enum.md#tfit) | Fill |
**OriginalBackColor** | Original background color | Color | Transparent |
||||
**Image** | Image | Image`?` | `null` |
**ImageSvg** | Image SVG | string`?` | `null` |
**CloseIcon** | Display close icon | bool | false |
**IconRatio** | Icon ratio | float | 0.7F |
**IconGap** | Icon-to-text spacing ratio | float | 0.25F |
**ImageSize** | Image size `Default automatic size` | Size | 0 × 0 |
**VirtualWidth** | Virtual width (overrides measured width) | int`?` | `null` |
||||
**Variant** | Variant (filled/solid/outlined) | TVariantTag | Filled |
**Shape** | Shape | [TShape](Enum.md#tshape) | Default |
||||
**Checkable** | Whether checkable | bool | false |
**Checked** | Checked state | bool | false |
**AutoCheck** | Auto-toggle checked state on click | bool | true |
**AutoEllipsis** | Text exceeds automatic processing | bool | false |
||||
**AutoSize** | Auto Size | bool | false |
**AutoSizeMode** | Auto size mode | [TAutoSize](Enum.md#tautosize) | None |
||||
**BorderWidth** | Border width | float | 1F |
**Radius** | Rounded corners | int | 6 |

### Events

Name | Description | Return Value | Parameters |
:--|:--|:--|:--|
**CloseChanged** | Occurs when the close icon is clicked | bool `return true to close` | |
**CheckedChanged** | Occurs when the Checked value changes | void | bool value `checked state` |
