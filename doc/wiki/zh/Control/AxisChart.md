[首页](../Home.md)・[更新日志](../UpdateLog.md)・[配置](../Config.md)・[主题](../Theme.md)

## AxisChart

AxisChart 坐标图 📈

> 轻量坐标图控件。支持线性 / 对数（log10、log2）坐标、优先数系刻度、折线系列、旋转文字注释与 x / y 选择十字线。
>
> 纯 GDI+ 绘制，不依赖任何第三方绘图库，适合工程图纸、选型图、试验曲线这类「看一眼、标一条线」的场景。
>
> 与 Chart 的分工：Chart 用类目轴回答「哪个比哪个高」，适合柱状图、饼图、雷达图；AxisChart 用**真实数值轴**回答「x 等于某值时 y 是多少」，适合对数坐标、优先数系刻度、需要精确读数的工程曲线。

- 默认属性：Text
- 默认事件：SelectionChanged

### 属性

名称 | 描述 | 类型 | 默认值 |
:--|:--|:--|:--|
**Text** | 标题 | string`?` | `null` |
||||
**XAxis** | X 轴配置，见 [AxisOption](#axisoption-属性) | AxisOption | - |
**YAxis** | Y 轴配置，见 [AxisOption](#axisoption-属性) | AxisOption | - |
**Selection** | 选择十字线，见 [AxisSelection](#axisselection-属性) | AxisSelection | - |
**Theme** | 配色主题，见 [AxisTheme](#axistheme-属性) | AxisTheme`?` | 跟随 AntdUI |
||||
**AllowSelect** | 点击绘图区设置 x / y 选择点 | bool | true |
**EnableZoom** | 滚轮缩放（Ctrl 只缩 X，Shift 只缩 Y） | bool | true |
**EnablePan** | 按住左键拖拽平移视图 | bool | true |
**EnableDoubleClickReset** | 双击绘图区恢复到自动范围 | bool | true |
**ReadOnlyView** | 只读视图：一次关闭缩放、平移与双击复位 | bool | false |
**ZoomFactor** | 每格滚轮的缩放系数 | float | 0.82F |
||||
**ShowCrosshair** | 鼠标跟随十字线 | bool | true |
**ShowLegend** | 显示图例（工程图多用注释直接标在线上） | bool | false |
**LegendCorner** | 图例停靠的角 | [AxisCorner](#axiscorner-枚举) | TopRight |
**ReadoutPosition** | 鼠标读数框位置：跟随鼠标或固定在某个角 | [AxisReadoutPosition](#axisreadoutposition-枚举) | Follow |
**ShowGrid** | 显示网格线（同时作用于 X / Y 轴） | bool | true |
**ShowMinorGrid** | 显示次网格线（对数坐标下细分刻度） | bool | true |
**EmptyText** | 没有数据时的提示文字 | string`?` | 暂无数据 |

#### 图例与读数框位置

图例默认在右上角，鼠标读数框默认跟随鼠标（放在光标右下方，贴边时自动翻到另一侧），因此两者默认不会叠在一起。

```csharp
chart.ShowLegend = true;
chart.LegendCorner = AxisCorner.BottomLeft;              // 图例挪到左下
chart.ReadoutPosition = AxisReadoutPosition.TopRight;    // 读数框固定在右上（不跟随鼠标）
```

绘制顺序是「选点 → 图例 → 鼠标读数」，所以读数框会自动让位：与图例或选点读数框重叠时，跟随模式换一个象限，固定模式依次试其余三个角。数据点、注释、选点位置都不受影响。

#### 缩放边界

缩放始终在坐标轴的变换空间里做（对数轴按十倍程等比缩放），因此任意位置的读数比例保持不变，放大后刻度仍是 R5 / R10 里的值（例如放大到 40~63 只会出现 40、50、63）。

为避免缩到无意义的尺度，范围做了钳制：

轴类型 | 视野跨度 | 数值边界 |
:--|:--|:--|
对数 | 0.15 ~ 12 个十倍程（约 1.41 倍 ~ 1T 倍） | 1e-12 ~ 1e300 |
线性 | 不限制最小跨度，仅防溢出 | ±1e300 |

滚轮滚到边界后视图停住，不会继续外扩。同一根轴内刻度文字统一采用一种记数法：量级超过 1e6 或含 1e-4 以下的值时，整根轴改用科学记数（`1.25E+6`），不会出现「160000」和「1E+6」混排。

标注同理：注释按数据坐标定位，锚点滚出视野后自动隐藏；所有注释绘制都裁剪在绘图区内，旋转文字不会被画到坐标轴标签上。

### 方法

名称 | 描述 | 返回值 |
:--|:--|:--|
**AddLine**(string name, double[] xs, double[] ys, Color color) | 添加一条折线，color 传 `Color.Empty` 时按调色板取色 | [AxisSeries](#axisseries-属性) |
**AddLine**(string name, double[] xs, double[] ys) | 添加折线，颜色按调色板顺序取 | AxisSeries |
**AddText**(string text, double x, double y) | 添加文字注释，x / y 为数据值 | [AxisAnnotation](#axisannotation-属性) |
**Clear**() | 清空所有系列与注释 | void |
**AutoScale**() | 按当前数据重新计算范围（等同双击复位） | void |
**ResetView**() | 回到初始视图 | void |
**RefreshData**() | 数据数组被就地修改后刷新 | void |
**RenderImage**(int width, int height, float scale) | 渲染为位图，scale 为缩放倍数（2 = 两倍高清） | Bitmap |
**SaveImage**(string path, int width, int height, float scale) | 导出 PNG | void |

### 事件

名称 | 描述 | 返回值 | 参数 |
:--|:--|:--|:--|
**SelectionChanged** | 选择十字线变化（点击、拖拽） | void | AxisSelectionEventArgs `e` |
**PointPicked** | 点选命中数据点 | void | AxisPickEventArgs `e` |

### AxisSelectionEventArgs 属性

名称 | 描述 | 类型 |
:--|:--|:--|
**X** | 当前 X（真实数据值） | double |
**Y** | 当前 Y（真实数据值） | double |
**ChangedX** | X 是否变了 | bool |
**ChangedY** | Y 是否变了 | bool |
**Finished** | 是否已松手（拖拽结束） | bool |

### AxisPickEventArgs 属性

名称 | 描述 | 类型 |
:--|:--|:--|
**X** | 点击位置换算出的 X | double |
**Y** | 点击位置换算出的 Y | double |
**Series** | 命中的系列，`null` 表示附近没有数据点 | AxisSeries`?` |
**PointIndex** | 命中的数据点下标，-1 表示没命中 | int |
**HasPoint** | 是否命中了数据点 | bool |

### AxisOption 属性

名称 | 描述 | 类型 | 默认值 |
:--|:--|:--|:--|
**Scale** | 刻度类型，见 [AxisScale](#axisscale) | AxisScale | Linear |
**Min** | 范围下限（数据值，不是对数值） | double`?` | `null`（自动） |
**Max** | 范围上限（数据值） | double`?` | `null`（自动） |
**Title** | 轴标题，如「计算功率 Pca / kW」 | string`?` | `null` |
**TitleFont** | 轴标题字体 | Font`?` | `null`（用主题字体） |
**LabelFont** | 刻度标签字体 | Font`?` | `null` |
**NumberFormat** | 刻度数字格式 | string`?` | 0.### |
**KiloSuffix** | ≥1000 时缩写为 1.25k | bool | false |
**Formatter** | 完全自定义刻度文字，设置后忽略 NumberFormat | Func`<double, string>` | `null` |
**Ticks** | 手工指定主刻度（数据值），设置后不再自动生成 | double[]`?` | `null` |
**TickSeries** | 对数轴自动刻度用哪个优先数系，见 [PreferredNumberSeries](#preferrednumberseries) | PreferredNumberSeries | R10 |
**MaxMajorTicks** | 主刻度最大数量，0 = 按像素长度自动 | int | 0 |
||||
**ShowLabels** | 显示刻度标签 | bool | true |
**ShowGrid** | 画主网格线 | bool | true |
**ShowMinorGrid** | 画次网格线（对数轴的 2~9 细线） | bool | true |
**ShowAxisLine** | 画轴线 | bool | true |
**ShowTickMarks** | 画刻度短线 | bool | true |
**TickLength** | 刻度短线长度（像素） | int | 4 |
**LabelGap** | 标签与轴线的间距（像素） | int | 6 |
||||
**LabelColor** | 标签颜色 | Color`?` | `null`（主题次要文字色） |
**TitleColor** | 标题颜色 | Color`?` | `null` |
**GridColor** | 主网格颜色 | Color`?` | `null` |
**MinorGridColor** | 次网格颜色 | Color`?` | `null` |
**AxisColor** | 轴线颜色 | Color`?` | `null` |

方法 | 描述 |
:--|:--|
**SetLimits**(double min, double max) | 设置范围（数据值，自动纠正 min > max） |
**ClearLimits**() | 恢复按数据自动计算范围 |
**Format**(double value) | 按当前格式把数值转成刻度文字 |

### AxisSelection 属性

名称 | 描述 | 类型 | 默认值 |
:--|:--|:--|:--|
**Visible** | 是否显示 | bool | false |
**X** | 选择的 X（真实数据值） | double | 0 |
**Y** | 选择的 Y（真实数据值） | double | 0 |
**ShowVertical** | 画竖线 | bool | true |
**ShowHorizontal** | 画横线 | bool | true |
**ShowPoint** | 交点画实心点 | bool | true |
**ShowLabel** | 交点旁显示读数框 | bool | true |
**Color** | 线色 | Color`?` | `null`（主题主色） |
**LineWidth** | 线宽 | float | 1.5F |
**LineStyle** | 线型 | DashStyle | Dash |
**PointRadius** | 交点半径 | float | 4.5F |
**Draggable** | 允许鼠标拖拽这两条线 | bool | true |
**HitTolerance** | 拖拽命中容差（像素） | int | 6 |
**LabelOffset** | 读数框相对交点的偏移（像素） | Point | 12, -12 |
**LabelFormat** | 读数格式，{0}=X，{1}=Y | string`?` | x = {0}\r\ny = {1} |

方法 | 描述 |
:--|:--|
**Set**(double x, double y) | 设置选择点并显示 |
**SetX**(double x) | 只移动竖线 |
**SetY**(double y) | 只移动横线 |
**Hide**() | 隐藏 |

### AxisSeries 属性

名称 | 描述 | 类型 | 默认值 |
:--|:--|:--|:--|
**Name** | 系列名（图例用） | string`?` | `null` |
**X** | X 数据（真实值，不要自己取对数） | double[] | 空 |
**Y** | Y 数据（真实值） | double[] | 空 |
**Color** | 线色 | Color | - |
**LineWidth** | 线宽 | float | 2F |
**LineStyle** | 线型 | DashStyle | Solid |
**DashPattern** | 自定义虚线样式（LineStyle 为 Custom 时生效） | float[]`?` | `null` |
**ShowLine** | 画折线 | bool | true |
**ShowMarkers** | 画数据点标记 | bool | false |
**MarkerShape** | 标记形状，见 [MarkerShape](#markershape) | MarkerShape | None |
**MarkerSize** | 标记大小 | float | 5F |
**Visible** | 是否显示 | bool | true |
**Tag** | 挂在系列上的业务对象 | object`?` | `null` |

### AxisAnnotation 属性

名称 | 描述 | 类型 | 默认值 |
:--|:--|:--|:--|
**Text** | 注释文字，支持 `\r\n` 换行 | string`?` | `null` |
**X** | 锚点 X（真实数据值） | double | 0 |
**Y** | 锚点 Y（真实数据值） | double | 0 |
**Color** | 文字颜色 | Color`?` | `null`（主题文字色） |
**Font** | 字体 | Font`?` | `null`（主题注释字体） |
**Rotation** | 旋转角度（顺时针为正），如 -45 | float | 0 |
**Alignment** | 锚点相对文字框的对齐方式 | ContentAlignment | MiddleCenter |
**BackColor** | 背景色 | Color`?` | `null`（无背景） |
**BorderColor** | 边框色 | Color`?` | `null`（无边框） |
**Padding** | 背景内边距（像素） | int | 4 |
**CornerRadius** | 背景圆角半径（像素） | int | 3 |
**OffsetX** | 像素偏移（正数向右） | float | 0 |
**OffsetY** | 像素偏移（正数向下） | float | 0 |
**Visible** | 是否显示 | bool | true |
**Tag** | 业务对象 | object`?` | `null` |

方法 | 描述 | 返回值 |
:--|:--|:--|
**SetStyle**(Color color, float fontSize, FontStyle style) | 一次设置颜色与字体 | AxisAnnotation |
**SetRotation**(float degrees) | 设置旋转角度 | AxisAnnotation |

### AxisTheme 属性

名称 | 描述 | 类型 |
:--|:--|:--|
**Background** | 控件底色 | Color |
**PlotBackground** | 绘图区底色 | Color |
**TextColor** | 主文字色 | Color |
**SecondaryTextColor** | 次要文字色 | Color |
**AxisColor** | 轴线色 | Color |
**GridColor** | 主网格色 | Color |
**MinorGridColor** | 次网格色 | Color |
**SelectionColor** | 选择十字线色 | Color |
**TooltipBackground** | 读数框底色 | Color |
**TooltipBorder** | 读数框边框色 | Color |
**TooltipText** | 读数框文字色 | Color |
**LegendBackground** | 图例底色 | Color |
**Padding** | 四周留白（像素） | int |
**TitleFont** | 标题字体 | Font |
**AxisTitleFont** | 轴标题字体 | Font |
**TickFont** | 刻度字体 | Font |
**AnnotationFont** | 注释字体 | Font |
**SeriesPalette** | 未指定颜色时按顺序取的系列配色 | Color[] |

静态方法 | 描述 | 返回值 |
:--|:--|:--|
**CreateDefault**() | 与 AntdUI 浅色观感一致的默认主题 | AxisTheme |
**CreateDark**() | 暗色主题 | AxisTheme |

### AxisScale

值 | 描述 |
:--|:--|
**Linear** | 线性坐标（等距） |
**Log10** | 常用对数坐标（底 10），机械行业选型图、功率-转速图基本都用它 |
**Log2** | 以 2 为底的对数坐标（倍频程、频谱图） |

### PreferredNumberSeries

值 | 描述 |
:--|:--|
**None** | 不用优先数系（对数轴按 1-2-5 十进制打刻度） |
**R5** | 1、1.6、2.5、4、6.3 |
**R10** | 1、1.25、1.6、2、2.5、3.15、4、5、6.3、8 |
**R20** | 1、1.12、1.25、1.4、1.6、1.8、2、2.24、2.5、2.8、3.15、3.55、4…… |
**R40** | 最密的一档 |

### MarkerShape

值 | 描述 |
:--|:--|
**None** | 不画标记 |
**Circle** | 圆形 |
**Square** | 方形 |
**Diamond** | 菱形 |

### AxisCorner

绘图区的四个角，用于图例停靠（`LegendCorner`）。

值 | 描述 |
:--|:--|
**TopLeft** | 左上 |
**TopRight** | 右上（默认） |
**BottomLeft** | 左下 |
**BottomRight** | 右下 |

### AxisReadoutPosition

鼠标读数框的位置（`ReadoutPosition`）。

值 | 描述 |
:--|:--|
**Follow** | 跟随鼠标，放在光标右下方，贴边时自动翻到另一侧（默认） |
**TopLeft** | 固定左上 |
**TopRight** | 固定右上 |
**BottomLeft** | 固定左下 |
**BottomRight** | 固定右下 |

### 示例

```csharp
// 双对数坐标：普通 V 带选型图（横轴计算功率 Pca，纵轴小带轮转速 n1）
var chart = new AntdUI.AxisChart
{
    Dock = DockStyle.Fill,
    Text = "普通 V 带选型"
};

chart.XAxis.Scale = AxisScale.Log10;
chart.YAxis.Scale = AxisScale.Log10;
chart.XAxis.Title = "计算功率 Pca/kW";
chart.YAxis.Title = "小带轮转速 n1(r/min)";
chart.XAxis.SetLimits(0.8, 250);
chart.YAxis.SetLimits(100, 5000);
chart.XAxis.NumberFormat = "0.###";
chart.YAxis.NumberFormat = "0";
chart.XAxis.TickSeries = PreferredNumberSeries.R10;
chart.YAxis.TickSeries = PreferredNumberSeries.R10;

// 折线：X / Y 传真实数据值，对数换算由轴负责。
// 双对数下每种带型的适用区间近似一条平行直线，所以相邻带型之间要拉开一个数量级才看得清。
var z = chart.AddLine("Z",
    new double[] { 0.8, 5.0, 5.74 },
    new double[] { 370.0, 2596.0, 3816.3 }, Color.FromArgb(40, 167, 69));
z.ShowMarkers = true;

var a = chart.AddLine("A",
    new double[] { 0.985, 10.08, 11.33 },
    new double[] { 100.0, 1295.55, 2339.5 }, Color.FromArgb(138, 43, 226));

var b = chart.AddLine("B",
    new double[] { 2.897, 19.915, 21.242 },
    new double[] { 100.0, 942.37, 1331.51 }, Color.FromArgb(255, 165, 0));

// 相邻带型之间的过渡边界，工程图惯例画成灰色虚线
var boundary = chart.AddLine("Axu",
    new double[] { 0.8, 7.96, 8.71 },
    new double[] { 158.3, 2028.0, 3094.5 }, Color.FromArgb(100, 100, 100));
boundary.LineStyle = DashStyle.Dash;

// 旋转注释：基准直径推荐范围沿选型线 -45° 排布
chart.AddText("dd1=50~71mm", 1.6, 1600).SetRotation(-45);
chart.AddText("dd1=75~100mm", 3, 850).SetRotation(-45);

// 代码指定选择点，读数框格式可自定义
chart.Selection.LabelFormat = "Pca = {0} kW\r\nn1 = {1} r/min";
chart.Selection.Set(5.0, 1500);

// 只看图、不许缩放平移
chart.ReadOnlyView = true;

// 导出 2 倍分辨率 PNG
chart.SaveImage(@"D:\axis-chart.png", chart.Width, chart.Height, 2f);
```

```csharp
// 线性坐标 + 手工刻度
chart.XAxis.Scale = AxisScale.Linear;
chart.YAxis.Scale = AxisScale.Linear;
chart.XAxis.ClearLimits();
chart.YAxis.ClearLimits();
chart.XAxis.Ticks = new double[] { 0, 25, 50, 75, 100 };
chart.YAxis.NumberFormat = "0.0";
chart.YAxis.KiloSuffix = true;
```

```csharp
// 跟随 AntdUI 主题（暗色模式自动切换）
chart.Theme = AxisTheme.CreateDark();
// 或彻底自定义
var theme = AxisTheme.CreateDefault();
theme.GridColor = Color.FromArgb(30, 0, 0, 0);
chart.Theme = theme;
```
