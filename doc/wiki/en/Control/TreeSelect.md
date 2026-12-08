[Home](../Home.md)・[UpdateLog](../UpdateLog.md)・[Config](../Config.md)・[Theme](../Theme.md)

## TreeSelect
👚

> A tree-structure selection control with search filtering and async child loading. Inherited from [Input](Input)

- DefaultProperty：Text
- DefaultEvent：SelectedValueChanged

### Properties

Name | Description | Type | Default Value |
:--|:--|:--|:--|
**Items** | Data `TreeSelectItem[]` | TreeSelectItemCollection | [] |
**SelectedItem** | Selected item | [TreeSelectItem](#treeselectitem)`?` | `null` |
**SelectedValue** | Select Value | object`?` | `null` |
||||
**AutoText** | Auto set text | bool | true |
**DefaultExpandAll** | Expand all nodes by default | bool | false |
**Empty** | Empty still dropdown | bool | false |
**List** | Is it a list style `Like Dropdown` | bool | false |
**ClickSwitchDropdown** | Click to switch dropdown menu | bool | true |
**ShowIcon** | Show icon | bool | true |
||||
**MaxCount** | Maximum of displayed items in the list `0 unlimited` | int | 0 |
**DropDownMaxHeight** | Maximum dropdown height `0 unlimited` | int | 400 |
**Placement** | Menu pop-up location | [TAlignFrom](Enum.md#talignfrom) | BL |
**DropDownRadius** | Pull down rounded corner | int`?` | `null` |
**DropDownArrow** | Is the dropdown arrow displayed | bool | false |
**DropDownPadding** | Pull down margin | Size | 12, 5 |
**ListAutoWidth** | List automatic width | bool | false |
||||
**Expand** | Whether the arrow is expanded (UI) | bool | false |
**ExpandDrop** | Expand dropdown menu | bool | false |

### Methods

Name | Description | Return Value | Parameters |
:--|:--|:--|:--|
**RefreshItems** | Refresh all items `call after node data changes` | void | |
**ExpandAllItems** | Expand / collapse all nodes | void | bool value `true expand, false collapse` = true |
**SetChildItems** | Set child nodes `thread-safe, callable from any thread` | void | [TreeSelectItem](#treeselectitem) item `Parent node`, IEnumerable<[TreeSelectItem](#treeselectitem)>`?` children `Child nodes` |
**IsSelected** | Whether the item is selected | bool | [TreeSelectItem](#treeselectitem) item |

### Events

Name | Description | Return Value | Parameters |
:--|:--|:--|:--|
**SelectedValueChanged** | Occurred when the SelectedValue property value is changed | void | object? value |
**ExpandDropChanged** | Occurred when the ExpandDrop property value is changed | void | bool value `Expand state` |
**LoadData** | Load child nodes asynchronously `triggered on expand when IsLeaf = false and the node has no children` | void | [TreeSelectLoadEventArgs](#treeselectloadeventargs) e `Arguments` |

> Once the dropdown is open, typing filters the tree; matched nodes keep their ancestors and are shown with tree indentation.

### Data

#### TreeSelectItem

Name | Description | Type | Default Value |
:--|:--|:--|:--|
**ID** | ID | string`?` | `null` |
**Text** | Text | string`?` | `null` |
🌏 **LocalizationText** | Localized text | string`?` | `null` |
**Title** | Title `same as Text` | string`?` | `null` |
**Value** | Value `falls back to Text when empty` | object`?` | `null` |
**Tag** | Value `same as Value` | object`?` | `null` |
||||
**Icon** | Icon | Image`?` | `null` |
**IconSvg** | Icon SVG | string`?` | `null` |
**IconRatio** | Icon scale | float`?` | `null` |
||||
**SubTitle** | Sub text | string`?` | `null` |
🌏 **LocalizationSubTitle** | Localized sub text | string`?` | `null` |
||||
**Enable** | Enabled | bool | true |
**Enabled** | Enabled `same as Enable` | bool | true |
**Visible** | Visible | bool | true |
**Expand** | Expanded | bool | false |
**IsLeaf** | Is leaf node `null auto-detect`; set to false to show the expand arrow while loading asynchronously | bool`?` | `null` |
**IsLoading** | Is loading child nodes `read-only` | bool | false |
**NeedLoad** | Needs async child loading `read-only` | bool | `false` |
**CanExpand** | Can expand `read-only` | bool | `false` |
||||
**CheckState** | Check state `multiple / checkbox` | CheckState | `Unchecked` |
**Checked** | Checked `multiple / checkbox` | bool | false |
||||
**Fore** | Text color | Color`?` | `null` |
**ForeSub** | Sub text color | Color`?` | `null` |
**Back** | Background color | Color`?` | `null` |
||||
**Items** | Child nodes ♾️ | TreeSelectItemCollection | [] |

#### TreeSelectLoadEventArgs

Name | Description | Type |
:--|:--|:--|
**Item** | Node whose children need to be loaded | [TreeSelectItem](#treeselectitem) |
**IsCompleted** | Whether the result has been set | bool `read-only` |

Name | Description | Return Value | Parameters |
:--|:--|:--|:--|
**Complete** | Complete loading `thread-safe` | void | params [TreeSelectItem[]](#treeselectitem) children `Child nodes` |
**Fail** | Loading failed `retried on next expand` | void | |


***


## TreeSelectMultiple
👚

> Tree-structure multi-select control that shows selections as tags. Inherited from [TreeSelect](#treeselect)

- DefaultProperty：Text
- DefaultEvent：SelectedValuesChanged

### Properties

Name | Description | Type | Default Value |
:--|:--|:--|:--|
**SelectedValue** | Select Value | object[] | [] |
**SelectedItems** | Selected items | [TreeSelectItem[]](#treeselectitem) | `read-only` |
**SelectedTexts** | Selected texts | string[] | `read-only` |
**Multiple** | Is multiple `always true` | bool | `read-only` |
**CheckMode** | Show selection as checkboxes `always true` | bool | `read-only` |
||||
**CheckStrictly** | Parent and child check state are no longer linked | bool | false |
**MaxChoiceCount** | Maximum selected quantity `0 unlimited` | int | 0 |
**CanDelete** | Can it be deleted `close icon shown when enabled and not read-only` | bool | true |
||||
**AutoHeight** | Height follows the number of tag rows `single row = tag height + one Gap above and below`; each extra row adds `tag height + Gap` | bool | false |
**Gap** | Gap `tag spacing and outer margin` | int | 4 |
||||
**MaxTagCount** | Maximum number of labels displayed `0 unlimited` | int | 0 |
**MaxTagTextLength** | Maximum text length of the label `0 unlimited` | int | 0 |
**TagPlaceholder** | Label overflow placeholder `{0} hidden quantity` | string | +{0} |
||||
**TagHeight** | Label height `0 auto` | int`?` | `null` |
**TagRadius** | Label radius `-1 semicircle` | int | 4 |
**TagPadding** | Label padding | int | 8 |
**TagBordered** | Whether to display the border of the checked item | bool | false |
**TagBack** | Label background color | Color`?` | `null` |
**TagFore** | Label text color | Color`?` | `null` |
**TagCloseSvg** | Label close icon | string`?` | `null` |

> All other properties, methods and events are inherited from [TreeSelect](#treeselect). In multiple mode use `SelectedValue` / `SelectedItems` / `SelectedTexts`; `SelectedItem` is no longer maintained.

### Methods

Name | Description | Return Value | Parameters |
:--|:--|:--|:--|
**SelectAllItems** | Select all items `skips disabled items and respects MaxChoiceCount` | void | |
**ClearSelect** | Clear selection | void | |
**RemoveItem** | Remove a selected item | void | [TreeSelectItem](#treeselectitem) item |

### Events

Name | Description | Return Value | Parameters |
:--|:--|:--|:--|
**SelectedValuesChanged** | Occurred when the SelectedValue property value is changed | void | object[] value `Array` |
