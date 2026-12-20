
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using APIPlaybackSample.Models;
using APIPlaybackSample.Services;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace APIPlaybackSample.ViewModels;

public partial class ServerInteractionPageViewModel(MediaServerState serverState) : ViewModelBase
{

	[ObservableProperty] public partial MediaServerState ServerState { get; set; } = serverState;

	[ObservableProperty] public partial string? OutputMessage { get; set; }


	public ObservableCollection<SubsonicChild> History { get; set; } = [];
	[ObservableProperty] public partial SubsonicChild? CurrentlyPlaying { get; set; } = null;
	[ObservableProperty] public partial Bitmap? CoverArt { get; set; }
	[ObservableProperty] public partial string? TrackName { get; set; }
	private string? AudioSource = null;
	public ObservableCollection<SubsonicChild> Queue { get; set; } = [];

	[ObservableProperty] public partial AudioPlayerState PlayerState { get; set; } = new();

	public async Task LoadCoverArt(string? coverArtUrl)
	{
		if (coverArtUrl is null)
		{
			CoverArt = null;
			return;
		}

		using var http = new HttpClient();
		var bytes = await http.GetByteArrayAsync(coverArtUrl);
		
		using var stream = new MemoryStream(bytes);
		CoverArt = new Bitmap(stream);
	}

	/// <summary>
	/// Load up the first source in the queue.
	/// </summary>
	private async void MoveQueueForward()
	{
		if (ServerState.ServerType == ServerType.OpenSubsonic)
		{
			// UNCOMMENT for OpenSubsonic
			// If there are no more sources in the queue...
			if (Queue.Count == 0)
			{
				// Set the audio source to null
				Debug.WriteLine("DbgPrt: No more tracks!");
				CurrentlyPlaying = null;
				AudioSource = null;
				PlayerState.SetAudioSourceURL(null);
				return;
			}

			// Store the previous audio source into the history
			if (CurrentlyPlaying is not null) History.Add(CurrentlyPlaying);

			// Get the next source in the queue
			SubsonicChild nextSource = Queue[0];
			Queue.RemoveAt(0);
			string? response = await ((OpenSubsonicClient) ServerState.SelectedClient).GetStreamURL(nextSource.Id);

			// Set the audio source
			PlayerState.SetAudioSourceURL(response);
			AudioSource = response;
			CurrentlyPlaying = nextSource;
			await LoadCoverArt(((OpenSubsonicClient) ServerState.SelectedClient).GetCoverArt(CurrentlyPlaying.CoverArt, 256));
			TrackName = CurrentlyPlaying.Title;
		}
		else
		{
			// UNCOMMENT for Jellyfin
			// if (Queue.Count == 0)
			// {
			// 	CurrentlyPlaying = null;
			// 	AudioSource = null;
			// 	await PlayerState.SetAudioSourceResponse(null);
			// 	return;
			// }

			// if (CurrentlyPlaying is not null) History.Add(CurrentlyPlaying);

			// JellyfinBaseItemDto nextSource = Queue[0];
			// Queue.RemoveAt(0);
			// HttpResponseMessage? response = await ((JellyfinClient) ServerState.SelectedClient).GetStreamResponse(nextSource.Id);

			// await PlayerState.SetAudioSourceResponse(response);
			// CurrentlyPlaying = nextSource;
			// TrackName = CurrentlyPlaying.Name;
		}
	}

	/// <summary>
	/// Load up the source that was most recently added to the playback history.
	/// </summary>
	private async void MoveQueueBackward()
	{
		if (ServerState.ServerType == ServerType.OpenSubsonic)
		{
			// UNCOMMENT for OpenSubsonic
			// If there are no previous sources...
			if (History.Count == 0)
			{
				Debug.WriteLine("DbgPrt: No previous tracks!");
				return;
			}

			// Add the current track back to the front of the queue
			if (CurrentlyPlaying is not null) Queue.Insert(0, CurrentlyPlaying);

			// Get the previous source
			SubsonicChild prevSource = History[^1];
			History.RemoveAt(History.Count-1);
			string? response = await ((OpenSubsonicClient) ServerState.SelectedClient).GetStreamURL(prevSource.Id);

			// Set the audio source
			PlayerState.SetAudioSourceURL(response);
			AudioSource = response;
			CurrentlyPlaying = prevSource;
			await LoadCoverArt(((OpenSubsonicClient) ServerState.SelectedClient).GetCoverArt(CurrentlyPlaying.CoverArt, 256));
			TrackName = CurrentlyPlaying.Title;
		}
		else
		{
			// UNCOMMENT for Jellyfin
			// if (History.Count == 0)
			// {
			// 	return;
			// }

			// if (CurrentlyPlaying is not null) Queue.Insert(0, CurrentlyPlaying);

			// JellyfinBaseItemDto prevSouce = History[^1];
			// History.RemoveAt(History.Count-1);
			// HttpResponseMessage? response = await ((JellyfinClient) ServerState.SelectedClient).GetStreamResponse(prevSouce.Id);

			// await PlayerState.SetAudioSourceResponse(response);
			// CurrentlyPlaying = prevSouce;
			// TrackName = CurrentlyPlaying.Name;
		}
	}

