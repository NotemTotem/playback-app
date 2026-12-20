
using System.Security.Cryptography;
using System.Text.Json.Serialization;

public record class SubsonicRoot<T>(
	[property: JsonPropertyName("subsonic-response")] T SubsonicResponse
);

public record class SubsonicResponse(
	string Status,
	string Version,
	string Type,
	string ServerVersion,
	bool OpenSubsonic
);

public record class SubsonicResponse_RandomSongs(
	string Status, string Version, string Type, string ServerVersion, bool OpenSubsonic,
	RandomSongs RandomSongs
) : SubsonicResponse(Status, Version, Type, ServerVersion, OpenSubsonic);

public record class RandomSongs(
	[property: JsonPropertyName("song")] List<Song> Songs
);

public record class Song(
	string? Id,
	string? Parent,
	string? Title,
	string? Album,
	string? Artist,
	int? Year,
	string? Genre,
	int? Duration
);
