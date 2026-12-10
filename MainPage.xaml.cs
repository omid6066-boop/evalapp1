namespace EvalApp;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

	// صفحه‌ی وب برای خروجی PDF به آدرس app://print?name=... می‌رود؛ اینجا آن را می‌گیریم
	// و پنجره‌ی چاپ اندروید را با کاغذ A4 باز می‌کنیم. در آن پنجره «Save as PDF» را بزنید.
	void OnNavigating(object? sender, WebNavigatingEventArgs e)
	{
		if (!e.Url.StartsWith("app://print", StringComparison.OrdinalIgnoreCase))
			return;

		e.Cancel = true;

		var name = "ارزیابی";
		var i = e.Url.IndexOf("name=", StringComparison.Ordinal);
		if (i >= 0)
		{
			try { name = Uri.UnescapeDataString(e.Url[(i + 5)..]); } catch { }
		}
		PrintPage(name);
	}

	void PrintPage(string jobName)
	{
#if ANDROID
		if (Web.Handler?.PlatformView is not Android.Webkit.WebView webView)
			return;

		var activity = Platform.CurrentActivity;
		if (activity?.GetSystemService(Android.Content.Context.PrintService) is not Android.Print.PrintManager pm)
			return;

		var adapter = webView.CreatePrintDocumentAdapter(jobName);
		var attrs = new Android.Print.PrintAttributes.Builder()
			.SetMediaSize(Android.Print.PrintAttributes.MediaSize.IsoA4!)!
			.Build();
		pm.Print(jobName, adapter, attrs);
#endif
	}
}
