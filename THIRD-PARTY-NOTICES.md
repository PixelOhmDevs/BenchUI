# Third party notices

Bench UI has its own license, see the LICENSE file. The parts below belong to others and keep their own licenses.

## Included in the BenchUI.Theme package

Fluent UI System Icons: a subset of the icons as path data.
Source: https://github.com/microsoft/fluentui-system-icons

```text
MIT License

Copyright (c) 2020 Microsoft Corporation

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## Installed from nuget.org when you add a Bench UI package

These are not inside the Bench UI packages. NuGet downloads them as dependencies.

| Package | License | Needed by |
| --- | --- | --- |
| Avalonia, Avalonia.Themes.Fluent, Avalonia.Remote.Protocol, Avalonia.BuildServices | MIT | All except BenchUI.Core |
| MicroCom.Runtime | MIT | Avalonia |
| ZXing.Net | Apache 2.0 | BenchUI.Documents |
| PdfPig, PdfPig.Rendering.Skia, PdfPig.Filters.Dct.JpegLibrary, PdfPig.Filters.Jbig2.PdfboxJbig2 | Apache 2.0 | BenchUI.Documents |
| PdfPig.Filters.Jpx.OpenJpeg | BSD 2-Clause | BenchUI.Documents |
| SkiaSharp, HarfBuzzSharp and their native files | MIT | BenchUI.Documents |

Applications made from the templates also use Avalonia.Desktop (MIT), Avalonia.Fonts.Inter (MIT, with the Inter font under the SIL Open Font License 1.1) and CommunityToolkit.Mvvm (MIT).

If you share an application, include the licenses of the packages it contains.
