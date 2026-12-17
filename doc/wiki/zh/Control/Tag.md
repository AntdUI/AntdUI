[首页](../Home.md)・[更新日志](../UpdateLog.md)・[配置](../Config.md)・[主题](../Theme.md)

## Tag

Tag 标签页 👚

> 进行标记和分类的小标签。支持图标、关闭按钮，以及可勾选（Checkable）交互。

- 默认属性：Text
- 默认事件：Click

### 属性

名称 | 描述 | 类型 | 默认值 |
:--|:--|:--|:--|
**Text** | 文本 | string`?` | `null` |
🌏 **LocalizationText** | 国际化文本 | string`?` | `null` |
**Type** | 类型 | [TTypeMini](Enum.md#ttypemini) | Default |
**TextAlign** | 文本位置 | ContentAlignment | MiddleCenter |
**TextMultiLine** | 是否多行 | bool | false |
**TextCenterHasIcon** | 文本居中显示（包含图标后） | bool | false |
||||
**ForeColor** | 文字颜色 | Color`?` | `null` |
**Color** | 主题色（影响 Variant 填充/描边） | Color`?` | `null` |
||||
**BackColor** | 背景颜色 | Color`?` | `null` |
**BackgroundImage** | 背景图片 | Image`?` | `null` |
**BackgroundImageLayout** | 背景图片布局 | [TFit](Enum.md#tfit) | Fill |
**OriginalBackColor** | 原装背景颜色 | Color | Transparent |
||||
**Image** | 图像 | Image`?` | `null` |
**ImageSvg** | 图像SVG | string`?` | `null` |
**CloseIcon** | 是否显示关闭图标 | bool | false |
**IconRatio** | 图标比例 | float | 0.7F |
**IconGap** | 图标与文字间距比例 | float | 0.25F |
**ImageSize** | 图像大小 `不设置为自动大小` | Size | 0 × 0 |
**VirtualWidth** | 虚拟宽度（覆盖测量宽度） | int`?` | `null` |
||||
**Variant** | 形态（填充/实心/描边） | TVariantTag | Filled |
**Shape** | 形状 | [TShape](Enum.md#tshape) | Default |
||||
**Checkable** | 是否可选中 | bool | false |
**Checked** | 选中状态 | bool | false |
**AutoCheck** | 点击时自动改变选中状态 | bool | true |
**AutoEllipsis** | 文本超出自动处理 | bool | false |
||||
**AutoSize** | 自动大小 | bool | false |
**AutoSizeMode** | 自动大小模式 | [TAutoSize](Enum.md#tautosize) | None |
||||
**BorderWidth** | 边框宽度 | float | 1F |
**Radius** | 圆角 | int | 6 |

### 事件

名称 | 描述 | 返回值 | 参数 |
:--|:--|:--|:--|
**CloseChanged** | 点击关闭图标时发生 | bool `返回true关闭` | |
**CheckedChanged** | Checked 属性值更改时发生 | void | bool value `选中状态` |
