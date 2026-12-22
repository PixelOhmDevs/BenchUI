# Application windows

![Document editor with a ribbon, tabs and tools](../images/editor-dark.png)

You can start your main window from a ready-made shell. It has a title bar with a menu, command search and a status line.

## Navigation window

```csharp
public class MainWindow : BenchNavigationShell
{
    public MainWindow()
    {
        Title = "Station studio";
        AddPage("Dashboard", BenchIconKind.Home, () => new TextBlock { Text = "Dashboard" });
        AddPage("Settings", BenchIconKind.Settings, () => new TextBlock { Text = "Settings" }, footer: true);
        AddCommand("_Station", "_Start", () => Status = "Running", new KeyGesture(Key.F5));
        UseSession(BenchFileStore.ForApplication("StationStudio"));
    }
}
```

- A page is created when you first open it. After that it is kept.
- Ctrl+1 to Ctrl+9 open the first nine pages.
- `AddCommand` puts a command in the menu and in the search. Its shortcut works anywhere in the window.
- Ctrl+Shift+P opens the command search.

The [sample app](../samples/BenchStation/MainWindow.cs) uses this window.

For an app that opens files, start from `BenchDocumentShell`. It adds a ribbon, tools, document tabs and the file commands. The quickest way to see it is `dotnet new benchui.editor`.

## Save the window and layout

`UseSession` saves the window position, tools and documents, and brings them back the next time. A damaged file is set aside and the app still starts. Your documents are not in this file, only which ones were open and where.

## Messages

```xml
<bench:BenchInfoBar Severity="Warning" Title="Connection lost" Message="Check the supply cable." IsOpen="{Binding Disconnected}" />
```

Put a `BenchToastHost` in your layout for short messages:

```csharp
var toasts = new BenchToastHost();
toasts.Show("Setup complete", BenchSeverity.Success);
```

Ask before something that cannot be undone:

```csharp
var prompt = new BenchUserPrompt
{
    Title = "Reset voltage limits?",
    Message = "This replaces the limits of all channels.",
    AcceptText = "Reset limits",
    IsDestructive = true
};
if (await prompt.ShowAsync(owner))
{
    ResetLimits();
}
```

`owner` is your window, and `ResetLimits` stands for your own code. The cancel button has the focus first, and Escape cancels.
