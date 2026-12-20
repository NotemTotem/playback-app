
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using PlaybackApp.Models;

namespace PlaybackApp.Services.MediaServer;

/// <summary>
/// All media client classes are to be singletons. They must inherit from this base class and
/// implement its abstract members.
/// </summary>
public abstract class MediaClientSingleton : IMediaClient
{

	/// <summary>
	/// Given a dictionary of parameters and an array of acceptable parameters, ensure that each parameter
	/// is an acceptable parameter.
	/// A 'required parameters' array may also be provided, and the dictionary must contain a mapping
	/// for each required parameter.
	/// </summary>
	/// <param name="parameters">The dictionary in question</param>
	/// <param name="acceptableParameters">Optional, the list of acceptable parameters</param>
	/// <param name="requiredParameters">Optional, a two-dimensional list of parameters. The dictionary's parameters must contain all of the specified parameters in one of these lists</param>
	public static bool VerifyParameters(
		Dictionary<string, string> parameters, string[]? acceptableParameters = null, string[][]? requiredParameters = null
	)
	{
		if (acceptableParameters is not null)
		{
			var lowerAcceptable = acceptableParameters.Select(k => k.ToLower());
			foreach (string key in parameters.Keys)
				if (!lowerAcceptable.Contains(key.ToLower())) return false;
		}
		if (requiredParameters is not null)
		{
			Debug.WriteLine("Checking required parameters!");

			bool match = false;

			var lowerParameters = parameters.Keys.Select(k => k.ToLower());

			foreach (string[] keySet in requiredParameters)
			{
				bool setMatch = true;

				foreach (string key in keySet)
				{
					if (!lowerParameters.Contains(key.ToLower())) 
					{
						setMatch = false;
						break;
					}
				}

				if (setMatch)
				{
					match = true;
					break;
				}
			}

			if (!match) return false;
		}

		return true;
	}



	/// <inheritdoc/>
	public abstract HttpRequestMessage BuildRequest(HttpMethod method, string endpoint, Dictionary<string, string>? queries = null, Dictionary<string, string>? headers = null, string? payload = null);

	/// <inheritdoc/>
	public abstract Task<GenericResponse<T>> SendRequest<T>(HttpMethod method, string endpoint, Dictionary<string, string>? queries = null, Dictionary<string, string>? headers = null, string? payload = null);

	/// <inheritdoc/>
	public abstract Task<bool> SendRequest(HttpMethod method, string endpoint, Dictionary<string, string>? queries = null, Dictionary<string, string>? headers = null, string? payload = null);

	/// <inheritdoc/>
	public abstract void Dispose();


	#region Media Server API Methods

	/// <summary>
	/// Ping the media server to verify connectivity
	/// </summary>
	public abstract Task<GenericResponse<T>> Ping<T>();

	/// <summary>
	/// Gets information about the server
	/// </summary>
	public abstract Task<GenericResponse<T>> GetServerInformation<T>(Dictionary<string, string>? parameters = null);


	#region Users

	/// <summary>
	/// Gets a list of users on the server
	/// </summary>
	public abstract Task<GenericResponse<T>> GetUsers<T>(Dictionary<string, string>? parameters = null);


	/// <summary>
	/// Gets a user on the media server
	/// </summary>
	public abstract Task<GenericResponse<T>> GetUser<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Creates a user on the media server
	/// </summary>
	public abstract Task<GenericResponse<T>> CreateUser<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Updates a user on the media server
	/// </summary>
	public abstract Task<GenericResponse<T>> UpdateUser<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Deletes a user on the media server
	/// </summary>
	public abstract Task<GenericResponse<T>> DeleteUser<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Changes a user's password on the media server
	/// </summary>
	public abstract Task<GenericResponse<T>> ChangeUserPassword<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Get a user's profile image
	/// </summary>
	public abstract Task<GenericResponse<Bitmap?>> GetUserAvatar(Dictionary<string, string>? parameters = null);

	#endregion


	#region Audio

	/// <summary>
	/// Get the audio source from the media server
	/// </summary>
	public abstract Task<GenericResponse<AudioSource?>> GetAudioSource(Dictionary<string, string>? parameters = null);

	#endregion


	#region Items

