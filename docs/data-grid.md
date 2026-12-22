# Data grid

![A grid with live readings, filtered while it runs](../images/live-grid.gif)

`BenchDataGrid` shows rows of any type. It creates only the rows you can see, so long lists stay quick.

## Rows and columns

Describe the columns in code. The value you return is used for sorting, and the format function for display. So `50 mV` sorts below `3.3 V`.

```csharp
public sealed record Reading(string Channel, double Voltage);

public class ReadingsViewModel
{
    public ObservableCollection<Reading> Readings { get; } = [new("CH-1", 0.05), new("CH-2", 3.3)];

    public IReadOnlyList<BenchGridColumn> Columns { get; } =
    [
        BenchGridColumn.Create<Reading, string>("Channel", 140, r => r.Channel),
        BenchGridColumn.Create<Reading, double>("Voltage", 160, r => r.Voltage,
            v => EngineeringValue.Format(v, "V"), alignRight: true)
    ];
}
```

```xml
<DockPanel>
  <TextBox Name="Search" DockPanel.Dock="Top" PlaceholderText="Filter" />
  <bench:BenchDataGrid Rows="{Binding Readings}" Columns="{Binding Columns}"
                       Filter="{Binding #Search.Text}" SelectionMode="Multiple" />
</DockPanel>
```

Give the grid a limited height. A star sized row or the last place in a `DockPanel` works. Inside a `StackPanel` or `ScrollViewer`, set `Height`.

## Live values

- **New rows:** use an `ObservableCollection`. A sorted or filtered grid puts new rows in the right place without building everything again.
- **Changed values:** let the row implement `INotifyPropertyChanged`. The cell then updates by itself.
- **Order:** a row does not jump while its value changes. Call `Refresh()` when you want to sort or filter again.
- **Threads:** change rows on the UI thread.

## Instruments in cells

A column can create its own control for each row. This one shows a colored lamp:

```csharp
BenchGridColumn.Create<Reading, string>("Result", 120, r => r.Voltage < 5 ? "Pass" : "Check",
    cell: r => new BenchLed
    {
        Diameter = 10,
        Label = r.Voltage < 5 ? "Pass" : "Check",
        Status = r.Voltage < 5 ? InstrumentStatus.Ok : InstrumentStatus.Fault
    });
```

A control you create must follow changes of the row itself. [Station.cs](../samples/BenchStation/Station.cs) in the sample app shows this with a bar and a lamp.

## What people can do

| Task | How |
| --- | --- |
| Sort | Click a heading. Click again for the other direction, then for the original order |
| Sort by a second column, filter, group, hide or freeze a column | Right-click a heading |
| Change a column's width | Drag its right edge |
| Copy rows | Ctrl+C, then paste into a spreadsheet |

Save the column layout with `CaptureColumns()` and bring it back with `RestoreColumns(layout)`. Each heading must be unique for this.

## Editing

Set `CellMode` and give a column a `Write` function. `Validate` returns a message, or null when the text is fine.

```csharp
public class Channel
{
    public int Limit { get; set; } = 10;
}
```

```csharp
var limit = BenchGridColumn.Create<Channel, int>("Limit", 160, c => c.Limit);
limit.Validate = (_, text) => int.TryParse(text, out var n) && n > 0 ? null : "Enter a number above zero.";
limit.Write = (row, text) => ((Channel)row).Limit = int.Parse(text);

var grid = new BenchDataGrid { CellMode = true, TrackEdits = true, Columns = [limit], Rows = new[] { new Channel(), new Channel() } };
```

Double-click or press F2 to edit, Enter to accept and Escape to cancel. Shift with the arrow keys selects a range. You can paste a block of cells from a spreadsheet. `TrackEdits` turns on undo with Ctrl+Z.

## Trees

`BenchTreeDataGrid` has the same columns, plus a function that returns the children of a row. Use it for devices with channels.

```csharp
public sealed record Device(string Name, string Address, params Device[] Children);
```

```csharp
var tree = new BenchTreeDataGrid
{
    Columns =
    [
        BenchGridColumn.Create<Device, string>("Device", 220, d => d.Name),
        BenchGridColumn.Create<Device, string>("Address", 160, d => d.Address)
    ],
    ChildrenSelector = item => ((Device)item).Children,
    Rows = new[] { new Device("Bench A", "Lab 1", new Device("Supply", "USB 1"), new Device("Meter", "USB 2")) }
};
```

A search shows each match together with its parents.
