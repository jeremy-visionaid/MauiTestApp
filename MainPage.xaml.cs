#if IOS || MACCATALYST
using AVFoundation;
using Foundation;
using ObjCRuntime;
#endif

namespace MauiTestApp;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
		RunRepro();
	}

	private void OnRunReproClicked(object? sender, EventArgs e)
	{
		RunRepro();
	}

	private void RunRepro()
	{
#if IOS || MACCATALYST
		NSString? mediaTypeConstant = AVMediaTypes.Audio.GetConstant();

		NativeHandle handleBefore = mediaTypeConstant?.Handle ?? NativeHandle.Zero;
		string? valueBefore = (string?)mediaTypeConstant;

		// AVCaptureDeviceDiscoverySession.Create binds mediaType via
		// [BindAs(typeof(AVMediaTypes))] NSString, which bgen wraps in `using var`,
		// disposing the shared managed NSString peer returned by GetConstant().
		using var session = AVCaptureDeviceDiscoverySession.Create(
			[AVCaptureDeviceType.Microphone],
			AVMediaTypes.Audio,
			AVCaptureDevicePosition.Unspecified);

		NativeHandle handleAfter = mediaTypeConstant?.Handle ?? NativeHandle.Zero;
		string? valueAfter = (string?)mediaTypeConstant;

		bool disposed = handleBefore != NativeHandle.Zero && handleAfter == NativeHandle.Zero;

		StatusLabel.Text = disposed
			? "BUG REPRODUCED: Shared NSString was disposed!"
			: "NOT REPRODUCED: Shared NSString is still valid.";
		StatusLabel.TextColor = disposed ? Colors.Red : Colors.Green;

		string details =
			$"Before Create(): Handle = {handleBefore}, Value = \"{valueBefore ?? "<null>"}\"\n" +
			$"After  Create(): Handle = {handleAfter}, Value = \"{valueAfter ?? "<null>"}\"";

		DetailsLabel.Text = details;
		Console.WriteLine($"[BindAsRepro] {StatusLabel.Text}");
		Console.WriteLine($"[BindAsRepro]\n{details}");
#else
		StatusLabel.Text = "Run this repro on iOS or Mac Catalyst.";
		DetailsLabel.Text = string.Empty;
#endif
	}
}
