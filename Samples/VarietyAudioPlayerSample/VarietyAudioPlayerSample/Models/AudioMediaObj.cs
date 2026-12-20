
using System;
using LibVLCSharp.Shared;

namespace VarietyAudioPlayerSample.Models;

/// <summary>
/// The AudioMediaObj class is used to store and manage the media player
/// </summary>
public class AudioMediaObj
{
	// The static LibVLC instance
	// You can create multiple media players using one instance (recommended practice)
	public static LibVLC MainLibVLC { get; set; }

	// The instance-specific media player
	private MediaPlayer AudioPlayer { get; set; }
	private AudioSource AudioSource { get; set; }
}
