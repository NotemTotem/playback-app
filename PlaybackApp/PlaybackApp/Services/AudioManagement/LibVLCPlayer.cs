
using System.IO;
using LibVLCSharp.Shared;
using PlaybackApp.Models;

namespace PlaybackApp.Services.AudioManagement;

/// <summary>
/// This is used to play audio via the LibVLCSharp library.
/// There should only be one audio player at any given time, so this will be a singleton class
/// that is to be accessed via dependency injection.
/// </summary>
public class LibVLCPlayer
{
	
	private LibVLC _mainLibVLC { get; set; }
	private MediaPlayer _mediaPlayer;
	private AudioSource? _currentAudioSource;

	public bool IsLoaded => _currentAudioSource is not null && _currentAudioSource.AudioStream is not null;
	public bool IsPlaying => _mediaPlayer.IsPlaying;

	public LibVLCPlayer()
	{
		// Initialise the static LibVLC instance
		_mainLibVLC = new LibVLC();

		// Initialise the media player
		_mediaPlayer = new MediaPlayer(_mainLibVLC);
	}



	/// <summary>
	/// Set the audio source of the player
	/// </summary>
	public void SetAudioSource(AudioSource? source)
	{
		_currentAudioSource = source;
		if (source is null) return;

		Stream? audioStream = source.AudioStream;
		if (audioStream is null) return;

		// Load the audio stream into the player
		Media media = new(_mainLibVLC, new StreamMediaInput(audioStream));
		_mediaPlayer.Media = media;
	}


	/// <summary>
	/// Play the currently-loaded audio if it is not already playing
	/// </summary>
	public void Play() { if (IsLoaded && !IsPlaying) _mediaPlayer.Play(); }
	/// <summary>
	/// Pause the currently-loaded audio if it is not already paused
	/// </summary>
	public void Pause() { if (IsLoaded && IsPlaying) _mediaPlayer.Pause(); }
	/// <summary>
	/// Play the currently-loaded audio if it is not already playing.
	/// Pause the currently-loaded audio if it is not already paused.
	/// </summary>
	public void TogglePlayPause()
	{
		if (IsLoaded)
		{
			if (IsPlaying) _mediaPlayer.Pause();
			else _mediaPlayer.Play();
		}
	}

	/// <summary>
	/// Jump to the start of the currently-loaded audio
	/// </summary>
	public void JumpToStartOfAudio()
	{
		if (IsLoaded)
		{
			_mediaPlayer.Stop();
			SetAudioSource(_currentAudioSource);
			_mediaPlayer.Play();
		}
	}
	/// <summary>
	/// Jump to the end of the currently-loaded audio
	/// </summary>
	public void SkipToEndOfAudio()
	{
		if (IsLoaded) _mediaPlayer.Time = _mediaPlayer.Media!.Duration;
	}

}
