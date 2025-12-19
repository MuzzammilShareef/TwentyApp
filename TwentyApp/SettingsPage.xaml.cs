using Microsoft.Maui.Storage;

namespace TwentyApp;

public partial class SettingsPage : ContentPage
{
    private int _workMinutes = 20;
    private int _breakSeconds = 20;
    private bool _isUpdating = false;

    public SettingsPage()
    {
        InitializeComponent();

        _workMinutes = Preferences.Get("WorkMinutes", 20);
        _breakSeconds = Preferences.Get("BreakSeconds", 20);
        var workColorHex = Preferences.Get("WorkColor", "#228B22");
        var breakColorHex = Preferences.Get("BreakColor", "#DC143C");

        WorkMinutesEntry.Text = _workMinutes.ToString();
        BreakSecondsEntry.Text = _breakSeconds.ToString();

        WorkColorEntry.Text = workColorHex;
        BreakColorEntry.Text = breakColorHex;

        try
        {
            WorkColorPreview.BackgroundColor = Color.FromArgb(workColorHex);
            BreakColorPreview.BackgroundColor = Color.FromArgb(breakColorHex);
        }
        catch { }
    }

    private void OnWorkMinutesTextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isUpdating) return;

        if (int.TryParse(e.NewTextValue, out int value))
        {
            if (value >= 1 && value <= 180)
            {
                _workMinutes = value;
            }
            else if (value > 180)
            {
                _isUpdating = true;
                WorkMinutesEntry.Text = "180";
                _workMinutes = 180;
                _isUpdating = false;
            }
        }
    }

    private void OnBreakSecondsTextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isUpdating) return;

        if (int.TryParse(e.NewTextValue, out int value))
        {
            if (value >= 1 && value <= 300)
            {
                _breakSeconds = value;
            }
            else if (value > 300)
            {
                _isUpdating = true;
                BreakSecondsEntry.Text = "300";
                _breakSeconds = 300;
                _isUpdating = false;
            }
        }
    }

    private void OnWorkMinutesUpClicked(object sender, EventArgs e)
    {
        if (_workMinutes < 180)
        {
            _workMinutes++;
            _isUpdating = true;
            WorkMinutesEntry.Text = _workMinutes.ToString();
            _isUpdating = false;
        }
    }

    private void OnWorkMinutesDownClicked(object sender, EventArgs e)
    {
        if (_workMinutes > 1)
        {
            _workMinutes--;
            _isUpdating = true;
            WorkMinutesEntry.Text = _workMinutes.ToString();
            _isUpdating = false;
        }
    }

    private void OnBreakSecondsUpClicked(object sender, EventArgs e)
    {
        if (_breakSeconds < 300)
        {
            _breakSeconds++;
            _isUpdating = true;
            BreakSecondsEntry.Text = _breakSeconds.ToString();
            _isUpdating = false;
        }
    }

    private void OnBreakSecondsDownClicked(object sender, EventArgs e)
    {
        if (_breakSeconds > 1)
        {
            _breakSeconds--;
            _isUpdating = true;
            BreakSecondsEntry.Text = _breakSeconds.ToString();
            _isUpdating = false;
        }
    }

    private void OnWorkColorTextChanged(object sender, TextChangedEventArgs e)
    {
        var text = WorkColorEntry.Text?.Trim();
        if (!string.IsNullOrWhiteSpace(text) && text.StartsWith("#") && text.Length == 7)
        {
            try
            {
                WorkColorPreview.BackgroundColor = Color.FromArgb(text);
            }
            catch { }
        }
    }

    private void OnBreakColorTextChanged(object sender, TextChangedEventArgs e)
    {
        var text = BreakColorEntry.Text?.Trim();
        if (!string.IsNullOrWhiteSpace(text) && text.StartsWith("#") && text.Length == 7)
        {
            try
            {
                BreakColorPreview.BackgroundColor = Color.FromArgb(text);
            }
            catch { }
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (_workMinutes < 1)
        {
            await DisplayAlert("Error", "Work duration must be at least 1 minute.", "OK");
            return;
        }

        if (_breakSeconds < 1)
        {
            await DisplayAlert("Error", "Break duration must be at least 1 second.", "OK");
            return;
        }

        var workColorHex = WorkColorEntry.Text?.Trim();
        var breakColorHex = BreakColorEntry.Text?.Trim();

        bool IsValidHex(string? hex) => !string.IsNullOrWhiteSpace(hex) && hex.StartsWith("#") && hex.Length == 7;

        if (!IsValidHex(workColorHex) || !IsValidHex(breakColorHex))
        {
            await DisplayAlert("Error", "Colors must be in #RRGGBB format.", "OK");
            return;
        }

        Preferences.Set("WorkMinutes", _workMinutes);
        Preferences.Set("BreakSeconds", _breakSeconds);
        Preferences.Set("WorkColor", workColorHex);
        Preferences.Set("BreakColor", breakColorHex);

        await DisplayAlert("Saved", "Settings updated.", "OK");

        var mainPageContent = Shell.Current.Items.OfType<TabBar>().FirstOrDefault()?.Items.FirstOrDefault()?.Items.FirstOrDefault();
        if (mainPageContent?.Content is MainPage mainPage)
        {
            mainPage.ReloadFromSettings();
        }
    }

    private async void OnResetClicked(object sender, EventArgs e)
    {
        _workMinutes = 20;
        _breakSeconds = 20;

        _isUpdating = true;
        WorkMinutesEntry.Text = "20";
        BreakSecondsEntry.Text = "20";
        _isUpdating = false;

        WorkColorEntry.Text = "#228B22";
        BreakColorEntry.Text = "#DC143C";

        WorkColorPreview.BackgroundColor = Color.FromArgb("#228B22");
        BreakColorPreview.BackgroundColor = Color.FromArgb("#DC143C");

        Preferences.Set("WorkMinutes", 20);
        Preferences.Set("BreakSeconds", 20);
        Preferences.Set("WorkColor", "#228B22");
        Preferences.Set("BreakColor", "#DC143C");

        var mainPageContent = Shell.Current.Items.OfType<TabBar>().FirstOrDefault()?.Items.FirstOrDefault()?.Items.FirstOrDefault();
        if (mainPageContent?.Content is MainPage mainPage)
        {
            mainPage.ReloadFromSettings();
        }

        await DisplayAlert("Reset", "Settings restored to defaults.", "OK");
    }
}
