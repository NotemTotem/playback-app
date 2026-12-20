
using System;
using System.Text.Json.Serialization;

namespace APIPlaybackSample.Services;

/*

Example Subsonic API response structure:
{
  "subsonic-response": {
    "status": "ok",
    "version": "1.16.1",
    "type": "AwesomeServerName",
    "serverVersion": "0.1.3 (tag)",
    "openSubsonic": true
  }
}

*/

/// <summary>
/// This record is used to store the subsonic-response property sent in a Subsonic API response message.
/// </summary>
public record class SubsonicRoot(
	[property: JsonPropertyName("subsonic-response")] SubsonicResponse SubsonicResponse
);

/// <summary>
/// This record is used to hold the actual response data sent in a Subsonic API response message.
/// </summary>
public record SubsonicResponse(
	// Properties sent from the Subsonic API
	string Status, string Version,
	// Properties sent from the OpenSubsonic API
	string Type, string ServerVersion, bool OpenSubsonic,
	// Optional Subsonic API properties
	SubsonicError? Error = null,
	SubsonicLicense? License = null, SubsonicTokenInfo? TokenInfo = null, OpenSubsonicExtension[]? OpenSubsonicExtensions = null,
	SubsonicChild? Song = null, SubsonicSongs? RandomSongs = null,
	SubsonicUser? User = null, SubsonicUsers? Users = null
)
{
	public override string ToString()
	{
		return $"""
		Status: {Status} | Version: {Version}
		Type: {Type} | ServerVersion: {ServerVersion} | OpenSubsonic: {OpenSubsonic}
		""";
	}
}

public class SubsonicError
{
	public int Code { get; set; }
	public string Message { get; set; }
	public string? HelpUrl { get; set; }

	public SubsonicError(int code, string? message = null, string? helpUrl = null)
	{
		Code = code;
		Message = code switch
		{
			10 => "Ensure all required details have been provided.",
			20 => "Subsonic Client version must be upgraded.",
			30 => "Subsonic Server must be upgraded.",
			40 => "Incorrect username or password provided.",
			41 => "Token authentication is not supported for LDAP users.",
			42 => "The provided authentication mechanism is not supported.",
			43 => "There are multiple conflicting authentication mechanisms provided.",
			44 => "Invalid API key.",
			50 => "You are not authorised for the given operation.",
			60 => "The trial period for the Subsonic server is over. PLease upgrade to Subsonic premium. Visit subsonic.org for details.",
			70 => "The requested data was not found.",
			_ => "Sorry, something went wrong."
		};
		HelpUrl = helpUrl;
	}

	public override string ToString()
	{
		return HelpUrl is null 
			   ? $"Subsonic Error {Code}: {Message}" 
			   : $"Subsonic Error {Code}: {Message}\nFor more info, see {HelpUrl}";
	}
}

public record SubsonicLicense(bool Valid, string? Email = null, string? LicenseExpires = null, string? TrialExpires = null)
{
	public override string ToString()
	{
		string returnStr = $"Subsonic License\n-------------------\nValid: {Valid}";
		if (Email is not null) returnStr += $"\nEmail: {Email}";
		if (LicenseExpires is not null) returnStr += $"\nLicense Expires: {LicenseExpires}";
		if (TrialExpires is not null) returnStr += $"\nTrial Expires: {TrialExpires}";

		return returnStr;
	}
}

public record SubsonicTokenInfo(string Username)
{
	public override string ToString()
	{
		return $"Subsonic Token Info\n----------------------\nUsername: {Username}";
	}
}

public record OpenSubsonicExtension(
	string Name, int[] Versions
);

