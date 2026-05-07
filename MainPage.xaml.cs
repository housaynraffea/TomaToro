using Plugin.LocalNotification;
using Plugin.LocalNotification.Core.Models;
using Plugin.LocalNotification.Core.Models.AndroidOption;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using System.Diagnostics;
namespace TomaToro
{
    public partial class MainPage : ContentPage
    {
        #region initial variables
        int studyTime = 0;
        int shortBreakTime = 0;
        int longBreakTime = 0;
        int longBreakInterval = 0;
        bool autoStartNextStudy = false;
        bool autoStartNextBreak = false;

        int totalStudyCounter = 1; // How many times we've studied IN TOTAL (we start with the first session...)
        int currentStudyCounter = 1; // How many times we've studied in one interval (has to be reset if we go over the interval limit)

        enum PROGRESS
        {
            Study = 1,
            Break = 2
        }
        enum BREAK_TYPE
        {
            ShortBreak = 0,
            LongBreak = 1,
        }

        int progress = (int)PROGRESS.Study;
        int breakType = (int)BREAK_TYPE.ShortBreak;
        string progressText = "STUDY";

        public required IDispatcherTimer timer;
        DateTime scheduledEndTime;
        TimeSpan timeRemaining = new TimeSpan();
        int currentMinutes;

        enum SELECTED_NOTIFICATION_TYPE
        {
            Regular,
            Progressive
        }

        int selectedNotificationType = (int)SELECTED_NOTIFICATION_TYPE.Regular;

        // so i can keep track
        const int regularNotificationId = 1;
        const int progressiveNotificationId = 2;
        #endregion

        public MainPage()
        {
            InitializeComponent();
            SetupSession();
            UpdateBackground();
        }

        private void OnTimerBtnClicked(object? sender, EventArgs e)
        {
            if (!timer.IsRunning)
            {
                StartTimer();
            }
            else
            {
                StopTimer();

                if (selectedNotificationType == (int)SELECTED_NOTIFICATION_TYPE.Regular)
                {
                    CancelScheduledNotification(regularNotificationId);
                }
            }
        }

        private void OnSkipSessionBtnClicked(object? sender, EventArgs e)
        {
            if (selectedNotificationType == (int)SELECTED_NOTIFICATION_TYPE.Regular)
            {
                CancelScheduledNotification(regularNotificationId);
            }
            else
            {
                CancelScheduledNotification(progressiveNotificationId);
            }

            if (timer.IsRunning)
            {
                StopTimer();
            }

            AdvanceToNextSession();
        }

        async void OnSettingsBtnClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//SettingsPage");
        }

        // This should be called **ONCE**!
        void SetupSession()
        {
            UpdateSession();

            if (timer == null)
            {
                timer = Dispatcher.CreateTimer();
                timer.Interval = TimeSpan.FromSeconds(1);
                timer.Tick += (s, e) => OnTick();
            }

            UpdateSessionProgress();
        }

        void OnTick()
        {
            timeRemaining = scheduledEndTime - DateTime.Now;

            if (timeRemaining <= TimeSpan.Zero)
            {
                EndSession();
                return; // skip
            }

            if (selectedNotificationType == (int)SELECTED_NOTIFICATION_TYPE.Progressive)
            {
                _ = ScheduleProgressingNotification(progressiveNotificationId);
            }
            
            ShowSessionProgress();
            progressCanvas.InvalidateSurface();
        }

        void EndSession()
        {
            StopTimer();
            AdvanceToNextSession();
        }

