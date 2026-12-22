# Bench UI

**Avalonia controls for engineering apps.** Gauges, LEDs, digital displays, knobs, live data grids and docking windows for instrument panels, test benches, lab tools and device configurators.

![Gauges, LEDs, level meters and a digital display moving with live values](https://raw.githubusercontent.com/Touseefelahi/BenchUI/main/images/instruments.gif)

[**Watch the 29 second video**](https://github.com/Touseefelahi/BenchUI/blob/main/images/bench-ui.mp4) · [Download the beta](https://github.com/Touseefelahi/BenchUI/releases) · [Documentation](https://github.com/Touseefelahi/BenchUI/blob/main/docs/README.md) · [Sample app](https://github.com/Touseefelahi/BenchUI/tree/main/samples/BenchStation)

> **This is a free public beta (0.8.0-beta.1).** Names and behavior can still change before the final version. It needs .NET 10 and Avalonia 12.2.2.

## Why Bench UI

General control libraries stop at buttons, lists and forms. An app for hardware also needs a needle that moves, a value that shows as `12.5 mV`, a lamp that turns red, and a table that updates many times a second. Bench UI has these parts and gives the normal Avalonia controls the same look, so the whole app fits together.

```xml
<bench:BenchRadialGauge Width="220" Height="220" Maximum="30" Unit="V" Label="Output" Value="{Binding Voltage}">
  <bench:GaugeZone From="0" To="24" Status="Ok" />
  <bench:GaugeZone From="24" To="30" Status="Fault" />
</bench:BenchRadialGauge>
```

## See it move

### Live data grid

Sort and filter while values change. Cells can hold instruments such as bars and LEDs.

![A grid with live readings, filtered while it runs](https://raw.githubusercontent.com/Touseefelahi/BenchUI/main/images/live-grid.gif)

### Docking

Drag a tool, drop it on a guide, float it or tuck it away at the edge. It works the way it does in Visual Studio.

![A tool dragged from the right side to the left side](https://raw.githubusercontent.com/Touseefelahi/BenchUI/main/images/docking.gif)

### Light, dark and your own accent

Change the theme, accent color and density while the app runs.

![The same page in light and dark with different accent colors](https://raw.githubusercontent.com/Touseefelahi/BenchUI/main/images/theme.gif)

### Tanks, meters and alarms

![A tank, a thermometer, a panel meter and an alarm list](https://raw.githubusercontent.com/Touseefelahi/BenchUI/main/images/tank.gif)

All values in these pictures are simulated. The recordings show the [sample app](https://github.com/Touseefelahi/BenchUI/tree/main/samples/BenchStation), which you can run yourself.

## Get started

The beta is not on nuget.org. You install it from a folder on your computer.

1. Download `BenchUI-0.8.0-beta.1.zip` from the [releases page](https://github.com/Touseefelahi/BenchUI/releases) and extract it, for example to `C:\Packages\BenchUI`.
2. Tell NuGet about the folder and create an app:

```powershell
dotnet nuget add source C:\Packages\BenchUI --name BenchUI
dotnet new install C:\Packages\BenchUI\BenchUI.Templates.0.8.0-beta.1.nupkg
dotnet new benchui.app -n StationStudio
dotnet run --project StationStudio
```

To add Bench UI to an app you already have, read [Getting started](https://github.com/Touseefelahi/BenchUI/blob/main/docs/getting-started.md).

## What you get

| Package | What it provides |
| --- | --- |
| BenchUI.Theme | Light and dark theme, accent color, density and icons |
| BenchUI.Instruments | Gauges, LEDs, seven segment displays, readouts, knobs and unit inputs |
| BenchUI.Controls | Data grid, property grid, navigation, docking, ribbon, advanced inputs, dialogs and application windows |
| BenchUI.Industrial | Multimeter, tank, thermometer, alarm list and other station displays |
| BenchUI.Documents | Barcode and PDF previews |
| BenchUI.Core | Engineering notation such as 12.5 mV, for reading and writing values |
| BenchUI.Templates | Starter projects for `dotnet new` |

## Documentation

| Guide | What it covers |
| --- | --- |
| [Getting started](https://github.com/Touseefelahi/BenchUI/blob/main/docs/getting-started.md) | Install, first gauge, templates |
| [Instruments](https://github.com/Touseefelahi/BenchUI/blob/main/docs/instruments.md) | Gauges, LEDs, displays, knobs and engineering values |
| [Data grid](https://github.com/Touseefelahi/BenchUI/blob/main/docs/data-grid.md) | Live rows, instruments in cells, editing, trees |
| [Docking](https://github.com/Touseefelahi/BenchUI/blob/main/docs/docking.md) | Tools, documents, floating windows, saved layouts |
| [Theme](https://github.com/Touseefelahi/BenchUI/blob/main/docs/theme.md) | Colors, accent, density, style classes, icons |
| [Inputs](https://github.com/Touseefelahi/BenchUI/blob/main/docs/inputs.md) | Units, IP and MAC addresses, tags, ranges, dates, files |
| [Application windows](https://github.com/Touseefelahi/BenchUI/blob/main/docs/application-windows.md) | Navigation, commands, saved sessions, messages |
| [Industrial displays](https://github.com/Touseefelahi/BenchUI/blob/main/docs/industrial.md) | Multimeter, tank, alarms, registers |
| [Barcodes and PDF](https://github.com/Touseefelahi/BenchUI/blob/main/docs/documents.md) | Labels and PDF preview |
| [Questions and answers](https://github.com/Touseefelahi/BenchUI/blob/main/docs/faq.md) | License, platforms, common problems |

## Not tested yet

- Screen readers such as Narrator
- Moving windows between displays with different scaling
- Linux and macOS as real desktops. Automated tests also run on Linux, without a display.
- The templates inside the Visual Studio dialogs. They are tested with `dotnet new`.

The industrial controls are displays. Do not use them as a safety system.

## Feedback

This beta is here to get feedback. Tell me what is missing for your app, or what does not work, in [Issues](https://github.com/Touseefelahi/BenchUI/issues). For a problem, include the version, your operating system and the steps to see it.

## License

The beta is free to use, also in commercial applications, under the Bench UI Beta License in the [LICENSE](https://github.com/Touseefelahi/BenchUI/blob/main/LICENSE) file. It covers the beta only. The final version may have a different license and a price. The library source code is not public. Parts made by others are listed in [THIRD-PARTY-NOTICES.md](https://github.com/Touseefelahi/BenchUI/blob/main/THIRD-PARTY-NOTICES.md).
