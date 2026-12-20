
using System;
using LibVLCSharp.Shared;
using VarietyAudioPlayerSample.Models;

namespace VarietyAudioPlayerSample.ViewModels;

/// <summary>
/// The ViewModel corresponding with AudioMediaObj in Models
/// </summary>
public partial class AudioMediaObjViewModel : ViewModelBase
{
	// The instance-specific media player
	private MediaPlayer AudioPlayer { get; set; }
	private AudioSource? AudioSource { get; set; }

	// True if an audio source has been selected, false otherwise
	public bool IsLoaded => AudioSource is not null;
	public bool IsPlaying => AudioPlayer.IsPlaying;
	
	public AudioMediaObjViewModel()
	{
		InitAudioPlayer();
	}


	/// <summary>
	/// Initialise the static LibVLC instance and the instance-specific MediaPlayer.
	/// </summary>
	private void InitAudioPlayer()
	{
		// Load the LibVLC library
		// May not be necessary
		// Core.Initialize();

		// Initialise the static LibVLC instance
		AudioMediaObj.MainLibVLC = new LibVLC(enableDebugLogs: true);

		// Initialise the media player
		AudioPlayer = new MediaPlayer(AudioMediaObj.MainLibVLC);
	}

	/// <summary>
	/// Set the audio source of the media player.
	/// </summary>
	/// <param name="audioSource">The AudioSource object representing the audio source.</param>
	public void SetAudioSource(AudioSource? audioSource)
	{
		AudioSource = audioSource;
		if (AudioSource is null) return;

		// This should work for both local audio sources and media server audio sources
		Media media = new(AudioMediaObj.MainLibVLC, AudioSource.GetFullUri());
		AudioPlayer?.Media = media;
	}

	/// <summary>
	/// Toggles play/pause.
	/// </summary>
	public void PlayPauseAudio()
	{
		if (!IsLoaded)
		{
			Console.WriteLine("DbgPrt: No media loaded!");
			return;
		}

		if (AudioPlayer.IsPlaying)
		{
			Console.WriteLine("DbgPrt: Pause!");
			AudioPlayer.Pause();
		}
		else
		{
			Console.WriteLine("DbgPrt: Play!");
			AudioPlayer.Play();
		}
	}

	/// <summary>
	/// Restart the audio (jump to the beginning of the audio)
	/// </summary>
	public void RestartAudio()
	{
		if (!IsLoaded)
		{
			Console.WriteLine("DbgPrt: No media loaded!");
			return;
		}
		
		AudioPlayer.Stop();

		// Reset the audio source
		SetAudioSource(AudioSource);

		AudioPlayer.Play();
	}

	/// <summary>
	/// Skip to the end of the audio
	/// </summary>
	public void SkipToEndOfAudio()
	{
		if (!IsLoaded)
		{
			Console.WriteLine("DbgPrt: No media loaded!");
			return;
		}

		AudioPlayer.Time = AudioPlayer.Media.Duration;
	}
}