	/// <summary>
	/// Rate an item on the media server
	/// </summary>
	public abstract Task<GenericResponse<T>> RateItem<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Unrate an item on the media server
	/// </summary>
	public abstract Task<GenericResponse<T>> UnrateItem<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Favourite an item on the media server
	/// </summary>
	public abstract Task<GenericResponse<T>> FavouriteItem<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Unfavourite an item on the media server
	/// </summary>
	public abstract Task<GenericResponse<T>> UnfavouriteItem<T>(Dictionary<string, string>? parameters = null);

	
	/// <summary>
	/// Search the media server for items
	/// </summary>
	public abstract Task<GenericResponse<T>> Search<T>(Dictionary<string, string>? parameters = null);

	#region Songs

	/// <summary>
	/// Get a song from a user's library
	/// </summary>
	public abstract Task<GenericResponse<T>> GetSong<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Update a song from a user's library
	/// </summary>
	public abstract Task<GenericResponse<T>> UpdateSong<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Download a song from a user's library
	/// </summary>
	public abstract Task<GenericResponse<T>> DownloadSong<T>(Dictionary<string, string>? parameters = null);


	/// <summary>
	/// Gets a list of songs, potentially with filters
	/// </summary>
	public abstract Task<GenericResponse<T>> GetSongs<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Get sonically-similar songs from a user's library
	/// </summary>
	public abstract Task<GenericResponse<T>> GetSimilarSongs<T>(Dictionary<string, string>? parameters = null);


	/// <summary>
	/// Get lyrics for a song
	/// </summary>
	public abstract Task<GenericResponse<T>> GetLyrics<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Get the image for a song
	/// </summary>
	public abstract Task<GenericResponse<Bitmap?>> GetSongImage(Dictionary<string, string>? parameters = null);

	#endregion

	#region Playlists

	/// <summary>
	/// Get a playlist
	/// </summary>
	public abstract Task<GenericResponse<T>> GetPlaylist<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Create a playlist
	/// </summary>
	public abstract Task<GenericResponse<T>> CreatePlaylist<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Update a playlist
	/// </summary>
	public abstract Task<GenericResponse<T>> UpdatePlaylist<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Add items to a playlist
	/// </summary>
	public abstract Task<GenericResponse<T>> AddPlaylistItems<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Remove items from a playlist
	/// </summary>
	public abstract Task<GenericResponse<T>> RemovePlaylistItems<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Rearrange the items in a playlist
	/// </summary>
	public abstract Task<GenericResponse<T>> MovePlaylistItems<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Delete a playlist
	/// </summary>
	public abstract Task<GenericResponse<T>> DeletePlaylist<T>(Dictionary<string, string>? parameters = null);

	#endregion

	#region Albums

	/// <summary>
	/// Get an album from a user's library
	/// </summary>
	public abstract Task<GenericResponse<T>> GetAlbum<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Update an album in a user's library
	/// </summary>
	public abstract Task<GenericResponse<T>> UpdateAlbum<T>(Dictionary<string, string>? parameters = null);


	/// <summary>
	/// Gets a list of albums, potentially with filters
	/// </summary>
	public abstract Task<GenericResponse<T>> GetAlbums<T>(Dictionary<string, string>? parameters = null);


	/// <summary>
	/// Get the cover for an album
	/// </summary>
	public abstract Task<GenericResponse<Bitmap?>> GetAlbumImage(Dictionary<string, string>? parameters = null);

	#endregion

	#region Artists

	/// <summary>
	/// Get an artist from a user's library
	/// </summary>
	public abstract Task<GenericResponse<T>> GetArtist<T>(Dictionary<string, string>? parameters = null);

	/// <summary>
	/// Update an artist in a user's library
	/// </summary>
	public abstract Task<GenericResponse<T>> UpdateArtist<T>(Dictionary<string, string>? parameters = null);

	
	/// <summary>
	/// Gets a list of artists, potentially with filters
	/// </summary>
	public abstract Task<GenericResponse<T>> GetArtists<T>(Dictionary<string, string>? parameters = null);

	
	/// <summary>
	/// Get the artist image
	/// </summary>
	public abstract Task<GenericResponse<Bitmap?>> GetArtistImage(Dictionary<string, string>? parameters = null);

	#endregion

	#region Genres

	/// <summary>
	/// Get a list of all genres
	/// </summary>
	public abstract Task<GenericResponse<T>> GetGenres<T>(Dictionary<string, string>? parameters = null);

	#endregion

	#endregion


	#endregion

}
