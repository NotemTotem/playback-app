
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace APIPlaybackSample.Services;

public class JellyfinClient : IMediaServerClient, IDisposable
{

	// This should be a singleton class
	// Access the instance using JellyfinClient.Instance
	// The static instance will only be created when it is first called
	private static Lazy<JellyfinClient> _instance;
	public static JellyfinClient Instance => _instance.Value;

	// The client used to interface with Jellyfin
	private readonly HttpClient _httpClient;
	private bool clientConfigured = false;
	private readonly string _clientName;
	private readonly string _version;
	// The server URL
	private readonly string _baseUrl;

	// User credentials
	private readonly string? _token;
	private readonly string? _deviceId;
	private readonly string? _deviceName;

	public static async Task<bool> Configure(string serverUrl, string clientName, string version, string deviceId, string deviceName, string username, string password)
	{
		if (
			string.IsNullOrWhiteSpace(serverUrl)
			|| string.IsNullOrWhiteSpace(clientName)
			|| string.IsNullOrWhiteSpace(version)
			|| string.IsNullOrWhiteSpace(deviceId)
			|| string.IsNullOrWhiteSpace(deviceName)
			|| string.IsNullOrWhiteSpace(username)
			|| string.IsNullOrWhiteSpace(password)
		)
			throw new ArgumentNullException("Please enter valid server configuration details.");
		
		Debug.WriteLine("DbgPrt: Configure");
		
		AuthenticationResult? authResult = await GetAuthToken(
			serverUrl,
			clientName, version, deviceId, deviceName,
			username, password
		);
		if (authResult is null || authResult.AccessToken is null)
		{
			Debug.WriteLine($"DbgPrt: AuthResult failed | {authResult}");
			return false;
		}	
		
		Debug.WriteLine("DbgPrt: Result");
		
		string token = authResult.AccessToken;

		Debug.WriteLine("DbgPrt: Instance made");
		
		// Assign a value to the instance
		_instance = new(
			() => new JellyfinClient(serverUrl, clientName, version, deviceId, deviceName, token)
		);

		return true;
	}
	public static async Task<bool> Configure(string serverUrl, string clientName, string version, string deviceId, string deviceName, string secret)
	{
		if (
			string.IsNullOrWhiteSpace(serverUrl)
			|| string.IsNullOrWhiteSpace(clientName)
			|| string.IsNullOrWhiteSpace(version)
			|| string.IsNullOrWhiteSpace(deviceId)
			|| string.IsNullOrWhiteSpace(deviceName)
			|| string.IsNullOrWhiteSpace(secret)
		)
			throw new ArgumentNullException("Please enter valid server configuration details.");
		
		AuthenticationResult? authResult = await GetAuthToken(
			serverUrl,
			clientName, version, deviceId, deviceName,
			secret
		);
		if (authResult is null || authResult.AccessToken is null)
			return false;
		
		string token = authResult.AccessToken;
		
		// Assign a value to the instance
		_instance = new(
			() => new JellyfinClient(serverUrl, clientName, version, deviceId, deviceName, token)
		);

		return true;
	}

	private JellyfinClient(string serverUrl, string clientName, string version, string deviceId, string deviceName, string token)
	{
		_baseUrl = serverUrl.TrimEnd('/');
		_clientName = clientName;
		_version = version;
		_deviceId = deviceId;
		_deviceName = deviceName;
		_token = token;

		_httpClient = new HttpClient();

		clientConfigured = true;
	}

