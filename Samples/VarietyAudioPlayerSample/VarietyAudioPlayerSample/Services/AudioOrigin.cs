
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net.Cache;
using System.Net.Http;
using System.Threading.Tasks;
using Avalonia.Controls.Platform;
using VarietyAudioPlayerSample.Services.ServerClients;

namespace VarietyAudioPlayerSample.Services;

/// <summary>
/// This interface is used to define potential locations of audio sources (e.g. a local folder,
/// a media server).
/// </summary>
public interface IAudioOrigin
{
	
	/// <returns>The base URI used to fetch an audio source</returns>
	Uri GetBaseUri();

	/// <param name="source">A string representing the audio source</param>
	/// <returns>Construct the full URI used to fetch an audio source</returns>
	Uri GetFullUri(string source);
}

public interface IClientOrigin : IAudioOrigin
{
	static abstract void Configure(Uri baseUri, Dictionary<string, string> parameters);

	IClient GetClientContainer();

}



/// <summary>
/// The AudOrg_Local class describes a singular song.
/// </summary>
public class AudOrg_Local : IAudioOrigin
{
	
	private Uri? BaseUri { get; init; }

	public AudOrg_Local(Uri baseUri)
	{
		if (!Directory.Exists(baseUri.LocalPath))
			throw new DirectoryNotFoundException("The provided base URI folder was not found.");

		BaseUri = baseUri;
	}


	/// <returns>
	/// The base URI used to fetch an audio source. 
	/// For a local audio source, this may be, for instance, /Users/user/Music/
	/// </returns>
	/// <exception cref="InvalidOperationException">If the base URI has not been set</exception>
	public Uri GetBaseUri()
	{
		if (BaseUri is null)
			throw new InvalidOperationException("Base URI has not been defined.");
		
		return BaseUri;
	}

	/// <param name="source">
	/// A string representing the audio source.
	/// For a local audio source, this may be, for instance, 
	/// the audio source's file name (including the extension)
	/// </param>
	/// <returns>Construct the full URI used to fetch an audio source</returns>
	/// <exception cref="InvalidOperationException">If the base URI has not been set or the source parameter is not well-formed.</exception>
	/// <exception cref="FileNotFoundException">If the full URI does not exist.</exception>
	public Uri GetFullUri(string source)
	{
		if (BaseUri is null)
			throw new InvalidOperationException("Base URI has not been defined.");
		if (string.IsNullOrWhiteSpace(source))
			throw new InvalidOperationException("Source has not been defined.");
		
		string fullPath = Path.Combine(BaseUri.LocalPath, source);

		// Use LocalPath to get an appropriate representation of the path for the operating system
		bool fileExists = File.Exists(fullPath);
		if (!fileExists)
			throw new FileNotFoundException("This audio file could not be found. Are you sure it exists?");
		
		return new Uri(fullPath);
	}
}

/// <summary>
/// The AudOrg_LocalFolder class describes a monitored folder that contains audio sources.
/// </summary>
public class AudOrg_LocalFolder : IAudioOrigin, IDisposable
{
	
	private Uri? BaseUri { get; init; }

	// The list of file names in the folder
	private HashSet<string> SourceNames { get; set; } = [];
	public event Action? SourceNamesChanged;

	private readonly FileSystemWatcher Watcher;

	public AudOrg_LocalFolder(Uri baseUri)
	{
		if (!Directory.Exists(baseUri.LocalPath))
			throw new DirectoryNotFoundException("The provided base URI folder was not found.");

		BaseUri = baseUri;

		// Read all the files in the folder and save them
		SourceNames = ReadBaseUri();


		Watcher = new FileSystemWatcher(baseUri.LocalPath)
		{
			NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.DirectoryName, // What changes to listen to
			IncludeSubdirectories = true,
			EnableRaisingEvents = true // Start the watcher
		};

		// Occurs when a file or subdirectory is changed
		// By 'changed', we mean when the properties (e.g. LastWrite, Size, LastAccess) have changed
		// Watcher.Changed += (_, _) => {};
		// Occurs when a file or subdirectory is created
		Watcher.Created += OnCreated;
		// Occurs when a file or subdirectory is deleted
		Watcher.Deleted += OnDeleted;
		// Occurs when a file or subdirectory is renamed
		Watcher.Renamed += OnRenamed;
	}

