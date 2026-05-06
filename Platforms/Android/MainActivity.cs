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
            LocalNotificationCenter.CreateNotificationChannels(new List<AndroidNotificationChannelRequest>
            {
                new AndroidNotificationChannelRequest
                {
                    Id = "tomatoro_channel",
                    Name = "TomaToro Notifications",
                    Description = "TomaToro session notifications",
                    Importance = AndroidImportance.High, // dont know if max is good for an app like this
                    EnableSound = true,
                },
            });
            
            // hide android's navigation bar
            Window.DecorView.SystemUiFlags = 
                SystemUiFlags.HideNavigation |
                SystemUiFlags.ImmersiveSticky | 
                SystemUiFlags.LayoutHideNavigation;
        }
    }
}
