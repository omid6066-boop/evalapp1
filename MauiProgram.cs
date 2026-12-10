namespace EvalApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder.UseMauiApp<App>();

#if ANDROID
		// localStorage برای ذخیره‌ی ارزیابی‌ها و دسترسی به فایل داخل برنامه
		Microsoft.Maui.Handlers.WebViewHandler.Mapper.AppendToMapping("EvalCfg", (handler, view) =>
		{
			var s = handler.PlatformView.Settings;
			s.JavaScriptEnabled = true;
			s.DomStorageEnabled = true;
			s.AllowFileAccess = true;
			s.SetSupportZoom(false);
		});
#endif

		return builder.Build();
	}
}
