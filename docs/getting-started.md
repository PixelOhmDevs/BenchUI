# Getting started

You need the .NET 10 SDK. Bench UI uses Avalonia 12.2.2.

## 1. Get the packages

The beta is not on nuget.org. Download `BenchUI-0.8.0-beta.1.zip` from the [releases page](https://github.com/Touseefelahi/BenchUI/releases) and extract it, for example to `C:\Packages\BenchUI`. Then tell NuGet about the folder. You do this once.

```powershell
dotnet nuget add source C:\Packages\BenchUI --name BenchUI
```

## 2a. Start a new app

```powershell
dotnet new install C:\Packages\BenchUI\BenchUI.Templates.0.8.0-beta.1.nupkg
dotnet new benchui.app -n StationStudio
dotnet run --project StationStudio
```

| Template | What you get |
| --- | --- |
| benchui.app | Navigation pages, simulated readings, a live grid and a settings page |
| benchui.editor | A text editor with a ribbon, document tabs, dockable tools and recent files |
| benchui.panel | A themed panel for a project you already have. Pass your namespace with `--namespace` |

Each app has a README that says which files to change first.

## 2b. Or add it to an app you have

```powershell
dotnet add package BenchUI.Controls --version 0.8.0-beta.1
```

BenchUI.Controls brings the theme and the instruments with it. Add BenchUI.Industrial or BenchUI.Documents only when you need them.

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

`Default` follows the system. Use `Light` or `Dark` to choose one.

## 3. Show a value

These three controls share one `Voltage` property. Turn the knob or type `4.7`, and the gauge follows.

```xml
<StackPanel Spacing="12">
  <bench:BenchRadialGauge Width="200" Height="200" Maximum="30" Unit="V" Value="{Binding Voltage}" />
  <bench:BenchKnob Width="88" Maximum="30" SmallChange="0.1" Unit="V" Value="{Binding Voltage}" />
  <bench:BenchUnitInput Minimum="0" Maximum="30" Increment="0.1" Unit="V" Value="{Binding Voltage}" />
</StackPanel>
```

The view model needs a `double` property that reports changes, for example with CommunityToolkit.Mvvm:

```csharp
public partial class SupplyViewModel : ObservableObject
{
    [ObservableProperty]
    public partial double Voltage { get; set; } = 12;
}
```

Change bound values on the UI thread. If your readings arrive on another thread, pass them on with `Dispatcher.UIThread.Post`.

## Next

- Run the [sample app](../samples/BenchStation). It has a power supply, a live grid, a tank station and docking.
- Read about [instruments](instruments.md) or the [data grid](data-grid.md).
