[首页](../Home.md)・[更新日志](../UpdateLog.md)・[配置](../Config.md)・[主题](../Theme.md)

## TimePicker

TimePicker 时间选择框 👚

> 输入或选择时间的控件。继承于 [Input](Input)

- 默认属性：Value
- 默认事件：ValueChanged

### 属性

名称 | 描述 | 类型 | 默认值 |
:--|:--|:--|:--|
**Value** | 控件当前日期 | TimeSpan | `00:00:00` |
**Format** | 格式化 | string | HH:mm:ss |
||||
**ShowIcon** | 是否显示图标 | bool | true |
||||
**EnabledValueTextChange** | 文本改变时是否更新Value值 | bool | false |
**ShowButtonNow** | 显示此刻 | bool | true |
||||
**Placement** | 菜单弹出位置 | [TAlignFrom](Enum.md#talignfrom) | BL |
**DropDownArrow** | 下拉箭头是否显示 | bool | false |
**ClickIcon** | 是否仅点击图标显示下拉 | bool | false |
||||
**ExpandDrop** | 展开下拉菜单 | bool | false |
**ValueTimeHorizontal** | 时间值水平对齐 | bool | false |


### 事件

名称 | 描述 | 返回值 | 参数 |
:--|:--|:--|:--|
**ValueChanged** | Value 属性值更改时发生 | void | TimeSpan value `控件当前时间` |
**ExpandDropChanged** | 下拉展开 属性值更改时发生 | void | bool value `展开状态` |