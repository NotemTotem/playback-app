using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using APIPlaybackSample.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;

namespace APIPlaybackSample.ViewModels;

public partial class MainViewModel : ViewModelBase
{

	[ObservableProperty]
	public partial ViewModelBase CurrentPage { get; set; }


	private readonly MediaServerState _serverState;
	private readonly IServiceProvider _serviceProvider;

	public MainViewModel(
		MediaServerState serverState,
		IServiceProvider serviceProvider
	)
	{
		_serverState = serverState;
		_serviceProvider = serviceProvider;

		_serverState.PropertyChanged += ServerState_PropertyChanged;

		// On opening, set the current page to the server log-in page
		CurrentPage = _serviceProvider.GetRequiredService<ServerLogInPageViewModel>();
	}



	private void ServerState_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName is null) return;

		// Check if the connection was actually valid and a client has been set-up
		if (e.PropertyName.Equals(nameof(MediaServerState.SelectedClient)))
		{
			if (_serverState.SelectedClient is not null)
			{
				// Change the page
				CurrentPage = _serviceProvider.GetRequiredService<ServerInteractionPageViewModel>();
			}
		}
	}
}
