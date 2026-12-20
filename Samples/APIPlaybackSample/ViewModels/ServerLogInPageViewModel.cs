
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using APIPlaybackSample.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace APIPlaybackSample.ViewModels;

public partial class ServerLogInPageViewModel : ViewModelBase
{
	public ObservableCollection<ServerType> ServerOptions { get; set; } = [ ServerType.OpenSubsonic, ServerType.Jellyfin ];
	[ObservableProperty] public partial ServerType SelectedServerOption { get; set; } = ServerType.OpenSubsonic;
	/// <summary>
	/// This executes whenever SelectedServerOption is changed.
	/// </summary>
	partial void OnSelectedServerOptionChanged(ServerType value)
	{
		if (ServerState is null) return;

		switch (SelectedServerOption)
		{
			case ServerType.OpenSubsonic:
				ServerState.ServerType = ServerType.OpenSubsonic;
				ServerState.ClientName = "OpenSubsonicClient";
				ServerState.Version = "1.16.1";

				break;

			case ServerType.Jellyfin:
				ServerState.ServerType = ServerType.Jellyfin;
				ServerState.ClientName = "JellyfinClient";
				ServerState.Version = "12.4.0";
				
				break;
			
			default:
				break;
		}
	}

	[ObservableProperty] public partial MediaServerState ServerState { get; set; }
	private void ServerState_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
			case nameof(MediaServerState.ServerUrl):
			case nameof(MediaServerState.Username):
			case nameof(MediaServerState.Password):
				OS_AuthPasswordCommand.NotifyCanExecuteChanged();
				break;
			case nameof(MediaServerState.ApiKey):
				OS_AuthAPIKeyCommand.NotifyCanExecuteChanged();
				break;
		}
	}

	[ObservableProperty] public partial string? ErrorMessage { get; set; }

	public ServerLogInPageViewModel(MediaServerState serverState)
	{
		ServerState = serverState;
		// Defaults
		ServerState.ServerType = ServerType.OpenSubsonic;
		ServerState.ClientName = "OpenSubsonicClient";
		ServerState.Version = "1.16.1";

		ServerState.PropertyChanged += ServerState_PropertyChanged;
	}

	private bool OS_CanAuthPassword() => !string.IsNullOrWhiteSpace(ServerState.ServerUrl) && !string.IsNullOrWhiteSpace(ServerState.Username) && !string.IsNullOrWhiteSpace(ServerState.Password);
	[RelayCommand(CanExecute = nameof(OS_CanAuthPassword))]
	/// <summary>
	/// Authenticate the client using a username and password.
	/// </summary>
	private async Task OS_AuthPassword()
	{
		ErrorMessage = "";

		// Verify details
		var response = await OpenSubsonicClient.VerifyConnection(ServerState.ServerUrl, ServerState.ClientName, ServerState.Version, ServerState.Username, ServerState.Password);

		// If the response is null, then something went wrong
		if (response is null)
		{
			ErrorMessage = "Could not connect to server. Ensure that the server address is correct and the server is available.";
			return;
		}

		// If there is an error...
		if (response.Status.Equals("failed") && response.Error is not null)
		{
			// Set the error message
			ErrorMessage = $"Subsonic Error {response.Error.Code}: {response.Error.Message}";
			return;
		}

		// If everything was successful (i.e. the credentials and server details were valid), 
		// configure and instantiate the server
		OpenSubsonicClient.Configure(ServerState.ServerUrl, ServerState.ClientName, ServerState.Version, ServerState.Username, ServerState.Password);
		ServerState.SelectedClient = OpenSubsonicClient.Instance;
	}

	private bool OS_CanAuthAPIKey() => !string.IsNullOrWhiteSpace(ServerState.ServerUrl) && !string.IsNullOrWhiteSpace(ServerState.ApiKey);
	/// <summary>
	/// Authenticate the client using an API key.
	/// </summary>
	[RelayCommand(CanExecute = nameof(OS_CanAuthAPIKey))]
	private async Task OS_AuthAPIKey()
	{	
		ErrorMessage = "";
		
		// Verify details
		var response = await OpenSubsonicClient.VerifyConnection(ServerState.ServerUrl, ServerState.ClientName, ServerState.Version, ServerState.ApiKey);
		
		// If the response is null, then something went wrong
		if (response is null)
		{
			ErrorMessage = "Could not connect to server. Ensure that the server address is correct and the server is available.";
			return;
		}

		// If there is an error...
		if (response.Status.Equals("failed") && response.Error is not null)
		{
			// Set the error message
			ErrorMessage = $"Subsonic Error {response.Error.Code}: {response.Error.Message}";
			return;
		}

		// If everything was successful (i.e. the credentials and server details were valid), 
		// configure and instantiate the server
		OpenSubsonicClient.Configure(ServerState.ServerUrl, ServerState.ClientName, ServerState.Version, ServerState.ApiKey);
		ServerState.SelectedClient = OpenSubsonicClient.Instance;
	}

	// TODO: Delete
	[RelayCommand]
	private async Task DevLogIn()
	{
		ErrorMessage = "";

		// CONFIGURE DETAILS FOR YOURSELF

		if (ServerState.ServerType == ServerType.OpenSubsonic)
		{
			// Verify details
			var response = await OpenSubsonicClient.VerifyConnection(ServerState.ServerUrl, ServerState.ClientName, ServerState.Version, ServerState.Username, ServerState.Password);

			// If the response is null, then something went wrong
			if (response is null)
			{
				ErrorMessage = "Could not connect to server. Ensure that the server address is correct and the server is available.";
				return;
			}

			// If there is an error...
			if (response.Status.Equals("failed") && response.Error is not null)
			{
				// Set the error message
				ErrorMessage = $"Subsonic Error {response.Error.Code}: {response.Error.Message}";
				return;
			}

			// If everything was successful (i.e. the credentials and server details were valid), 
			// configure and instantiate the server
			OpenSubsonicClient.Configure(ServerState.ServerUrl, ServerState.ClientName, ServerState.Version, ServerState.Username, ServerState.Password);
			ServerState.SelectedClient = OpenSubsonicClient.Instance;
		}
		else
		{
			Debug.WriteLine("DbgPrt: Dev logging in");
			await JF_AuthPassword();
		}
	}

	private bool JF_CanAuthPassword() => !string.IsNullOrWhiteSpace(ServerState.ServerUrl) && !string.IsNullOrWhiteSpace(ServerState.Username) && !string.IsNullOrWhiteSpace(ServerState.Password);
	[RelayCommand(CanExecute = nameof(JF_CanAuthPassword))]
	private async Task JF_AuthPassword()
	{
		ErrorMessage = "";

		Debug.WriteLine("DbgPrt: Authing");

		bool successful = await JellyfinClient.Configure(ServerState.ServerUrl, ServerState.ClientName, ServerState.Version, "1234", "JellyfinDeviceTest", ServerState.Username, ServerState.Password);
		if (!successful)
		{
			ErrorMessage = $"Invalid, try again";
			return;
		}

		ServerState.SelectedClient = JellyfinClient.Instance;
	}

	private bool JF_CanAuthSecret() => !string.IsNullOrWhiteSpace(ServerState.ServerUrl) && !string.IsNullOrWhiteSpace(ServerState.ApiKey);
	[RelayCommand(CanExecute = nameof(JF_CanAuthSecret))]
	private async Task JF_AuthSecret()
	{
		
	}

}
