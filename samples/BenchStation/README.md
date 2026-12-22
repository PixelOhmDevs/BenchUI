# Bench station

A small app that shows what Bench UI can do. All values are simulated and no hardware is needed.

![The power supply page](../../images/power-supply-light.png)

| Page | What it shows |
| --- | --- |
| Power supply | Gauges, a digital display, knobs, LEDs and level meters |
| Live readings | A grid that updates while you sort and filter it |
| Tank station | Tank, thermometer, panel meter, multimeter and alarms |
| Workspace | Tools that dock around documents |

## Run it

First add the package folder as shown in [Getting started](../../docs/getting-started.md#1-get-the-packages). Then run this in the folder of the repository:

```powershell
dotnet run --project samples/BenchStation
```

F5 stops and starts the simulation. F6 switches between light and dark.

## Use your own device

`Station.cs` holds the values that the pages show. Replace the code in `Tick` with readings from your device.
