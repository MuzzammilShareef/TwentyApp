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

    private void StartWorkPhase()
    {
        workDuration = TimeSpan.FromMinutes(Preferences.Get("WorkMinutes", 20));
        breakDuration = TimeSpan.FromSeconds(Preferences.Get("BreakSeconds", 20));

        currentPhase = TimerPhase.Work;
        remainingTime = workDuration;
        overtimeElapsed = TimeSpan.Zero;
        alertShown = false;

        var workColorHex = Preferences.Get("WorkColor", "#228B22");
        RootPage.BackgroundColor = Color.FromArgb(workColorHex);

        PhaseLabel.Text = "Work";
        StatusLabel.Text = $"Working... next break in {workDuration.TotalMinutes:0} minutes.";
        StartBtn.Text = "TAKE BREAK";
        StartBtn.IsEnabled = true;
        PauseBtn.Text = "PAUSE";
        PauseBtn.IsEnabled = true;

        UpdateTimeLabel();
    }

    public void ReloadFromSettings()
    {
        workDuration = TimeSpan.FromMinutes(Preferences.Get("WorkMinutes", 20));
        breakDuration = TimeSpan.FromSeconds(Preferences.Get("BreakSeconds", 20));

        if (currentPhase == TimerPhase.Work || currentPhase == TimerPhase.WorkOvertime)
        {
            StartWorkPhase();
        }
        else if (currentPhase == TimerPhase.Break)
        {
            StartBreakPhase();
        }
    }


    private void StartBreakPhase()
    {
        currentPhase = TimerPhase.Break;
        remainingTime = breakDuration;

        var breakColorHex = Preferences.Get("BreakColor", "#DC143C");
        RootPage.BackgroundColor = Color.FromArgb(breakColorHex);

        PhaseLabel.Text = "Break";
        StatusLabel.Text =
            $"Look 20ft away! You waited {overtimeElapsed.Minutes:00}:{overtimeElapsed.Seconds:00} extra.";
        StartBtn.IsEnabled = false;
        PauseBtn.Text = "PAUSE";
        PauseBtn.IsEnabled = true;

        UpdateTimeLabel();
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

        // Flash taskbar on Windows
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
        isPaused = !isPaused;

        if (isPaused)
        {
            PauseBtn.Text = "RESUME";
            StatusLabel.Text = "Paused";
        }
        else
        {
            PauseBtn.Text = "PAUSE";
            StartWorkPhase();
        }
    }

    private void UpdateTimeLabel()
    {
        if (currentPhase == TimerPhase.Work)
        {
            TimeLabel.Text = $"{remainingTime.Minutes:00}:{remainingTime.Seconds:00}";
            PhaseLabel.Text = "Work";
            RootPage.BackgroundColor = Color.FromArgb("#228B22"); // green
        }
        else if (currentPhase == TimerPhase.WorkOvertime)
        {
            TimeLabel.Text = $"20:00 + {overtimeElapsed.Minutes:00}:{overtimeElapsed.Seconds:00}";
            PhaseLabel.Text = "Work (Overtime)";
            StatusLabel.Text = "You missed your break! Click TAKE BREAK.";
            RootPage.BackgroundColor = Color.FromArgb("#FFD700"); // yellow (gold)
        }
        else if (currentPhase == TimerPhase.Break)
        {
            TimeLabel.Text = $"{remainingTime.Minutes:00}:{remainingTime.Seconds:00}";
            PhaseLabel.Text = "Break";
            RootPage.BackgroundColor = Color.FromArgb("#DC143C"); // red
        }
    }

}
