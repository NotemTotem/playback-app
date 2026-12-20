
using TagLib;
using System;
using System.IO;
using Avalonia.Platform.Storage;
using VarietyAudioPlayerSample.Services;
using Avalonia.Media.Imaging;
using System.Threading.Tasks;
using Avalonia.Controls;

namespace VarietyAudioPlayerSample.Models;

public class AudioSource
{

	// The origin for this audio source
	private IAudioOrigin AudioOrigin { get; init; }
	
	// The name of the audio source relative to the base URI, e.g. "subdirectory/file.mp3"
	public string SourceName { get; private set; }
	// The name attributed to the audio, e.g. if the SourceName is the example above, the Name could be "file"
	public string? Name { get; private set; }
	
	// The album cover
	public Bitmap? CoverImage { get; private set; }

	public AudioSource(IAudioOrigin audioOrigin, string sourceName, 
		string? name,
		Bitmap? image
	)
	{
		AudioOrigin = audioOrigin;

		SourceName = sourceName;
		Name = name;

		CoverImage = image;
	}

	/// <summary>
	/// Construct the full URI for an AudioSource instance.
	/// </summary>
	/// <returns>The full URI.</returns>
	public Uri GetFullUri()
	{
		return AudioOrigin.GetFullUri(SourceName);
	}


	public override string ToString()
	{
		return Name ?? "";
	}
	

	/// <summary>
	/// Given an IStorageFile instance, construct a corresponding AudioSource instance, with
	/// AudOrd_Local as the origin.
	/// </summary>
	/// <param name="storageFile">The file to base the AudioSource instance on.</param>
	/// <returns>The corresponding AudioSource instance.</returns>
	/// <exception cref="InvalidOperationException">If the file path cannot be parsed.</exception>
	public static AudioSource ConstructAudioSource(IStorageFile storageFile, IAudioOrigin? origin = null)
	{
		return ConstructAudioSource(storageFile.Path, origin);
	}
	public static AudioSource ConstructAudioSource(Uri filePath, IAudioOrigin? origin = null)
	{
		// Deconstruct the provided file path
		string? fullPath = filePath.LocalPath;
		string? directory = origin is null ? Path.GetDirectoryName(fullPath) : origin.GetBaseUri().LocalPath;
		string? sourceName = origin is null ? Path.GetFileName(fullPath) : Path.GetRelativePath(origin.GetBaseUri().LocalPath, fullPath);
		if (string.IsNullOrWhiteSpace(fullPath) || string.IsNullOrWhiteSpace(directory) || string.IsNullOrWhiteSpace(sourceName))
			throw new InvalidOperationException("Failed to get this file's path!");
		
		// Extract file details
		string? name = ExtractName(filePath);
		Bitmap? image = ExtractCoverImage(filePath);

		// If an origin was not provided, assume this is for a local file
		if (origin is null)
		{
			// Create the origin
			AudOrg_Local audioOrigin = new AudOrg_Local(new Uri(directory));
			// Return the source
			return new AudioSource(audioOrigin, sourceName, name, image);
		}
		// Otherwise, use the provided origin
		else
		{
			// Return the source
			return new AudioSource(origin, sourceName, name, image);
		}
	}

	public static string? ExtractName(Uri filePath)
	{
		// Create a TagLib.File representation of the file
		var tlFile = TagLib.File.Create(filePath.LocalPath);

		return tlFile.Tag.Title;
	}
	public static Bitmap? ExtractCoverImage(Uri filePath)
	{
		// Create a TagLib.File representation of the file
		var tlFile = TagLib.File.Create(filePath.LocalPath);
		Console.WriteLine($"DbgPrt: {tlFile.Tag.Pictures.Length} pictures in {filePath}");

		// Check if there are any pictures embedded
		if (tlFile.Tag.Pictures.Length > 0)
		{
			IPicture picture = tlFile.Tag.Pictures[0];

			// Convert the byte array to an Avalonia Bitmap
			using var ms = new MemoryStream(picture.Data.Data);
			return new Bitmap(ms);
		}

		return null;
	}
}
