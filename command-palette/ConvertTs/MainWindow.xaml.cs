using System;
using System.Collections.ObjectModel;
using System.IO;
using ConvertTs.Utilities;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.ApplicationModel.DataTransfer;

namespace ConvertTs;

public sealed class ConversionRow
{
    public ConversionRow(string seconds, string milliseconds, string utc, string local)
    {
        Seconds = seconds;
        Milliseconds = milliseconds;
        Utc = utc;
        Local = local;
    }

    public string Seconds { get; set; }

    public string Milliseconds { get; set; }

    public string Utc { get; set; }

    public string Local { get; set; }
}

public sealed partial class MainWindow : Window
{
    private bool updating;
    private ConversionSource source = ConversionSource.Seconds;

    public ObservableCollection<ConversionRow> Rows { get; } = new();

    public MainWindow()
    {
        InitializeComponent();
        Title = "Convert TS";
        ExtendsContentIntoTitleBar = false;
        AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "Assets", "ConvertTs.ico"));
        AppWindow.Resize(new Windows.Graphics.SizeInt32(1100, 700));
        SetFields(UnixTimestampConverter.GetNowTimestamp(), null);
    }

    private void OnFieldTextChanged(object sender, TextChangedEventArgs e)
    {
        if (updating)
        {
            return;
        }

        // The field the user last edited is the source for the next conversion.
        source = ReferenceEquals(sender, SecondsBox) ? ConversionSource.Seconds
            : ReferenceEquals(sender, MillisecondsBox) ? ConversionSource.Milliseconds
            : ReferenceEquals(sender, UtcBox) ? ConversionSource.Utc
            : ConversionSource.Local;
        StatusText.Text = string.Empty;
    }

    private void OnNowClicked(object sender, RoutedEventArgs e)
    {
        var ts = UnixTimestampConverter.GetNowTimestamp();
        SetFields(ts, null);
        AddRow(ts);
    }

    private void OnConvertClicked(object sender, RoutedEventArgs e)
    {
        var input = source switch
        {
            ConversionSource.Seconds => SecondsBox.Text,
            ConversionSource.Milliseconds => MillisecondsBox.Text,
            ConversionSource.Utc => UtcBox.Text,
            _ => LocalBox.Text,
        };

        if (!ManualConversion.TryConvert(source, input, TimeZoneInfo.Local, out var ts))
        {
            StatusText.Text = "Could not convert the value entered.";
            return;
        }

        SetFields(ts, source);
        AddRow(ts);
        StatusText.Text = string.Empty;
    }

    private void SetFields(Timestamp ts, ConversionSource? keep)
    {
        updating = true;
        try
        {
            if (keep != ConversionSource.Seconds)
            {
                SecondsBox.Text = ts.SecondsText;
            }

            if (keep != ConversionSource.Milliseconds)
            {
                MillisecondsBox.Text = ts.MillisecondsText;
            }

            if (keep != ConversionSource.Utc)
            {
                UtcBox.Text = ts.UtcText;
            }

            if (keep != ConversionSource.Local)
            {
                LocalBox.Text = LocalText(ts);
            }
        }
        finally
        {
            updating = false;
        }
    }

    private static string LocalText(Timestamp ts) =>
        UnixTimestampConverter.FormatInTimeZone(ts.Utc, TimeZoneInfo.Local);

    private void AddRow(Timestamp ts)
    {
        Rows.Insert(0, new ConversionRow(ts.SecondsText, ts.MillisecondsText, ts.UtcText, LocalText(ts)));
    }

    private void OnCopyClicked(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: string text })
        {
            var package = new DataPackage();
            package.SetText(text);
            Clipboard.SetContent(package);
            StatusText.Text = "Copied to clipboard.";
        }
    }
}
