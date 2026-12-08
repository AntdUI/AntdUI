[Home](../Home.md)・[UpdateLog](../UpdateLog.md)・[Config](../Config.md)・[Theme](../Theme.md)

## Select
👚

> A dropdown menu for displaying choices. Inherited from [Input](Input)

- DefaultProperty：Text
- DefaultEvent：SelectedIndexChanged

### Properties

Name | Description | Type | Default Value |
:--|:--|:--|:--|
**Items** | Data [More Styles](../DropdownStyles.md) | BaseCollection | [] |
**AutoText** | Auto set text | bool | true |
||||
**AutoPrefixSvg** | Auto set dropdown prefix | bool | false |
**CloseIcon** | Display close icon | bool | false |
**ShowIcon** | Show icon | bool | true |
||||
**SelectedIndex** | Select Index | int | -1 |
**SelectedValue** | Select Value | object`?` | `null` |
**ListAutoWidth** | List automatic width | bool | false |
**WheelModifyEnabled** | Mouse wheel modify value | bool | true |
**DropDownEmptyClose** | Dropdown empty close | bool | false |
||||
**MaxCount** | Maximum of displayed items in the list | int | 4 |
**Placement** | Menu pop-up location | [TAlignFrom](Enum.md#talignfrom) | BL |
**ArrowKeyDropDown** | Whether the Down arrow opens the drop-down | bool | true |
**DropDownArrow** | Is the dropdown arrow displayed | bool | false |
**DropDownPadding** | Pull down margin | Size | 12, 5 |
**DropDownTextAlign** | Dropdown text alignment | [TAlign](Enum.md#talign) | Left |
||||
**ClickEnd** | Click to the end `No nodes to click` | bool | false |
**Empty** | Empty still dropdown | bool | false |
**Expand** | Whether the arrow is expanded (UI) | bool | false |
**ExpandDrop** | Expand dropdown menu | bool | false |
**List** | Is it a list style `Like Dropdown` | bool | false |
**ClickSwitchDropdown** | Click to switch dropdown menu | bool | true |
**DropDownRadius** | Pull down rounded corner | int`?` | `null` |
**EnterDropDown** | Allow enter key to trigger dropdown | bool | true |

### Events

Name | Description | Return Value | Parameters |
:--|:--|:--|:--|
**SelectedIndexChanged** | Occurred when the SelectedIndex property value is changed | void | int index |
**SelectedValueChanged** | Occurred when the SelectedValue property value is changed | void | object? value |
**ExpandDropChanged** | Occurred when the ExpandDrop property value is changed | void | bool value |
**FilterChanged** | Control filter Text changes that occur | IList<object>`?` | string value `Search For` |
**ClosedItem** | Occurred when closing a certain item | void | object? value |
**DrawItem** | Triggered before child item external rendering | bool `Whether rendering was handled` | DrawItemEventArgs e `Event parameters, including canvas, rectangle, item information, etc.` |


***


## SelectMultiple
👚

> A dropdown multi-selector. Inherited from [Input](Input)

- DefaultProperty：Text
- DefaultEvent：SelectedValueChanged

### Properties

Name | Description | Type | Default Value |
:--|:--|:--|:--|
**Items** | Data [More Styles](../DropdownStyles.md) | BaseCollection | [] |
**SelectedValue** | Select Value | object[] | [] |
||||
**AutoHeight** | Height follows the number of tag rows `single row = tag height + one Gap above and below`; each extra row adds `tag height + Gap` | bool | false |
**CanDelete** | Can it be deleted | bool | true |
**CheckMode** | Checkbox mode | bool | false |
**MaxChoiceCount** | Maximum selected quantity | int | 0 |
**ShowIcon** | Is the icon displayed | bool | true |
||||
**MaxTagCount** | Maximum number of labels displayed `0 unlimited` | int | 0 |
**MaxTagTextLength** | Maximum text length of the label `0 unlimited` | int | 0 |
**TagPlaceholder** | Label overflow placeholder `{0} hidden quantity` | string | +{0} |
||||
**TagHeight** | Label height `0 auto` | int`?` | `null` |
**TagRadius** | Label radius `-1 semicircle` | int | 4 |
**TagPadding** | Label padding | int | 8 |
**Gap** | Gap | int | 4 |
**TagBordered** | Whether to display the border of the checked item | bool | false |
**TagBack** | Label background color | Color`?` | `null` |
**TagFore** | Label text color | Color`?` | `null` |
**TagBorderColor** | Label border color | Color`?` | `null` |
**TagCloseSvg** | Label close icon | string`?` | `null` |
||||
**MaxCount** | Maximum of displayed items in the list | int | 4 |
**Placement** | Menu pop-up location | [TAlignFrom](Enum.md#talignfrom) | BL |
**DropDownArrow** | Is the dropdown arrow displayed | bool | false |
**DropDownPadding** | Pull down margin | Size | 12, 5 |
**DropDownTextAlign** | Drop-down text align | [TAlign](Enum.md#talign) | Left |
**DropDownEmptyClose** | Close when the drop-down is empty | bool | false |
**ListAutoWidth** | List automatic width | bool | false |
||||
**List** | Is it a list style `Like Dropdown` | bool | false |
**Empty** | Drop down even if empty | bool | false |
**Expand** | Is the arrow expanded (UI) | bool | false |
**ExpandDrop** | Expand the dropdown menu | bool | false |

> A [SelectItem](../DropdownStyles.md) in `Items` can carry nested `Sub` items: hovering such a row shows a chevron and opens the child dropdown, and clicking the parent selects/unselects all of its children (`CheckMode` and tag mode behave the same).

### Methods

Name | Description | Return Value | Parameters |
:--|:--|:--|:--|
**SelectAllItems** | Select all projects | void | |
**ClearSelect** | Clear Selection | void | |

### Events

Name | Description | Return Value | Parameters |
:--|:--|:--|:--|
**SelectedValueChanged** | Occurred when the SelectedValue property value is changed | void | object[] value |
**ExpandDropChanged** | Occurred when the ExpandDrop property value is changed | void | bool value `Expand state` |
**DrawItem** | Triggered before child item external rendering | bool `Whether rendering was handled` | DrawItemEventArgs e `Event parameters, including canvas, rectangle, item information, etc.` |
**DrawTag** | Triggered before label external rendering | bool `Whether rendering was handled` | TagDrawEventArgs e `Event parameters, including canvas, label information, etc.` |