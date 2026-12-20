
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using PlaybackApp.Models;

namespace PlaybackApp.Services.MediaServer.Jellyfin;

public class JellyfinClient : MediaClientSingleton
{
	
	// This is how the singleton is defined.
	// We use a System.Lazy object for lazy evaluation, i.e. the actual value of this object
	// will only be evaluated when called (with _instance.Value)
	private static Lazy<JellyfinClient>? _instance;
	// To access the actual singleton client instance, use IMediaClient.Instance
	public static JellyfinClient? Instance => _instance?.Value;

	private readonly HttpClient _httpClient;
	private readonly bool _clientConfigured = false;
	/// <returns>If the client has been successfully configured</returns>
	public bool IsConfigured() => _clientConfigured;

	private readonly string _serverAddress;
	private readonly string _clientName;
	private readonly string _version;
	private readonly string _deviceId;
	private readonly string _deviceName;
	private readonly string _token;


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
		string[][] requiredParameters = [ [ "username", "password", "deviceId", "deviceName" ] ];
		if (!VerifyParameters(parameters, requiredParameters: requiredParameters))
		{
			return new GenericResponse<bool>(440, customMessage: "Please ensure a username, password, device ID, and device name have been provided and are well-formed");
		}
		
		string username = parameters["username"];
		string password = parameters["password"];
		string deviceId = parameters["deviceId"];
		string deviceName = parameters["deviceName"];
		if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password)
			|| string.IsNullOrWhiteSpace(deviceId) || string.IsNullOrWhiteSpace(deviceName)
		)
		{
			return new GenericResponse<bool>(440, customMessage: "Please ensure a username, password, device ID, and device name have been provided and are well-formed");
		}
		
		// Verify server connection and authentication
		GenericResponse<JF_AuthenticationResult> verificationResponse = await VerifyConnection(serverAddress, clientName, version, deviceId, deviceName, username, password);
		if (!verificationResponse.IsSuccess || verificationResponse.Payload?.AccessToken is null)
			return new GenericResponse<bool>(verificationResponse.Code, false, verificationResponse.Message);
		
		// Assign a value to the instance
		_instance = new(
			() => new JellyfinClient(serverAddress, clientName, version, deviceId, deviceName, verificationResponse.Payload?.AccessToken!)
		);

		return new GenericResponse<bool>(200);
	}


	private JellyfinClient(string serverAddress, string clientName, string version, string deviceId, string deviceName, string token)
	{
		// Trim any '/' at the end
		_serverAddress = serverAddress.TrimEnd('/');
		_clientName = clientName;
		_version = version;
		_deviceId = deviceId;
		_deviceName = deviceName;
		_token = token;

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

		// Add headers
		if (headers is not null)
		{
			foreach (KeyValuePair<string, string> header in headers)
			{
				requestMsg.Headers.Add(header.Key, header.Value);
			}
		}
		// Authentication header
		if (_clientConfigured)
		{
			requestMsg.Headers.Add(
				"Authorizaton",
				$"MediaBrowser Token=\"{_token}\", Client=\"{_clientName}\", Version=\"{_version}\", DeviceId=\"{_deviceId}\", Device=\"{_deviceName}\""
			);
		}

		// JSON payload
		if (!string.IsNullOrWhiteSpace(payload))
		{
			requestMsg.Content = new StringContent(
				payload, Encoding.UTF8, "application/json"
			);
		}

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


	#region Jellyfin API Methods

	/// <summary>
	/// Verifies connection and authentication, returning an authentication token if successful
	/// </summary>
	private static async Task<GenericResponse<JF_AuthenticationResult>> VerifyConnection(
		string serverAddress, string clientName, string version, string deviceId, string deviceName,
		string username, string password
	)
	{
		try
		{
			// Use a temporary HTTP client
			using var httpClient = new HttpClient();

			// Construct the request
			HttpRequestMessage requestMsg = new(
				HttpMethod.Post, serverAddress + "/Users/AuthenticateByName"
			);
			requestMsg.Headers.Add(
				"Authorization",
				$"MediaBrowser Client=\"{clientName}\", Version=\"{version}\", DeviceId=\"{deviceId}\", Device=\"{deviceName}\""
			);
			requestMsg.Content = new StringContent(
				JsonSerializer.Serialize(new
				{
					Username = username,
					Pw = password
				}),
				Encoding.UTF8, "application/json"
			);

			HttpResponseMessage responseMsg = await httpClient.SendAsync(requestMsg);
			if (responseMsg.IsSuccessStatusCode)
			{
				JF_AuthenticationResult? authResult = await responseMsg.Content.ReadFromJsonAsync<JF_AuthenticationResult>();
				return new GenericResponse<JF_AuthenticationResult>(200, true, payload: authResult);
			}
			else
			{
				return new GenericResponse<JF_AuthenticationResult>((int) responseMsg.StatusCode, false, $"Tried to verify connection:\n\t{responseMsg.Content.ToString() ?? "Verification failed"}");
			}

		}
		catch (HttpRequestException e)
		{
			if (e.StatusCode is not null)
				return new GenericResponse<JF_AuthenticationResult>((int) e.StatusCode, false, $"Tried to verify connection:\n\t{e.Message ?? "Verification failed"}");
			else
				return new GenericResponse<JF_AuthenticationResult>(400, false, $"Tried to verify connection:\n\t{e.Message ?? "Verification failed"}");
		}
		catch (Exception e)
		{
			return new GenericResponse<JF_AuthenticationResult>(400, false, $"Tried to verify connection:\n\t{e.Message ?? "Verification failed"}");
		}
	}

	public override async Task<GenericResponse<T>> Ping<T>()
	{
		return await SendRequest<T>(
			HttpMethod.Get, "/System/Ping"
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
