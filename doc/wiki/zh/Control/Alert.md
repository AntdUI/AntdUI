[首页](../Home.md)・[更新日志](../UpdateLog.md)・[配置](../Config.md)・[主题](../Theme.md)

## Alert

Alert 警告提示 👚

> 警告提示，展现需要关注的信息。

- 默认属性：Text
- 默认事件：Click

### 属性

名称 | 描述 | 类型 | 默认值 |
:--|:--|:--|:--|
**Text** | 文本 | string`?` | `null` |
🌏 **LocalizationText** | 国际化文本 | string`?` | `null` |
**TextAlign** | 文本位置 | ContentAlignment | MiddleLeft |
**TextTitle** | 标题 | string`?` | `null` |
🌏 **LocalizationTextTitle** | 国际化标题 | string`?` | `null` |
||||
**TextColor** | 文本的自定义颜色 | Color`?` | `null` |
**TextTitleColor** | 标题的自定义颜色 | Color`?` | `null` |
||||
**Icon** | 样式 | [TType](Enum.md#ttype) | None |
**IconSvg** | 自定义图标SVG | string`?` | `null` |
**CloseIcon** | 是否显示关闭图标 | bool | false |
**IconCustom** | 自定义图标 | Image`?` | `null` |
**IconGap** | 图标与文字间距比例 | float`?` | `null` |
**IconRatio** | 图标比例 | float`?` | `null` |
||||
**Loop** | 文本轮播 | bool | false |
**LoopInfinite** | 轮播文本无尽 | bool | true |
**LoopOverflow** | 溢出轮播 | bool | false |
**LoopPauseOnMouseEnter** | 鼠标移入时暂停轮播 | bool | true |
**LoopSpeed** | 文本轮播速率 | int | 10 |
||||
**BorderWidth** | 边框宽度 | float | 0F |
**Radius** | 圆角 | int | 6 |
||||
**AutoSize** | 自动大小 | bool | false |
**AutoSizeMode** | 自动大小模式 | [TAutoSize](Enum.md#tautosize) | None |