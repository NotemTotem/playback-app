using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PlaybackApp.Models;
using PlaybackApp.Services.MediaServer;
using PlaybackApp.Services.MediaServer.Jellyfin;
using PlaybackApp.Services.MediaServer.OpenSubsonic;
using PlaybackApp.ViewModels.Shared;

namespace PlaybackApp.ViewModels;

public partial class DELETE_DevTestPageViewModel : ViewModelBase
{
    
	public ObservableCollection<ServerType> ServerOptions { get; set; } = [ ServerType.OpenSubsonic, ServerType.Jellyfin ];
	[ObservableProperty] public partial ServerType SelectedServerOption { get; set; } = ServerType.OpenSubsonic;

	partial void OnSelectedServerOptionChanged(ServerType value)
	{
		switch (value)
		{
			case ServerType.OpenSubsonic:
				ClientName = "OpenSubsonicClient";
				ProtocolVersion = "1.16.1";
				
				break;
			
			case ServerType.Jellyfin:
				ClientName = "JellyfinClient";
				ProtocolVersion = "12.4.0";
				
				break;
		}
	}


	private MediaServerState _serverState;

	public DELETE_DevTestPageViewModel(
		MediaServerState serverState
	)
	{
		_serverState = serverState;
	}

	#region Notifications

	public NotificationContext NtfCtx_LogIn { get; } = new NotificationContext();
	private void NtfLogIn_ShowInfo(string title, string message) => NtfCtx_LogIn.ShowInfo(title, message);
	private void NtfLogIn_ShowError(string title, string message) => NtfCtx_LogIn.ShowError(title, message);
	private void NtfLogIn_ShowSuccess(string title, string message) => NtfCtx_LogIn.ShowSuccess(title, message);
	private void NtfLogIn_ShowWarning(string title, string message) => NtfCtx_LogIn.ShowWarning(title, message);

	#endregion



	[NotifyCanExecuteChangedFor(nameof(OS_AuthPasswordCommand))]
	[ObservableProperty] public partial string? ServerAddress { get; set; }
	[NotifyCanExecuteChangedFor(nameof(OS_AuthPasswordCommand))]
	[ObservableProperty] public partial string? ClientName { get; set; } = "OpenSubsonicClient";
	[NotifyCanExecuteChangedFor(nameof(OS_AuthPasswordCommand))]
	[ObservableProperty] public partial string? ProtocolVersion { get; set; } = "1.16.1";

	#region OpenSubsonic Authentication

	[NotifyCanExecuteChangedFor(nameof(OS_AuthPasswordCommand))]
	[ObservableProperty] public partial string? OS_Username { get; set; }
	[NotifyCanExecuteChangedFor(nameof(OS_AuthPasswordCommand))]
	[ObservableProperty] public partial string? OS_Password { get; set; }

	private bool OS_CanAuthPassword() => !string.IsNullOrWhiteSpace(ServerAddress)
										 && !string.IsNullOrWhiteSpace(ClientName)
										 && !string.IsNullOrWhiteSpace(ProtocolVersion)
										 && !string.IsNullOrWhiteSpace(OS_Username)
										 && !string.IsNullOrWhiteSpace(OS_Password);
	/// <summary>
	/// Authenticate an OpenSubsonic client using a username and password
	/// </summary>
	[RelayCommand(CanExecute = nameof(OS_CanAuthPassword))]
	private async Task OS_AuthPassword()
	{
		string? finalAddress = ServerAddress;
		// Fix incomplete addresses
		if (!ServerAddress!.StartsWith("http://") && !ServerAddress.StartsWith("https://"))
			// Assume HTTP is being used, not HTTPS
			finalAddress = "http://" + ServerAddress;

		GenericResponse<bool> configured = await OpenSubsonicClient.Configure(
			finalAddress!, ClientName!, ProtocolVersion!,
			new() { ["username"] = OS_Username!, ["password"] = OS_Password! }
		);
		// If the configuration failed, send an error notification
		if (!configured.IsSuccess)
		{
			NtfCtx_LogIn.ShowError("Configuration Failed", configured.Message);
			return;
		}

		// Otherwise, if the configuration is successful, create the server client instance
		_serverState.ActiveClient = OpenSubsonicClient.Instance;

		NtfCtx_LogIn.ShowSuccess("Log-In Successful", $"Successfully logged into OpenSubsonic:\n{ServerAddress}\n{OS_Username} | {OS_Password}");
	}
	// TODO: Delete
	[RelayCommand]
	private async Task OS_DevLogIn()
	{
		// CONFIGURE DETAILS FOR YOURSELF
		
		await OS_AuthPassword();
	}

	#endregion

	#region Jellyfin Authentication

	[NotifyCanExecuteChangedFor(nameof(JF_AuthPasswordCommand))]
	[ObservableProperty] public partial string? JF_Username { get; set; }
	[NotifyCanExecuteChangedFor(nameof(JF_AuthPasswordCommand))]
	[ObservableProperty] public partial string? JF_Password { get; set; }

	private bool JF_CanAuthPassword() => !string.IsNullOrWhiteSpace(ServerAddress)
										 && !string.IsNullOrWhiteSpace(ClientName)
										 && !string.IsNullOrWhiteSpace(ProtocolVersion)
										 && !string.IsNullOrWhiteSpace(JF_Username)
										 && !string.IsNullOrWhiteSpace(JF_Password);
	/// <summary>
	/// Authenticate an OpenSubsonic client using a username and password
	/// </summary>
	[RelayCommand(CanExecute = nameof(JF_CanAuthPassword))]
	private async Task JF_AuthPassword()
	{
		string? finalAddress = ServerAddress;
		// Fix incomplete addresses
		if (!ServerAddress!.StartsWith("http://") && !ServerAddress.StartsWith("https://"))
			// Assume HTTP is being used, not HTTPS
			finalAddress = "http://" + ServerAddress;

		// TODO: Actual device names and IDs
		GenericResponse<bool> configured = await JellyfinClient.Configure(
			finalAddress!, ClientName!, ProtocolVersion!,
			new() { ["username"] = JF_Username!, ["password"] = JF_Password!, [ "deviceId" ] = "1234", [ "deviceName" ] = "JellyfinDevice" }
		);
		// If the configuration failed, send an error notification
		if (!configured.IsSuccess)
		{
			NtfCtx_LogIn.ShowError("Configuration Failed", configured.Message);
			return;
		}

		// Otherwise, if the configuration is successful, create the server client instance
		_serverState.ActiveClient = JellyfinClient.Instance;

		NtfCtx_LogIn.ShowSuccess("Log-In Successful", $"Successfully logged into Jellyfin:\n{ServerAddress}\n{JF_Username} | {JF_Password}");
	}
	// TODO: Delete
	[RelayCommand]
	private async Task JF_DevLogIn()
	{
		// CONFIGURE DETAILS FOR YOURSELF
		
		await JF_AuthPassword();
	}

	#endregion

}
