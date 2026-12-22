# Inputs

![Text boxes and number inputs in the light theme](../images/inputs-light.png)

All of these bind in both directions and work from the keyboard. For knobs and `BenchUnitInput`, see [Instruments](instruments.md#knobs-and-unit-inputs).

## Numbers and ranges

```xml
<StackPanel Spacing="12">
  <bench:BenchNumericSpinner Value="{Binding Current}" Unit="A" Minimum="0" Maximum="5" Increment="0.05" />
  <bench:BenchRangeSlider Minimum="0" Maximum="30" Step="0.5" LowerValue="{Binding Low}" UpperValue="{Binding High}" />
</StackPanel>
```

The spinner accepts text such as `250m` or `1.2k`. It has up and down buttons and also follows the arrow keys and the mouse wheel.

## IP, MAC, hex and your own patterns

```xml
<StackPanel Spacing="12">
  <bench:BenchMaskedInput Mask="IPv4" Value="{Binding Address}" />
  <bench:BenchMaskedInput Mask="Mac" Value="{Binding Mac}" />
  <bench:BenchMaskedInput Mask="Hex" HexDigits="4" Value="{Binding Register}" />
  <bench:BenchMaskedInput Mask="Pattern" Pattern="[A-Z]{2}-\d{3}" Value="{Binding Serial}" />
</StackPanel>
```

The text is checked when you press Enter or leave the box. `001a2b3c4d5e` becomes `00:1A:2B:3C:4D:5E`, and `1f40` becomes `0x1F40`. Only valid text reaches your view model.

## Search, choices and tags

```xml
<StackPanel Spacing="12">
  <bench:BenchSearchBox ItemsSource="{Binding Instruments}" Query="{Binding Search}" PlaceholderText="Find an instrument" />
  <bench:BenchMultiSelectComboBox ItemsSource="{Binding Channels}" SelectedItems="{Binding SelectedChannels}" PlaceholderText="No channels" />
  <bench:BenchTagInput Tags="{Binding Tags}" MaxTags="8" PlaceholderText="Add a tag" />
</StackPanel>
```

`Query` waits a moment after you type, so your search does not run for every key. Bind `SelectedItems` to an `ObservableCollection<object>` and `Tags` to an `ObservableCollection<string>`.

## Date, color and file

```xml
<StackPanel Spacing="12">
  <bench:BenchDateTimePicker Value="{Binding Start}" ShowSeconds="False" />
  <bench:BenchColorPicker Color="{Binding TraceColor}" />
  <bench:BenchFilePathPicker Mode="SaveFile" Path="{Binding LogPath}" Filters="CSV files|*.csv|All files|*.*" />
</StackPanel>
```

`Mode` is `OpenFile`, `SaveFile` or `Folder`.
