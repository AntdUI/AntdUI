[首页](../Home.md)・[更新日志](../UpdateLog.md)・[配置](../Config.md)・[主题](../Theme.md)

## TreeSelect

TreeSelect 树选择 👚

> 树型结构的选择控件，支持搜索过滤、异步加载子节点。继承于 [Input](Input)

- 默认属性：Text
- 默认事件：SelectedValueChanged

### 属性

名称 | 描述 | 类型 | 默认值 |
:--|:--|:--|:--|
**Items** | 数据 `TreeSelectItem[]` | TreeSelectItemCollection | [] |
**SelectedItem** | 选中项 | [TreeSelectItem](#treeselectitem)`?` | `null` |
**SelectedValue** | 选中值 | object`?` | `null` |
||||
**AutoText** | 自动设置文本 | bool | true |
**DefaultExpandAll** | 默认展开全部节点 | bool | false |
**Empty** | 为空依旧下拉 | bool | false |
**List** | 是否列表样式 `与Dropdown一样` | bool | false |
**ClickSwitchDropdown** | 点击切换下拉 | bool | true |
**ShowIcon** | 是否显示图标 | bool | true |
||||
**MaxCount** | 列表最多显示条数 `0 不限制` | int | 0 |
**DropDownMaxHeight** | 下拉最大高度 `0 不限制` | int | 400 |
**Placement** | 菜单弹出位置 | [TAlignFrom](Enum.md#talignfrom) | BL |
**DropDownRadius** | 下拉圆角 | int`?` | `null` |
**DropDownArrow** | 下拉箭头是否显示 | bool | false |
**DropDownPadding** | 下拉边距 | Size | 12, 5 |
**ListAutoWidth** | 是否列表自动宽度 | bool | false |
||||
**Expand** | 箭头是否展开(UI) | bool | false |
**ExpandDrop** | 展开下拉菜单 | bool | false |

### 方法

名称 | 描述 | 返回值 | 参数 |
:--|:--|:--|:--|
**RefreshItems** | 刷新所有项 `节点数据变化后调用` | void | |
**ExpandAllItems** | 展开/收起全部节点 | void | bool value `true 展开、false 收起` = true |
**SetChildItems** | 设置子节点 `线程安全，可在任意线程调用` | void | [TreeSelectItem](#treeselectitem) item `父节点`, IEnumerable<[TreeSelectItem](#treeselectitem)>`?` children `子节点` |
**IsSelected** | 是否选中 | bool | [TreeSelectItem](#treeselectitem) item `项` |

### 事件

名称 | 描述 | 返回值 | 参数 |
:--|:--|:--|:--|
**SelectedValueChanged** | SelectedValue 属性值更改时发生 | void | object? value `数值` |
**ExpandDropChanged** | 下拉展开 属性值更改时发生 | void | bool value `展开状态` |
**LoadData** | 异步加载子节点 `节点 IsLeaf = false 且无子节点时，展开触发` | void | [TreeSelectLoadEventArgs](#treeselectloadeventargs) e `参数` |

> 下拉展开后可直接输入文本搜索，匹配项保留祖先节点并以树形缩进展示。

### 数据

#### TreeSelectItem

名称 | 描述 | 类型 | 默认值 |
:--|:--|:--|:--|
**ID** | ID | string`?` | `null` |
**Text** | 文本 | string`?` | `null` |
🌏 **LocalizationText** | 国际化（文本） | string`?` | `null` |
**Title** | 标题 `等同 Text` | string`?` | `null` |
**Value** | 值 `为空时回退为 Text` | object`?` | `null` |
**Tag** | 值 `等同 Value` | object`?` | `null` |
||||
**Icon** | 图标 | Image`?` | `null` |
**IconSvg** | 图标SVG | string`?` | `null` |
**IconRatio** | 图标比例 | float`?` | `null` |
||||
**SubTitle** | 子文本 | string`?` | `null` |
🌏 **LocalizationSubTitle** | 国际化（子文本） | string`?` | `null` |
||||
**Enable** | 是否启用 | bool | true |
**Enabled** | 是否启用 `等同 Enable` | bool | true |
**Visible** | 是否显示 | bool | true |
**Expand** | 是否展开 | bool | false |
**IsLeaf** | 是否叶子节点 `null 自动判断`，异步加载时设为 false 以显示展开箭头 | bool`?` | `null` |
**IsLoading** | 是否正在加载子节点 `只读` | bool | false |
**NeedLoad** | 是否需要异步加载子节点 `只读` | bool | `false` |
**CanExpand** | 是否可以展开 `只读` | bool | `false` |
||||
**CheckState** | 选中状态 `多选/复选框` | CheckState | `Unchecked` |
**Checked** | 是否选中 `多选/复选框` | bool | false |
||||
**Fore** | 文字颜色 | Color`?` | `null` |
**ForeSub** | 子文字颜色 | Color`?` | `null` |
**Back** | 背景颜色 | Color`?` | `null` |
||||
**Items** | 子节点 ♾️ | TreeSelectItemCollection | [] |

#### TreeSelectLoadEventArgs

名称 | 描述 | 类型 |
:--|:--|:--|
**Item** | 需要加载子节点的节点 | [TreeSelectItem](#treeselectitem) |
**IsCompleted** | 是否已设置结果 | bool `只读` |

名称 | 描述 | 返回值 | 参数 |
:--|:--|:--|:--|
**Complete** | 完成加载 `线程安全` | void | params [TreeSelectItem[]](#treeselectitem) children `子节点` |
**Fail** | 加载失败 `下次展开重新尝试` | void | |


***


## TreeSelectMultiple

TreeSelect 多选器 👚

> 树型结构的多选控件，以标签展示选中。继承于 [TreeSelect](#treeselect)

- 默认属性：Text
- 默认事件：SelectedValuesChanged

### 属性

名称 | 描述 | 类型 | 默认值 |
:--|:--|:--|:--|
**SelectedValue** | 选中值 | object[] | [] |
**SelectedItems** | 选中项 | [TreeSelectItem[]](#treeselectitem) | `只读` |
**SelectedTexts** | 选中文本 | string[] | `只读` |
**Multiple** | 是否为多选 `恒为 true` | bool | `只读` |
**CheckMode** | 是否以复选框方式展示选中 `恒为 true` | bool | `只读` |
||||
**CheckStrictly** | 父子节点选中状态不再关联 | bool | false |
**MaxChoiceCount** | 最大选中数量 `0 不限制` | int | 0 |
**CanDelete** | 是否可以删除 `启用、非只读时显示关闭图标` | bool | true |
||||
**AutoHeight** | 高度随标签行数变化 `单行 = 标签高 + 上下各一个 Gap`，多行每行递增 `标签高 + Gap` | bool | false |
**Gap** | 间距 `标签间距与外边距` | int | 4 |
||||
**MaxTagCount** | 标签最多显示数量 `0 不限制` | int | 0 |
**MaxTagTextLength** | 标签文本最大长度 `0 不限制` | int | 0 |
**TagPlaceholder** | 标签溢出占位 `{0} 隐藏数量` | string | +{0} |
||||
**TagHeight** | 标签高度 `0 自适应` | int`?` | `null` |
**TagRadius** | 标签圆角 `-1 半圆` | int | 4 |
**TagPadding** | 标签内边距 | int | 8 |
**TagBordered** | 是否显示勾选项的边框 | bool | false |
**TagBack** | 标签背景颜色 | Color`?` | `null` |
**TagFore** | 标签文字颜色 | Color`?` | `null` |
**TagCloseSvg** | 标签关闭图标 | string`?` | `null` |

> 其余属性、方法与事件同 [TreeSelect](#treeselect)。多选状态下请使用 `SelectedValue` / `SelectedItems` / `SelectedTexts`，`SelectedItem` 不再维护。

### 方法

名称 | 描述 | 返回值 | 参数 |
:--|:--|:--|:--|
**SelectAllItems** | 全选项目 `跳过禁用项，尊重 MaxChoiceCount` | void | |
**ClearSelect** | 清空选中 | void | |
**RemoveItem** | 移除选中项 | void | [TreeSelectItem](#treeselectitem) item `项` |

### 事件

名称 | 描述 | 返回值 | 参数 |
:--|:--|:--|:--|
**SelectedValuesChanged** | SelectedValue 属性值更改时发生 | void | object[] value `数组` |
