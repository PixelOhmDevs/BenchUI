using System.Globalization;
using BenchUI;
using BenchUI.Controls;
using BenchUI.Instruments;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BenchStation;

/// <summary>A simulated power supply, a set of channels and a tank. Replace <see cref="Tick"/> with your device.</summary>
public partial class Station : ObservableObject
{
    private readonly Random _random = new(7);
    private double _time;

    public Station()
    {
        (string Name, double Nominal)[] rails =
        [
            ("Logic supply", 3.3), ("USB supply", 5), ("Motor supply", 24), ("Sensor reference", 2.5),
            ("Shunt voltage", 0.05), ("Relay supply", 12), ("ADC input", 1.2), ("Bias voltage", 0.6)
        ];
        Channels = [.. Enumerable.Range(0, 48).Select(i =>
        {
            var (name, nominal) = rails[i % rails.Length];
            return new Channel($"CH-{i + 1:00}", $"{name} {(char)('A' + (i / rails.Length))}", nominal);
        })];
        Columns =
        [
            BenchGridColumn.Create<Channel, string>("Channel", 110, x => x.Id),
            BenchGridColumn.Create<Channel, string>("Signal", 190, x => x.Name),
            BenchGridColumn.Create<Channel, double>("Nominal", 120, x => x.Nominal, Volts, alignRight: true),
            BenchGridColumn.Create<Channel, double>("Reading", 140, x => x.Value, Volts, alignRight: true),
            BenchGridColumn.Create<Channel, double>("Deviation", 210, x => x.Deviation, cell: DeviationBar),
            BenchGridColumn.Create<Channel, string>("Result", 120, x => x.Result, cell: ResultLed)
        ];
        for (var i = 0; i < 90; i++)
        {
            Tick(1 / 30.0);
        }
    }

    public Meter[] Meters { get; } = [.. Enumerable.Range(1, 8).Select(i => new Meter($"CH{i}"))];

    public Channel[] Channels { get; }

    public IReadOnlyList<BenchGridColumn> Columns { get; }

    [ObservableProperty]
    public partial double SetVoltage { get; set; } = 12;

    [ObservableProperty]
    public partial double CurrentLimit { get; set; } = 2.5;

    [ObservableProperty]
    public partial bool IsOutputOn { get; set; } = true;

    [ObservableProperty]
    public partial double Voltage { get; private set; }

    [ObservableProperty]
    public partial double Current { get; private set; }

    [ObservableProperty]
    public partial double Power { get; private set; }

    [ObservableProperty]
    public partial double Temperature { get; private set; } = 38;

    [ObservableProperty]
    public partial string Display { get; private set; } = "00.000";

    [ObservableProperty]
    public partial bool IsLimiting { get; private set; }

    [ObservableProperty]
    public partial bool IsHot { get; private set; }

    [ObservableProperty]
    public partial double TankLevel { get; private set; } = 60;

    [ObservableProperty]
    public partial double TankTemperature { get; private set; } = 48;

    [ObservableProperty]
    public partial double Leakage { get; private set; } = 20;

    /// <summary>Moves the simulation forward.</summary>
    public void Tick(double seconds)
    {
        _time += seconds;
        var load = 13 + (2 * Math.Sin(_time * 0.9));
        var target = IsOutputOn ? SetVoltage : 0;
        IsLimiting = target / load > CurrentLimit;
        target = IsLimiting ? CurrentLimit * load : target;
        Voltage = Math.Max(0, Voltage + ((target - Voltage) * Math.Min(1, seconds * 8)) + Noise(IsOutputOn ? 0.01 : 0));
        Current = Voltage / load;
        Power = Voltage * Current;
        Temperature += (28 + (Power * 1.5) - Temperature) * seconds * 0.4;
        IsHot = Temperature > 60;
        Display = Voltage.ToString("00.000", CultureInfo.InvariantCulture);

        for (var i = 0; i < Meters.Length; i++)
        {
            Meters[i].Level = Math.Clamp(52 + (40 * Math.Sin((_time * (1.2 + (i * 0.31))) + i)) + Noise(14), 0, 100);
        }
        for (var i = 0; i < Channels.Length; i++)
        {
            var drift = ((i % 6 == 2 ? 4.8 : 3.2) * Math.Sin((_time * (0.5 + (i % 5 * 0.12))) + (i * 1.7))) + Noise(0.5);
            Channels[i].Update(drift);
        }
        TankLevel = 58 + (36 * Math.Sin(_time * 0.55));
        TankTemperature = 50 + (22 * Math.Sin((_time * 0.4) + 1));
        Leakage = Math.Pow(10, 1.6 + (1.1 * Math.Sin(_time * 0.7)));
    }

    private double Noise(double size) => (_random.NextDouble() - 0.5) * 2 * size;

    private static string Volts(double value) => EngineeringValue.Format(value, "V", 4);

    private static BenchLinearGauge DeviationBar(Channel channel)
    {
        var bar = new BenchLinearGauge
        {
            Minimum = -5, Maximum = 5, ShowScale = false, ShowValue = false, BarThickness = 10, IsAnimated = false,
            Margin = new Avalonia.Thickness(4, 0), VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
            Zones = { new(-5, -4, InstrumentStatus.Fault), new(-4, 4, InstrumentStatus.Ok), new(4, 5, InstrumentStatus.Fault) }
        };
        void Show() => bar.Value = channel.Deviation;
        channel.PropertyChanged += (_, _) => Show();
        Show();
        return bar;
    }

    private static BenchLed ResultLed(Channel channel)
    {
        var led = new BenchLed { Diameter = 10 };
        void Show()
        {
            led.Label = channel.Result;
            led.Status = channel.Result == "Pass" ? InstrumentStatus.Ok : InstrumentStatus.Fault;
        }
        channel.PropertyChanged += (_, _) => Show();
        Show();
        return led;
    }
}

/// <summary>One row of the live grid.</summary>
public partial class Channel(string id, string name, double nominal) : ObservableObject
{
    public string Id { get; } = id;

    public string Name { get; } = name;

    public double Nominal { get; } = nominal;

    public double Deviation { get; private set; }

    public string Result => Math.Abs(Deviation) <= 4 ? "Pass" : "Check";

    [ObservableProperty]
    public partial double Value { get; private set; } = nominal;

    public void Update(double deviation)
    {
        Deviation = deviation;
        Value = Nominal * (1 + (deviation / 100));
    }
}

public partial class Meter(string name) : ObservableObject
{
    public string Name { get; } = name;

    [ObservableProperty]
    public partial double Level { get; set; }
}
