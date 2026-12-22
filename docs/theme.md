# Theme

![The same page in light and dark with different accent colors](../images/theme.gif)

`BenchTheme` styles the Bench UI controls and the normal Avalonia controls. Add it in `App.axaml` as shown in [Getting started](getting-started.md).

## Change it while the app runs

```csharp
var theme = BenchTheme.Find()!;
theme.Accent = Color.Parse("#0E9F8E");
theme.Density = BenchDensity.Compact;
Application.Current!.RequestedThemeVariant = ThemeVariant.Dark;
```

Compact density makes controls smaller, for screens with many values. `TextScale` makes all text larger or smaller, and `Radius` changes the corners.

There are ready-made presets, one of them with high contrast:

```csharp
BenchTheme.Find()!.Preset = "High contrast";
```

## Use the theme colors

Every color is a resource. Use `DynamicResource`, so your own parts change together with the theme.

```xml
<Border Background="{DynamicResource Bench.Surface}" BorderBrush="{DynamicResource Bench.Border}" BorderThickness="1" Padding="12">
  <TextBlock Foreground="{DynamicResource Bench.Status.Ok}" Text="Connected" />
</Border>
```

| Group | Names |
| --- | --- |
| Surfaces | `Bench.Background`, `Bench.Surface`, `Bench.Surface.Alt`, `Bench.Surface.Raised`, `Bench.Surface.Sunken` |
| Lines | `Bench.Border`, `Bench.Border.Strong`, `Bench.Divider` |
| Text | `Bench.Text`, `Bench.Text.Muted`, `Bench.Text.Disabled` |
| Status | `Bench.Status.Ok`, `Bench.Status.Warn`, `Bench.Status.Fault`, `Bench.Status.Info`, `Bench.Status.Offline`, `Bench.Status.Neutral` |
| Accent | `Bench.Accent`, `Bench.Accent.Hover`, `Bench.Accent.Subtle`, `Bench.Accent.Text`, `Bench.Accent.Foreground` |

Each name is a brush. Add `.Color` for the color, for example `Bench.Surface.Color`. In code, the names are constants on `BenchTokens`.

## Style classes

```xml
<StackPanel Spacing="8">
  <TextBlock Classes="h1" Text="Voltage checks" />
  <TextBlock Classes="muted" Text="Station 01" />
  <Button Classes="accent" Content="Start" />
  <Button Classes="danger" Content="Stop" />
  <Border Classes="card">
    <TextBlock Classes="mono" Text="12.500 V" />
  </Border>
</StackPanel>
```

| Class | Effect |
| --- | --- |
| `Button.accent`, `Button.subtle`, `Button.danger` | Main action, toolbar button, stop or delete |
| `TextBlock.h1`, `h2`, `h3`, `caption`, `muted`, `mono` | Text sizes and styles |
| `Border.card` | A surface with a border and padding |
| `TextBox.clearButton`, `TextBox.revealPasswordButton` | A button to clear the text or show the password |
| `ProgressBar.ok`, `warn`, `fault` | Status colors |

## Icons

The theme includes a set of icons for apps and engineering, such as `Chip`, `Plug`, `Gauge`, `Wave`, `Battery` and `Usb`. Your editor lists all names.

```xml
<StackPanel Spacing="8">
  <bench:BenchIcon Kind="Gauge" />
  <bench:BenchIcon Kind="Bolt" Classes="fault" IconSize="32" />
  <Button Classes="accent">
    <bench:IconLabel Icon="Play" Text="Start run" />
  </Button>
  <Button Content="{bench:Icon Settings}" ToolTip.Tip="Settings" />
</StackPanel>
```

An icon takes the text color of the control it is in. For your own icon, set `Data` to any geometry.
