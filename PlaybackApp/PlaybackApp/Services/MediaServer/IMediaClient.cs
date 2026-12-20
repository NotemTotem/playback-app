
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using PlaybackApp.Models;

namespace PlaybackApp.Services.MediaServer;

/// <summary>
/// This interface is used for client implementations of a media server, like OpenSubsonic or Jellyfin.
/// Any client interfacing with any such media server should inherit from this interface and must
/// implement its methods.
/// This inherits from IDisposable to handle the HTTP client when finished
/// </summary>
public interface IMediaClient : IDisposable
{
	
	/// <summary>
	/// Build a HttpRequestMessage using the given parameters.
	/// </summary>
	/// <param name="method">The HttpMethod (e.g. GET, POST)</param>
	/// <param name="endpoint">The endpoint for the request</param>
	/// <param name="queries">Any queries to be appended to the endpoint</param>
	/// <param name="headers">Any headers to be appended to the request</param>
	/// <param name="payload">The payload to be appended to the request</param>
	/// <returns>The constructed HttpRequestMessage</returns>
	public HttpRequestMessage BuildRequest(
		HttpMethod method, string endpoint, 
		Dictionary<string, string>? queries = null, Dictionary<string, string>? headers = null, string? payload = null
	);
	
	/// <summary>
	/// Send a HttpRequestMessage using the given parameters and deserialise the HttpResponseMessage
	/// into a GenericResponse object.
	/// </summary>
	/// <typeparam name="T">The type to deserialise the payload into</typeparam>
	/// <param name="method">The HttpMethod (e.g. GET, POST)</param>
	/// <param name="endpoint">The endpoint for the request</param>
	/// <param name="queries">Any queries to be appended to the endpoint</param>
	/// <param name="headers">Any headers to be appended to the request</param>
	/// <param name="payload">The payload to be appended to the request</param>
	/// <returns>A GenericResponse instance containing the deserialised payload</returns>
	public Task<GenericResponse<T>> SendRequest<T>(
		HttpMethod method, string endpoint,
		Dictionary<string, string>? queries = null, Dictionary<string, string>? headers = null, string? payload = null
	);
	/// <summary>
	/// Send a HttpRequestMessage using the given parameters.
	/// </summary>
	/// <returns>True if the request was successfully sent and a success response was received, false otherwise</returns>
	public Task<bool> SendRequest(
		HttpMethod method, string endpoint,
		Dictionary<string, string>? queries = null, Dictionary<string, string>? headers = null, string? payload = null
	);



	#region Media Server API Methods

	/// <summary>
	/// Ping the media server to verify connectivity
	/// </summary>
	public Task<GenericResponse<T>> Ping<T>();

	/// <summary>
	/// Gets information about the server
	/// </summary>
	public Task<GenericResponse<T>> GetServerInformation<T>(Dictionary<string, string>? parameters = null);


	#region Users

	/// <summary>
	/// Gets a list of users on the server
	/// </summary>
	public Task<GenericResponse<T>> GetUsers<T>(Dictionary<string, string>? parameters = null);


	/// <summary>
	/// Gets a user on the media server
	/// </summary>
	public Task<GenericResponse<T>> GetUser<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Creates a user on the media server
	/// </summary>
	public Task<GenericResponse<T>> CreateUser<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Updates a user on the media server
	/// </summary>
	public Task<GenericResponse<T>> UpdateUser<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Deletes a user on the media server
	/// </summary>
	public Task<GenericResponse<T>> DeleteUser<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Changes a user's password on the media server
	/// </summary>
	public Task<GenericResponse<T>> ChangeUserPassword<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Get a user's profile image
	/// </summary>
	public Task<GenericResponse<Bitmap?>> GetUserAvatar(Dictionary<string, string>? parameters = null);

	#endregion


	#region Audio

	/// <summary>
	/// Get the audio source from the media server
	/// </summary>
	public Task<GenericResponse<AudioSource?>> GetAudioSource(Dictionary<string, string>? parameters = null);

	#endregion


	#region Items

