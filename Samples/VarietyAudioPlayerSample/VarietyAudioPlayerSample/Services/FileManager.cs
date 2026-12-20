
using System;
using System.Collections.Generic;
using System.IO;
using Avalonia.Platform.Storage;

namespace VarietyAudioPlayerSample.Services;

public class FileManager
{
	public static HashSet<string> audioExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
			// Common formats
			".mp3",
			".aac", ".adts",
			".wav",
			".wma",
			".flac",
			".ogg", ".oga",
			".opus",
			".ac3", ".a52",
			// Lossless and hi-res formats
			".mlp",
			".dts",
			".m4a",
			// Legacy and niche
			".mid",
			".amr",
			".spx",
			".mpc",
			".ape",
			".ra",
			".mod", ".s3m", ".xm",
			".3ga",
			".669",
			".aif",
			".au",
			".awb",
			".amb",
			".qcp",
			".tak",
			".tta",
			".voc",
			".w64",
			".wv",
			".xm"
		};

	// Used for Avalonia-specific actions (e.g. opening a file picker dialog)
	public static FilePickerFileType audioType = new FilePickerFileType("Audio")
	{
		Patterns = ["*.mp3", "*.wav", "*.aac", "*.ogg", "*.flac", "*.m4a"], // The patterns to search for in file names (for Windows, Linux, and Browser)
		AppleUniformTypeIdentifiers = ["public.audio"], // The type identify that Apple uses for audio files (for macOS and iOS)
		MimeTypes = ["audio/*"] // Another identifier for audio files (for Android, Linux, and Browser)
	};

	/// <summary>
	/// Return the type of the object represented by the provided path.
	/// </summary>
	/// <param name="path"></param>
	/// <returns>The PathType (PathType.File/1 if file, PathType.Directory/2 if directory, PathType.None/0 otherwise)</returns>
	public static PathType GetPathType(string path) => path switch
	{
		var p when Directory.Exists(p) => PathType.Directory,
		var p when File.Exists(p) => PathType.File,
		_ => PathType.None
	};
}

public enum PathType { None = 0, File = 1, Directory = 2 }
