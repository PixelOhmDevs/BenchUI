# Questions and answers

## Is it free?

The beta is free, also at work and inside apps you sell. There is no key, time limit or watermark. The [license](../LICENSE) covers the beta only. The final version may have a different license and a price. Apps you made with the beta can keep using that beta.

## Can I see the source code?

No, the library source is not public. The [sample app](../samples/BenchStation) and the starter projects are, and you can use them in your own apps.

## Why is it not on nuget.org?

It is an early beta, so for now you download it from the [releases page](https://github.com/Touseefelahi/BenchUI/releases).

## Which platforms work?

I use and test it on Windows. Automated tests also run on Linux without a display. Linux and macOS desktops are not tested yet, so please [tell me](https://github.com/Touseefelahi/BenchUI/issues) how it goes.

## Does it work with WPF?

No, it is for Avalonia.

## NuGet cannot find BenchUI.Controls

Check that the folder with the packages is in the list:

```powershell
dotnet nuget list source
```

If it is missing, add it as shown in [Getting started](getting-started.md). The version must be written in full, because it is a beta: `0.8.0-beta.1`.

## My controls have no style

Check that `App.axaml` has `BenchTheme` and no longer has `FluentTheme`.

## Values stop when I float a tool

A floating tool is in its own window and does not get the `DataContext` of your page. Set the `DataContext` on the tool itself. See [Docking](docking.md).

## The app says the call came from the wrong thread

Your device probably reports values on another thread. Update bound values on the UI thread with `Dispatcher.UIThread.Post`.

## How do I report a problem?

Open an [issue](https://github.com/Touseefelahi/BenchUI/issues) with the version, your operating system and the steps to see it. A picture helps.
