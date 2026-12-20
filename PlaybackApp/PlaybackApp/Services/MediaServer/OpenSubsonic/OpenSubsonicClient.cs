
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using PlaybackApp.Models;

namespace PlaybackApp.Services.MediaServer.OpenSubsonic;

public class OpenSubsonicClient : MediaClientSingleton
{
	
	// This is how the singleton is defined.
	// We use a System.Lazy object for lazy evaluation, i.e. the actual value of this object
	// will only be evaluated when called (with _instance.Value)
	private static Lazy<OpenSubsonicClient>? _instance;
	// To access the actual singleton client instance, use IMediaClient.Instance
	public static OpenSubsonicClient? Instance => _instance?.Value;

	private readonly HttpClient _httpClient;
	private readonly bool _clientConfigured = false;
	/// <returns>If the client has been successfully configured</returns>
	public bool IsConfigured() => _clientConfigured;

	private readonly string _serverAddress;
	private readonly string _clientName;
	private readonly string _version;
	private readonly string _username;
	private readonly string _password;


	/// <summary>
	/// Configure the details that a media server needs for configuration.
	/// This method also checks if the provided details are valid, i.e. if they do at least allow for
	/// connection and authentication.
	/// This must be called prior to retrieving the instance.
	/// </summary>
	/// <param name="serverAddress">The IP address and port of the server, e.g. 192.168.x.x:4533</param>
	/// <param name="clientName">The name to be given to the client interfacing with the server</param>
	/// <param name="version">The version of the media server's API to use</param>
	/// <param name="parameters">Additional parameters for authentication</param>
	/// <returns>
	/// A 200 StatusCode response if the configuration was successful and the details were valid.
	/// TODO
	/// </returns>
	public static async Task<GenericResponse<bool>> Configure(string serverAddress, string clientName, string version, Dictionary<string, string> parameters)
	{
		if (string.IsNullOrWhiteSpace(serverAddress)
			|| string.IsNullOrWhiteSpace(clientName)
			|| string.IsNullOrWhiteSpace(version)
		)
			return new GenericResponse<bool>(440, customMessage: "Please ensure a server address, clientName, and version have been provided and are well-formed");
		
		// Ensure all provided parameters are acceptable and all required parameters are present
		string[][] requiredParameters = [ [ "username", "password" ] ];
		if (!VerifyParameters(parameters, requiredParameters: requiredParameters))
			return new GenericResponse<bool>(440, customMessage: "Please ensure a username and password have been provided and are well-formed");
		
		string username = parameters["username"];
		string password = parameters["password"];
		if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
			return new GenericResponse<bool>(440, customMessage: "Please ensure a username and password have been provided and are well-formed");
		
		// Verify server connection and authentication
		GenericResponse<bool> verificationResponse = await VerifyConnection(serverAddress, clientName, version, username, password);
		if (!verificationResponse.IsSuccess)
			return verificationResponse;
		
		// Assign a value to the instance
		_instance = new(
			() => new OpenSubsonicClient(serverAddress, clientName, version, username, password)
		);

		return new GenericResponse<bool>(200);
	}


	private OpenSubsonicClient(string serverAddress, string clientName, string version, string username, string password)
	{
		// Trim any '/' at the end
		_serverAddress = serverAddress.TrimEnd('/');
		_clientName = clientName;
		_version = version;
		_username = username;
		_password = password;

		_httpClient = new HttpClient();

		_clientConfigured = true;
	}



