# TomaToro
TomaToro is a simple & customizable app made for students, using the [Pomodoro technique](https://en.wikipedia.org/wiki/Pomodoro_Technique) (The name 'TomaToro' is inspired by the real life kitchen timer that looks like a tomato, as well as the italian word for tomato, 'Pomodoro').

The app starts with a 'STUDY' state by default (This is not customizable). The app's timer will count down from the current session's amount of minutes. Each session has a 'STUDY'-state and a 'BREAK'-state in which the user can either work or take a break. If enough intervals of sessions have passed, the next 'BREAK'-state will turn from a 'SHORT BREAK' into a 'LONG BREAK', which will then be reset. By default, study sessions are 25 minutes, short breaks are 5 minutes, long breaks are 10 minutes, with a long break interval of 4 sessions. States can be set to be automatically started if the user allows them to (changes from the settings take effect when the current session ends).

The app's background color switches according to which session state the user is currently in. By default, if the user is in a 'STUDY'-state, the background color will be light-blue-ish, whereas if the user is in a 'BREAK'-state, the background color will be red. 

After a session ends, a notification will pop up, announcing that the session has ended. This can be changed in the settings, where the user can choose if they want a 'progress bar'-like notification that updates for every tick of the app's timer.

### The customizability of the app extends to:
  - Setting the amount of time you want to study, take a short/long break (And the interval between short and long breaks)
  - Setting the color of the background according to which session state that is currently active
  - Setting the notification type to whether the user wants to view a 'progress bar'-like notification that updates every tick, or a regular scheduled notification

Note that some of the changes from the settings will take effect after the current session ends. The app's timer will not change for the current session according to what duration you set one of the states to (because it is already active; changing something might break it).

### NuGet packages used:
  - nor0x.Maui.ColorPicker (For the ColorPicker in the settings page)
  - Plugin.LocalNotifications (For general notification-handling)
  - SkiaSharp (To draw the circle representing the app's timer in the main page)
