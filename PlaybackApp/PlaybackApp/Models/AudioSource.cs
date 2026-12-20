
using System.IO;
using Avalonia.Media.Imaging;

namespace PlaybackApp.Models;

public class AudioSource
{
	
	public AudioSourceType? SourceType { get; set; }
	public Stream? AudioStream { get; set; }

	public string? Name { get; set; }
	public Bitmap? Image { get; set; }

}