	/// <summary>
	/// Build a HttpRequestMessage using the given parameters.
	/// </summary>
	/// <param name="method">The HttpMethod (e.g. GET, POST)</param>
	/// <param name="endpoint">The endpoint for the request</param>
	/// <param name="queries">Any queries to be appended to the endpoint</param>
	/// <param name="headers">Any headers to be appended to the request. Not used for OpenSubsonic</param>
	/// <param name="payload">The payload to be appended to the request. Not used for OpenSubsonic</param>
	/// <returns>The constructed HttpRequestMessage</returns>
	public override HttpRequestMessage BuildRequest(HttpMethod method, string endpoint, Dictionary<string, string>? queries = null, Dictionary<string, string>? headers = null, string? payload = null)
	{
		
		string url = $"{_serverAddress}/{endpoint}";

		// Add authentication parameters
		if (_clientConfigured)
		{
			var salt = GetSalt();
			var token = GetPasswordToken(salt);

			url = $"u={_username}&t={token}&s={salt}&v={_version}&c={_clientName}&f=json";
		}

		// Add query parameters
		if (queries is not null && queries.Count > 0)
		{
			url += '?' + string.Join('&',
				   queries.Select(q =>
				   		$"{Uri.EscapeDataString(q.Key)}={Uri.EscapeDataString(q.Value)}"
				   )
			);
		}

		// Base message
		HttpRequestMessage requestMsg = new(method, url);

		return requestMsg;
	}

	/// <inheritdoc/>
	public override async Task<GenericResponse<T>> SendRequest<T>(HttpMethod method, string endpoint, Dictionary<string, string>? queries = null, Dictionary<string, string>? headers = null, string? payload = null)
	{
		try
		{
			HttpRequestMessage requestMsg = BuildRequest(method, endpoint, queries, headers, payload);

			HttpResponseMessage responseMsg = await _httpClient.SendAsync(requestMsg);

			if (responseMsg.IsSuccessStatusCode)
			{
				T? result = await responseMsg.Content.ReadFromJsonAsync<T>();
				return new GenericResponse<T>(200, payload: result);
			}
			else
			{
				return new GenericResponse<T>((int) responseMsg.StatusCode, false, $"Tried to send request: {requestMsg}\n\t{responseMsg.Content.ToString() ?? "Request failed"}");
			}
		}
		catch (HttpRequestException e)
		{
			if (e.StatusCode is not null)
				return new GenericResponse<T>((int) e.StatusCode, false, $"Tried to send request: {_serverAddress + endpoint}\n\t{e.Message ?? "Request failed"}");
			else
				return new GenericResponse<T>(400, false, $"Tried to send request: {_serverAddress + endpoint}\n\t{e.Message ?? "Request failed"}");
		}
		catch (Exception e)
		{
			return new GenericResponse<T>(400, false, $"Tried to send request: {_serverAddress + endpoint}\n\t{e.Message ?? "Request failed"}");
		}
	}
	/// <inheritdoc/>
	public override async Task<bool> SendRequest(HttpMethod method, string endpoint, Dictionary<string, string>? queries = null, Dictionary<string, string>? headers = null, string? payload = null)
	{
		try
		{
			HttpRequestMessage requestMsg = BuildRequest(method, endpoint, queries, headers, payload);

			HttpResponseMessage responseMsg = await _httpClient.SendAsync(requestMsg);

			if (responseMsg.IsSuccessStatusCode)
			{
				return true;
			}
			else
			{
				return false;
			}
		}
		catch (HttpRequestException e)
		{
			if (e.StatusCode is not null)
				return false;
			else
				return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	/// <inheritdoc/>
	public override void Dispose()
	{
		_httpClient.Dispose();
	}



	/// <summary>
	/// For each REST call to the Subsonic API, if we are to use token-based authentication (MD5),
	/// we must generate a salt of at least 6 bytes, converted to a string.
	/// This is used for authentication with username and password.
	/// </summary>
	private static string GetSalt() => Convert.ToHexString(RandomNumberGenerator.GetBytes(6)).ToLower();

	/// <summary>
	/// Get the MD5-hashed token for authentication.
	/// This is used for authentication with username and password.
	/// </summary>
	/// <param name="password">The password to use.</param>
	/// <param name="salt">The salt to use.</param>
	/// <returns>The MD5-hashed token, as a string.</returns>
	private static string GetPasswordToken(string password, string salt)
	{
		// Create an instance of the MD5 hashing algorithm
		using var md5 = MD5.Create();
		// Hash the password and salt
		var hash = md5.ComputeHash(Encoding.UTF8.GetBytes(password + salt));
		return Convert.ToHexString(hash).ToLower();
	}
	/// <summary>
	/// Get the MD5-hashed token for authentication.
	/// This is used for authentication with username and password.
	/// </summary>
	/// <param name="salt">The salt to use.</param>
	/// <returns>The MD5-hashed token, as a string.</returns>
	private string GetPasswordToken(string salt)
	{
		return GetPasswordToken(_password, salt);
	}


	#region OpenSubsonic API Methods

	/// <summary>
	/// Verifies connection and authentication to an OpenSubsonic server
	/// </summary>
	private static async Task<GenericResponse<bool>> VerifyConnection(
		string serverAddress, string clientName, string version,
		string username, string password
	)
	{
		try
		{
			// Use a temporary HTTP client
			using var httpClient = new HttpClient();

			// Construct the URL with the appropriate authentication credentials
			var salt = GetSalt();
			var token = GetPasswordToken(password, salt);
			string query = $"u={username}&t={token}&s={salt}&v={version}&c={clientName}&f=json";
			var url = $"{serverAddress}/rest/ping.view?{query}";

			HttpRequestMessage requestMsg = new(HttpMethod.Get, url);

			HttpResponseMessage responseMsg = await httpClient.SendAsync(requestMsg);
			if (responseMsg.IsSuccessStatusCode)
			{
				return new GenericResponse<bool>(200, true);
			}
			else
			{
				return new GenericResponse<bool>((int) responseMsg.StatusCode, false, $"Tried to verify connection:\n\t{responseMsg.Content.ToString() ?? "Verification failed"}");
			}
		}
		catch (HttpRequestException e)
		{
			if (e.StatusCode is not null)
				return new GenericResponse<bool>((int) e.StatusCode, false, $"Tried to verify connection:\n\t{e.Message ?? "Verification failed"}");
			else
				return new GenericResponse<bool>(400, false, $"Tried to verify connection:\n\t{e.Message ?? "Verification failed"}");
		}
		catch (Exception e)
		{
			return new GenericResponse<bool>(400, false, $"Tried to verify connection:\n\t{e.Message ?? "Verification failed"}");
		}
	}

	public override async Task<GenericResponse<T>> Ping<T>()
	{
		return await SendRequest<T>(
			HttpMethod.Get, "/rest/ping.view"
		);
	}

	public override Task<GenericResponse<T>> GetServerInformation<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}


	#region Users

	public override Task<GenericResponse<T>> GetUsers<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}