	/// <summary>
	/// To be run when the file system watcher detects that a file or subdirectory was added.
	/// Updates the stored audio source names.
	/// </summary>
	/// <param name="sender">The object broadcasting the event.</param>
	/// <param name="e">The event arguments.</param>
	/// <exception cref="InvalidOperationException">If the path is null.</exception>
	private void OnCreated(object sender, FileSystemEventArgs e)
	{
		string? fullPath = e.FullPath ?? throw new InvalidOperationException("The file path is null.");
		PathType pathType = FileManager.GetPathType(fullPath);

		Console.WriteLine("DbgPrt: File created in folder!");

		// If a file was created...
		if (pathType == PathType.File)
		{
			// Ensure this is an audio file
			if (!FileManager.audioExtensions.Contains(Path.GetExtension(fullPath)))
				return;
			
			// Get the relative path
			string relativePath = Path.GetRelativePath(BaseUri!.LocalPath, fullPath);

			// Store the relative path
			// Because we store in a hash, there can be no duplicates
			SourceNames.Add(relativePath);
		}
		// Otherwise, if a directory was created...
		else if (pathType == PathType.Directory)
		{
			// Get the relative path
			string relativePath = Path.GetRelativePath(BaseUri!.LocalPath, fullPath);

			// Search the created directory
			var files = Directory.EnumerateFiles(new Uri(BaseUri!, relativePath).LocalPath, "*", SearchOption.AllDirectories)
				.Where(f => FileManager.audioExtensions.Contains(Path.GetExtension(f)))
				.Select(f => Path.GetRelativePath(BaseUri!.LocalPath, f));
			
			// Store the found audio files
			SourceNames.UnionWith(files);
		}

		SourceNamesChanged?.Invoke();
	}

	/// <summary>
	/// To be run when the file system watcher detects that a file or subdirectory was deleted.
	/// /// Updates the stored audio source names.
	/// </summary>
	/// <param name="sender">The object broadcasting the event.</param>
	/// <param name="e">The event arguments.</param>
	/// <exception cref="InvalidOperationException">If the path is null.</exception>
	private void OnDeleted(object sender, FileSystemEventArgs e)
	{
		string? fullPath = e.FullPath ?? throw new InvalidOperationException("The file path is null.");
		PathType pathType = FileManager.GetPathType(fullPath);

		// If a file was deleted...
		if (pathType == PathType.File)
		{
			// Ensure this is an audio file
			if (!FileManager.audioExtensions.Contains(Path.GetExtension(fullPath)))
				return;
			
			// Get the relative path
			string relativePath = Path.GetRelativePath(BaseUri!.LocalPath, fullPath);

			Console.WriteLine($"DbPrt: Deleting: {relativePath}");

			// Remove the relative path
			SourceNames.Remove(relativePath);
		}
		// Otherwise, if a directory was deleted...
		else if (pathType == PathType.Directory)
		{
			// Get the relative path
			string relativePath = Path.GetRelativePath(BaseUri!.LocalPath, fullPath);

			// Removes all files that were part of this subdirectory
			SourceNames.RemoveWhere(f => f.StartsWith(relativePath));
		}

		SourceNamesChanged?.Invoke();
	}

	/// <summary>
	/// To be run when the file system watcher detects that a file or subdirectory was renamed.
	/// /// Updates the stored audio source names.
	/// </summary>
	/// <param name="sender">The object broadcasting the event.</param>
	/// <param name="e">The event arguments.</param>
	/// <exception cref="InvalidOperationException">If the path is null.</exception>
	private void OnRenamed(object sender, RenamedEventArgs e)
	{
		string fullPath = e.FullPath ?? throw new InvalidOperationException("The file path is null.");
		string oldFullpath = e.OldFullPath ?? throw new InvalidOperationException("The file path is null.");
		PathType pathType = FileManager.GetPathType(fullPath);

		// If a file was renamed...
		if (pathType == PathType.File)
		{
			// Ensure this is an audio file
			if (!FileManager.audioExtensions.Contains(Path.GetExtension(fullPath)))
				return;
			
			// Get the relative paths
			string relativePath = Path.GetRelativePath(BaseUri!.LocalPath, fullPath);
			string oldRelativePath = Path.GetRelativePath(BaseUri!.LocalPath, oldFullpath);

			// Remove the relative path
			SourceNames.Remove(oldRelativePath);
			SourceNames.Add(relativePath);
		}
		// Otherwise, if a directory was renamed...
		else if (pathType == PathType.Directory)
		{
			// Get the relative paths
			string relativePath = Path.GetRelativePath(BaseUri!.LocalPath, fullPath);
			string oldRelativePath = Path.GetRelativePath(BaseUri!.LocalPath, oldFullpath);

			// Removes all files that were part of this subdirectory
			SourceNames.RemoveWhere(f => f.StartsWith(oldRelativePath));

			// Search the renamed directory
			var files = Directory.EnumerateFiles(new Uri(BaseUri!, relativePath).LocalPath, "*", SearchOption.AllDirectories)
				.Where(f => FileManager.audioExtensions.Contains(Path.GetExtension(f)))
				.Select(f => Path.GetRelativePath(BaseUri!.LocalPath, f));
			
			// Store the found audio files
			SourceNames.UnionWith(files);
		}

		SourceNamesChanged?.Invoke();
	}


	public HashSet<string> GetSourceNames()
	{
		return new HashSet<string>(SourceNames);
	}

	/// <returns>
	/// The base URI used to fetch an audio source. 
	/// For a local audio source, this may be, for instance, /Users/user/Music/
	/// </returns>
	/// <exception cref="InvalidOperationException">If the base URI has not been set</exception>
	public Uri GetBaseUri()
	{
		if (BaseUri is null)
			throw new InvalidOperationException("Base URI has not been defined.");
		
		return BaseUri;
	}

