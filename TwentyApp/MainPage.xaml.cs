using Microsoft.Maui.Storage;

namespace TwentyApp;

public partial class MainPage : ContentPage
{
    private enum TimerPhase
    {
        Work,
        WorkOvertime,
        Break
    }

    private IDispatcherTimer timer;
    private IDispatcherTimer notificationTimer;
    private TimerPhase currentPhase = TimerPhase.Work;

    private TimeSpan workDuration;
    private TimeSpan breakDuration;

    private TimeSpan remainingTime;
    private TimeSpan overtimeElapsed = TimeSpan.Zero;

    private bool isPaused = false;
    private bool alertShown = false;
    private int notificationCountdown = 0;

    public MainPage()
    {
        InitializeComponent();

        // Initial durations from preferences
        workDuration = TimeSpan.FromMinutes(Preferences.Get("WorkMinutes", 20));
        breakDuration = TimeSpan.FromSeconds(Preferences.Get("BreakSeconds", 20));

        timer = Dispatcher.CreateTimer();
        timer.Interval = TimeSpan.FromSeconds(1);
        timer.Tick += OnTimerTick;
        timer.IsRepeating = true;

        notificationTimer = Dispatcher.CreateTimer();
        notificationTimer.Interval = TimeSpan.FromSeconds(1);
        notificationTimer.Tick += OnNotificationTimerTick;

        StartWorkPhase();
        timer.Start();
    }

