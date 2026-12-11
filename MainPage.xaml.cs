namespace EvalApp;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
		LoadForm();
	}

	// فرم از داخل خود برنامه خوانده می‌شود (فایل Resources/Raw/index.html)
	void LoadForm()
	{
		try
		{
			using var stream = typeof(MainPage).Assembly.GetManifestResourceStream("index.html");
			if (stream == null)
				throw new FileNotFoundException("index.html is not embedded in the app");
			using var reader = new StreamReader(stream, System.Text.Encoding.UTF8);
			Web.Source = new HtmlWebViewSource
			{
				Html = reader.ReadToEnd(),
				// آدرس ثابت، تا ذخیره‌ها (localStorage) بین دفعه‌های باز کردن برنامه بمانند
				BaseUrl = "https://eval.local/"
			};
		}
		catch (Exception ex)
		{
			Web.Source = new HtmlWebViewSource
			{
				Html = "<meta charset='utf-8'><body dir='ltr' style='font:16px sans-serif;padding:20px'>" +
				       "<h3>Could not load the form</h3><pre style='white-space:pre-wrap'>" +
				       System.Net.WebUtility.HtmlEncode(ex.ToString()) + "</pre>"
			};
		}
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
