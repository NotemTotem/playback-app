
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace APIPlaybackSample.Services;

public class OpenSubsonicClient : IMediaServerClient, IDisposable
{

	// This should be a singleton class
	// Access the instance using OpenSubsonicClient.Instance
	// The static instance will only be created when it is first called
	private static Lazy<OpenSubsonicClient> _instance;
	public static OpenSubsonicClient Instance => _instance.Value;

	// The client used to interface with OpenSubsonic
	private readonly HttpClient _httpClient;
	private bool clientConfigured = false;
	private readonly string _clientName;
	private readonly string _version;
	// The server URL
	private readonly string _baseUrl;

	// User credentials
	private readonly string? _username;
	private readonly string? _password;
	// Authentication may also be done with an API key
	private readonly string? _apiKey;

	/// <summary>
	/// Configure the server configuration details prior to creating the instance.
	/// This must be called prior to Instance being accessed.
	/// </summary>
	/// <param name="serverUrl">The URL of the media server.</param>
	/// <param name="clientName">The name to be given to the client.</param>
	/// <param name="username">The username used to log in.</param>
	/// <param name="password">The password used to log in.</param>
	/// <exception cref="ArgumentNullException">If any of the parameters or null, empty, or whitespace.</exception>
	public static void Configure(string serverUrl, string clientName, string version, string username, string password)
	{
		if (
			string.IsNullOrWhiteSpace(serverUrl)
			|| string.IsNullOrWhiteSpace(clientName)
			|| string.IsNullOrWhiteSpace(version)
			|| string.IsNullOrWhiteSpace(username)
			|| string.IsNullOrWhiteSpace(password)
		)
			throw new ArgumentNullException("Please enter valid server configuration details.");
		
		// Assign a value to the instance.
		// When _instance.Value is called, this function will run.
		_instance = new(
			() => new OpenSubsonicClient(serverUrl, clientName, version, username, password)
		);
	}
	/// <summary>
	/// Configure the server configuration details prior to creating the instance.
	/// This must be called prior to Instance being accessed.
	/// </summary>
	/// <param name="serverUrl">The URL of the media server.</param>
	/// <param name="clientName">The name to be given to the client.</param>
	/// <param name="apiKey">The API key created by the server to be used for authentication.</param>
	/// <exception cref="ArgumentNullException">If any of the parameters or null, empty, or whitespace.</exception>
	public static void Configure(string serverUrl, string clientName, string version, string apiKey)
	{
		if (
			string.IsNullOrWhiteSpace(serverUrl)
			|| string.IsNullOrWhiteSpace(clientName)
			|| string.IsNullOrWhiteSpace(version)
			|| string.IsNullOrWhiteSpace(apiKey)
		)
			throw new ArgumentNullException("Please enter valid server configuration details.");
		
		// Assign a value to the instance.
		// When _instance.Value is called, this function will run.
		_instance = new(
			() => new OpenSubsonicClient(serverUrl, clientName, version, apiKey)
		);
		
	}

	// Private constructor to ensure that this is a singleton
	private OpenSubsonicClient(string serverUrl, string clientName, string version, string username, string password)
	{
		_baseUrl = serverUrl.TrimEnd('/');
		_clientName = clientName;
		_version = version;
		_username = username;
		_password = password;

		_httpClient = new HttpClient();

		clientConfigured = true;
	}
	private OpenSubsonicClient(string serverUrl, string clientName, string version, string apiKey)
	{
		_baseUrl = serverUrl.TrimEnd('/');
		_clientName = clientName;
		_version = version;
		_apiKey = apiKey;

		_httpClient = new HttpClient();

		clientConfigured = true;
	}


	/// <summary>
	/// For each REST call to the Subsonic API, if we are to use token-based authentication (MD5),
	/// we must generate a salt of at least 6 bytes, converted to a string.
	/// This is used for authentication with username and password.
	/// </summary>
	/// <returns>The salt, as a string.</returns>
	private static string GetSalt() => Convert.ToHexString(RandomNumberGenerator.GetBytes(6)).ToLower();

	/// <summary>
	/// Get the MD5-hashed token for authentication.
	/// This is used for authentication with username and password.
	/// </summary>
	/// <param name="salt">The salt to use.</param>
	/// <returns>The MD5-hashed token, as a string.</returns>
	private string GetToken(string salt)
	{
		// Create an instance of the MD5 hashing algorithm
		using var md5 = MD5.Create();
		// Hash the password and salt
		var hash = md5.ComputeHash(Encoding.UTF8.GetBytes(_password + salt));
		return Convert.ToHexString(hash).ToLower();
	}


	/// <summary>
	/// Construct the URL used to interface with the OpenSubsonic API.
	/// </summary>
	/// <param name="endpoint">The endpoint, representing the request.</param>
	/// <param name="parameters">Optional, any additional parameters.</param>
	/// <returns>The constructed URL, as a string.</returns>
	/// <exception cref="InvalidOperationException">If the client has not been configured correctly.</exception>
	private string BuildUrl(string endpoint, Dictionary<string, string>? parameters = null)
	{
		if (!clientConfigured)
			throw new InvalidOperationException("Ensure the client has been successfully configured before sending any requests to the server.");

		string query = "";

		// If the username and password have been set...
		if (!string.IsNullOrWhiteSpace(_username) && !string.IsNullOrWhiteSpace(_password))
		{
			// Construct the URL using the username and token
			var salt = GetSalt();
			var token = GetToken(salt);

			query = $"u={_username}&t={token}&s={salt}&v={_version}&c={_clientName}&f=json";
		}
		// Otherwise, if the API key has been set...
		else if (!string.IsNullOrWhiteSpace(_apiKey))
		{
			// Construct the URL using the API key
			query = $"apiKey={_apiKey}&v={_version}&c={_clientName}&f=json";
		}
		// If neither have been set, throw an error.
		else
			throw new InvalidOperationException("Ensure the client has been successfully configured before sending any requests to the server.");
		
		// Add any extra parameters
		if (parameters is not null)
			query += '&' + string.Join('&', parameters.Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value)}"));
		
