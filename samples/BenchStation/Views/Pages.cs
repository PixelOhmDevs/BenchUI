using Avalonia.Controls;
using Avalonia.Media;
using BenchUI.Instruments;

namespace BenchStation.Views;

public partial class SupplyPage : UserControl
{
    public SupplyPage() => InitializeComponent();
}

public partial class ReadingsPage : UserControl
{
    public ReadingsPage() => InitializeComponent();
}

public partial class TankPage : UserControl
{
    private bool _high;

    public TankPage()
    {
        InitializeComponent();
        Dial.Zones.Add((1, 100, Brushes.SeaGreen));
        Dial.Zones.Add((100, 1000, Brushes.OrangeRed));
        Alarms.Raise(InstrumentStatus.Info, "Station ready");
        DataContextChanged += (_, _) =>
        {
            if (DataContext is Station station)
            {
                station.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName == nameof(Station.Leakage))
                    {
                        Update(station);
                    }
                };
            }
        };
    }

    private void Update(Station station)
    {
        Meter.Push(station.Leakage / 1e6);
        var high = station.TankLevel >= Tank.HighLevel;
        if (high && !_high)
        {
            Alarms.Raise(InstrumentStatus.Fault, "Tank level is high");
        }
        _high = high;
    }

    private static class Tank
    {
        public const double HighLevel = 90;
    }
}
