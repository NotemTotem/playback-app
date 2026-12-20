using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VarietyAudioPlayerSample.Models;
using VarietyAudioPlayerSample.Services;
using VarietyAudioPlayerSample.Services.Dialog;
using VarietyAudioPlayerSample.Services.ServerClients;

namespace VarietyAudioPlayerSample.ViewModels;

public partial class MainViewModel : ViewModelBase, IDialogParticipant
{

    [ObservableProperty]
    public partial AudioMediaObjViewModel MainAudioPlayer { get; set; } = new();

	public ObservableCollection<AudioSource> PlaybackHistory { get; set; } = [];
	[ObservableProperty]
	public partial AudioSource? AudioSource { get; set; }
	public ObservableCollection<AudioSource> AudioQueue { get; set; } = [];
	
	public bool IsPlaying => MainAudioPlayer.IsPlaying;

	private AudOrg_LocalFolder? MonitoredFolder { get; set; }
	public ObservableCollection<AudioSource> ActiveFolderSources { get; set; } = [];

	private List<string> Clients = [];
	public Dictionary<string, List<Navi_Song>> ClientSongs { get; set; } = [];



	/// <summary>
	/// Select locally-downloaded audio files to be added to the queue.
	/// </summary>
	[RelayCommand]
	private async Task SelectAudioFiles()
	{
		Console.WriteLine("DbgPrt: Selecting local files!");

		// Open the file dialog and have the user select some audio files
		IEnumerable<IStorageFile>? storageFiles = await this.OpenFileDialogAsync("Select some audio files.");
		if (storageFiles is null) return;

		// Add each of the files into the queue as AudioSource instances
		foreach (IStorageFile file in storageFiles)
		{
			AudioSource fileAudioSource = AudioSource.ConstructAudioSource(file);
			AudioQueue.Add(fileAudioSource);
		}
	}

	/// <summary>
	/// Select a locally-stored folder to be monitored and to source audio files from.
	/// </summary>
	[RelayCommand]
	private async Task SelectAudioFolder()
	{
		Console.WriteLine("DbgPrt: Selecting local folder!");

		// Open the folder dialog and have the user select an audio folder
		IStorageFolder? storageFolder = await this.OpenFolderDialogAsync("Select a folder containing audio files.");
		if (storageFolder is null) return;

		Console.WriteLine($"DbgPrt: Folder path: {storageFolder.Path}");

		// Begin monitoring the folder
		AudOrg_LocalFolder audioOriginFolder = new(storageFolder.Path);
		MonitoredFolder = audioOriginFolder;
		MonitoredFolder.SourceNamesChanged += UpdateActiveFolderSources;

		// Get and store the audio files in the folder
		UpdateActiveFolderSources();
	}
	/// <summary>
	/// Get and store the audio files in the folder being actively monitored
	/// </summary>
	private void UpdateActiveFolderSources()
	{
		if (MonitoredFolder is null) return;

		ActiveFolderSources.Clear();

		// Create an AudioSource for each audio file in the monitored folder and add it
		foreach (string source in MonitoredFolder.GetSourceNames())
		{
			try
			{
				Uri fullUri = MonitoredFolder.GetFullUri(source);
				Console.WriteLine($"DbgPrt: AudioSource uri: {fullUri}");
				// Store the AudioSource representation of the file
				AudioSource fileSource = AudioSource.ConstructAudioSource(fullUri, MonitoredFolder);
				ActiveFolderSources.Add(fileSource);
			}
			catch (FileNotFoundException)
			{
				// Skip the file
				continue;
			}
		}
	}
	/// <summary>
	/// Take the files in the monitored folder and add them to the queue.
	/// </summary>
	[RelayCommand]
	private void AddFolderFilesToQueue()
	{
		if (MonitoredFolder is null) return;

		foreach (AudioSource source in ActiveFolderSources)
		{
			AudioQueue.Add(source);
		}
	}

	[ObservableProperty]
	public partial string? NaviServAdd { get; set; }
	[ObservableProperty]
	public partial string? NaviUser { get; set; }
	[ObservableProperty]
	public partial string? NaviPass { get; set; }