	private HttpRequestMessage BuildRequest(HttpMethod method, string endpoint, Dictionary<string, string>? queries = null, Dictionary<string, string>? headers = null, string? payload = null)
	{
		if (!clientConfigured)
			throw new InvalidOperationException("Ensure the client has been successfully configured before sending any requests to the server.");
		
		string url = _baseUrl + endpoint;

		// Add query parameters
		if (queries is not null && queries.Count > 0)
		{
			url += "?" + string.Join("&",
					queries.Select(q =>
						$"{Uri.EscapeDataString(q.Key)}={Uri.EscapeDataString(q.Value)}"));
		}
		
		// Base message
		var request = new HttpRequestMessage(
			method,
			url
		);

		// Add headers
		if (headers is not null)
		{
			foreach (KeyValuePair<string, string> entry in headers)
			{
				request.Headers.Add(
					entry.Key, entry.Value
				);
			}
		}

		// Authentication header
		if (
			!string.IsNullOrWhiteSpace(_token)
			&& !string.IsNullOrWhiteSpace(_clientName)
			&& !string.IsNullOrWhiteSpace(_version)
			&& !string.IsNullOrWhiteSpace(_deviceId)
			&& !string.IsNullOrWhiteSpace(_deviceName)
		)
		{
			request.Headers.Add(
				"Authorization",
				$"MediaBrowser Token=\"{_token}\", Client=\"{_clientName}\", Version=\"{_version}\", DeviceId=\"{_deviceId}\", Device=\"{_deviceName}\""
			);
		}
		else
			throw new InvalidOperationException("Ensure the client has been successfully configured before sending any requests to the server.");

		// JSON payload
		if (!string.IsNullOrWhiteSpace(payload))
		{
			request.Content = new StringContent(
				payload, Encoding.UTF8, "application/json"
			);
		}

		return request;
	}

	private async Task<T?> SendRequest<T>(HttpMethod method, string endpoint, Dictionary<string, string>? queries = null, Dictionary<string, string>? headers = null, string? payload = null)
	{
		try
		{

			HttpRequestMessage request = BuildRequest(method, endpoint, queries, headers, payload);
			HttpResponseMessage response = await _httpClient.SendAsync(request);

			if (response.IsSuccessStatusCode)
			{
				T? result = await response.Content.ReadFromJsonAsync<T>();
				return result;
			}
			else
			{
				// TODO
				Debug.WriteLine($"ERROR!\n{response}");
			}
		}
		catch (Exception e)
		{
			// TODO
			Console.WriteLine($"SendRequest failed: {e}");
		}

		return default;
	}

	public void Dispose()
	{
		// Dispose of the HTTP client
		_httpClient.Dispose();
	}

	#region Jellyfin API Methods
	
	#region Connectivity

	public async Task<string?> Ping()
	{
		return await SendRequest<string>(HttpMethod.Get, "/System/Ping");
	}

	#endregion

	#region Users and Authentication

	public static async Task<AuthenticationResult?> GetAuthToken(
		string? serverUrl, string? clientName, string? version, string? deviceId, string? deviceName,
		string? username, string? password
	)
	{
		try
		{
			Debug.WriteLine("DbgPrt: GetAuthToken");

			using var httpClient = new HttpClient();

			// Build authentication request
			var request = new HttpRequestMessage(
				HttpMethod.Post, serverUrl + "/Users/AuthenticateByName"
			);
			request.Headers.Add(
				"Authorization",
				$"MediaBrowser Client=\"{clientName}\", Version=\"{version}\", DeviceId=\"{deviceId}\", Device=\"{deviceName}\""
			);
			request.Content = new StringContent(
				JsonSerializer.Serialize(new
				{
					Username = username,
					Pw = password
				}),
				Encoding.UTF8, "application/json"
			);

			Debug.WriteLine("DbgPrt: GAT, req constructed");

			// Get response
			HttpResponseMessage response = await httpClient.SendAsync(request);

			Debug.WriteLine($"DbgPrt: response | {response}");

			if (response.IsSuccessStatusCode)
			{
				Debug.WriteLine("DbgPrt: Success");

				AuthenticationResult? result = await response.Content.ReadFromJsonAsync<AuthenticationResult>();
				return result;
			}

			Debug.WriteLine("DbgPrt: Sent");

		}
		catch (Exception e)
		{
			Debug.WriteLine($"Failed to get Jellyfin auth token: {e}");
		}

		return null;
	}
	public static async Task<AuthenticationResult?> GetAuthToken(
		string? serverUrl, string? clientName, string? version, string? deviceId, string? deviceName,
		string? secret
	)
	{
		try
		{
			using var httpClient = new HttpClient();

			// Build authentication request
			var request = new HttpRequestMessage(
				HttpMethod.Post, serverUrl + "/Users/AuthenticateByName"
			);
			request.Headers.Add(
				"Authorization",
				$"MediaBrowser Client=\"{clientName}\", Version=\"{version}\", DeviceId=\"{deviceId}\", Device=\"{deviceName}\""
			);
			request.Content = new StringContent(
				JsonSerializer.Serialize(new
				{
					Secret = secret
				}),
				Encoding.UTF8, "application/json"
			);

			// Get response
			HttpResponseMessage response = await httpClient.SendAsync(request);

			if (response.IsSuccessStatusCode)
			{
				AuthenticationResult? result = await response.Content.ReadFromJsonAsync<AuthenticationResult>();
				return result;
			}

		}
		catch (Exception e)
		{
			Debug.WriteLine($"Failed to get Jellyfin auth token: {e}");
		}

		return null;
	}

