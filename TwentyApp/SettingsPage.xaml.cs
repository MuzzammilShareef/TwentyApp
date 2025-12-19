using Microsoft.Maui.Storage;

namespace TwentyApp;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();

        // Load existing values or defaults
        var workMin = Preferences.Get("WorkMinutes", 20);
        var breakSec = Preferences.Get("BreakSeconds", 20);
        var workColorHex = Preferences.Get("WorkColor", "#228B22");
        var breakColorHex = Preferences.Get("BreakColor", "#DC143C");

        WorkMinutesSlider.Value = workMin;
        BreakSecondsSlider.Value = breakSec;

        WorkMinutesLabel.Text = $"{workMin} min";
        BreakSecondsLabel.Text = $"{breakSec} sec";

        WorkColorButton.BackgroundColor = Color.FromArgb(workColorHex);
        BreakColorButton.BackgroundColor = Color.FromArgb(breakColorHex);
    }

    private void OnWorkMinutesChanged(object sender, ValueChangedEventArgs e)
    {
        WorkMinutesLabel.Text = $"{(int)e.NewValue} min";
    }

    private void OnBreakSecondsChanged(object sender, ValueChangedEventArgs e)
    {
        BreakSecondsLabel.Text = $"{(int)e.NewValue} sec";
    }

    private async void OnWorkColorClicked(object sender, EventArgs e)
    {
        var choice = await DisplayActionSheet(
            "Select work color", "Cancel", null,
            "Green", "Blue", "Gray");

        if (choice == "Green")
            WorkColorButton.BackgroundColor = Colors.ForestGreen;
        else if (choice == "Blue")
            WorkColorButton.BackgroundColor = Colors.SteelBlue;
        else if (choice == "Gray")
            WorkColorButton.BackgroundColor = Colors.DimGray;
    }

    private async void OnBreakColorClicked(object sender, EventArgs e)
    {
        var choice = await DisplayActionSheet(
            "Select break color", "Cancel", null,
            "Red", "Orange", "Purple");

        if (choice == "Red")
            BreakColorButton.BackgroundColor = Colors.Crimson;
        else if (choice == "Orange")
            BreakColorButton.BackgroundColor = Colors.DarkOrange;
        else if (choice == "Purple")
            BreakColorButton.BackgroundColor = Colors.MediumPurple;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var workMin = (int)WorkMinutesSlider.Value;
        var breakSec = (int)BreakSecondsSlider.Value;

        var workColor = WorkColorButton.BackgroundColor.ToArgbHex();
        var breakColor = BreakColorButton.BackgroundColor.ToArgbHex();

        Preferences.Set("WorkMinutes", workMin);
        Preferences.Set("BreakSeconds", breakSec);
        Preferences.Set("WorkColor", workColor);
        Preferences.Set("BreakColor", breakColor);

        await DisplayAlert("Saved", "Settings updated.", "OK");

        // Optionally notify MainPage to reload (only if you add this later)
        await Navigation.PopAsync();
    }

    private async void OnResetClicked(object sender, EventArgs e)
    {
        Preferences.Remove("WorkMinutes");
        Preferences.Remove("BreakSeconds");
        Preferences.Remove("WorkColor");
        Preferences.Remove("BreakColor");

        WorkMinutesSlider.Value = 20;
        BreakSecondsSlider.Value = 20;
        WorkMinutesLabel.Text = "20 min";
        BreakSecondsLabel.Text = "20 sec";
        WorkColorButton.BackgroundColor = Color.FromArgb("#228B22");
        BreakColorButton.BackgroundColor = Color.FromArgb("#DC143C");

        await DisplayAlert("Reset", "Defaults restored (20/20 and default colors).", "OK");
    }
}
