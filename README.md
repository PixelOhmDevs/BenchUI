# Bench UI

Bench UI is an Avalonia control and theme library for engineering apps: instrument panels, test benches, lab tools and device configurators.

**This is a beta (0.8.0-beta.1).** Names and behavior can still change before the final version. It needs .NET 10 and uses Avalonia 12.2.2.

![A voltage test application in the dark theme](https://raw.githubusercontent.com/Touseefelahi/BenchUI/main/images/workbench-dark.png)

## What you get

| Package | What it provides |
| --- | --- |
| BenchUI.Theme | Light and dark theme, accent color, density and 103 icons |
| BenchUI.Instruments | Gauges, LEDs, seven segment displays, readouts, knobs and unit inputs |
| BenchUI.Controls | Data grid, property grid, navigation, docking, ribbon, advanced inputs, dialogs and application windows |
| BenchUI.Industrial | Multimeter, tank, thermometer, alarm list and other station displays |
| BenchUI.Documents | Barcode and PDF previews |
| BenchUI.Core | Engineering notation such as 12.5 mV, for reading and writing values |
| BenchUI.Templates | Starter projects for `dotnet new` |

![Gauges](https://raw.githubusercontent.com/Touseefelahi/BenchUI/main/images/gauges-dark.png)

![Data grid in the light theme](https://raw.githubusercontent.com/Touseefelahi/BenchUI/main/images/grid-light.png)

![Industrial station](https://raw.githubusercontent.com/Touseefelahi/BenchUI/main/images/industrial-dark.png)

![Moving a tool to a new place, with guides that show where it will dock](https://raw.githubusercontent.com/Touseefelahi/BenchUI/main/images/docking-dark.png)

![Text boxes and number inputs in the light theme](https://raw.githubusercontent.com/Touseefelahi/BenchUI/main/images/inputs-light.png)

![Document editor with a ribbon, tabs and tools](https://raw.githubusercontent.com/Touseefelahi/BenchUI/main/images/editor-dark.png)

## Install

The beta is not on nuget.org. You install it from a folder on your computer.

1. Download `BenchUI-0.8.0-beta.1.zip` from the [releases page](https://github.com/Touseefelahi/BenchUI/releases) and extract it, for example to `C:\Packages\BenchUI`.
2. Tell NuGet about the folder:

```powershell
dotnet nuget add source C:\Packages\BenchUI --name BenchUI
```

## Start a new application

```powershell
dotnet new install C:\Packages\BenchUI\BenchUI.Templates.0.8.0-beta.1.nupkg
dotnet new benchui.app -n StationStudio
dotnet run --project StationStudio
```

`benchui.app` has navigation pages, simulated readings and saved settings. `benchui.editor` is a document editor with a ribbon, tabs and tools. `benchui.panel` adds a themed panel to a project you already have.

## Add it to an existing Avalonia application

```powershell
dotnet add package BenchUI.Controls --version 0.8.0-beta.1
```

In `App.axaml`, use `BenchTheme` in place of `FluentTheme`:

```xml
<Application xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:bench="https://github.com/Touseefelahi/BenchUI"
             x:Class="StationStudio.App"
             RequestedThemeVariant="Default">
  <Application.Styles>
    <bench:BenchTheme Accent="#1F6FEB" Density="Normal" />
  </Application.Styles>
</Application>
```

Change the look while the application runs:

```csharp
var theme = BenchTheme.Find()!;
theme.Accent = Color.Parse("#0E9F8E");
theme.Density = BenchDensity.Compact;
Application.Current!.RequestedThemeVariant = ThemeVariant.Dark;
```

The packages include descriptions of the public types, so your editor shows help as you type.

## Not tested yet

- Screen readers such as Narrator
- Moving windows between displays with different scaling
- Linux and macOS as real desktops. Automated tests also run on Linux, without a display.
- The templates inside the Visual Studio dialogs. They are tested with `dotnet new`.

The industrial controls are displays. Do not use them as a safety system.

## Feedback

Please report problems in [Issues](https://github.com/Touseefelahi/BenchUI/issues). Include the version, your operating system and the steps to see the problem.

## License

The beta is free to use, also in commercial applications, under the Bench UI Beta License in the LICENSE file. It covers the beta only. The final version may have a different license and a price. The library source code is not public. Parts made by others are listed in THIRD-PARTY-NOTICES.md.
