
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace VarietyAudioPlayerSample.Services.ServerClients;

public class NavidromeClient : IClient
{

	// This should be a singleton class
	private static Lazy<NavidromeClient> _instance;
	public static NavidromeClient Instance => _instance.Value;
	
	// The client used to interface with Navidrome
	private readonly HttpClient _httpClient;
	// The Navidrome server URL
	private readonly string _baseUrl;
	
	private readonly string _username;
	private readonly string _password;

	public static NavidromeClient Instantiate(string serverUrl, string username, string password)
	{
		Configure(serverUrl, new() { ["username"] = username, ["password"] = password });

		return Instance;
	}
	public static void Configure(string serverUrl, Dictionary<string, string> parameters)
	{
		ArgumentNullException.ThrowIfNull(parameters);

		if (!parameters.ContainsKey("username") || !parameters.ContainsKey("password"))
			throw new ArgumentException("Ensure the dictionary of parameters contains 'username' and 'password'");
		string username = parameters["username"];
		string password = parameters["password"];

		_instance = new(() => new NavidromeClient(serverUrl, username, password));
	}

	private NavidromeClient(string serverUrl, string username, string password)
	{
		_baseUrl = serverUrl.TrimEnd('/');
		_username = username;
		_password = password;
		
		_httpClient = new HttpClient();
	}

	public HttpClient GetClient()
	{
		return _httpClient;
	}



	/// <summary>
	/// For each REST call to the OpenSubsonic API, if we are to use token-based authentication (MD5),
	/// we must generate a random string called the 'salt', which we send as parameter 's'.
	/// The salt must be at least size bytes.
	/// </summary>
	/// <returns>A string, representing the salt</returns>
	private string GetSalt() =>
		// Take 6 bytes in hexadecimal and convert it to a lowercase string
		Convert.ToHexString(RandomNumberGenerator.GetBytes(6)).ToLower();

	/// <summary>
	/// Get the MD5-hashed token for authentication.
	/// </summary>
	/// <param name="salt">The salt to use</param>
	/// <returns>A lowercase string representing the MD5-hashed token</returns>
	private string GetToken(string salt)
	{
		// Create an instance of the MD5 hashing algorithm
		using var md5 = MD5.Create();
		// Hash the password and salt
		var hash = md5.ComputeHash(Encoding.UTF8.GetBytes(_password + salt));
		return Convert.ToHexString(hash).ToLower();
	}

	
	public string BuildUrl(string endpoint, Dictionary<string, string>? parameters)
	{
		var salt = GetSalt();
		var token = GetToken(salt);
		
		// These parameters come from the OpenSubsonic API
		// 'u' is the username
		// 't' is the token
		// 's' is the salt
		// 'v' is the protocol version implemented by the client (i.e. the version of the 
		// subsonic-rest-api.xsd schema used)
		// 'c' is a unique string identifying the client application
		// 'f' is used to specify the format of the data to be returned, either 'xml', 'json', or 'jsonp'
		var query = $"u={_username}&t={token}&s={salt}&v=1.16.1&c=NaviClient&f=json";
		// Add any extra parameters
		if (parameters is not null)
			query += "&" + string.Join("&", parameters.Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value)}"));

		return $"{_baseUrl}/rest/{endpoint}?{query}";
	}



	/// <summary>
	/// Get a number fo random songs from a Navidrome server.
	/// </summary>
	/// <param name="size">Optional parameter, the numbert of songs to retrieve. 10 by default.</param>
	/// <returns>The JsonElement with the data.</returns>
	public async Task<IResponse?> GetRandomSongs(int size = 10)
	{
		var url = BuildUrl("getRandomSongs.view", new() { ["size"] = size.ToString() });
		var response = await _httpClient.GetFromJsonAsync<SubsonicRoot>(url);
		return response?.SubsonicResponse;
	}

	// public async Task<IResponse?> StreamSong(string id)
	// {
	// 	var url = BuildUrl("stream.view", new() { ["id"] = id });
	// }
}