	/// <summary>
	/// Take all the audio files in the base URI folder and store them.
	/// </summary>
	/// <exception cref="InvalidOperationException">If the base URI has not been set</exception>
	public HashSet<string> ReadBaseUri()
	{
		if (BaseUri is null)
			throw new InvalidOperationException("Base URI has not been defined.");

		// Parse all the files in the directory and its subdirectories
		// Ensure that they are a compatible audio file
		// Also trim the base URI from the name when storing them
		var files = Directory.EnumerateFiles(BaseUri.LocalPath, "*", SearchOption.AllDirectories)
			.Where(f => FileManager.audioExtensions.Contains(Path.GetExtension(f)))
			.Select(f => Path.GetRelativePath(BaseUri.LocalPath, f));
		
		return [.. files];
	}

	/// <param name="source">
	/// A string representing the audio source.
	/// For a local audio source, this may be, for instance, 
	/// the audio source's file name (including the extension)
	/// </param>
	/// <returns>Construct the full URI used to fetch an audio source</returns>
	/// <exception cref="InvalidOperationException">If the base URI has not been set or the source parameter is not well-formed.</exception>
	/// <exception cref="FileNotFoundException">If the full URI does not exist.</exception>
	public Uri GetFullUri(string source)
	{
		if (BaseUri is null)
			throw new InvalidOperationException("Base URI has not been defined.");
		if (string.IsNullOrWhiteSpace(source))
			throw new InvalidOperationException("Source has not been defined.");
		
		Uri fullUri = new Uri(BaseUri, source);
		
		// Use LocalPath to get an appropriate representation of the path for the operating system
		bool fileExists = File.Exists(fullUri.LocalPath);
		if (!fileExists)
			throw new FileNotFoundException("This audio file could not be found. Are you sure it exists?");
		
		return fullUri;
	}

	

	public void Dispose()
	{
		Watcher.Dispose();
	}
}

public class AudOrg_NavidromeClient : IClientOrigin
{

	private Uri BaseUri { get; init; }
	private string _username;
	private string _password;

	private static NavidromeClient _naviClient;


	// Used to make this class a singleton
	// We only want one instance of a specific server client at any given time
	private static Lazy<AudOrg_NavidromeClient> _instance;
	public static AudOrg_NavidromeClient Instance => _instance.Value;

	public static AudOrg_NavidromeClient Instantiate(Uri baseUri, string username, string password)
	{
		Configure(baseUri, new() { ["username"] = username, ["password"] = password });

		return Instance;
	}
	/// <summary>
	/// Create a singleton instance with the parameters.
	/// This must be called before the constructor.
	/// </summary>
	/// <param name="baseUri">For a Navidrome AudioOrigin, this should be the server address.</param>
	/// <param name="username">The username used to log in.</param>
	/// <param name="password">The password used to log in.</param>
	public static void Configure(Uri baseUri, Dictionary<string, string> parameters)
	{
		ArgumentNullException.ThrowIfNull(parameters);

		if (!parameters.ContainsKey("username") || !parameters.ContainsKey("password"))
			throw new ArgumentException("Ensure the dictionary of parameters contains 'username' and 'password'");
		string username = parameters["username"];
		string password = parameters["password"];

		_instance = new(() => new AudOrg_NavidromeClient(baseUri, username, password));
	}

	/// <summary>
	/// Creates an AudioOrigin instance that sources audio files from a Navidrome media server.
	/// </summary>
	/// <param name="baseUri">For a Navidrome AudioOrigin, this should be the server address.</param>
	/// <param name="username">The username used to log in.</param>
	/// <param name="password">The password used to log in.</param>
	private AudOrg_NavidromeClient(Uri baseUri, string username, string password)
	{
		BaseUri = baseUri;
		_username = username;
		_password = password;

		_naviClient = NavidromeClient.Instantiate(baseUri.LocalPath, username, password);
	}

	public IClient GetClientContainer()
	{
		return _naviClient;
	}

	/// <returns>
	/// The base URI used to fetch an audio source. 
	/// For a Navidrome server, this is the server address
	/// </returns>
	/// <exception cref="InvalidOperationException">If the base URI has not been set</exception>
	public Uri GetBaseUri()
	{
		if (BaseUri is null)
			throw new InvalidOperationException("Base URI has not been defined.");
		
		return BaseUri;
	}

	/// <param name="source">
	/// A string representing a Navidrome API endpoint.
	/// </param>
	/// <returns>Construct the full URI used to interface with the Navidrome API</returns>
	/// <exception cref="InvalidOperationException">If the base URI has not been set or the endpoint parameter is not well-formed.</exception>
	public Uri GetFullUri(string endpoint)
	{
		string fullPath = Path.Combine(BaseUri.LocalPath, endpoint);
		
		return new Uri(fullPath);
	}



	public async Task<SubsonicResponse?> GetRandomSongs(int size = 10)
	{
		IResponse? response = await _naviClient.GetRandomSongs(size);
		if (response is null || response is not SubsonicResponse subResp)
			throw new InvalidOperationException("Something went wrong with the client!");
		
		return subResp;
	}
}
