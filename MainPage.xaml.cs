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
		if (e.Url.StartsWith("app://backup", StringComparison.OrdinalIgnoreCase))
		{
			e.Cancel = true;
			_ = BackupAsync();
			return;
		}
		if (e.Url.StartsWith("app://savefile", StringComparison.OrdinalIgnoreCase))
		{
			e.Cancel = true;
			var q = e.Url.IndexOf('?');
			string fname = "file.xlsx", mime = "application/octet-stream";
			if (q >= 0)
			{
				foreach (var part in e.Url[(q + 1)..].Split('&'))
				{
					var kv = part.Split('=', 2);
					if (kv.Length != 2) continue;
					try
					{
						if (kv[0] == "name") fname = Uri.UnescapeDataString(kv[1]);
						else if (kv[0] == "mime") mime = Uri.UnescapeDataString(kv[1]);
					}
					catch { }
				}
			}
			_ = SaveFileAsync(fname, mime);
			return;
		}
		if (e.Url.StartsWith("app://restore", StringComparison.OrdinalIgnoreCase))
		{
			e.Cancel = true;
			_ = RestoreAsync();
			return;
		}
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

	async Task ShowToast(string message)
	{
		try
		{
			var js = "window.__toast && window.__toast(" + System.Text.Json.JsonSerializer.Serialize(message) + ")";
			await Web.EvaluateJavaScriptAsync(js);
		}
		catch { }
	}

	// پشتیبان‌گیری: کاربر محل و نام فایل را انتخاب می‌کند و همه‌ی اطلاعات در آن نوشته می‌شود
	async Task BackupAsync()
	{
#if ANDROID
		try
		{
			var act = MainActivity.Current;
			if (act == null) return;
			var uri = await act.PickSaveLocation("eval-backup-" + DateTime.Now.ToString("yyyy-MM-dd") + ".json");
			if (uri == null) return;

			var b64 = (await Web.EvaluateJavaScriptAsync("window.__exportData()") ?? "").Trim().Trim('"');
			if (b64.Length == 0 || b64 == "null") throw new InvalidOperationException("no data");
			var bytes = Convert.FromBase64String(b64);

			using (var os = act.ContentResolver!.OpenOutputStream(uri, "wt")!)
			{
				await os.WriteAsync(bytes, 0, bytes.Length);
				await os.FlushAsync();
			}
			await ShowToast("فایل پشتیبان ذخیره شد");
		}
		catch (Exception)
		{
			await ShowToast("پشتیبان‌گیری انجام نشد. دوباره تلاش کنید.");
		}
#else
		await Task.CompletedTask;
#endif
	}

	// ذخیره‌ی فایل ساخته‌شده توسط صفحه (مثلاً Excel): کاربر محل ذخیره را انتخاب می‌کند
	async Task SaveFileAsync(string fileName, string mime)
	{
#if ANDROID
		try
		{
			var act = MainActivity.Current;
			if (act == null) return;
			var uri = await act.PickSaveLocation(fileName, mime);
			if (uri == null) return;

			var b64 = (await Web.EvaluateJavaScriptAsync("window.__getFile()") ?? "").Trim().Trim('"');
			if (b64.Length == 0 || b64 == "null") throw new InvalidOperationException("no data");
			var bytes = Convert.FromBase64String(b64);

			using (var os = act.ContentResolver!.OpenOutputStream(uri, "wt")!)
			{
				await os.WriteAsync(bytes, 0, bytes.Length);
				await os.FlushAsync();
			}
			await ShowToast("فایل ذخیره شد");
		}
		catch (Exception)
		{
			await ShowToast("ذخیره‌ی فایل انجام نشد. دوباره تلاش کنید.");
		}
#else
		await Task.CompletedTask;
#endif
	}

	// بازیابی: کاربر فایل پشتیبان را انتخاب می‌کند و اطلاعات آن به اطلاعات فعلی اضافه می‌شود
	async Task RestoreAsync()
	{
#if ANDROID
		try
		{
			var act = MainActivity.Current;
			if (act == null) return;
			var uri = await act.PickBackupFile();
			if (uri == null) return;

			using var input = act.ContentResolver!.OpenInputStream(uri)!;
			using var ms = new MemoryStream();
			await input.CopyToAsync(ms);
			var b64 = Convert.ToBase64String(ms.ToArray());
			await Web.EvaluateJavaScriptAsync("window.__importData('" + b64 + "')");
		}
		catch (Exception)
		{
			await ShowToast("بازیابی انجام نشد. دوباره تلاش کنید.");
		}
#else
		await Task.CompletedTask;
#endif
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