	/// <summary>
	/// Rate an item on the media server
	/// </summary>
	public Task<GenericResponse<T>> RateItem<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Unrate an item on the media server
	/// </summary>
	public Task<GenericResponse<T>> UnrateItem<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Favourite an item on the media server
	/// </summary>
	public Task<GenericResponse<T>> FavouriteItem<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Unfavourite an item on the media server
	/// </summary>
	public Task<GenericResponse<T>> UnfavouriteItem<T>(Dictionary<string, string>? parameters = null);

	
	/// <summary>
	/// Search the media server for items
	/// </summary>
	public Task<GenericResponse<T>> Search<T>(Dictionary<string, string>? parameters = null);

	#region Songs

	/// <summary>
	/// Get a song from a user's library
	/// </summary>
	public Task<GenericResponse<T>> GetSong<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Update a song from a user's library
	/// </summary>
	public Task<GenericResponse<T>> UpdateSong<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Download a song from a user's library
	/// </summary>
	public Task<GenericResponse<T>> DownloadSong<T>(Dictionary<string, string>? parameters = null);


	/// <summary>
	/// Gets a list of songs, potentially with filters
	/// </summary>
	public Task<GenericResponse<T>> GetSongs<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Get sonically-similar songs from a user's library
	/// </summary>
	public Task<GenericResponse<T>> GetSimilarSongs<T>(Dictionary<string, string>? parameters = null);


	/// <summary>
	/// Get lyrics for a song
	/// </summary>
	public Task<GenericResponse<T>> GetLyrics<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Get the image for a song
	/// </summary>
	public Task<GenericResponse<Bitmap?>> GetSongImage(Dictionary<string, string>? parameters = null);

	#endregion

	#region Playlists

	/// <summary>
	/// Get a playlist
	/// </summary>
	public Task<GenericResponse<T>> GetPlaylist<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Create a playlist
	/// </summary>
	public Task<GenericResponse<T>> CreatePlaylist<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Update a playlist
	/// </summary>
	public Task<GenericResponse<T>> UpdatePlaylist<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Add items to a playlist
	/// </summary>
	public Task<GenericResponse<T>> AddPlaylistItems<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Remove items from a playlist
	/// </summary>
	public Task<GenericResponse<T>> RemovePlaylistItems<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Rearrange the items in a playlist
	/// </summary>
	public Task<GenericResponse<T>> MovePlaylistItems<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Delete a playlist
	/// </summary>
	public Task<GenericResponse<T>> DeletePlaylist<T>(Dictionary<string, string>? parameters = null);

	#endregion

	#region Albums

	/// <summary>
	/// Get an album from a user's library
	/// </summary>
	public Task<GenericResponse<T>> GetAlbum<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Update an album in a user's library
	/// </summary>
	public Task<GenericResponse<T>> UpdateAlbum<T>(Dictionary<string, string>? parameters = null);


	/// <summary>
	/// Gets a list of albums, potentially with filters
	/// </summary>
	public Task<GenericResponse<T>> GetAlbums<T>(Dictionary<string, string>? parameters = null);


	/// <summary>
	/// Get the cover for an album
	/// </summary>
	public Task<GenericResponse<Bitmap?>> GetAlbumImage(Dictionary<string, string>? parameters = null);

	#endregion

	#region Artists

	/// <summary>
	/// Get an artist from a user's library
	/// </summary>
	public Task<GenericResponse<T>> GetArtist<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Update an artist in a user's library
	/// </summary>
	public Task<GenericResponse<T>> UpdateArtist<T>(Dictionary<string, string>? parameters = null);

	
	/// <summary>
	/// Gets a list of artists, potentially with filters
	/// </summary>
	public Task<GenericResponse<T>> GetArtists<T>(Dictionary<string, string>? parameters = null);

	
	/// <summary>
	/// Get the artist image
	/// </summary>
	public Task<GenericResponse<Bitmap?>> GetArtistImage(Dictionary<string, string>? parameters = null);

	#endregion

	#region Genres

	/// <summary>
	/// Get a list of all genres
	/// </summary>
	public Task<GenericResponse<T>> GetGenres<T>(Dictionary<string, string>? parameters = null);

	#endregion

	#endregion


	#endregion

}
