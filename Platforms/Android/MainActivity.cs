using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;

namespace EvalApp;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop,
	ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode |
	ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
	protected override void OnCreate(Bundle? savedInstanceState)
	{
		base.OnCreate(savedInstanceState);
		// وقتی کیبورد باز می‌شود، صفحه کوچک می‌شود تا کادر متن زیر کیبورد نرود
		Window?.SetSoftInputMode(SoftInput.AdjustResize);
	}
}