public record SubsonicChild(
	// Required properties
	string Id, // the ID of the media
	bool IsDir, // The media is a directory
	string Title, // The media name
	// Optional properties
	string? Parent = null, // The ID of the parent (folder/album)
	string? Album = null, // The album name
	string? Artist = null, // The artist name
	int Track = -1, // The track number
	int Year = -1, // The media year
	string? Genre = null, // The media genre
	string? CoverArt = null, // A cover art ID
	long Size = -1, // A file size of the media
	string? ContentType = null, // The MIME type
	string? Suffix = null, // The file suffix
	string? TranscodedContentType = null, // The transcoded mediaType if transcoding should happen
	string? TranscodedSuffix = null, // The file suffix of the transcoded media
	int Duration = -1, // The duration of the media in seconds
	int BitRate = -1, // The bitrate of the media
	string? Path = null, // The full path of the media
	bool IsVideo = false, // The media is a video
	int UserRating = 0, // The user rating
	float AverageRating = 0, // The average rating of the media
	long PlayCount = 0, // The play count
	int DiscNumber = -1, // The disc number
	string? Created = null, // Date the media was created
	string? Starred = null, // Date the media was starred
	string? AlbumId = null, // The album ID
	string? ArtistId = null, // The artist ID
	string? Type = null, // The generic type of media (music/podcast/audiobook/video)
	long BookmarkPosition = -1, // The bookmark position in seconds
	int OriginalWidth = -1, // The video original width
	int OriginalHeight = -1, // The video original height
	// OpenSubsonic properties
	int BitDepth = -1, // The bit depth of the media (number of bits used to represent each sample)
	int SamplingRate = -1, // The sampling rate of the media
	int ChannelCount = -1, // The number of channels
	string? MediaType = null, // The actual media type (song/album/artist)
	string? Played = null, // Date the album was last played
	int Bpm = -1, // The BPM of the song
	string? comment = null, // The comment tag of the song
	string? Sortname = null, // The song sort name
	string? MusicBrainzId = null, // The track MusicBrainzId
	string[]? Isrc = null, // The track ISRC(s)
	SubsonicItemGenre[]? Genres = null, // The list of all genres
	SubsonicArtistID3[]? Artists = null, // The list of all song artists
	string? DisplayArtist = null, // The single value display artist
	SubsonicArtistID3[]? AlbumArtists = null, // The list of all album artists
	string? DisplayAlbumArtist = null, // The single value display album artists
	OpenSubsonicContributor[]? Contributors = null, // The list of all contributors
	string? DisplayComposer = null, // The single value display composer
	string[]? Moods = null, // The list of all moods
	OpenSubsonicReplayGain? ReplayGain = null, // The replay gain data of the song
	string? ExplicitStatus = null, // Returns "explicit", "clean", or ""
	OpenSubsonicWork[]? Works = null, // The list of works associated with the song
	OpenSubsonicMovement[]? Movements = null, // The list of movements associated with the song
	string[]? Groupings = null // The list of groupings associated with the song
)
{
	public override string ToString()
	{
		string returnStr = $"Subsonic Child\n-----------------\nID: {Id}\nTitle: {Title}\nIs Directory: {IsDir}";
		if (Album is not null) returnStr += $"\nAlbum: {Album}";
		if (Artist is not null) returnStr += $"\nArtist: {Artist}";

		return returnStr;
	}
}

public record SubsonicItemGenre(
	string Name
)
{
	public override string ToString()
	{
		return $"Subsonic Genre\n-----------------\nName: {Name}";
	}
}

public record SubsonicArtistID3(
	string Id, string Name,
	string? CoverArt = null, string? ArtistImageUrl = null,
	int AlbumCount = -1, string? Starred = null, 
	// OpenSubsonic properties
	string? MusicBrainzId = null, 
	string? SortName = null, string? Disambiguation = null, string[]? Roles = null
)
{
	public override string ToString()
	{
		return $"Subsonic Artist\n------------------\nName: {Name}";
	}
}

public record SubsonicSongs(
	SubsonicChild[]? Song = null
)
{
	public override string ToString()
	{
		if (Song is null) return "No Subsonic songs in this object!";

		string returnStr = "Subsonic Songs\n--------------------\n";
		foreach (var child in Song)
		{
			returnStr += child.ToString() + "\n\n";
		}
		return returnStr;
	}
}

public record SubsonicUser(
	string Username, bool ScrobblingEnabled,
	bool AdminRole, bool SettingsRole, bool DownloadRole, bool UploadRole,
	bool PlaylistRole, bool CoverArtRole, bool CommentRole, bool PodcastRole,
	bool StreamRole, bool JukeboxRole, bool ShareRole, bool VideoConversionRole,
	int MaxBitRate = -1, string? AvatarLastChanged = null, int[]? Folder = null
)
{
	public override string ToString()
	{
		return $"Subsonic User\n----------------\nUsername: {Username}";
	}
}

public record SubsonicUsers(
	SubsonicUser[] User
)
{
	public override string ToString()
	{
		if (User.Length == 0) return "No users found!";

		string returnStr = "Subsonic Users\n-------------------\n";
		foreach (var user in User)
		{
			returnStr += user.ToString() + "\n";
		}
		return returnStr;
	}
}

// OpenSubsonic only
public record OpenSubsonicContributor(
	string Role, SubsonicArtistID3 Artist,
	string? SubRole = null
)
{
	public override string ToString()
	{
		return $"Subsonic Contributor\n--------------------------\n{Artist}\nRole: {Role}";
	}
}

// OpenSubsonic only
public record OpenSubsonicReplayGain(
	double TrackGain = -1, float AlbumGain = -1, 
	float TrackPeak = -1, float AlbumPeak = -1,
	float BaseGain = -1, float FallbackGain = -1
);

// OpenSubsonic only
public record OpenSubsonicWork(
	string Name, string? MusicBrainzId = null
);

// OpenSubsonic only
public record OpenSubsonicMovement(
	string Name,
	int Number = -1, int Count = -1
);