	private bool CanInstNavi => !Clients.Contains("navidrome");
	[RelayCommand(CanExecute = nameof(CanInstNavi))]
	private void ConnectNavidrome()
	{
		if (string.IsNullOrWhiteSpace(NaviServAdd) || string.IsNullOrWhiteSpace(NaviUser) || string.IsNullOrWhiteSpace(NaviPass))
		{
			throw new ArgumentException("Ensure you have entered all necessary details for the server client.");
		}

		Uri baseUri = new(NaviServAdd);

		var audOrg_Navidrome = AudOrg_NavidromeClient.Instantiate(baseUri, NaviUser, NaviPass);
		Clients.Add("navidrome");
	}

	private bool CanUseNavi => Clients.Contains("navidrome");
	[RelayCommand(CanExecute = nameof(CanUseNavi))]
	private async Task GetRandomSongs()
	{
		SubsonicResponse? randomSongs = await AudOrg_NavidromeClient.Instance.GetRandomSongs();
		if (randomSongs is null || randomSongs.Navi_RandomSongs is null) return;

		ClientSongs["navidrome"] = randomSongs.Navi_RandomSongs.Songs;
	}



	/// <summary>
	/// Load up the first source in the queue.
	/// </summary>
	private void MoveQueueForward()
	{
		// If there are no more sources in the queue...
		if (AudioQueue.Count == 0)
		{
			// Set the audio source to null
			Console.WriteLine("DbgPrt: No more tracks!");
			AudioSource = null;
			MainAudioPlayer.SetAudioSource(null);
			return;
		}

		// Store the previous audio source into the history
		if (AudioSource is not null) PlaybackHistory.Add(AudioSource);

		// Get the next source in the queue
		AudioSource nextSource = AudioQueue[0];
		AudioQueue.RemoveAt(0);

		// Set the audio source
		MainAudioPlayer.SetAudioSource(nextSource);
		AudioSource = nextSource;
	}

	/// <summary>
	/// Load up the source that was most recently added to the playback history.
	/// </summary>
	private void MoveQueueBackward()
	{
		// If there are no previous sources...
		if (PlaybackHistory.Count == 0)
		{
			Console.WriteLine("DbgPrt: No previous tracks!");
			return;
		}

		// Add the current track back to the front of the queue
		if (AudioSource is not null) AudioQueue.Insert(0, AudioSource);

		// Get the previous source
		AudioSource prevSource = PlaybackHistory[^1];
		PlaybackHistory.RemoveAt(PlaybackHistory.Count-1);

		// Set the audio source
		MainAudioPlayer.SetAudioSource(prevSource);
		AudioSource = prevSource;
	}

	/// <summary>
	/// Toggle play/pause.
	/// </summary>
	[RelayCommand]
	private void PlayPauseAudio()
	{
		if (AudioSource is null && AudioQueue.Count == 0)
		{
			Console.WriteLine("DbgPrt: Nothing to play!");
			return;
		}

		if (!MainAudioPlayer.IsLoaded)
		{
			MoveQueueForward();
		}

		// Toggle play/pause
		MainAudioPlayer.PlayPauseAudio();
	}

	/// <summary>
	/// Skip to the next track.
	/// </summary>
	[RelayCommand]
	private void SkipTrack()
	{
		// If there are no tracks after this, skip to the end of the track
		if (AudioQueue.Count == 0 && AudioSource is not null) MainAudioPlayer.SkipToEndOfAudio();
		else MoveQueueForward();
		MainAudioPlayer.PlayPauseAudio();
	}

	[RelayCommand]
	private void ReturnTrack()
	{
		// If there are no previous tracks to get, restart the currently playing track
		if (PlaybackHistory.Count == 0 && AudioSource is not null) MainAudioPlayer.RestartAudio();
		// Otherwise, get the previous track as usual
		else MoveQueueBackward();
		MainAudioPlayer.PlayPauseAudio();
	}
}
