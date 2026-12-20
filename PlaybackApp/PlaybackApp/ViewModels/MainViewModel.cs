using CommunityToolkit.Mvvm.ComponentModel;
using PlaybackApp.Services.AudioManagement;
using PlaybackApp.Services.MediaServer;

namespace PlaybackApp.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    
	[ObservableProperty]
	public partial ViewModelBase CurrentPage { get; set; }


	private readonly MediaServerState _serverState;
	private readonly LibVLCPlayer _vlcPlayer;

	public MainViewModel(
		MediaServerState serverState,
		LibVLCPlayer vlcPlayer
	)
	{

		_serverState = serverState;
		_vlcPlayer = vlcPlayer;
		
		// TODO Change, test page
		CurrentPage = new DELETE_DevTestPageViewModel(serverState);
	}

}
