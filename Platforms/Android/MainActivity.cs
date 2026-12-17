using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Views;

namespace EvalApp;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop,
	Icon = "@mipmap/appicon", RoundIcon = "@mipmap/appicon_round",
	ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode |
	ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
	public static MainActivity? Current { get; private set; }

	const int ReqSave = 9001;
	const int ReqOpen = 9002;
	TaskCompletionSource<Android.Net.Uri?>? pending;

	protected override void OnCreate(Bundle? savedInstanceState)
	{
		base.OnCreate(savedInstanceState);
		Current = this;
		// وقتی کیبورد باز می‌شود، صفحه کوچک می‌شود تا کادر متن زیر کیبورد نرود
		Window?.SetSoftInputMode(SoftInput.AdjustResize);
	}

	// پنجره‌ی انتخاب محل و نام فایل برای ذخیره‌ی پشتیبان
	public Task<Android.Net.Uri?> PickSaveLocation(string fileName, string mime = "application/json")
	{
		pending = new TaskCompletionSource<Android.Net.Uri?>();
		var intent = new Intent(Intent.ActionCreateDocument);
		intent.AddCategory(Intent.CategoryOpenable);
		intent.SetType(mime);
		intent.PutExtra(Intent.ExtraTitle, fileName);
		StartActivityForResult(intent, ReqSave);
		return pending.Task;
	}

	// پنجره‌ی انتخاب فایل پشتیبان برای بازیابی
	public Task<Android.Net.Uri?> PickBackupFile()
	{
		pending = new TaskCompletionSource<Android.Net.Uri?>();
		var intent = new Intent(Intent.ActionOpenDocument);
		intent.AddCategory(Intent.CategoryOpenable);
		intent.SetType("*/*");
		StartActivityForResult(intent, ReqOpen);
		return pending.Task;
	}

	protected override void OnActivityResult(int requestCode, Result resultCode, Intent? data)
	{
		base.OnActivityResult(requestCode, resultCode, data);
		if (requestCode == ReqSave || requestCode == ReqOpen)
		{
			pending?.TrySetResult(resultCode == Result.Ok ? data?.Data : null);
			pending = null;
		}
	}
}