        async void StartTimer()
        {
            if (timeRemaining > TimeSpan.Zero)
            {
                scheduledEndTime = DateTime.Now.Add(timeRemaining);
            }
            else
            {
                // i dont know why, i dont know how, but it somehow skips over one second every single time
                scheduledEndTime = DateTime.Now.Add(TimeSpan.FromMinutes(currentMinutes)).AddSeconds(1);
            }

            timer.Start();

            TimerBtn.Source = "timer_pause_button.svg";

            UpdateSessionText();

            try
            {
                if (selectedNotificationType == (int)SELECTED_NOTIFICATION_TYPE.Regular)
                {
                    await ScheduleNotification(regularNotificationId, scheduledEndTime);
                }
                else
                {
                    await ScheduleProgressingNotification(progressiveNotificationId);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Notification error: {ex.Message}");
            }
        }

        void StopTimer()
        {
            timer.Stop();
            TimerBtn.Source = "timer_start_button.svg";

            UpdateSessionText(" (PAUSED)");
        }

        // This can be called **ANYTIME**! Preferably when we've updated the entries when running the app
        void UpdateSession()
        {
            studyTime = Int32.Parse(Preferences.Get("StudyTime", "25"));
            shortBreakTime = Int32.Parse(Preferences.Get("ShortBreakTime", "5"));
            longBreakTime = Int32.Parse(Preferences.Get("LongBreakTime", "10"));
            longBreakInterval = Int32.Parse(Preferences.Get("LongBreakInterval", "4"));
            autoStartNextStudy = Preferences.Get("AutoStartNextStudy", false);
            autoStartNextBreak = Preferences.Get("AutoStartNextBreak", false);
            selectedNotificationType = Preferences.Get("NotificationType", 0);

            UpdateBackground();
        }

        void UpdateSessionProgress()
        {
            UpdateSession();

            #region enumerator checks
            if (progress == (int)PROGRESS.Study)
            {
                currentMinutes = studyTime;
                progressText = "STUDY";
            }
            else if (progress == (int)PROGRESS.Break)
            {
                if (currentStudyCounter % longBreakInterval == 0)
                {
                    breakType = (int)BREAK_TYPE.LongBreak;
                    progressText = "LONG BREAK";
                }
                else
                {
                    breakType = (int)BREAK_TYPE.ShortBreak;
                    progressText = "SHORT BREAK";
                }

                if (breakType == (int)BREAK_TYPE.ShortBreak)
                {
                    currentMinutes = shortBreakTime;
                }
                else
                {
                    currentMinutes = longBreakTime;
                }
            }
            #endregion

            if (currentStudyCounter >= longBreakInterval)
            {
                currentStudyCounter = 0;
            }

            ShowSessionProgress();
        }

        void ShowSessionProgress()
        {
            if (timer.IsRunning || timeRemaining > TimeSpan.Zero) // weird fix?
            {
                lbTimer.Text = $"{(int)timeRemaining.TotalMinutes:00}:{timeRemaining.Seconds:00}";
            }
            else
            {
                lbTimer.Text = $"{currentMinutes:00}:00";
            }

            UpdateSessionText();

            lbSessionCounter.Text = $"Session #{totalStudyCounter}";
        }

        void UpdateSessionText(string additionalText = "")
        {
            if (progress == (int)PROGRESS.Study)
            {
                lbSessionType.Text = progressText + additionalText;
            }
            else
            {
                if (breakType == (int)BREAK_TYPE.ShortBreak)
                {
                    lbSessionType.Text = progressText + additionalText;
                }
                else
                {
                    lbSessionType.Text = progressText + additionalText;
                }
            }
        }
        void AdvanceToNextSession()
        {
            if (selectedNotificationType == (int)SELECTED_NOTIFICATION_TYPE.Progressive)
            {
                CancelScheduledNotification(progressiveNotificationId);
            }

            timeRemaining = TimeSpan.Zero;

            if (progress == (int)PROGRESS.Study)
            {
                progress += 1;

                UpdateSessionProgress();
                if (autoStartNextBreak)
                {
                    StartTimer();
                }
            }
            else if (progress == (int)PROGRESS.Break)
            {
                totalStudyCounter++;
                currentStudyCounter++;
                progress = 1;

                UpdateSessionProgress();
                if (autoStartNextStudy)
                {
                    StartTimer();
                }
            }

            progressCanvas.InvalidateSurface();
        }

        void UpdateBackground()
        {
            string backgroundColor = "";
            string defaultBackgroundColor = "";

            if (progress == (int)PROGRESS.Study)
            {
                backgroundColor = "StudyBackgroundColor";
                defaultBackgroundColor = "#00DDFF";
            }
            else
            {
                backgroundColor = "BreakBackgroundColor";
                defaultBackgroundColor = "#FF0000";
            }

            if (Color.TryParse(Preferences.Get(backgroundColor, defaultBackgroundColor), out Color color))
            {
                BackgroundColor = color;
            }
        }

        async Task ScheduleNotification(int id, DateTime endTime)
        {
            string title, description;

            // general logic is; if the progress right now is 'STUDY',
            // then we'll schedule for the next progress (which is 'BREAK')
            if (progress == (int)PROGRESS.Study)
            {
                title = "Break time!";
                description = "Time to take a break!";
            }
            else
            {
                title = "Study time!";
                description = "Time to study!";
            }

            var notification = new NotificationRequest
            {
                NotificationId = id,
                Title = "TomaToro - " + title,
                Description = description,
                Android = new AndroidOptions
                {
                    ChannelId = "tomatoro_channel_regular",
                    Priority = AndroidPriority.Max, // please make some noise please
                    IconSmallName =
                    {
                        ResourceName = "icon_notification",
                    },
                },
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = endTime
                },
            };

            //Debug.WriteLine($"Scheduling notification for: {endTime} (Current time: {DateTime.Now})");

            try
            {
                await LocalNotificationCenter.Current.Show(notification);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        async Task ScheduleProgressingNotification(int id)
        {
            string title, description;

            if (progress == (int)PROGRESS.Study)
            {
                title = "Study time!";
                description = "Time to study!";
            }
            else
            {
                title = "Break time!";
                description = "Time to take a break!";
            }

            int max = currentMinutes * 60;
            int remaining = max - (int)timeRemaining.TotalSeconds;

            var notification = new NotificationRequest
            {
                NotificationId = id,
                Title = "TomaToro - " + title,
                Description = description,
                Android = new AndroidOptions
                {
                    ChannelId = "tomatoro_channel_progressive",
                    ProgressBar = new AndroidProgressBar
                    {
                        Progress = remaining,
                        Max = max
                    },
                    IconSmallName =
                    {
                        ResourceName = "icon_notification",
                    },
                    Priority = AndroidPriority.Low // shhhhhhh...
                }
            };

            //Debug.WriteLine($"Scheduled at: {scheduledEndTime.Hour}:{scheduledEndTime.Minute:00}:{scheduledEndTime.Second:00}, progress: {(remaining)*100/max}% ({DateTime.Now.Hour:00}:{DateTime.Now.Minute:00}:{DateTime.Now.Second:00})");

            try
            {
                await LocalNotificationCenter.Current.Show(notification);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        void CancelScheduledNotification(int id)
        {
            Debug.WriteLine($"Scheduled notification cancelled at {DateTime.Now}");
            LocalNotificationCenter.Current.Cancel(id);
        }

        private void OnPaintSurface(object sender, SKPaintSurfaceEventArgs e)
        {
            var canvas = e.Surface.Canvas;
            canvas.Clear();

            float cx = e.Info.Width / 2f;
            float cy = e.Info.Height / 2f;
            float radius = Math.Min(cx, cy) - 10;

            var rect = new SKRect(cx - radius, cy - radius, cx + radius, cy + radius);

            // progress arc
            using var progressPaint = new SKPaint
            {
                Style = SKPaintStyle.Stroke,
                Color = (SKColor) new SKColorF(255, 255, 255, 0.75f),
                StrokeWidth = 12,
                StrokeCap = SKStrokeCap.Square,
                IsAntialias = true
            };

            float totalSeconds = currentMinutes * 60f;
            float remainingSeconds;

            if (timeRemaining > TimeSpan.Zero)
            {
                remainingSeconds = (float)timeRemaining.TotalSeconds;
            }
            else
            {
                remainingSeconds = totalSeconds;
            }

            float arcProgress = remainingSeconds / totalSeconds;

            using var path = new SKPath();
            path.AddArc(rect, -90, -360 * arcProgress);
            canvas.DrawPath(path, progressPaint);
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            UpdateSessionProgress();
            await UpdateNotifications();

            if (!timer.IsRunning && timeRemaining > TimeSpan.Zero) // hacky fix
            {
                UpdateSessionText(" (PAUSED)");
            }

            await LocalNotificationCenter.Current.RequestNotificationPermission();

            //Debug.WriteLine($"(is notification permission allowed?): {await LocalNotificationCenter.Current.RequestNotificationPermission()}");
        }

        protected override async void OnDisappearing()
        {
            base.OnDisappearing();
            UpdateSessionProgress();

            if (!timer.IsRunning && timeRemaining > TimeSpan.Zero)
            {
                UpdateSessionText(" (PAUSED)");
            }

            await UpdateNotifications();
        }

        async Task UpdateNotifications()
        {
            if (selectedNotificationType == (int)SELECTED_NOTIFICATION_TYPE.Regular)
            {
                CancelScheduledNotification(progressiveNotificationId);

                if (timer.IsRunning)
                {
                    await ScheduleNotification(regularNotificationId, scheduledEndTime);
                }
            }
        }
    }
}