		return $"{_baseUrl}/rest/{endpoint}?{query}";
	}

	/// <summary>
	/// Using the given endpoint, send a request to the Subsonic API.
	/// </summary>
	private async Task<SubsonicResponse?> SendRequest(string endpoint, Dictionary<string, string>? parameters = null)
	{
		try
		{
			var url = BuildUrl(endpoint, parameters);

			HttpRequestMessage request = new(
				HttpMethod.Get, url
			);
			HttpResponseMessage response = await _httpClient.SendAsync(request);
			
			if (response.IsSuccessStatusCode)
			{
				SubsonicRoot? rootResult = await response.Content.ReadFromJsonAsync<SubsonicRoot>();
				return rootResult?.SubsonicResponse;
			}

			return null;

			/*

			SubsonicRoot? rootResponse = await _httpClient.GetFromJsonAsync<SubsonicRoot?>(url);
			if (rootResponse is null) return null;

			return rootResponse.SubsonicResponse;

			*/
		}
		catch (Exception e)
		{
			Console.WriteLine($"SendRequest failed: {e}");
			return null;
		}
	}

	public void Dispose()
	{
		// Dispose of the HTTP client
		_httpClient.Dispose();
	}



	#region OpenSubsonic API Methods

	#region Connectivity

	/// <summary>
	/// Essentially a static implementation of the Ping method.
	/// This allows us to verify credentials and server details prior to any finalisation.
	/// </summary>
	/// <param name="serverUrl">The server address.</param>
	/// <param name="version">The API version.</param>
	/// <param name="clientName">The client name.</param>
	/// <param name="username">The username.</param>
	/// <param name="password">The password</param>
	public static async Task<SubsonicResponse?> VerifyConnection(
		string? serverUrl, string? clientName, string? version, 
		string? username, string? password
	)
	{
		try
		{
			using var httpClient = new HttpClient();

			var salt = GetSalt();

			// Create an instance of the MD5 hashing algorithm
			using var md5 = MD5.Create();
			// Hash the password and salt
			var hash = md5.ComputeHash(Encoding.UTF8.GetBytes(password + salt));
			var token =  Convert.ToHexString(hash).ToLower();

			string query = $"u={username}&t={token}&s={salt}&v={version}&c={clientName}&f=json";
			var url = $"{serverUrl}/rest/ping.view?{query}";

			HttpRequestMessage request = new(
				HttpMethod.Get, url
			);

			HttpResponseMessage httpResponse = await httpClient.SendAsync(request);
			if (httpResponse.IsSuccessStatusCode)
			{
				SubsonicRoot? rootResult = await httpResponse.Content.ReadFromJsonAsync<SubsonicRoot>();
				return rootResult?.SubsonicResponse;
			}

			return null;

			/*

			// Send the request to the server and convert the JSON response into a SubsonicRoot instance
			SubsonicRoot? rootResponse = await httpClient.GetFromJsonAsync<SubsonicRoot>(url);
			if (rootResponse is null) return null;

			// Parse the response
			SubsonicResponse response = rootResponse.SubsonicResponse;
			Console.WriteLine(response);

			return response;
			*/

		}
		catch (Exception)
		{
			return null;
		}
	}
	public static async Task<SubsonicResponse?> VerifyConnection(
		string? serverUrl, string? clientName, string? version, 
		string? apiKey
	)
	{
		try
		{
			using var httpClient = new HttpClient();

			string query = $"apiKey={apiKey}&v={version}&c={clientName}&f=json";
			var url = $"{serverUrl}/rest/ping.view?{query}";

			// Send the request to the server and convert the JSON response into a SubsonicRoot instance
			SubsonicRoot? rootResponse = await httpClient.GetFromJsonAsync<SubsonicRoot>(url);
			if (rootResponse is null) return null;

			// Parse the response
			SubsonicResponse response = rootResponse.SubsonicResponse;
			Console.WriteLine(response);

			return response;
		}
		catch (Exception)
		{
			return null;
		}
	}

	/// <summary>
	/// Test connectivity with the server.
	/// Since Subsonic 1.0.0.
	/// </summary>
	public async Task<SubsonicResponse?> Ping()
	{
		/*

		We expect an empty subsonic-response element on success.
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

		return await SendRequest("ping.view");
	}

	#endregion

	#region Details

	/// <summary>
	/// Get details about the software license.
	/// Since Subsonic 1.0.0.
	/// </summary>
	public async Task<SubsonicResponse?> GetLicense()
	{
		/*

		On success, we expect:
		{
			"subsonic-response": {
				"status": "ok",
				"version": "1.16.1",
				"type": "AwesomeServerName",
				"serverVersion": "0.1.3 (tag)",
				"openSubsonic": true,
				"license": {
					"valid": true,
					"email": "demo@demo.org",
					"licenseExpires": "2017-04-11T10:42:50.842Z",
					"trialExpires": "2017-04-11T10:42:50.842Z"
				}
			}
		}

		*/

		return await SendRequest("getLicense.view");
	}

	/// <summary>
	/// Returns data about an API key.
	/// This is an OpenSubsonic addition.
	/// </summary>
	public async Task<SubsonicResponse?> TokenInfo()
	{
		/*


		{
			"subsonic-response": {
			"status": "ok",
			"version": "1.16.1",
			"type": "AwesomeServerName",
			"serverVersion": "0.1.3 (tag)",
			"openSubsonic": true,
				"tokenInfo": {
				"username": "token username"
				}
			}
		}

		*/

		return await SendRequest("tokenInfo.view");
	}

	/// <summary>
	/// List the OpenSubsonic extensions supported by this server.
	/// This is an OpenSubsonic addition.
	/// </summary>
	public async Task<SubsonicResponse?> GetOpenSubsonicExtensions()
	{
		/*

		On success, we expect:
		{
			"subsonic-response": {
				"status": "ok",
				"version": "1.16.1",
				"type": "AwesomeServerName",
				"serverVersion": "0.1.3 (tag)",
				"openSubsonic": true,
				"openSubsonicExtensions": [
					{
						"name": "template",
						"versions": [
							1,
							2
						]
					},
					{
						"name": "transcodeOffset",
						"versions": [
							1
						]
					},
					{
						"name": "sonicSimilarity",
						"versions": [
							1
						]
					},
					{
						"name": "topSongsByArtistId",
						"versions": [
							1
						]
					}
				]
			}
		}

		*/

		return await SendRequest("getOpenSubsonicExtensions.view");
	}

	#endregion

	#region Users and Authentication

	/// <summary>
	/// Creates a new user on the server, using the following parameters.
	/// Since Subsonic 1.1.0.
	/// </summary>
	/// <param name="username">Required, the name of the new user.</param>
	/// <param name="password">Required, the password of the new user.</param>
	/// <param name="email">Required, the email address of the new user.</param>
	/// <param name="ldapAuthenticated">Optional, whether the user is authenticated in LDAP. Default is false.</param>
	/// <param name="adminRole">Optional, whether the user is administrator. Default is false.</param>
	/// <param name="settingsRole">Optional, whether the user is allowed to change personal settings and password. Default is true.</param>
	/// <param name="streamRole">Optional, whether the user is is allowed to play files. Default is true.</param>
	/// <param name="jukeboxRole">Optional, whether the user is allowed to play files in jukebox mode. Default is false.</param>
	/// <param name="downloadRole">Optional, whether the user is allowed to download files. Default is false.</param>
	/// <param name="uploadRole">Optional, whether the user is allowed to upload files. Default is false.</param>
	/// <param name="playlistRole">
	/// 	Optional, whether the user is allowed to create playlists. Default is false.
	/// 	Since Subsonic 1.8.0, changing this role has no effect.
	/// </param>
	/// <param name="coverArtRole">Optional, whether the user is allowed to change cover art and tags. Default is false.</param>
	/// <param name="commentRole">Optional, whether the user is allowed to create and edit comments and ratings. Default is false.</param>
	/// <param name="podcastRole">Optional, whether the user is allowed to administrate Podcasts. Default is false.</param>
	/// <param name="shareRole">
	/// 	Optional, whether the user is allowed to share files with anyone. Default is false.
	/// 	Since Subsonic 1.8.0.
	/// </param>
	/// <param name="videoConversionRole">
	/// 	Optional, whether the user is allowed to start video conversions. Default is false.
	/// 	Since Subsonic 1.15.0.
	/// </param>
	/// <param name="musicFolderId">
	/// 	Optional, whether the user is IDs of the music folders the user is allowed access to. Default is all folders.
	/// 	Since Subsonic 1.12.0.
	/// </param>
	public async Task<SubsonicResponse?> CreateUser(
		string username, string password, string email, 
		bool ldapAuthenticated = false,
		bool adminRole = false, bool settingsRole = true, bool streamRole = true,
		bool jukeboxRole = false, bool downloadRole = false, bool uploadRole = false,
		bool playlistRole = false, bool coverArtRole = false, bool commentRole = false,
		bool podcastRole = false, bool shareRole = false, bool videoConversionRole = false,
		string? musicFolderId = null
	)
	{
		var parameters = new Dictionary<string, string>
		{
			["username"] = username, ["password"] = password, ["email"] = email
		};
		if (ldapAuthenticated) parameters["ldapAuthenticated"] = ldapAuthenticated.ToString();
		if (adminRole) parameters["adminRole"] = adminRole.ToString();
		if (!settingsRole) parameters["settingsRole"] = settingsRole.ToString();
		if (!streamRole) parameters["streamRole"] = streamRole.ToString();
		if (jukeboxRole) parameters["jukeboxRole"] = jukeboxRole.ToString();
		if (downloadRole) parameters["downloadRole"] = downloadRole.ToString();
		if (uploadRole) parameters["uploadRole"] = uploadRole.ToString();
		if (playlistRole) parameters["playlistRole"] = playlistRole.ToString();
		if (coverArtRole) parameters["coverArtRole"] = coverArtRole.ToString();
		if (commentRole) parameters["commentRole"] = commentRole.ToString();
		if (podcastRole) parameters["podcastRole"] = podcastRole.ToString();
		if (shareRole) parameters["shareRole"] = shareRole.ToString();
		if (videoConversionRole) parameters["videoConversionRole"] = videoConversionRole.ToString();
		if (musicFolderId is not null) parameters["musicFolderId"] = musicFolderId;

		return await SendRequest("createUser.view", parameters);
	}

	/// <summary>
	/// Modifies an existing user on the server.
	/// Since Subsonic 1.10.1.
	/// </summary>
	/// <param name="username">Required, the name of the new user.</param>
	/// <param name="password">Required, the password of the new user.</param>
	/// <param name="email">Required, the email address of the new user.</param>
	/// <param name="ldapAuthenticated">Optional, whether the user is authenticated in LDAP. Default is false.</param>
	/// <param name="adminRole">Optional, whether the user is administrator. Default is false.</param>
	/// <param name="settingsRole">Optional, whether the user is allowed to change personal settings and password. Default is true.</param>
	/// <param name="streamRole">Optional, whether the user is is allowed to play files. Default is true.</param>
	/// <param name="jukeboxRole">Optional, whether the user is allowed to play files in jukebox mode. Default is false.</param>
	/// <param name="downloadRole">Optional, whether the user is allowed to download files. Default is false.</param>
	/// <param name="uploadRole">Optional, whether the user is allowed to upload files. Default is false.</param>
	/// <param name="coverArtRole">Optional, whether the user is allowed to change cover art and tags. Default is false.</param>
	/// <param name="commentRole">Optional, whether the user is allowed to create and edit comments and ratings. Default is false.</param>
	/// <param name="podcastRole">Optional, whether the user is allowed to administrate Podcasts. Default is false.</param>
	/// <param name="shareRole">
	/// 	Optional, whether the user is allowed to share files with anyone. Default is false.
	/// 	Since Subsonic 1.8.0.
	/// </param>
	/// <param name="videoConversionRole">
	/// 	Optional, whether the user is allowed to start video conversions. Default is false.
	/// 	Since Subsonic 1.15.0.
	/// </param>
	/// <param name="musicFolderId">
	/// 	Optional, whether the user is IDs of the music folders the user is allowed access to. Default is all folders.
	/// 	Since Subsonic 1.12.0.
	/// </param>
	/// <param name="maxBitRate">
	/// 	Optional, the maximum bit rate (in Kbps) for the user.
	/// 	Audio streams of higher bit rates are automatically downsampled to this bit rate.
	/// 	Legal values: 0 (no limit), 32, 40, 48, 56, 64, 80, 96, 112, 128, 160, 192, 224, 256, 320.
	/// 	Since Subsonic 1.13.0.
	/// <returns></returns>
	public async Task<SubsonicResponse?> UpdateUser(
		string username, string? password = null, string? email = null, 
		bool ldapAuthenticated = false,
		bool adminRole = false, bool settingsRole = true, bool streamRole = true,
		bool jukeboxRole = false, bool downloadRole = false, bool uploadRole = false,
		bool coverArtRole = false, bool commentRole = false,
		bool podcastRole = false, bool shareRole = false, bool videoConversionRole = false,
		string? musicFolderId = null, long maxBitRate = -1
	)
	{
		var parameters = new Dictionary<string, string>
		{
			["username"] = username
		};
		if (password is not null) parameters["password"] = password;
		if (email is not null) parameters["email"] = email;
		if (ldapAuthenticated) parameters["ldapAuthenticated"] = ldapAuthenticated.ToString();
		if (adminRole) parameters["adminRole"] = adminRole.ToString();
		if (!settingsRole) parameters["settingsRole"] = settingsRole.ToString();
		if (!streamRole) parameters["streamRole"] = streamRole.ToString();
		if (jukeboxRole) parameters["jukeboxRole"] = jukeboxRole.ToString();
		if (downloadRole) parameters["downloadRole"] = downloadRole.ToString();
		if (uploadRole) parameters["uploadRole"] = uploadRole.ToString();
		if (coverArtRole) parameters["coverArtRole"] = coverArtRole.ToString();
		if (commentRole) parameters["commentRole"] = commentRole.ToString();
		if (podcastRole) parameters["podcastRole"] = podcastRole.ToString();
		if (shareRole) parameters["shareRole"] = shareRole.ToString();
		if (videoConversionRole) parameters["videoConversionRole"] = videoConversionRole.ToString();
		if (musicFolderId is not null) parameters["musicFolderId"] = musicFolderId;
		if ((new[] { 0L, 3, 40, 38, 56, 64, 80, 96, 112, 128, 160, 192, 224, 256, 320}).Contains(maxBitRate)) parameters["maxBitRate"] = maxBitRate.ToString();

		return await SendRequest("updateUser.view", parameters);
	}

	/// <summary>
	/// Deletes an existing user on the server.
	/// Since Subsonic 1.3.0.
	/// </summary>
	/// <param name="username">The name of the user to delete.</param>
	/// <returns></returns>
	public async Task<SubsonicResponse?> DeleteUser(string username)
	{
		if (string.IsNullOrWhiteSpace(username))
			return null;
		
		return await SendRequest("deleteUser.view", new() { ["username"] = username });
	}

	/// <summary>
	/// Get details about a given user, including which authorisation roles and folder access it has.
	/// Can be used to enable/disable certain features in the client, such as jukebox control.
	/// Since Subsonic 1.3.0.
	/// </summary>
	/// <param name="username">The name of the user to retrieve. You can only retrieve your own user unless you have admin privileges.</param>
	/// <returns></returns>
	public async Task<SubsonicResponse?> GetUser(string username)
	{
		if (string.IsNullOrWhiteSpace(username))
			return null;
		
		return await SendRequest("getUser.view", new() { ["username"] = username });
	}

	/// <summary>
	/// Get details about all users, including which authorisation roles and folder access they have.
	/// Only users with admin privileges are allowed to call this method.
	/// Since Subsonic 1.8.0.
	/// </summary>
	/// <returns></returns>
	public async Task<SubsonicResponse?> GetUsers()
	{
		return await SendRequest("getUsers.view");
	}


	/// <summary>
	/// Changes the password of an existing user on the server, using the following parameters.
	/// You can only change your own password unless you have admin privileges.
	/// Since Subsonic 1.1.0.
	/// </summary>
	/// <param name="username">The name of the user which should change its password</param>
	/// <param name="newPassword">The new password.</param>
	public async Task<SubsonicResponse?> ChangePassword(string username, string newPassword)
	{
		if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(newPassword))
			return null;
		
		return await SendRequest("changePassword.view", new() { ["username"] = username, ["password"] = newPassword });
	}


	/// <summary>
	/// Returns the avatar (personal image) for a user.
	/// Since Subsonic 1.8.0.
	/// </summary>
	/// <param name="username">The user in question.</param>
	public string? GetAvatarUrl(string username)
	{
		if (string.IsNullOrWhiteSpace(username))
			return null;

		return BuildUrl("getAvatar.view", new() { ["username"] = username });
	}

	#endregion

	#region Playback

	/// <summary>
	/// Controls the jukebox, i.e.e playback directly on the server's audio hardware.
	/// Note: The user must be authorised to control the jukebox.
	/// Since Subsonic 1.2.0.
	/// </summary>
	/// <param name="action">
	/// The operation to perform.
	/// Must be one of: "get", "status" (since Subsonic 1.7.0), "set" (since Subsonic 1.7.0), "start", "stop",
	/// "skip", "add", "clear", "remove", "shuffle", "setGain".
	/// </param>
	/// <param name="index">Optional, used by "skip" and "remove". Zero-based index of the song to skip or remove.</param>
	/// <param name="offset">
	/// Optional, used by "skip". Start playing this many seconds into the track.
	/// Since Subsonic 1.7.0.
	/// </param>
	/// <param name="id">
	/// Optional, used by "add" and "set". ID of the song to add to the jukebox playlist. Use multiple
	/// id parameters to add many songs in the same request. ("set" is similar to a "clear" followed by an "add",
	/// but will not change the currently playing track).
	/// </param>
	/// <param name="gain">Optional, used by "setGain" to control the playback volume. A float value between 0.0 and 1.0.</param>
	/// <returns></returns>
	public bool JukeboxControl(string action, int index = -1, int offset = -1, string? id = null, float gain = -1f)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Streams a given media file.
	/// Since Subsonic 1.0.0.
	/// </summary>
	/// <param name="id">A string which uniquely identifies the file to stream. Obtained by calls to GetMusicDirectory.</param>
	/// <param name="maxBitRate">
	/// Optional, the server will attempt to limit the bitrate to this value, in kilobits per second.
	/// If set to zero, no limit is imposed.
	/// Since Subsonic 1.2.0.
	/// </param>
	/// <param name="format">
	/// Optional, specifies the preferred target format (e.g. "mp3") in case there are multiple applicable
	/// transcodings. Starting with Subsonic 1.9.0, you can use the special value "raw" to disable transcoding.
	/// Since Subsonic 1.6.0.
	/// </param>
	/// <param name="estimateContentLength">
	/// Optional. If set to 'true', the Content-Length HTTP header will be set to an estimated value for
	/// transcoded or downsampled media.
	/// Since Subsonic 1.8.0.
	/// </param>
	/// <returns>The URL used to stream the song</returns>
	public async Task<string?> GetStreamURL(string id, long maxBitRate = -1, string? format = null, bool estimateContentLength = false)
	{
		if (string.IsNullOrWhiteSpace(id))
			return null;

		// Set parameters
		Dictionary<string, string> parameters = new()
		{
			["id"] = id
		};
		if (maxBitRate != -1) parameters["maxBitRate"] = maxBitRate.ToString();
		if (format is not null) parameters["format"] = format;
		if (estimateContentLength) parameters["estimateContentLength"] = estimateContentLength.ToString();

		return BuildUrl("stream.view", parameters);
	}

	#endregion

	#region Songs

	/// <summary>
	/// Returns details for a song.
	/// Since Subsonic 1.8.0.
	/// </summary>
	/// <param name="id">The song ID.</param>
	public async Task<SubsonicResponse?> GetSong(string id)
	{

		/*

		On success, we expect
		{
			"subsonic-response": {
				"status": "ok",
				"version": "1.16.1",
				"type": "AwesomeServerName",
				"serverVersion": "0.1.3 (tag)",
				"openSubsonic": true,
				"song": {
				"id": "082f435a363c32c57d5edb6a678a28d4",
				"parent": "e8a0685e3f3ec6f251649af2b58b8617",
				"isDir": false,
				"title": "\"polar expedition\"",
				"album": "Live at The Casbah - 2005-04-29",
				"artist": "The New Deal",
				"track": 4,
				"year": 2005,
				"coverArt": "mf-082f435a363c32c57d5edb6a678a28d4_6410b3ce",
				"size": 19866778,
				"contentType": "audio/flac",
				"suffix": "flac",
				"starred": "2023-03-27T09:45:27Z",
				"duration": 178,
				"bitRate": 880,
				"bitDepth": 16,
				"samplingRate": 44100,
				"channelCount": 2,
				"path": "The New Deal/Live at The Casbah - 2005-04-29/04 - \"polar expedition\".flac",
				"playCount": 8,
				"played": "2023-03-26T22:27:46Z",
				"discNumber": 1,
				"created": "2023-03-14T17:51:22.112827504Z",
				"albumId": "e8a0685e3f3ec6f251649af2b58b8617",
				"artistId": "97e0398acf63f9fb930d7d4ce209a52b",
				"type": "music",
				"mediaType": "song",
				"isVideo": false,
				"bpm": 134,
				"comment": "This is a song comment",
				"sortName": "Polar expedition",
				"musicBrainzId": "189002e7-3285-4e2e-92a3-7f6c30d407a2",
				"genres": [
					{
					"name": "Hip-Hop"
					},
					{
					"name": "East coast"
					}
				],
				"artists": [
					{
					"id": "ar-1",
					"name": "Artist 1"
					},
					{
					"id": "ar-2",
					"name": "Artist 2"
					}
				],
				"displayArtist": "Artist 1 feat. Artist 2",
				"albumArtists": [
					{
					"id": "ar-6",
					"name": "Artist 6"
					},
					{
					"id": "ar-7",
					"name": "Artist 7"
					}
				],
				"displayAlbumArtist": "Artist 6 & Artist 7",
				"contributors": [
					{
					"role": "composer",
					"artist": {
						"id": "ar-3",
						"name": "Artist 3"
					}
					},
					{
					"role": "composer",
					"artist": {
						"id": "ar-4",
						"name": "Artist 4"
					}
					},
					{
					"role": "lyricist",
					"artist": {
						"id": "ar-5",
						"name": "Artist 5"
					}
					},
					{
					"role": "performer",
					"subRole": "Bass",
					"artist": {
						"id": "ar-5",
						"name": "Artist 5"
					}
					}
				],
				"displayComposer": "Artist 3, Artist 4",
				"moods": [
					"slow",
					"cool"
				],
				"replayGain": {
					"trackGain": 0.1,
					"albumGain": 1.1,
					"trackPeak": 9.2,
					"albumPeak": 9,
					"baseGain": 0
				}
				}
			}
		}

		*/

		if (string.IsNullOrWhiteSpace(id)) return null;

		return await SendRequest("getSong.view", new() { ["id"] = id });
	}

	/// <summary>
	/// Downloads a given media file. Similar to stream, but this method returns the original media data without transcoding or downsampling.
	/// Since Subsonic 1.0.0.
	/// </summary>
	/// <param name="id">A string which uniquely identifies the file to stream. Obtained by calls to GetMusicDirectory.</param>
	/// <returns></returns>
	public bool Download(string id)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Registers the local playback of one or more media files.
	/// Typically used when playing media that is cached on the client. This operation includes the following:
	/// - 'Scrobbles' the media files on Last.fm, if the user has configured their Last.fm credentials on the server.
	/// - Updates the play count and last played timestamp for the media files (since Subsonic 1.11.0).
	/// - Makes the media files appear in the 'Now playing' page in the web app, and appear in the list of songs returned by GetNowPlaying (since Subsonic 1.11.0).
	/// Since Subsonic 1.8.0, you may specify multiple id (and optionally time) parameters to scrobble multiple files.
	/// Since Subsonic 1.5.0.
	/// </summary>
	/// <param name="id">A string which uniquely identifies the file to scrobble.</param>
	/// <param name="time">
	/// Optional, the time (in milliseconds since 1 Jan 1970) at which the song was listened to.
	/// Since Subsonic 1.8.0.
	/// </param>
	/// <param name="submission">Optional, whether this is a 'submission' or a 'now playing' notification. Default is true.</param>
	/// <returns></returns>
	/// <exception cref="NotImplementedException"></exception>
	public bool Scrobble(string id, string? time = null, bool submission = true)
	{
		throw new NotImplementedException();
	}


	/// <summary>
	/// Returns random songs matching the given criteria.
	/// Since Subsonic 1.2.0.
	/// </summary>
	/// <param name="size">Optional, the maximum number of songs to return. Max is 500, default is 10.</param>
	/// <param name="genre">Optional, only return songs belonging to this genre.</param>
	/// <param name="fromYear">Optional, only return songs published after or in this year.</param>
	/// <param name="toYear">Optional, only return songs published before or in this year.</param>
	/// <param name="musicFolderId">Optional, only return songs in the music folder with the given ID. See GetMusicFolders.</param>
	public async Task<SubsonicResponse?> GetRandomSongs(int size = 10, string? genre = null, string? fromYear = null, string? toYear = null, string? musicFolderId = null)
	{

		/*

		On success, we expect
		{
			"subsonic-response": {
				"status": "ok",
				"version": "1.16.1",
				"type": "AwesomeServerName",
				"serverVersion": "0.1.3 (tag)",
				"openSubsonic": true,
				"randomSongs": {
				"song": [
					{
					"id": "300000060",
					"parent": "200000002",
					"title": "BrownSmoke",
					"isDir": false,
					"isVideo": false,
					"type": "music",
					"albumId": "200000002",
					"album": "Colorsmoke EP",
					"artistId": "100000002",
					"artist": "Synthetic",
					"coverArt": "300000060",
					"duration": 304,
					"bitRate": 20,
					"bitDepth": 16,
					"samplingRate": 44100,
					"channelCount": 2,
					"userRating": 5,
					"averageRating": 5,
					"track": 4,
					"year": 2007,
					"genre": "Electronic",
					"size": 792375,
					"discNumber": 1,
					"suffix": "wma",
					"contentType": "audio/x-ms-wma",
					"path": "Synthetic/Synthetic_-_Colorsmoke_EP-20k217-2007/04-Synthetic_-_BrownSmokeYSBM20k22khS.wma"
					},
					{
					"id": "300000055",
					"parent": "200000002",
					"title": "Red&GreenSmoke",
					"isDir": false,
					"isVideo": false,
					"type": "music",
					"albumId": "200000002",
					"album": "Colorsmoke EP",
					"artistId": "100000002",
					"artist": "Synthetic",
					"coverArt": "300000055",
					"duration": 400,
					"bitRate": 64,
					"bitDepth": 16,
					"samplingRate": 44100,
					"channelCount": 2,
					"track": 5,
					"year": 2007,
					"genre": "Electronic",
					"size": 3209886,
					"discNumber": 1,
					"suffix": "mp3",
					"contentType": "audio/mpeg",
					"path": "Synthetic/Synthetic_-_Colorsmoke_EP-20k217-2007(1)/05-Synthetic_-_RedGreenSmokePM20k22khS_64kb.mp3"
					}
				]
				}
			}
		}

		*/

		Dictionary<string, string> parameters = new() { ["size"] = size.ToString() };
		if (genre is not null) parameters["genre"] = genre;
		if (fromYear is not null) parameters["fromYear"] = fromYear;
		if (toYear is not null) parameters["toYear"] = toYear;
		if (musicFolderId is not null) parameters["musicFolderId"] = musicFolderId;

		return await SendRequest("getRandomSongs.view", parameters);
	}

	#region Play Queue

	/// <summary>
	/// Returns what is currently being played by all users. Takes no extra parameters.
	/// Since Subsonic 1.0.0.
	/// </summary>
	/// <returns></returns>
	public bool GetNowPlaying()
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Returns the state of the play queue for this user (as set by SavePlayQueue). 
	/// This includes the tracks in the play queue, the currently playing track, and the position
	/// within this track. Typically used to allow a user to move between different clients/apps
	/// while retaining the same play queue (for instance, when listening to an audio book).
	/// Since Subsonic 1.12.0.
	/// </summary>
	/// <returns></returns>
	public bool GetPlayQueue()
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Returns the state of the play queue for this user (as set by SavePlayQueue or SavePlayQueueByIndex).
	/// This includes the tracks in the play queue, the currently playing track index (0-based), and the
	/// position within this track. Typically used to allow a user to move between different clients/apps
	/// while retaining the same play queue (for instance, when listening to an audio book).
	/// This is an OpenSubsonic addition.
	/// </summary>
	/// <returns></returns>
	public bool GetPlayQueueByIndex()
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Saves the state of the play queue for this user.
	/// This includes the tracks in the play queue, the currently playing track, and the positiong
	/// within this track. Typically used to allow a user to move between different clients/apps
	/// while retaining the same play queue.
	/// Since Subsonic 1.12.0.
	/// </summary>
	/// <param name="id">Optional, the ID of a song in the play queue. Use one id parameter for each song in the play queue.</param>
	/// <param name="current">Optional, the ID of the currently playing song</param>
	/// <param name="position">Optional, the position in milliseconds within the currently playing song</param>
	/// <returns></returns>
	public bool SavePlayQueue(string? id = null, string? current = null, long position = -1)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Saves the state of the play queue for this user.
	/// This includes the tracks in the play queue, the currently playing track, and the positiong
	/// within this track. Typically used to allow a user to move between different clients/apps
	/// while retaining the same play queue.
	/// Uses an index instead, as this allows for uniquely identifying play queues which may have multiple copies of the same track.
	/// This is an OpenSubsonic addition.
	/// </summary>
	/// <param name="id">Optional, the ID of a song in the play queue. Use one id parameter for each song in the play queue.</param>
	/// <param name="currentIndex">Required, unless no id is provided. The 0-based index of the current playing track. This must be between 0 and length of the queue - 1 (inclusive).</param>
	/// <param name="position">Optional, the position in milliseconds within the currently playing song</param>
	/// <returns></returns>
	public bool SavePlayQueueByIndex(string? id = null, int currentIndex = -1, long position = -1)
	{
		throw new NotImplementedException();
	}

	#endregion

	#region Similar Songs

	/// <summary>
	/// Finds a path of songs connecting a start song to an end song, navigating throw audio similarity space.
	/// This is an OpenSubsonic addition.
	/// </summary>
	/// <param name="startSongId">The ID of the starting song.</param>
	/// <param name="endSongId">The ID of the ending/target song.</param>
	/// <param name="count">Optional, maximum number of songs in the path.</param>
	/// <returns></returns>
	public bool FindSonicPath(string startSongId, string endSongId, int count = 25)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Returns a random collection of songs from the given artist and similar artists, using data from Last.fm.
	/// Typically used for artist radio features.
	/// Since Subsonic 1.11.0.
	/// </summary>
	/// <param name="id">The artist, album, or song ID.</param>
	/// <param name="count">Optional, the max number of songs to return. Default is 50.</param>
	/// <returns></returns>
	public bool GetSimilarSongs(string id, int count = 50)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Similar to GetSimilarSongs, but organises music according to ID3 tags.
	/// Since Subsonic 1.11.0.
	/// </summary>
	/// <param name="id">The artist ID.</param>
	/// <param name="count">Optional, the max number of songs to return. Default is 50.</param>
	/// <returns></returns>
	public bool GetSimilarSongs2(string id, int count = 50)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Returns tracks that are sonically similar to a given track, based on audio analysis.
	/// Results are ordered from most similar to least similar. Each result includes a normalised
	/// similarity score to the query track. Higher values indicate a greater similarity, with 1.0
	/// meaning it is the exact same song and 0.0 meaning the most different.
	/// This is an OpenSubsonic addition.
	/// </summary>
	/// <param name="id">The ID of the song.</param>
	/// <param name="count">Optional, the max number of similar tracks to return.</param>
	/// <returns></returns>
	public bool GetSonicSimilarTracks(string id, int count = 10)
	{
		throw new NotImplementedException();
	}

	#endregion

	#region Metadata

	#region Bookmarks

	/// <summary>
	/// Creates or updates a bookmark (a position within a media file). Bookmarks are personal and not visible to other users.
	/// Since Subsonic 1.9.0.
	/// </summary>
	/// <param name="id">ID of the media file to bookmark. If a bookmark already exists for this file, it will be overwritten.</param>
	/// <param name="position">The position (in milliseconds) within the media file.</param>
	/// <param name="comment">Optional, a user-defined comment.</param>
	/// <returns>True if succeeded, false otherwise</returns>
	public bool CreateBookmark(string id, int position, string? comment = null)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Creates or updates a bookmark (a position within a media file).
	/// Since Subsonic 1.9.0.
	/// </summary>
	/// <param name="id">ID of the media file for which to delete the bookmark. Other users' bookmarks are not affected.</param>
	/// <returns></returns>
	/// <exception cref="NotImplementedException"></exception>
	public bool DeleteBookmark(string id)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Returns all bookmarks for this user. A bookmark is a position within a certain media file.
	/// Since Subsonic 1.9.0.
	/// </summary>
	/// <returns></returns>
	public bool GetBookmarks()
	{
		throw new NotImplementedException();
	}

	#endregion

	/// <summary>
	/// Returns a cover art image.
	/// Since Subsonic 1.0.0.
	/// </summary>
	/// <param name="id">The coverArt ID.</param>
	/// <param name="size">Optional, scale image to this size</param>
	public string? GetCoverArt(string id, int size = -1)
	{
		var parameters = new Dictionary<string, string>
		{
			["id"] = id
		};
		if (size > 0) parameters["size"] = size.ToString();

		return BuildUrl("getCoverArt.view", parameters);
	}

	#region Lyrics

	/// <summary>
	/// Searches for and returns lyrics for a given song.
	/// </summary>
	/// <param name="artist">The artist name.</param>
	/// <param name="title">The song title.</param>
	/// <returns></returns>
	public bool GetLyrics(string? artist = null, string? title = null)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Retrieves all structured lyrics from the server for a given song. The lyrics can come from embedded tags (SYLT/USLT), LRC file/text file, or any other external source.
	/// This is an OpenSubsonic addition.
	/// </summary>
	/// <param name="id">The track ID.</param>
	/// <param name="enhanced">
	/// 	Option. When true, the response includes cueLine arrays, cue byteStart/byteEnd offsets into cueLine.value, and non-main kind tracks (translations, pronunciations).
	/// 	When false or omitted, only kind="main" entries are returned with no cueLine data.
	/// 	Added in songLyrics version 2.
	/// </param>
	/// <returns></returns>
	public bool GetLyricsBySongId(string id, bool? enhanced = false)
	{
		throw new NotImplementedException();
	}

	#endregion

	#endregion

	#endregion

	#region Music Collections and Library

	/// <summary>
	/// Initiates a rescan of the media libraries.
	/// </summary>
	/// <returns></returns>
	public bool StartScan()
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Returns the current status for media library scanning.
	/// Since Subsonic 1.15.0.
	/// </summary>
	/// <returns></returns>
	public bool GetScanStatus()
	{
		throw new NotImplementedException();
	}


	/// <summary>
	/// Returns a listing of all files in a music directory. Typically used to get a list of albums for an artist or a list of songs for an album.
	/// Since Subsonic 1.0.0.
	/// </summary>
	/// <param name="id">A string which uniquely identifies the music folder. Obtained by calls to GetIndexes or GetMusicDirectory.</param>
	/// <returns></returns>
	/// <exception cref="NotImplementedException"></exception>
	public bool GetMusicDirectory(string id)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Returns all configured top-level music folders. Takes no extra parameters.
	/// Since Subsonic 1.0.0.
	/// </summary>
	/// <returns></returns>
	public bool GetMusicFolders()
	{
		throw new NotImplementedException();
	}

	#region Filters

	/// <summary>
	/// Returns albums, artists, and songs matching the given search criteria. Supports paging through the result.
	/// Since Subsonic 1.4.0.
	/// </summary>
	/// <param name="query">Search query.</param>
	/// <param name="artistCount">Optional, the maximum number of artists to return. Default is 20.</param>
	/// <param name="artistOffset">Optional, the search result offset for artists. Used for paging. Default is 0.</param>
	/// <param name="albumCount">Optional, the maximum number of albums to return. Default is 20.</param>
	/// <param name="albumOffset">Optional, the search result offset for albums. Used for paging. Default is 0.</param>
	/// <param name="songCount">Optional, the maximum number of songs to return. Default is 20.</param>
	/// <param name="songOffset">Optional, the search result offset for songs. Used for paging. Default is 0.</param>
	/// <param name="musicFolderId">
	/// Optional, only return results from the music folder with the given ID. See GetMusicFolders.
	/// Since Subsonic 1.12.0.
	/// </param>
	/// <returns></returns>
	public bool Search(string query, int artistCount = 20, int artistOffset = 0, int albumCount = 20, int albumOffset = 0, int songCount = 20, int songOffset = 0, string? musicFolderId = null)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Returns albums, artists, and songs matching the given search criteria. Supports paging through the result.
	/// Music is organised according to ID3 tags.
	/// Since Subsonic 1.8.0.
	/// </summary>
	/// <param name="query">Search query.</param>
	/// <param name="artistCount">Optional, the maximum number of artists to return. Default is 20.</param>
	/// <param name="artistOffset">Optional, the search result offset for artists. Used for paging. Default is 0.</param>
	/// <param name="albumCount">Optional, the maximum number of albums to return. Default is 20.</param>
	/// <param name="albumOffset">Optional, the search result offset for albums. Used for paging. Default is 0.</param>
	/// <param name="songCount">Optional, the maximum number of songs to return. Default is 20.</param>
	/// <param name="songOffset">Optional, the search result offset for songs. Used for paging. Default is 0.</param>
	/// <param name="musicFolderId">
	/// Optional, only return results from the music folder with the given ID. See GetMusicFolders.
	/// Since Subsonic 1.12.0.
	/// </param>
	/// <returns></returns>
	public bool Search2(string query, int artistCount = 20, int artistOffset = 0, int albumCount = 20, int albumOffset = 0, int songCount = 20, int songOffset = 0, string? musicFolderId = null)
	{
		throw new NotImplementedException();
	}


	/// <summary>
	/// Sets the rating for a music file.
	/// Since Subsonic 1.6.0.
	/// </summary>
	/// <param name="id">A string which uniquely identifies the file or folder to rate.</param>
	/// <param name="rating">The rating between 1 and 5 (inclusive), or 0 to remove the rating.</param>
	/// <returns></returns>
	public bool SetRating(string id, int rating)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Attaches a star to a song, album, or artist.
	/// Since Subsonic 1.8.0.
	/// </summary>
	/// <param name="id">Optional, the ID of the file or folder to star. Multiple parameters allowed.</param>
	/// <param name="albumId">
	/// Optional, the ID of an album to star. 
	/// Use this rather than id if the client accesses the media collection according to ID3 tags rather than file structure.
	/// Multiple parameters allowed.
	/// </param>
	/// <param name="artistId">
	/// Optional, the ID of an artist to star.
	/// Use this rather than id if the client accesses the media collection according to ID3 tags rather than file structure.
	/// Multiple parameters allowed.
	/// </param>
	/// <returns></returns>
	public bool Star(string? id = null, string? albumId = null, string? artistId = null)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Removes a star to a song, album, or artist.
	/// Since Subsonic 1.8.0.
	/// </summary>
	/// <param name="id">Optional, the ID of the file or folder to unstar. Multiple parameters allowed.</param>
	/// <param name="albumId">
	/// Optional, the ID of an album to unstar. 
	/// Use this rather than id if the client accesses the media collection according to ID3 tags rather than file structure.
	/// Multiple parameters allowed.
	/// </param>
	/// <param name="artistId">
	/// Optional, the ID of an artist to unstar.
	/// Use this rather than id if the client accesses the media collection according to ID3 tags rather than file structure.
	/// Multiple parameters allowed.
	/// </param>
	/// <returns></returns>
	public bool Unstar(string? id = null, string? albumId = null, string? artistId = null)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Returns starred songs, albums, and artists.
	/// Since Subsonic 1.8.0.
	/// </summary>
	/// <param name="musicFolderId">
	/// 	Optional, only return results from the music folder with the given ID. See GetMusicFolders.
	/// 	Since Subsonic 1.12.0.
	/// </param>
	/// <returns></returns>
	public bool GetStarred(string? musicFolderId = null)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Similar to GetStarred, but organises music according to ID3 tags.
	/// Since Subsonic 1.8.0.
	/// </summary>
	/// <param name="musicFolderId">
	/// 	Optional, only return results from the music folder with the given ID. See GetMusicFolders.
	/// 	Since Subsonic 1.12.0.
	/// </param>
	/// <returns></returns>
	public bool GetStarred2(string? musicFolderId = null)
	{
		throw new NotImplementedException();
	}

	#endregion

	#region Playlists

	/// <summary>
	/// Returns a listing of files in a saved playlist.
	/// Since Subsonic 1.0.0.
	/// </summary>
	/// <param name="id">ID of the playlist to return as obtained by GetPlaylists.</param>
	/// <returns></returns>
	public bool GetPlaylist(string id)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Returns all playlists a user is allowed to play.
	/// Since Subsonic 1.0.0.
	/// </summary>
	/// <param name="username">
	/// 	Optional. Return playlists for this user rather than for the authenticated user. The authenticated user must have admin role if this parameter is used.
	/// 	Since Subsonic 1.8.0.
	/// </param>
	/// <returns></returns>
	public bool GetPlaylists(string? username = null)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Creates (or updates) a playlist.
	/// Since Subsonic 1.2.0.
	/// </summary>
	/// <param name="playlistId">The playlist ID.</param>
	/// <param name="name">The human-readable name of the playlist.</param>
	/// <param name="songId">Optional, ID of a song in the playlist. Use one songId parameter for each song in the playlist.</param>
	/// <returns>True if succeeded, false otherwise</returns>
	public bool CreatePlaylist(string? playlistId = null, string? name = null, string? songId = null)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Updates a playlist. Only the owner of a playlist is allowed to update it.
	/// Since Subsonic 1.8.0.
	/// </summary>
	/// <param name="playlistId">The playlis ID.</param>
	/// <param name="name">Optional, the human-readable name of the playlist.</param>
	/// <param name="comment">Optional, the playlist comment.</param>
	/// <param name="isPublic">Optional, true if the playlist should be visible to all users, false otherwise.</param>
	/// <param name="songIdToAdd">Optional, add the song with this ID to the playlist. Multiple parameters allowed.</param>
	/// <param name="songIndexToRemove">Optional, remove the song at this position in the playlist. Multiple parameters allowed.</param>
	/// <returns></returns>
	public bool UpdatePlaylist(string playlistId, string? name = null, string? comment = null, bool isPublic = false, string? songIdToAdd = null, string? songIndexToRemove = null)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Deletes a saved playlist.
	/// Since Subsonic 1.2.0.
	/// </summary>
	/// <param name="id">ID of the playlist to delete, as obtained by getPlaylists.</param>
	/// <returns></returns>
	public bool DeletePlaylist(string id)
	{
		throw new NotImplementedException();
	}

	#endregion

	#region Albums

	/// <summary>
	/// Returns details for an album, including a list of songs. This method organises music according to ID3 tags.
	/// Since Subsonic 1.8.0.
	/// </summary>
	/// <param name="id">The album ID.</param>
	/// <returns></returns>
	public bool GetAlbum(string id)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Returns album notes, image URLs, etc. using data from Last.fm.
	/// Since Subsonic 1.14.0.
	/// </summary>
	/// <param name="id">The album ID or song ID.</param>
	/// <returns></returns>
	public bool GetAlbumInfo(string id)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Similar to GetAlbumInfo, but organises music according to ID3 tags.
	/// Since Subsonic 1.14.0.
	/// </summary>
	/// <param name="id">The album ID or song ID.</param>
	/// <returns></returns>
	public bool GetAlbumInfo2(string id)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Returns a list of random, newest, highest rated, etc. albums. Similar to the album lists on the home page of the Subsonic web interface.
	/// Since Subsonic 1.2.0.
	/// </summary>
	/// <param name="type">
	/// 	The list type.
	/// 	Must be on eof the following: "random", "newest", "highest", "frequent", "recent". 
	/// 	Since Subsonic 1.8.0, you can also use "alphabeticalByName" or "alphabeticalByArtist" to page through all albumc alphabetically,
	/// 	and "starred" to retrieve starred albums.
	/// 	Since Subsonic 1.10.1, you can use "byYear" and "byGenre" to list albums in a given year range or genre.
	/// </param>
	/// <param name="size">Optional, the number of albums to return. Max 500, default is 10.</param>
	/// <param name="offset">Optional, the list offset. Useful if you, for example, want to page through the list of newest albums. Default is 0.</param>
	/// <param name="fromYear">Required if type is byYear. The first year in the range. If fromYear > toYear, a reverse chronological list is returned.</param>
	/// <param name="toYear">Required if type is byYear. The last year in the range.</param>
	/// <param name="genre">Required if type is byGenre. The name of the genre, e.g. "Rock".</param>
	/// <param name="musicFolderId">
	/// 	Optional, only return albums in the music folder with the given ID. See GetMusicFolders.
	/// 	Since Subsonic 1.11.0.
	/// </param>
	/// <returns></returns>
	public bool GetAlbumList(
		string type, int size = 10, int offset = 0,
		int fromYear = 0, int toYear = 0, string? genre = null,
		string? musicFolderId = null 
	)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Similar to GetAlbumList, but organises music according to ID3 tags.
	/// Since Subsonic 1.8.0.
	/// </summary>
	/// <param name="type">
	/// 	The list type.
	/// 	Must be on eof the following: "random", "newest", "highest", "frequent", "recent". 
	/// 	Since Subsonic 1.8.0, you can also use "alphabeticalByName" or "alphabeticalByArtist" to page through all albumc alphabetically,
	/// 	and "starred" to retrieve starred albums.
	/// 	Since Subsonic 1.10.1, you can use "byYear" and "byGenre" to list albums in a given year range or genre.
	/// </param>
	/// <param name="size">Optional, the number of albums to return. Max 500, default is 10.</param>
	/// <param name="offset">Optional, the list offset. Useful if you, for example, want to page through the list of newest albums. Default is 0.</param>
	/// <param name="fromYear">Required if type is byYear. The first year in the range. If fromYear > toYear, a reverse chronological list is returned.</param>
	/// <param name="toYear">Required if type is byYear. The last year in the range.</param>
	/// <param name="genre">Required if type is byGenre. The name of the genre, e.g. "Rock".</param>
	/// <param name="musicFolderId">
	/// 	Optional, only return albums in the music folder with the given ID. See GetMusicFolders.
	/// 	Since Subsonic 1.11.0.
	/// </param>
	/// <returns></returns>
	public bool GetAlbumList2(
		string type, int size = 10, int offset = 0,
		int fromYear = 0, int toYear = 0, string? genre = null,
		string? musicFolderId = null 
	)
	{
		throw new NotImplementedException();
	}

	#endregion

	#region Artists

	/// <summary>
	/// Returns an indexed structure of all artists.
	/// Since Subsonic 1.0.0.
	/// </summary>
	/// <param name="musicFolderId">Optional, only return artists in the music folder with the given ID. See GetMusicFolders.</param>
	/// <param name="ifModifiedSince">Optional, only return a result if the artist collection has changed since the given time (in milliseconds since 1 Jan 1970).</param>
	/// <returns></returns>
	public bool GetIndexes(string? musicFolderId = null, string? ifModifiedSince = null)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Returns details for an artist, including a list of albums. This method organises music according to ID3 tags.
	/// Since Subsonic 1.8.0.
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	public bool GetArtist(string id)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Returns artist info with biography, image URLs, and similar artists, using data from Last.fm.
	/// Since Subsonic 1.11.0.
	/// </summary>
	/// <param name="id">The artist, album, or song ID.</param>
	/// <param name="count">Optional, max number of similar artists to return. Default is 20.</param>
	/// <param name="includeNotPresent">Optional, whether to return artists that are not present in the media library. Default is false.</param>
	/// <returns></returns>
	public bool GetArtistInfo(string id, int count = 0, bool includeNotPresent = false)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Similar to getArtistInfo, but organises music according to ID3 tags.
	/// Since Subsonic 1.11.0.
	/// </summary>
	/// <param name="id">The artist, album, or song ID.</param>
	/// <param name="count">Optional, max number of similar artists to return. Default is 20.</param>
	/// <param name="includeNotPresent">Optional, whether to return artists that are not present in the media library. Default is false.</param>
	/// <returns></returns>
	public bool GetArtistInfo2(string id, int count = 0, bool includeNotPresent = false)
	{
		throw new NotImplementedException();
	}
	
	/// <summary>
	/// Similar to GetIndexes(), but organises music according to ID3 tags.
	/// Since Subsonic 1.8.0.
	/// </summary>
	/// <param name="musicFolderId">Optional, whether to return only artists in the music folder with the given ID. See GetMusicFolders.</param>
	/// <returns></returns>
	public bool GetArtists(string? musicFolderId = null)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Returns top songs for the given artist, using data from Last.fm.
	/// Since Subsonic 1.13.0.
	/// </summary>
	/// <param name="artist">Required, unless id is provided. The artist name.</param>
	/// <param name="id">
	/// 	Optional, the artist ID. 
	/// 	Requires the OpenSubsonic TopSongsByArtistId extension.
	/// </param>
	/// <param name="count">Optional, the max number of songs to return. Default is 50.</param>
	/// <returns></returns>
	/// <exception cref="NotImplementedException"></exception>
	public bool GetTopSongs(string? artist = null, string? id = null, int count = 50)
	{
		throw new NotImplementedException();
	}

	#endregion

	#region Genres

	/// <summary>
	/// Returns all genres.
	/// Since Subsonic 1.9.0.
	/// </summary>
	/// <returns></returns>
	public bool GetGenres()
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Returns songs in a given genre.
	/// Since Subsonic 1.9.0.
	/// </summary>
	/// <param name="genre">The genre, as returned by GetGenres.</param>
	/// <param name="count">Optional, the maximum number of songs to return. The maximum is 500, the default is 10.</param>
	/// <param name="offset">Optional, the offset. Useful if you want to page through the songs in a genre.</param>
	/// <param name="musicFolderId">
	/// 	Optional, only return albums in the music folder with the given ID. See GetMusicFolders.
	/// 	Since Subsonic 1.12.0.
	/// </param>
	/// <returns></returns>
	public bool GetSongsByGenre(string genre, int count = 10, int offset = 0, string? musicFolderId = null)
	{
		throw new NotImplementedException();
	}

	#endregion

	#endregion

	#region Sharing and Streaming

	#region Shares

	/// <summary>
	/// Returns information about shared media this user is allowed to manage.
	/// Since Subsonic 1.6.0.
	/// </summary>
	/// <returns></returns>
	public bool GetShares()
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Creates a public URL that can be used by anyone to stream music or video from the server. 
	/// The URL is short and suitable for posting on Facebook, Twitter, etc.
	/// Note: The user must be authorised to share.
	/// Since Subsonic 1.6.0.
	/// </summary>
	/// <param name="id">ID of a song, album, or video to share.</param>
	/// <param name="description">A user-defined description that will be displayed to people visiting the shared media.</param>
	/// <param name="expires">The time at which the share expires. Given as milliseconds since 1970.</param>
	/// <returns></returns>
	public bool CreateShare(string id, string? description = null, long? expires = 0)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Updates the description and/or expiration date for an existing share.
	/// Since Subsonic 1.6.0.
	/// </summary>
	/// <param name="id">ID of the share to update.</param>
	/// <param name="description">Optional, a user-defined description that will be displayed to people visiting the shared media.</param>
	/// <param name="expires">Optional, the time at which the share expires. Given as milliseconds since 1970, or zero to remove the expiration.</param>
	/// <returns></returns>
	public bool UpdateShare(string id, string? description = null, string? expires = null)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Deletes an existing share.
	/// Since Subsonic 1.6.0.
	/// </summary>
	/// <param name="id">ID of the share to delete.</param>
	/// <returns></returns>
	public bool DeleteShare(string id)
	{
		throw new NotImplementedException();
	}

	#endregion

	#region Radio Stations

	/// <summary>
	/// Returns all internet radio stations. Takes no extra parameters.
	/// Since Subsonic 1.9.0.
	/// </summary>
	/// <returns></returns>
	public bool GetInternetRadioStations()
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Adds a new internet radio station. Only users with admin privileges are allowed to call this method.
	/// Since Subsonic 1.16.0.
	/// </summary>
	/// <param name="streamUrl">The stream URL for the station.</param>
	/// <param name="name">The user-defined name for the station.</param>
	/// <param name="homepageUrl">The home page URL for the station.</param>
	/// <returns>True if succeeded, false otherwise</returns>
	public bool CreateInternetRadioStation(Uri streamUrl, string name, Uri? homepageUrl = null)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Updates an existing internet radio station. Only users with admin privileges are allowed to call this method.
	/// Since Subsonic 1.16.0.
	/// </summary>
	/// <param name="id">The ID of the station.</param>
	/// <param name="streamUrl">The stream URL for the station.</param>
	/// <param name="name">The user-defined name for the station.</param>
	/// <param name="homepageUrl">The home page URL for the station.</param>
	/// <returns></returns>
	public bool UpdateInternetRadioStation(string id, Uri streamUrl, string name, Uri? homepageUrl)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Deletes an existing internet radio station. Only users with admin privileges are allowed to call this method.
	/// Since Subsonic 1.16.0.
	/// </summary>
	/// <param name="id">The ID for the station.</param>
	/// <returns></returns>
	public bool DeleteInternetRadioStation(string id)
	{
		throw new NotImplementedException();
	}

	#endregion

	#region Podcasts

	/// <summary>
	/// Returns details for a podcast episode.
	/// This is an OpenSubsonic addition.
	/// </summary>
	/// <returns></returns>
	public bool GetPodcastEpisode()
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Returns all Podcast channels the server subscribes to, and (optionally) their episodes.
	/// This method can also be used to return details for only one channel - refer to the id parameter.
	/// A typical use case for this method would be to first retrieve all channels without episodes,
	/// and then retrieve all episodes for the single channel the user selects.
	/// Since Subsonic 1.6.0.
	/// </summary>
	/// <param name="includeEpisodes">
	/// 	Optional, whether to include Podcast episodes in the returned result.
	/// 	Since Subsonic 1.9.0.
	/// </param>
	/// <param name="id">
	/// 	Optional, return only the Podcast channel with this ID.
	/// 	Since Subsonic 1.9.0.
	/// </param>
	/// <returns></returns>
	public bool GetPodcasts(bool includeEpisodes = false, string? id = null)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Returns the most recently published Podcast episodes.
	/// Since Subsonic 1.13.0.
	/// </summary>
	/// <param name="count">Optional, the maximum number of episodes to return.</param>
	/// <returns></returns>
	public bool GetNewestPodcasts(int count = 20)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Adds a new Podcast channel. Note: The user must be authorised for Podcast administration.
	/// Since Subsonic 1.9.0.
	/// </summary>
	/// <param name="url"></param>
	/// <returns></returns>
	public bool CreatePodcastChannel(Uri url)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Deletes a Podcast channel.
	/// Note: The user must be authorised for Podcast administration.
	/// Since Subsonic 1.9.0.
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	public bool DeletePodcastChannel(string id)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Request the server to start downloading a given Podcast episode.
	/// Note: The user must be authorised for Podcast administration.
	/// Since Subsonic 1.9.0.
	/// </summary>
	/// <param name="id">A string which uniquely identifies the file to stream. Obtained by calls to GetMusicDirectory.</param>
	/// <returns></returns>
	public bool DownloadPodcastEpisode(string id)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Deletes a Podcast episode.
	/// Note: The user must be authorised for Podcast administration.
	/// Since Subsonic 1.9.0.
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	public bool DeletePodcastEpisode(string id)
	{
		throw new NotImplementedException();
	}

	/// <summary>
	/// Requests the server to check for new Podcast episodes.
	/// Note: The user must be authorised for Podcast administration.
	/// Since Subsonic 1.9.0.
	/// </summary>
	/// <returns></returns>
	public bool RefreshPodcasts()
	{
		throw new NotImplementedException();
	}

	#endregion

	#endregion

	#endregion
}
