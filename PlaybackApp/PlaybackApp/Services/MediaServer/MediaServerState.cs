
using System.Collections.Generic;

namespace PlaybackApp.Services.MediaServer;

/// <summary>
/// This is used to keep track of any media server which the user has connected to.
/// The user may source their music locally and/or from any one compatible media server at any
/// given time.
/// Note: Compatible media server types are OpenSubsonic (e.g. Navidrome) and Jellyfin.
/// This is a singleton instance to be used by view models via dependency injection.
/// </summary>
public class MediaServerState
{
	
	// The selected server to source songs from
	public MediaClientSingleton? ActiveClient { get; set; }
	public ServerType? ServerType { get; set; }
	public bool IsActive() => ActiveClient is not null;

	// Basic server configuration details
	public string? ServerUrl { get; set; }
	public string? ClientName { get; set; }
	public string? Version { get; set; }

	// Any other details used to configure the server
	public Dictionary<string, string>? Details { get; set; }
	// The credentials (e.g. username, password, API key, secret)
	public Dictionary<string, string>? Credentials { get; set; }

}
