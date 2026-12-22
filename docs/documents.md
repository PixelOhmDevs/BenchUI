# Barcodes and PDF

```powershell
dotnet add package BenchUI.Documents --version 0.8.0-beta.1
```

## Barcodes

```xml
<StackPanel Spacing="12">
  <bench:BenchBarcode Format="Code128" Value="PS-305-0248" Height="96" />
  <bench:BenchBarcode Format="QrCode" Value="{Binding AssetUrl}" Height="205" />
</StackPanel>
```

`Error` tells you when a value does not fit the format. For printing, save a PNG instead of using a small preview:

```csharp
var label = new BenchBarcode { Format = BenchBarcodeFormat.QrCode, Value = "PS-305-0248" };
using var file = File.Create("label.png");
label.SavePng(file, pixelsPerModule: 5);
```

## PDF preview

```csharp
var viewer = new BenchPdfViewer { Height = 520 };
await using var input = File.OpenRead(path);
await viewer.OpenAsync(input);
```

Call `OpenAsync` when the viewer is on screen. It has buttons for pages and zoom, and Page Up, Page Down, Home and End also work.

- Open only PDF files that you trust.
- A file can be up to 32 MiB.
- It is a preview. Passwords, text selection, search and forms do not work.
