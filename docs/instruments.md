# Instruments

![Gauges, LEDs, level meters and a digital display](../images/instruments.gif)

These controls are in BenchUI.Instruments, which comes with BenchUI.Controls.

| Control | Use it for |
| --- | --- |
| BenchRadialGauge | A round gauge with a needle or an arc |
| BenchLinearGauge | A bar or level meter, horizontal or vertical |
| BenchSevenSegment | A digital display with a fixed number of digits |
| BenchValueReadout | A large value with label, unit, trend, minimum and maximum |
| BenchLed | A status lamp that can blink |
| BenchKnob | A knob you drag, turn with the wheel or move with the arrow keys |
| BenchUnitInput | A text box that understands `2.2 MHz` or `250m` |

## Round gauge

```xml
<bench:BenchRadialGauge Width="220" Height="220" Minimum="0" Maximum="30" Unit="V" Label="Output" Value="{Binding Voltage}">
  <bench:GaugeZone From="0" To="20" Status="Ok" />
  <bench:GaugeZone From="20" To="25" Status="Warn" />
  <bench:GaugeZone From="25" To="30" Status="Fault" />
</bench:BenchRadialGauge>
```

- `GaugeStyle="Arc"` fills an arc in place of the needle.
- `StartAngle` and `SweepAngle` change the shape. `-90` and `180` give a half circle.
- The needle moves smoothly to a new value. Set `IsAnimated="False"` to show each value at once.
- `MajorTickCount`, `MinorTicksPerMajor` and `ShowLabels` control the scale.

A new value redraws only the needle or bar, at most once per frame. You can send values faster than the screen can show them.

## Bars and level meters

```xml
<StackPanel Spacing="16">
  <bench:BenchLinearGauge Width="320" Label="Heatsink" Unit="°C" Minimum="20" Maximum="80" Value="{Binding Temperature}">
    <bench:GaugeZone From="50" To="60" Status="Warn" />
    <bench:GaugeZone From="60" To="80" Status="Fault" />
  </bench:BenchLinearGauge>
  <bench:BenchLinearGauge Orientation="Vertical" Height="150" Segments="16" ShowPeak="True" ShowScale="False" Value="{Binding Level}" />
</StackPanel>
```

`Segments` splits the bar into blocks. `ShowPeak` keeps a marker at the highest recent value, then lets it fall.

## Displays and lamps

```xml
<StackPanel Spacing="12">
  <bench:BenchSevenSegment Text="{Binding Display}" DigitCount="6" DigitHeight="44" Status="Ok" />
  <bench:BenchValueReadout Label="Current" Unit="A" Value="{Binding Current}" ShowMinMax="True" />
  <bench:BenchLed Label="Output" Status="Ok" IsOn="{Binding IsOutputOn}" />
  <bench:BenchLed Label="Hot" Status="Fault" IsBlinking="True" IsOn="{Binding IsHot}" />
</StackPanel>
```

`Status` picks a color from the theme: `Accent`, `Ok`, `Warn`, `Fault`, `Info`, `Neutral` or `Offline`.

Give a readout a fixed `Width` when its value changes often, so the controls beside it stay in place.

## Knobs and unit inputs

```xml
<StackPanel Spacing="12">
  <bench:BenchKnob Width="88" Maximum="30" SmallChange="0.1" LargeChange="1" Unit="V" Value="{Binding Voltage}" />
  <bench:BenchUnitInput Width="160" Unit="Hz" Minimum="1" Maximum="10000000" Value="{Binding Frequency}" />
</StackPanel>
```

- Hold Shift while you turn a knob for small steps. `Step` makes it click between values. `IsEndless` lets it turn past the end.
- In a unit input, Enter accepts the text and Escape brings back the last value.

## Engineering values

`EngineeringValue` reads and writes numbers the way engineers do. It is in the `BenchUI` namespace.

```csharp
EngineeringValue.Parse("4.7k").Value;          // 4700
EngineeringValue.Parse("4k7").Value;           // 4700
EngineeringValue.Parse("2.2 MHz");             // 2200000 Hz
EngineeringValue.Format(0.0125, "V");          // "12.5 mV"
EngineeringValue.Format(0.000010, "F");        // "10 µF"
```

A single letter after a number is a prefix, so `5m` means 0.005. If you mean 5 meters, pass the unit: `EngineeringValue.Parse("5 m", "m")`.

## Edit settings in a property grid

Give `BenchPropertyGrid` an object and it builds the editors. Use the normal .NET attributes and `Unit`.

```csharp
public class SupplySettings
{
    [Category("Output"), DisplayName("Voltage"), Unit("V", Increment = 0.1), Range(0, 30)]
    public double Voltage { get; set; } = 12;

    [Category("Output"), DisplayName("Output on")]
    public bool IsOn { get; set; }
}
```

```xml
<bench:BenchPropertyGrid SelectedObject="{Binding Settings}" />
```

Implement `INotifyPropertyChanged` on the object if your code also changes its values. To edit several objects of the same type at once, call `SelectObjects(first, second)`.
