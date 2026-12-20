
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace VarietyAudioPlayerSample.Services.ServerClients;

/*

Example JSON Output:

{
  "subsonic-response": {
    "status": "ok",
    "version": "1.16.1",
    "type": "navidrome",
    "serverVersion": "0.65.0 (b2debbb3)",
    "openSubsonic": true
  }
}

*/

public record class SubsonicRoot(
	[property: JsonPropertyName("subsonic-response")] SubsonicResponse SubsonicResponse
) : IResponse;

public record class SubsonicResponse(
	// Necessary in all Subsonic responses from the Subsonic API
	string Status,
	string Version,
	// From the OpenSubsonic API
	string? Type = null,
	string? ServerVersion = null,
	bool? OpenSubsonic = false,
	// From Navidrome
	Navi_RandomSongs? Navi_RandomSongs = null
) : IResponse;

public record class Navi_RandomSongs(
	[property: JsonPropertyName("song")] List<Navi_Song> Songs
) : IResponse;
public record class Navi_Song(
	string? Id,
	string? Parent,
	string? Title,
	string? Album,
	string? Artist,
	int? Year,
	string? Genre,
	int? Duration
) : IResponse;
