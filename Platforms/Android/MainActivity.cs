using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Plugin.LocalNotification;
using Plugin.LocalNotification.Core.Models.AndroidOption;

namespace TomaToro
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            var regularNotification = new AndroidNotificationChannelRequest
            {
                Id = "tomatoro_channel_regular",
                Name = "TomaToro notification (regular)",
                Description = "TomaToro notification channel for the regular notification",
                Importance = AndroidImportance.High,
                EnableSound = true,
            };

            var progressiveNotification = new AndroidNotificationChannelRequest
            {
                Id = "tomatoro_channel_progressive",
                Name = "TomaToro notification (progressive)",
                Description = "TomaToro notification channel for the progressive notification",
                Importance = AndroidImportance.Low,
                EnableSound = false, // SHHHHHHHH...!!
            };

            LocalNotificationCenter.CreateNotificationChannels(new List<AndroidNotificationChannelRequest>
            {
                regularNotification,
                progressiveNotification
            });
            
            // hide android's navigation bar
            Window.DecorView.SystemUiFlags = 
                SystemUiFlags.HideNavigation |
                SystemUiFlags.ImmersiveSticky | 
                SystemUiFlags.LayoutHideNavigation;
        }
    }
}
