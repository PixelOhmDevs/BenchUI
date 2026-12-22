using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using BenchStation.Views;
using BenchUI.Controls;
using BenchUI.Icons;
using BenchUI.Theme;

namespace BenchStation;

/// <summary>Four pages that share one simulated instrument.</summary>
public class MainWindow : BenchNavigationShell
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(33) };

    public MainWindow()
    {
        Title = "Bench station";
        Width = 1280;
        Height = 720;
        DataContext = Station;
        TitleBar.Icon = new BenchIcon { Kind = BenchIconKind.Gauge, Margin = new Thickness(12, 0, 4, 0) };

        AddPage("Power supply", BenchIconKind.Bolt, () => new SupplyPage());
        AddPage("Live readings", BenchIconKind.Table, () => new ReadingsPage());
        AddPage("Tank station", BenchIconKind.Thermometer, () => new TankPage());
        AddPage("Workspace", BenchIconKind.PanelLeft, () => new WorkspacePage(Station));

        AddCommand("_Station", "_Start or stop", () => IsRunning = !IsRunning, new KeyGesture(Key.F5));
        AddCommand("_View", "_Light or dark", ToggleTheme, new KeyGesture(Key.F6));
        AddCommand("_View", "_Blue accent", () => SetAccent("#1F6FEB"));
        AddCommand("_View", "_Teal accent", () => SetAccent("#0E9F8E"));
        AddCommand("_View", "_Violet accent", () => SetAccent("#7C4DDB"));

        _timer.Tick += (_, _) => Station.Tick(_timer.Interval.TotalSeconds);
        _timer.Start();
        Status = "Simulated values. No hardware is connected.";
    }

    public Station Station { get; } = new();

    /// <summary>Runs or pauses the simulation.</summary>
    public bool IsRunning
    {
        get => _timer.IsEnabled;
        set => _timer.IsEnabled = value;
    }

    public static void ToggleTheme()
    {
        var app = Application.Current!;
        app.RequestedThemeVariant = app.ActualThemeVariant == ThemeVariant.Dark ? ThemeVariant.Light : ThemeVariant.Dark;
    }

    public static void SetAccent(string color) => BenchTheme.Find()!.Accent = Color.Parse(color);

    protected override void OnClosed(EventArgs e)
    {
        _timer.Stop();
        base.OnClosed(e);
    }
}
