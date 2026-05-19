using System.Globalization;

namespace TomaToro;

public partial class SettingsPage : ContentPage
{
	public SettingsPage()
	{
        InitializeComponent();
        InitializeSettings();
        BackgroundColor = Color.FromRgb(0, 0, 0);
    }

	async void OnBackBtnClicked(object? sender, EventArgs e)
	{
        SaveSettings();
        await Shell.Current.GoToAsync("//MainPage");
    }

    void OnRestoreDefaultSettingsClicked(object? sender, EventArgs e)
    {
        txtStudyTimer.Text = "25";
        txtShortBreakTimer.Text = "5";
        txtLongBreakTimer.Text = "10";
        txtLongBreakInterval.Text = "4";
        swAutoStartNextStudy.IsToggled = false;
        swAutoStartNextBreak.IsToggled = false;
        studyBackgroundColor.PickedColor = Color.FromArgb("#00DDFF");
        breakBackgroundColor.PickedColor = Color.FromArgb("#FF0000");
        pkNotificationType.SelectedIndex = 0;
    }

    void InitializeSettings()
    {
        FixEmptyEntries();

        txtStudyTimer.Text = Preferences.Get("StudyTime", "25");
        txtShortBreakTimer.Text = Preferences.Get("ShortBreakTime", "5");
        txtLongBreakTimer.Text = Preferences.Get("LongBreakTime", "10");
        txtLongBreakInterval.Text = Preferences.Get("LongBreakInterval", "4");
        swAutoStartNextStudy.IsToggled = Preferences.Get("AutoStartNextStudy", false);
        swAutoStartNextBreak.IsToggled = Preferences.Get("AutoStartNextBreak", false);
        pkNotificationType.SelectedIndex = Preferences.Get("NotificationType", 0);

        string studyBackgroundColor_ = Preferences.Get("StudyBackgroundColor", "#00DDFF");
        string breakBackgroundColor_ = Preferences.Get("BreakBackgroundColor", "#FF0000");

        if (Color.TryParse(studyBackgroundColor_, out Color colorStudy))
        {
            studyBackgroundColor.PickedColor = colorStudy;
        }

        if (Color.TryParse(breakBackgroundColor_, out Color colorBreak))
        {
            breakBackgroundColor.PickedColor = colorBreak;
        }
    }

    void SaveSettings()
	{
        // Fool-proofed (hopefully)
        FixDecimalEntries();
        FixEmptyEntries();

        Preferences.Set("StudyTime", txtStudyTimer.Text);
        Preferences.Set("ShortBreakTime", txtShortBreakTimer.Text);
        Preferences.Set("LongBreakTime", txtLongBreakTimer.Text);
        Preferences.Set("LongBreakInterval", txtLongBreakInterval.Text);
		Preferences.Set("AutoStartNextStudy", swAutoStartNextStudy.IsToggled);
        Preferences.Set("AutoStartNextBreak", swAutoStartNextBreak.IsToggled);
        Preferences.Set("StudyBackgroundColor", studyBackgroundColor.PickedColor.ToHex());
        Preferences.Set("BreakBackgroundColor", breakBackgroundColor.PickedColor.ToHex());
        Preferences.Set("NotificationType", pkNotificationType.SelectedIndex);

        InitializeSettings();
    }

    protected override bool OnBackButtonPressed()
    {
        SaveSettings();
        Shell.Current.GoToAsync("//MainPage");
        return true;
    }

    void FixEmptyEntries()
    {
        if (txtStudyTimer.Text == String.Empty || txtStudyTimer.Text == "0")
        {
            txtStudyTimer.Text = "1";
        }

        if (txtShortBreakTimer.Text == String.Empty || txtShortBreakTimer.Text == "0")
        {
            txtShortBreakTimer.Text = "1";
        }

        if (txtLongBreakTimer.Text == String.Empty || txtLongBreakTimer.Text == "0")
        {
            txtLongBreakTimer.Text = "1";
        }

        if (txtLongBreakInterval.Text == String.Empty || txtLongBreakInterval.Text == "0")
        {
            txtLongBreakInterval.Text = "1";
        }
    }

    void FixDecimalEntries()
    {
        double studyTime, shortBreakTime, longBreakTime, longBreakInterval;

        FixCommaToDot();

        if (Double.TryParse(txtStudyTimer.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out studyTime))
        {
            studyTime = (int)Math.Floor(studyTime);
            txtStudyTimer.Text = studyTime.ToString();
        }
        else
        {
            txtStudyTimer.Text = String.Empty;
        }

        if (Double.TryParse(txtShortBreakTimer.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out shortBreakTime))
        {
            shortBreakTime = (int)Math.Floor(shortBreakTime);
            txtShortBreakTimer.Text = shortBreakTime.ToString();
        }
        else
        {
            txtShortBreakTimer.Text = String.Empty;
        }

        if (Double.TryParse(txtLongBreakTimer.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out longBreakTime))
        {
            longBreakTime = (int)Math.Floor(longBreakTime);
            txtLongBreakTimer.Text = longBreakTime.ToString();
        }
        else
        {
            txtLongBreakTimer.Text = String.Empty;
        }

        if (Double.TryParse(txtLongBreakInterval.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out longBreakInterval))
        {
            longBreakInterval = (int)Math.Floor(longBreakInterval);
            txtLongBreakInterval.Text = longBreakInterval.ToString();
        }
        else
        {
            txtLongBreakInterval.Text = String.Empty;
        }
    }

    void FixCommaToDot()
    {
        if (txtStudyTimer.Text.Contains(",")) 
            txtStudyTimer.Text = txtStudyTimer.Text.Replace(",", ".");
        
        if (txtShortBreakTimer.Text.Contains(",")) 
            txtShortBreakTimer.Text = txtShortBreakTimer.Text.Replace(",", ".");
        
        if (txtLongBreakTimer.Text.Contains(",")) 
            txtLongBreakTimer.Text = txtLongBreakTimer.Text.Replace(",", ".");
        
        if (txtLongBreakInterval.Text.Contains(",")) 
            txtLongBreakInterval.Text = txtLongBreakInterval.Text.Replace(",", ".");
    }
}