	/// <summary>
	/// Toggle play/pause.
	/// </summary>
	[RelayCommand]
	private void PlayPauseAudio()
	{
		if (AudioSource is null && Queue.Count == 0)
		{
			Debug.WriteLine("DbgPrt: Nothing to play!");
			return;
		}

		if (!PlayerState.IsLoaded)
		{
			MoveQueueForward();
		}

		// Toggle play/pause
		PlayerState.PlayPauseAudio();
	}

	/// <summary>
	/// Skip to the next track.
	/// </summary>
	[RelayCommand]
	private void SkipTrack()
	{
		// If there are no tracks after this, skip to the end of the track
		if (Queue.Count == 0 && AudioSource is not null) PlayerState.SkipToEndOfAudio();
		else MoveQueueForward();
		PlayerState.PlayPauseAudio();
	}

	[RelayCommand]
	private void ReturnTrack()
	{
		// If there are no previous tracks to get, restart the currently playing track
		if (History.Count == 0 && AudioSource is not null) PlayerState.RestartAudio();
		// Otherwise, get the previous track as usual
		else MoveQueueBackward();
		PlayerState.PlayPauseAudio();
	}


	#region OpenSubsonic Methods

	#region Details

	[RelayCommand]
	private async Task OS_GetLicense()
	{
		if (ServerState.SelectedClient is not OpenSubsonicClient serverClient) return;
		
		SubsonicResponse? response = await serverClient.GetLicense();
		// Handle failures
		if (response is null)
		{
			OutputMessage = "Could not complete this action!";
			return;
		}
		if (response.Status.Equals("failed"))
		{
			OutputMessage = response.Error!.ToString();
			return;
		}

		OutputMessage = response.License!.ToString();
		Debug.WriteLine(OutputMessage);
	}
	
	[RelayCommand]
	private async Task OS_TokenInfo()
	{
		if (ServerState.SelectedClient is not OpenSubsonicClient serverClient) return;
		
		SubsonicResponse? response = await serverClient.TokenInfo();
		// Handle failures
		if (response is null)
		{
			OutputMessage = "Could not complete this action!";
			return;
		}
		if (response.Status.Equals("failed"))
		{
			OutputMessage = response.Error!.ToString();
			return;
		}

		OutputMessage = response.TokenInfo!.ToString();
		Debug.WriteLine(OutputMessage);
	}

	[RelayCommand]
	private async Task OS_GetOpenSubsonicExtensions()
	{
		if (ServerState.SelectedClient is not OpenSubsonicClient serverClient) return;
		
		SubsonicResponse? response = await serverClient.GetOpenSubsonicExtensions();
		// Handle failures
		if (response is null)
		{
			OutputMessage = "Could not complete this action!";
			return;
		}
		if (response.Status.Equals("failed"))
		{
			OutputMessage = response.Error!.ToString();
			return;
		}

		OutputMessage = response.OpenSubsonicExtensions!.ToString();
		Debug.WriteLine(OutputMessage);
	}

	#endregion

	#region Playback

	[ObservableProperty] public partial int os_RandomSongCount { get; set; } = 10;

	[RelayCommand]
	private async Task OS_GetRandomSongs()
	{
		if (ServerState.SelectedClient is not OpenSubsonicClient serverClient) return;

		SubsonicResponse? response = await serverClient.GetRandomSongs(os_RandomSongCount);
		// Handle failures
		if (response is null)
		{
			OutputMessage = "Could not complete this action!";
			return;
		}
		if (response.Status.Equals("failed"))
		{
			OutputMessage = response.Error!.ToString();
		}

		var randomSongs = response.RandomSongs;
		if (randomSongs is null || randomSongs.Song is null)
		{
			OutputMessage = "Could not complete this action!";
			return;
		}

		// UNCOMMENT for OpenSubsonic
		foreach (var child in randomSongs.Song)
		{
			Queue.Add(child);
		}
	}

	#endregion

	#endregion

	#region Jellyfin Methods

	[ObservableProperty] public partial int jf_RandomSongCount { get; set; } = 10;

	[RelayCommand]
	private async Task JF_GetRandomSongs()
	{
		if (ServerState.SelectedClient is not JellyfinClient serverClient) return;

		ItemsResult? result = await serverClient.GetRandomSongs(recursive: true, limit: jf_RandomSongCount);
		Debug.WriteLine($"DbgPrt: result {result}");
		if (result is null)
		{
			OutputMessage = "Could not complete this action!";
			return;
		}

		var randomSongs = result.Items;
		if (randomSongs is null)
		{
			OutputMessage = "Could not complete this action!";
			return;
		}

		// UNCOMMENT for Jellyfin
		// foreach (var item in randomSongs)
		// {
		// 	Queue.Add(item);
		// }
	}

	#endregion

}
