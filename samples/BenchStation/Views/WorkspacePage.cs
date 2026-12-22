using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using BenchUI.Controls;
using BenchUI.Instruments;

namespace BenchStation.Views;

/// <summary>Tools that dock around documents. The tools and documents show the same live station.</summary>
public class WorkspacePage : UserControl
{
    public WorkspacePage(Station station)
    {
        var documents = new BenchDocumentWorkspace();
        documents.Open("voltage", Gauge("V", 30, nameof(Station.Voltage)), "Voltage");
        documents.Open("current", Gauge("A", 3, nameof(Station.Current)), "Current");
        documents.Activate("voltage");

        Manager.Document = documents;
        Manager.AddTool("Devices", new ListBox { ItemsSource = new[] { "PS-01 power supply", "DM-02 multimeter", "Tank controller" }, SelectedIndex = 0 }, Dock.Left);
        // A floating tool lives in its own window, so it does not inherit the DataContext of this page. Set it on the tool.
        Manager.AddTool("Readings", Readings(station), Dock.Right);
        Manager.AddTool("Output", new TextBox { Classes = { "mono" }, IsReadOnly = true, AcceptsReturn = true, BorderThickness = default, Text = "PS-01 connected\nOutput set to 12 V\nLimit set to 2.5 A" }, Dock.Bottom);
        Content = Manager;
    }

    public BenchDockManager Manager { get; } = new();

    private static BenchRadialGauge Gauge(string unit, double maximum, string path) => new()
    {
        Unit = unit,
        Maximum = maximum,
        Margin = new Thickness(16),
        [!GaugeBase.ValueProperty] = new ReflectionBinding(path)
    };

    private static StackPanel Readings(Station station)
    {
        var panel = new StackPanel { Margin = new Thickness(12), Spacing = 10, DataContext = station };
        foreach (var (label, unit, path) in new[]
        {
            ("Voltage", "V", nameof(Station.Voltage)), ("Current", "A", nameof(Station.Current)), ("Power", "W", nameof(Station.Power))
        })
        {
            panel.Children.Add(new BenchValueReadout
            {
                Label = label, Unit = unit, ShowTrend = false, FontSize = 22,
                [!BenchValueReadout.ValueProperty] = new ReflectionBinding(path)
            });
        }
        return panel;
    }
}