	#endregion

	#region Playback

	public async Task<HttpResponseMessage?> GetStreamResponse(string id)
	{
		HttpRequestMessage request = new HttpRequestMessage(
			HttpMethod.Get, _baseUrl + $"/Audio/{id}/stream"
		);

		// Authentication header
		request.Headers.Add(
			"Authorization",
			$"MediaBrowser Token=\"{_token}\", Client=\"{_clientName}\", Version=\"{_version}\", DeviceId=\"{_deviceId}\", Device=\"{_deviceName}\""
		);

		return await _httpClient.SendAsync(request);
	}

	#endregion

	#region Songs

	public async Task<ItemsResult?> GetRandomSongs(
		bool recursive, JellyfinSortOrder? sortOrder = null,
		string? userId = null, string? adjacentTo = null, string? parentId = null,
		int? indexNumber = null, int? parentIndexNumber = null, bool? hasParentalRating = null,
		JellyfinLocationType[]? locationTypes = null, JellyfinLocationType[]? excludeLocationTypes = null,
		double? minCommunityRating = null, double? minCriticRating = null,
		string? minDateLastSaved = null, string? minDateLastSavedForUser = null,
		bool? hasOverview = null, 
		string[]? excludeItemIds = null, 
		int? startIndex = null, string? searchTerm = null,
		int? limit = null,
		JellyfinItemFields[]? fields = null, JellyfinBaseItemKind[]? excludeItemTypes = null, JellyfinBaseItemKind[]? includeItemTypes = null,
		JellyfinItemFilters[]? filters = null, bool? isFavorite = null, JellyfinMediaType[]? imageTypes = null,
		JellyfinItemSortBy[]? sortBy = null,
		bool? isPlayed = null, string[]? genres = null, string[]? tags = null, int[]? years = null,
		bool? enableUserData = false, string? person = null, string[]? personIds = null, string[]? personType = null,
		string[]? studios = null, string[]? artists = null, string[]? excludeArtistIds = null, string[]? artistIds = null,
		string[]? albumArtistIds = null, string[] contributingArtistIds = null, string[]? albums = null, bool? enableImages = true
	)
	{
		return await SendRequest<ItemsResult>(HttpMethod.Get, "/Items",
			new()
			{
				[ "Recursive" ] = recursive.ToString(),
				[ "Limit" ] = limit.ToString(),
				[ "SortBy" ] = "Random",
				[ "Fields" ] = "Path,MediaSources",
				[ "IncludeItemTypes" ] = "Audio"
			}
		);
	}

	#endregion

	#endregion

}
