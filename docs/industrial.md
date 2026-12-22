# Industrial displays

![A tank, a thermometer, a panel meter and an alarm list](../images/tank.gif)

Add the package when you need these controls:

```powershell
dotnet add package BenchUI.Industrial --version 0.8.0-beta.1
```

> These controls only display values and collect input. They do not talk to hardware and they are not a safety system. Never use a button on the screen as an emergency stop.

| Control | What it does |
| --- | --- |
| BenchMultimeter | Shows a reading with the right prefix, plus minimum, maximum and hold |
| BenchTank, BenchThermometer | Fill up to a value and turn red outside `Low` and `High` |
| BenchPanelMeter | A needle meter with a logarithmic or linear scale |
| BenchLedMatrix | A dot matrix with a scrolling message |
| BenchAlarmManager | A list of alarms with search, filter and acknowledge |
| BenchRegisterEditor | Edits a 16 bit register as bits, hex, decimal or binary |
| BenchDigitalIo | Named inputs and outputs |
| BenchPidPanel | Setpoint, gains, process value and output |
| BenchMeasurementTable | Measurements with limits, pass count, range and mean |

```xml
<StackPanel Spacing="12">
  <bench:BenchLedMatrix Width="400" Height="44" Columns="60" Message="READY" />
  <bench:BenchTank Value="{Binding TankLevel}" Low="10" High="90" />
  <bench:BenchThermometer Value="{Binding TankTemperature}" />
</StackPanel>
```

Some controls get their data from code:

```csharp
var meter = new BenchMultimeter { Unit = "A" };
meter.Push(0.0000198);   // shows 19.8 µA

var alarms = new BenchAlarmManager();
var id = alarms.Raise(InstrumentStatus.Fault, "Tank level is high");
alarms.Acknowledge(id);
```

The alarm list is kept in memory. Save it in your own app if you need the history later.

See [TankPage](../samples/BenchStation/Views/TankPage.axaml) in the sample app for a full page.