	public override Task<GenericResponse<T>> GetUser<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> CreateUser<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> UpdateUser<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> DeleteUser<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> ChangeUserPassword<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<Bitmap?>> GetUserAvatar(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	#endregion


	#region Audio

	public override Task<GenericResponse<AudioSource?>> GetAudioSource(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	#endregion


	#region Items

	public override Task<GenericResponse<T>> RateItem<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> UnrateItem<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> FavouriteItem<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> UnfavouriteItem<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}


	public override Task<GenericResponse<T>> Search<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	#region Songs

	public override Task<GenericResponse<T>> GetSong<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> UpdateSong<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> DownloadSong<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}


	public override Task<GenericResponse<T>> GetSongs<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> GetSimilarSongs<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}


	public override Task<GenericResponse<T>> GetLyrics<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<Bitmap?>> GetSongImage(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	#endregion

	#region Playlists

	public override Task<GenericResponse<T>> GetPlaylist<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> CreatePlaylist<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> UpdatePlaylist<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> AddPlaylistItems<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> RemovePlaylistItems<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> MovePlaylistItems<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> DeletePlaylist<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	#endregion

	#region Albums

	public override Task<GenericResponse<T>> GetAlbum<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> UpdateAlbum<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> GetAlbums<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}


	public override Task<GenericResponse<Bitmap?>> GetAlbumImage(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	#endregion

	#region Artists

	public override Task<GenericResponse<T>> GetArtist<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> UpdateArtist<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	public override Task<GenericResponse<T>> GetArtists<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}


	public override Task<GenericResponse<Bitmap?>> GetArtistImage(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	#endregion

	#region Genres

	public override Task<GenericResponse<T>> GetGenres<T>(Dictionary<string, string>? parameters = null)
	{
		throw new NotImplementedException();
	}

	#endregion

	#endregion


	#endregion

}
