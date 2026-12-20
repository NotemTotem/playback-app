
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using LibVLCSharp.Shared;

namespace APIPlaybackSample.Services;

public class AudioPlayerState
{
	public static LibVLC MainLibVLC { get; set; }

	public MediaPlayer AudioPlayer { get; set; }
	public string? AudioSourceURL { get; set; }

	public bool IsLoaded => !string.IsNullOrWhiteSpace(AudioSourceURL);
	public bool IsPlaying => AudioPlayer.IsPlaying;

	public AudioPlayerState()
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
		MainLibVLC = new LibVLC(enableDebugLogs: true);

		// Initialise the media player
		AudioPlayer = new MediaPlayer(MainLibVLC);
	}

	/// <summary>
	/// Set the audio source of the media player.
	/// </summary>
	public void SetAudioSourceURL(string? source)
	{
		AudioSourceURL = source;
		if (source is null) return;

		// This should work for both local audio sources and media server audio sources
		Media media = new(MainLibVLC, source, FromType.FromLocation);
		AudioPlayer?.Media = media;
	}
	public async Task SetAudioSourceResponse(HttpResponseMessage? response)
	{
		if (response is null) return;
		AudioSourceURL = "thing";

		if (!response.IsSuccessStatusCode)
		{
			response.Dispose();

			throw new HttpRequestException($"Jellyfin stream failed: {response.StatusCode}\n{response}");
		}

		Stream stream = await response.Content.ReadAsStreamAsync();
		Media media = new(MainLibVLC, new StreamMediaInput(stream));
		AudioPlayer?.Media = media;
	}

	/// <summary>
	/// Toggles play/pause.
	/// </summary>
	public void PlayPauseAudio()
	{
		if (!IsLoaded)
		{
			Debug.WriteLine("DbgPrt: No media loaded!");
			return;
		}

		if (AudioPlayer.IsPlaying)
		{
			Debug.WriteLine("DbgPrt: Pause!");
			AudioPlayer.Pause();
		}
		else
		{
			Debug.WriteLine("DbgPrt: Play!");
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
			Debug.WriteLine("DbgPrt: No media loaded!");
			return;
		}
		
		AudioPlayer.Stop();

		// Reset the audio source
		SetAudioSourceURL(AudioSourceURL);

		AudioPlayer.Play();
	}

	/// <summary>
	/// Skip to the end of the audio
	/// </summary>
	public void SkipToEndOfAudio()
	{
		if (!IsLoaded)
		{
			Debug.WriteLine("DbgPrt: No media loaded!");
			return;
		}

		AudioPlayer.Time = AudioPlayer.Media.Duration;
	}
}
