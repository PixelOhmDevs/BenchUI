# Docking

![A tool dragged from the right side to the left side](../images/docking.gif)

`BenchDockManager` puts tool panes around your documents. It works the way it does in Visual Studio: every pane has a title bar with a menu, a pin and a close button.

```csharp
var documents = new BenchDocumentWorkspace();
documents.Open("voltage", new BenchRadialGauge { Maximum = 30, Unit = "V", Value = 12 }, "Voltage");

var manager = new BenchDockManager { Document = documents };
manager.AddTool("Devices", new ListBox(), Dock.Left);
manager.AddTool("Channels", new ListBox(), Dock.Left);
manager.AddTool("Output", new TextBox { AcceptsReturn = true }, Dock.Bottom);
manager.ShowTool("Devices");

var view = new MenuItem { Header = "_View" };
view.Items.Add(manager.CreateToolsMenu());
```

Tools on the same edge share a pane and show as tabs. Put the tools menu in your View menu, so people can bring back a tool they closed.

**Set the `DataContext` on the tool itself.** A floating tool is in its own window and does not get the `DataContext` of your page.

## What people can do

| Task | With the mouse | With the keyboard | In code |
| --- | --- | --- | --- |
| Move a whole pane | Drag its title bar to a guide | Alt+Minus, Move to | `DockTool` |
| Move one tool | Drag its tab to a guide | | `DockTool` |
| Join another pane as a tab | Drop on the center guide | | `DockTool` |
| Float | Drop away from the guides, or double-click the title bar | Alt+Minus, Float | `FloatTool` |
| Dock again | Double-click the title bar of the window | Alt+Minus, Dock | `RedockTool` |
| Hide at the edge | Pin button | Alt+Minus, Auto hide | `AutoHide`, `PinTool` |
| Close | Close button | Shift+Escape | `HideTool` |
| Show again | Tools menu | Tools menu | `ShowTool` |
| Cancel a drag | | Escape | |

Hold Ctrl while you drag a window to move it without docking. `CanFloat = false` keeps everything in one window. `CanHideTools = false` removes the close buttons.

## Save the layout

```csharp
var layout = manager.CaptureLayout();
manager.RestoreLayout(layout);
manager.ResetLayout();
```

Add the same tools before you restore. To save the window, tools and documents without extra code, use a session. See [Application windows](application-windows.md#save-the-window-and-layout).

## Documents

`BenchDocumentWorkspace` holds the tabs in the middle. Give every document an ID that stays the same, such as its file path.

Drag a tab to split the area, join another group or float it. Ctrl+F4 closes the active document. Call `SetDirty` when the content changes, and people are asked before unsaved work is closed.