    // Safely parse color, fallback if invalid
    private Color SafeColorFromHex(string? hex, string fallbackHex)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(hex))
                return Color.FromArgb(fallbackHex);

            // MAUI supports #RRGGBB and #AARRGGBB formats [web:13]
            return Color.FromArgb(hex);
        }
        catch
        {
            return Color.FromArgb(fallbackHex);
        }
    }

    private void StartWorkPhase()
    {
        // Reload in case settings changed
        workDuration = TimeSpan.FromMinutes(Preferences.Get("WorkMinutes", 20));
        breakDuration = TimeSpan.FromSeconds(Preferences.Get("BreakSeconds", 20));

        currentPhase = TimerPhase.Work;
        remainingTime = workDuration;
        overtimeElapsed = TimeSpan.Zero;
        alertShown = false;
        isPaused = false;

        var workColorHex = Preferences.Get("WorkColor", "#228B22");
        RootPage.BackgroundColor = SafeColorFromHex(workColorHex, "#228B22");

        PhaseLabel.Text = "Work";
        StatusLabel.Text = $"Working... next break in {workDuration.TotalMinutes:0} minutes.";
        StartBtn.Text = "TAKE BREAK";
        StartBtn.IsEnabled = true;
        PauseBtn.Text = "PAUSE";
        PauseBtn.IsEnabled = true;

        UpdateTimeLabel();
    }

    private void StartBreakPhase()
    {
        currentPhase = TimerPhase.Break;
        remainingTime = breakDuration;
        isPaused = false;

        var breakColorHex = Preferences.Get("BreakColor", "#DC143C");
        RootPage.BackgroundColor = SafeColorFromHex(breakColorHex, "#DC143C");

        PhaseLabel.Text = "Break";
        StatusLabel.Text =
            $"Look 20ft away! You waited {overtimeElapsed.Minutes:00}:{overtimeElapsed.Seconds:00} extra.";
        StartBtn.IsEnabled = false;
        PauseBtn.Text = "PAUSE";
        PauseBtn.IsEnabled = true;

        UpdateTimeLabel();
    }

    // Called from SettingsPage after Save/Reset
    public void ReloadFromSettings()
    {
        // Remember if we were paused
        bool wasPaused = isPaused;

        // Update the durations from preferences
        workDuration = TimeSpan.FromMinutes(Preferences.Get("WorkMinutes", 20));
        breakDuration = TimeSpan.FromSeconds(Preferences.Get("BreakSeconds", 20));

        // Stop timer
        timer?.Stop();

        // Reset to work phase
        StartWorkPhase();

        // Only restart if wasn't paused
        if (!wasPaused)
        {
            timer.Start();
            isPaused = false;
        }
        else
        {
            isPaused = true;
            PauseBtn.Text = "RESUME";
            StatusLabel.Text = "Paused";
        }
    }





    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (isPaused)
            return;

        if (currentPhase == TimerPhase.Work)
        {
            remainingTime = remainingTime.Subtract(TimeSpan.FromSeconds(1));
            if (remainingTime.TotalSeconds < 0)
                remainingTime = TimeSpan.Zero;

            UpdateTimeLabel();

            if (remainingTime.TotalSeconds == 0 && !alertShown)
            {
                currentPhase = TimerPhase.WorkOvertime;
                alertShown = true;
                ShowTimedNotification();
            }
        }
        else if (currentPhase == TimerPhase.WorkOvertime)
        {
            overtimeElapsed = overtimeElapsed.Add(TimeSpan.FromSeconds(1));
            UpdateTimeLabel();
        }
        else if (currentPhase == TimerPhase.Break)
        {
            remainingTime = remainingTime.Subtract(TimeSpan.FromSeconds(1));
            if (remainingTime.TotalSeconds < 0)
                remainingTime = TimeSpan.Zero;

            UpdateTimeLabel();

            if (remainingTime.TotalSeconds == 0)
            {
                StatusLabel.Text = "Break complete!";
                StartWorkPhase();
            }
        }
    }

    private void ShowTimedNotification()
    {
        NotificationOverlay.IsVisible = true;
        notificationCountdown = 10;
        NotificationTimer.Text = $"Dismissing in {notificationCountdown}s...";
        notificationTimer.Start();

#if WINDOWS
        var handle = TwentyApp.Platforms.Windows.WindowsTaskbarHelper.GetWindowHandle();
        if (handle != IntPtr.Zero)
        {
            TwentyApp.Platforms.Windows.WindowsTaskbarHelper.FlashTaskbar(handle);
        }
#endif
    }

    private void OnNotificationTimerTick(object? sender, EventArgs e)
    {
        notificationCountdown--;
        NotificationTimer.Text = $"Dismissing in {notificationCountdown}s...";

        if (notificationCountdown <= 0)
        {
            HideNotification();
        }
    }

    private void OnNotificationOkClicked(object sender, EventArgs e)
    {
        HideNotification();
    }

    private void HideNotification()
    {
        notificationTimer.Stop();
        NotificationOverlay.IsVisible = false;
    }

    private void OnStartBreakClicked(object sender, EventArgs e)
    {
        HideNotification();
        StartBreakPhase();
    }

    private void OnPauseClicked(object sender, EventArgs e)
    {
        // First time click: PAUSE -> freeze only
        if (!isPaused)
        {
            isPaused = true;
            PauseBtn.Text = "RESUME";
            StatusLabel.Text = "Paused";
            return;
        }

        // Second click: RESUME -> full reset to fresh work phase
        isPaused = false;
        PauseBtn.Text = "PAUSE";

        // Reset everything back to a new work phase
        StartWorkPhase();
    }


    private void UpdateTimeLabel()
    {
        if (currentPhase == TimerPhase.Work)
        {
            TimeLabel.Text = $"{remainingTime.Minutes:00}:{remainingTime.Seconds:00}";
            PhaseLabel.Text = "Work";
            // Background color from StartWorkPhase
        }
        else if (currentPhase == TimerPhase.WorkOvertime)
        {
            TimeLabel.Text = $"{workDuration.Minutes:00}:00 + {overtimeElapsed.Minutes:00}:{overtimeElapsed.Seconds:00}";
            PhaseLabel.Text = "Work (Overtime)";
            StatusLabel.Text = "You missed your break! Click TAKE BREAK.";

            // Keep same work color
            var workColorHex = Preferences.Get("WorkColor", "#228B22");
            RootPage.BackgroundColor = SafeColorFromHex(workColorHex, "#228B22");
        }
        else if (currentPhase == TimerPhase.Break)
        {
            TimeLabel.Text = $"{remainingTime.Minutes:00}:{remainingTime.Seconds:00}";
            PhaseLabel.Text = "Break";
            // Background color from StartBreakPhase
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        System.Diagnostics.Debug.WriteLine($"MainPage appeared - isPaused: {isPaused}, Timer running: {timer.IsRunning}");

        // If timer is not running and we're not deliberately paused, restart it
        if (!timer.IsRunning)
        {
            // Reset pause state
            isPaused = false;
            PauseBtn.Text = "PAUSE";

            // Restart timer
            timer.Start();
            System.Diagnostics.Debug.WriteLine("Timer restarted in OnAppearing");
        }
    }





    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        // Stop timer when leaving page
        timer?.Stop();
        notificationTimer?.Stop();

        // Pause if running
        if (!isPaused && currentPhase != TimerPhase.Break)
        {
            isPaused = true;
            PauseBtn.Text = "RESUME";
            StatusLabel.Text = "Paused";
        }
    }

    // Add this for proper cleanup when app closes
    protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
    {
        base.OnNavigatedFrom(args);
        timer?.Stop();
        notificationTimer?.Stop();
    }


}
