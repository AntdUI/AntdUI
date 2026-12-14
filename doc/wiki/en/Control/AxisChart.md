[Home](../Home.md)・[UpdateLog](../UpdateLog.md)・[Config](../Config.md)・[Theme](../Theme.md)

## AxisChart

AxisChart Chart 📈

> A lightweight plotting control. Supports linear / logarithmic (log10, log2) axes, preferred number series ticks, line series, rotated text annotations and an x / y selection crosshair.
>
> Drawn with GDI+ only, with no third-party charting dependency. Suited to engineering drawings, selection charts and test curves.
>
> Compared with Chart: Chart uses a **category axis** to answer "which bar is higher" (bar / pie / radar), while AxisChart uses a **real numeric axis** to answer "what is y at this x" — logarithmic axes, preferred number ticks, and exact readouts.

- DefaultProperty：Text
- DefaultEvent：SelectionChanged

### Properties

Name | Description | Type | Default Value |
:--|:--|:--|:--|
**Text** | Title | string`?` | `null` |
||||
**XAxis** | X axis settings, see [AxisOption](#plotaxis-properties) | AxisOption | - |
**YAxis** | Y axis settings, see [AxisOption](#plotaxis-properties) | AxisOption | - |
**Selection** | Selection crosshair, see [AxisSelection](#plotselection-properties) | AxisSelection | - |
**Theme** | Color theme, see [AxisTheme](#plottheme-properties) | AxisTheme`?` | follows AntdUI |
||||
**AllowSelect** | Click the chart area to set an x / y selection point | bool | true |
**EnableZoom** | Mouse wheel zoom (Ctrl = X only, Shift = Y only) | bool | true |
**EnablePan** | Drag with left button to pan | bool | true |
**EnableDoubleClickReset** | Double click to reset to the auto range | bool | true |
**ReadOnlyView** | Read-only view: disables zoom, pan and double click reset at once | bool | false |
**ZoomFactor** | Zoom factor per wheel notch | float | 0.82F |
||||
**ShowCrosshair** | Crosshair following the mouse | bool | true |
**ShowLegend** | Show legend (engineering charts usually label lines directly) | bool | false |
**LegendCorner** | Corner where the legend docks | [AxisCorner](#axiscorner) | TopRight |
**ReadoutPosition** | Mouse readout position: follow the cursor or pin to a corner | [AxisReadoutPosition](#axisreadoutposition) | Follow |
**ShowGrid** | Show grid lines (applies to both X and Y axis) | bool | true |
**ShowMinorGrid** | Show minor grid lines (subdivisions on log axes) | bool | true |
**EmptyText** | Text shown when there is no data | string`?` | 暂无数据 |

#### Legend and readout placement

The legend docks to the top-right corner by default, and the mouse readout follows the cursor (placed to its lower right, flipping to the other side near an edge), so the two never overlap by default.

```csharp
chart.ShowLegend = true;
chart.LegendCorner = AxisCorner.BottomLeft;              // legend to the bottom-left
chart.ReadoutPosition = AxisReadoutPosition.TopRight;    // readout pinned to top-right (no follow)
```

Drawing order is selection → legend → mouse readout, and the readout always yields: when it would cover the legend or the selection label, follow mode picks another quadrant and pinned mode tries the remaining corners. Data, annotations and the selection point are unaffected.

#### Zoom limits

Zooming always happens in the axis transform space, so a log axis scales in equal decades and any reading keeps its ratio. After zooming in, ticks are still R5 / R10 values — zooming into 40~63 only yields 40, 50 and 63.

Ranges are clamped so you cannot scroll into a meaningless view:

Axis | Visible span | Value bounds |
:--|:--|:--|
Log | 0.15 ~ 12 decades (about 1.41x ~ 1T) | 1e-12 ~ 1e300 |
Linear | No minimum span, overflow guarded | ±1e300 |

Once a limit is reached the view stops instead of expanding further. Tick labels on one axis share a single notation: when the range reaches 1e6 or includes values below 1e-4, the whole axis switches to scientific notation (`1.25E+6`), so `160000` never sits next to `1E+6`.

Annotations behave the same way: they are anchored to data coordinates, are hidden once their anchor scrolls out of view, and all annotation drawing is clipped to the plot area so rotated text can never spill onto the axis labels.

### Methods

Name | Description | Returns |
:--|:--|:--|
**AddLine**(string name, double[] xs, double[] ys, Color color) | Add a line series; pass `Color.Empty` to use the palette | [AxisSeries](#plotseries-properties) |
**AddLine**(string name, double[] xs, double[] ys) | Add a line series, color taken from the palette | AxisSeries |
**AddText**(string text, double x, double y) | Add a text annotation; x / y are data values | [AxisAnnotation](#plotannotation-properties) |
**Clear**() | Remove all series and annotations | void |
**AutoScale**() | Recalculate the range from the data (same as double click reset) | void |
**ResetView**() | Return to the initial view | void |
**RefreshData**() | Repaint after the data arrays were modified in place | void |
**RenderImage**(int width, int height, float scale) | Render to a bitmap; scale 2 = 2x resolution | Bitmap |
**SaveImage**(string path, int width, int height, float scale) | Export a PNG file | void |

### Events

Name | Description | Returns | Parameters |
:--|:--|:--|:--|
**SelectionChanged** | Selection crosshair changed (click or drag) | void | AxisSelectionEventArgs `e` |
**PointPicked** | A data point was picked | void | AxisPickEventArgs `e` |

### AxisSelectionEventArgs Properties

Name | Description | Type |
:--|:--|:--|
**X** | Current X (real data value) | double |
**Y** | Current Y (real data value) | double |
**ChangedX** | Whether X changed | bool |
**ChangedY** | Whether Y changed | bool |
**Finished** | Whether the mouse was released (drag finished) | bool |

### AxisPickEventArgs Properties

Name | Description | Type |
:--|:--|:--|
**X** | X value converted from the click position | double |
**Y** | Y value converted from the click position | double |
**Series** | Hit series, `null` when no data point is nearby | AxisSeries`?` |
**PointIndex** | Index of the hit data point, -1 when nothing was hit | int |
**HasPoint** | Whether a data point was hit | bool |

### AxisOption Properties

Name | Description | Type | Default Value |
:--|:--|:--|:--|
**Scale** | Scale type, see [AxisScale](#axisscale) | AxisScale | Linear |
**Min** | Lower limit (data value, not the logarithm) | double`?` | `null` (auto) |
**Max** | Upper limit (data value) | double`?` | `null` (auto) |
**Title** | Axis title, e.g. "Power Pca / kW" | string`?` | `null` |
**TitleFont** | Axis title font | Font`?` | `null` (theme font) |
**LabelFont** | Tick label font | Font`?` | `null` |
**NumberFormat** | Tick number format | string`?` | 0.### |
**KiloSuffix** | Abbreviate values ≥1000 as 1.25k | bool | false |
**Formatter** | Custom tick text; overrides NumberFormat | Func`<double, string>` | `null` |
**Ticks** | Manual major ticks (data values); disables automatic ticks | double[]`?` | `null` |
**TickSeries** | Preferred number series for log ticks, see [PreferredNumberSeries](#preferrednumberseries) | PreferredNumberSeries | R10 |
**MaxMajorTicks** | Maximum number of major ticks, 0 = automatic by pixel length | int | 0 |
||||
**ShowLabels** | Show tick labels | bool | true |
**ShowGrid** | Draw major grid lines | bool | true |
**ShowMinorGrid** | Draw minor grid lines (2~9 subdivisions on log axes) | bool | true |
**ShowAxisLine** | Draw the axis line | bool | true |
**ShowTickMarks** | Draw tick marks | bool | true |
**TickLength** | Tick mark length in pixels | int | 4 |
**LabelGap** | Gap between label and axis line in pixels | int | 6 |
||||
**LabelColor** | Label color | Color`?` | `null` (secondary text) |
**TitleColor** | Title color | Color`?` | `null` |
**GridColor** | Major grid color | Color`?` | `null` |
**MinorGridColor** | Minor grid color | Color`?` | `null` |
**AxisColor** | Axis line color | Color`?` | `null` |

Methods | Description |
:--|:--|
**SetLimits**(double min, double max) | Set the range (data values, min > max is corrected) |
**ClearLimits**() | Restore automatic range |
**Format**(double value) | Format a value as tick text |

### AxisSelection Properties

Name | Description | Type | Default Value |
:--|:--|:--|:--|
**Visible** | Whether the crosshair is visible | bool | false |
**X** | Selected X (real data value) | double | 0 |
**Y** | Selected Y (real data value) | double | 0 |
**ShowVertical** | Draw the vertical line | bool | true |
**ShowHorizontal** | Draw the horizontal line | bool | true |
**ShowPoint** | Draw a filled dot at the intersection | bool | true |
**ShowLabel** | Show the read-out box next to the intersection | bool | true |
**Color** | Line color | Color`?` | `null` (theme primary) |
**LineWidth** | Line width | float | 1.5F |
**LineStyle** | Dash style | DashStyle | Dash |
**PointRadius** | Intersection dot radius | float | 4.5F |
**Draggable** | Allow dragging the two lines with the mouse | bool | true |
**HitTolerance** | Drag hit tolerance in pixels | int | 6 |
**LabelOffset** | Read-out box offset from the intersection in pixels | Point | 12, -12 |
**LabelFormat** | Read-out format, {0}=X, {1}=Y | string`?` | x = {0}\r\ny = {1} |

Methods | Description |
:--|:--|
**Set**(double x, double y) | Set and show the selection point |
**SetX**(double x) | Move the vertical line only |
**SetY**(double y) | Move the horizontal line only |
**Hide**() | Hide the crosshair |

### AxisSeries Properties

Name | Description | Type | Default Value |
:--|:--|:--|:--|
**Name** | Series name (used by the legend) | string`?` | `null` |
**X** | X data (real values, do not pre-apply log) | double[] | empty |
**Y** | Y data (real values) | double[] | empty |
**Color** | Line color | Color | - |
**LineWidth** | Line width | float | 2F |
**LineStyle** | Dash style | DashStyle | Solid |
**DashPattern** | Custom dash pattern (when LineStyle is Custom) | float[]`?` | `null` |
**ShowLine** | Draw the line | bool | true |
**ShowMarkers** | Draw data point markers | bool | false |
**MarkerShape** | Marker shape, see [MarkerShape](#markershape) | MarkerShape | None |
**MarkerSize** | Marker size | float | 5F |
**Visible** | Whether the series is visible | bool | true |
**Tag** | User data attached to the series | object`?` | `null` |

### AxisAnnotation Properties

Name | Description | Type | Default Value |
:--|:--|:--|:--|
**Text** | Annotation text, supports `\r\n` | string`?` | `null` |
**X** | Anchor X (real data value) | double | 0 |
**Y** | Anchor Y (real data value) | double | 0 |
**Color** | Text color | Color`?` | `null` (theme text) |
**Font** | Font | Font`?` | `null` (theme annotation font) |
**Rotation** | Rotation in degrees, clockwise positive, e.g. -45 | float | 0 |
**Alignment** | Anchor alignment inside the text box | ContentAlignment | MiddleCenter |
**BackColor** | Background color | Color`?` | `null` (transparent) |
**BorderColor** | Border color | Color`?` | `null` (none) |
**Padding** | Background padding in pixels | int | 4 |
**CornerRadius** | Background corner radius in pixels | int | 3 |
**OffsetX** | Pixel offset (positive = right) | float | 0 |
**OffsetY** | Pixel offset (positive = down) | float | 0 |
**Visible** | Whether the annotation is visible | bool | true |
**Tag** | User data | object`?` | `null` |

Methods | Description | Returns |
:--|:--|:--|
**SetStyle**(Color color, float fontSize, FontStyle style) | Set color and font at once | AxisAnnotation |
**SetRotation**(float degrees) | Set the rotation angle | AxisAnnotation |

### AxisTheme Properties

Name | Description | Type |
:--|:--|:--|
**Background** | Control background | Color |
**PlotBackground** | AxisChart area background | Color |
**TextColor** | Primary text color | Color |
**SecondaryTextColor** | Secondary text color | Color |
**AxisColor** | Axis line color | Color |
**GridColor** | Major grid color | Color |
**MinorGridColor** | Minor grid color | Color |
**SelectionColor** | Selection crosshair color | Color |
**TooltipBackground** | Read-out box background | Color |
**TooltipBorder** | Read-out box border | Color |
**TooltipText** | Read-out box text color | Color |
**LegendBackground** | Legend background | Color |
**Padding** | Padding in pixels | int |
**TitleFont** | Title font | Font |
**AxisTitleFont** | Axis title font | Font |
**TickFont** | Tick font | Font |
**AnnotationFont** | Annotation font | Font |
**SeriesPalette** | Palette used when no color is given | Color[] |

Static methods | Description | Returns |
:--|:--|:--|
**CreateDefault**() | Default theme matching the AntdUI light look | AxisTheme |
**CreateDark**() | Dark theme | AxisTheme |

### AxisScale

Value | Description |
:--|:--|
**Linear** | Linear scale (even spacing) |
**Log10** | Base 10 logarithmic scale; the usual choice for selection charts and power-speed charts |
**Log2** | Base 2 logarithmic scale (octave, spectrum) |

### PreferredNumberSeries

Value | Description |
:--|:--|
**None** | No preferred series (log axes use 1-2-5 decades) |
**R5** | 1, 1.6, 2.5, 4, 6.3 |
**R10** | 1, 1.25, 1.6, 2, 2.5, 3.15, 4, 5, 6.3, 8 |
**R20** | 1, 1.12, 1.25, 1.4, 1.6, 1.8, 2, 2.24, 2.5, 2.8, 3.15, 3.55, 4 ... |
**R40** | The densest series |

### MarkerShape

Value | Description |
:--|:--|
**None** | No marker |
**Circle** | Circle |
**Square** | Square |
**Diamond** | Diamond |

### AxisCorner

The four corners of the plot area, used by `LegendCorner`.

Value | Description |
:--|:--|
**TopLeft** | Top-left |
**TopRight** | Top-right (default) |
**BottomLeft** | Bottom-left |
**BottomRight** | Bottom-right |

### AxisReadoutPosition

Position of the mouse readout box (`ReadoutPosition`).

Value | Description |
:--|:--|
**Follow** | Follow the cursor, placed to its lower right and flipping near edges (default) |
**TopLeft** | Pinned top-left |
**TopRight** | Pinned top-right |
**BottomLeft** | Pinned bottom-left |
**BottomRight** | Pinned bottom-right |

### Example

```csharp
// Log-log axes: V-belt selection chart (x = design power Pca, y = small pulley speed n1)
var chart = new AntdUI.AxisChart
{
    Dock = DockStyle.Fill,
    Text = "V-belt selection"
};

chart.XAxis.Scale = AxisScale.Log10;
chart.YAxis.Scale = AxisScale.Log10;
chart.XAxis.Title = "Design power Pca/kW";
chart.YAxis.Title = "Small pulley speed n1(r/min)";
chart.XAxis.SetLimits(0.8, 250);
chart.YAxis.SetLimits(100, 5000);
chart.XAxis.NumberFormat = "0.###";
chart.YAxis.NumberFormat = "0";
chart.XAxis.TickSeries = PreferredNumberSeries.R10;
chart.YAxis.TickSeries = PreferredNumberSeries.R10;

// Line series: pass real data values, the axis applies the log.
// On log-log axes each belt type is nearly a straight parallel line, so neighbouring
// types have to be about one order of magnitude apart to stay readable.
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

// Boundary between neighbouring belt types, drawn as a grey dashed line by convention
var boundary = chart.AddLine("Axu",
    new double[] { 0.8, 7.96, 8.71 },
    new double[] { 158.3, 2028.0, 3094.5 }, Color.FromArgb(100, 100, 100));
boundary.LineStyle = DashStyle.Dash;

// Rotated annotations: recommended dd1 ranges run -45 degrees along the selection lines
chart.AddText("dd1=50~71mm", 1.6, 1600).SetRotation(-45);
chart.AddText("dd1=75~100mm", 3, 850).SetRotation(-45);

// Set the selection point in code; the readout format is customisable
chart.Selection.LabelFormat = "Pca = {0} kW\r\nn1 = {1} r/min";
chart.Selection.Set(5.0, 1500);

// View only, no zoom or pan
chart.ReadOnlyView = true;

// Export a 2x PNG
chart.SaveImage(@"D://axis-chart.png", chart.Width, chart.Height, 2f);
```

```csharp
// Linear axes with manual ticks
chart.XAxis.Scale = AxisScale.Linear;
chart.YAxis.Scale = AxisScale.Linear;
chart.XAxis.ClearLimits();
chart.YAxis.ClearLimits();
chart.XAxis.Ticks = new double[] { 0, 25, 50, 75, 100 };
chart.YAxis.NumberFormat = "0.0";
chart.YAxis.KiloSuffix = true;
```

```csharp
// Follow the AntdUI theme (dark mode switches automatically)
chart.Theme = AxisTheme.CreateDark();
// Or fully custom
var theme = AxisTheme.CreateDefault();
theme.GridColor = Color.FromArgb(30, 0, 0, 0);
chart.Theme = theme;
```
