
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

#region GitHub API Sample

// This app calls the GitHub API to get information about the projects under the .NET Foundation umbrella.
// The endpoint is https://api.github.com/orgs/dotnet/repos
// To retrieve information, it makes a HTTP GET request. Browsers also make HTTP GET requests,
// so you can paste this URL into your browser address bar to see what information you'll be
// receiving and processing.

// Use the HttpClient class to make HTTP requests. HttpClient supports only async methods for its
// long-running APIs.

// Create a HttpClient instance
using HttpClient client = new();
// We set the Accept header in the request message, which indicates the content types (expressed as
// MIME types) the sender is able to understand.
// In a request message, the server uses content negotiation (the mechanism by which the best
// representation of a given resource is chosen) to select one of the proposals and informs the
// client of the choice with the Content-Type response header.
// In responses, it provides information about which content types the server can understand in
// messages to the requested resource, so that the content type can be used in subsequent requests
// to the resource.
// We first clear any Accept header values
client.DefaultRequestHeaders.Accept.Clear();
// Specifying 'application/vnd.github.v3+json' tells the GitHub REST API to return responses
// formatted for version 3 of its API.
client.DefaultRequestHeaders.Accept.Add(
	// This class represents a media type with an additional quality factor (representing its
	// relative preference on a scale of 0-1).
	new MediaTypeWithQualityHeaderValue("application/vnd.github.v3+json"));
// We also set the User-Agent header, which is a characteristic string that lets servers and network
// peers identify the application, operating system, vendor, and/or version of the requesting
// user agent.
// The GitHub API requires all requests to include a User-Agent header; requests without one are
// rejected with HTTP 403 Forbidden. You can set this value to any descriptive identifier for your
// application or GitHub username.
client.DefaultRequestHeaders.Add("User-Agent", ".NET Foundation Repository Reporter");

// var repositories = await ProcessRepositoriesAsync(client);

// foreach (var repo in repositories ?? Enumerable.Empty<Repository>())
// {
// 	Console.WriteLine($"Name: {repo.Name}");
//     Console.WriteLine($"Homepage: {repo.Homepage}");
//     Console.WriteLine($"GitHub: {repo.GitHubHomeUrl}");
//     Console.WriteLine($"Description: {repo.Description}");
//     Console.WriteLine($"Watchers: {repo.Watchers:#,0}");
//     Console.WriteLine($"Last push: {repo.LastPush}");
//     Console.WriteLine();
// }

static async Task<List<Repository>> ProcessRepositoriesAsync(HttpClient client)
{
	// Call the GitHub endpoint that returns a list of all repositories
	// under the .NET foundation organisation
	// Await the task returned from calling HttpClient.GetStringAsync(String). This method sends a
	// HTTP GET request to the specified URI. The body of the responses is returned as a String,
	// which is available when the task completes.
	// var json = await client.GetStringAsync("https://api.github.com/orgs/dotnet/repos");

	// Console.Write(json);

	// The first argument to GetFromJsonAsync is an await expression.
	// The next parameter, requestUri, is optional and doesn't have to be provided if it was already
	// specified when creating the client object.
	// The last optional parameter, the CancellationToken, is omitted in this snippet.
	// In this example, we're deserialising to a List<Repository>, because the JSON represents a
	// collection of repository objects.
	var repositories = await client.GetFromJsonAsync<List<Repository>>("https://api.github.com/orgs/dotnet/repos");
	return repositories ?? new();
}

#endregion

#region Navidrome API Sample

var naviClient = new NavidromeClient("http://100.96.189.78:4533", "ratzac", "C00k!e_ratzac?");

Console.WriteLine("Pinging...");
var ping = await naviClient.Ping();
Console.WriteLine("Ping finished!");
if (ping is not null)
{
	Console.WriteLine($"Status: {ping.Status}");
	Console.WriteLine($"Version: {ping.Version}");
	Console.WriteLine($"Type: {ping.Type}");
	Console.WriteLine($"Server Version: {ping.ServerVersion}");
	Console.WriteLine($"Is OpenSubsonic: {ping.OpenSubsonic}");
}
else Console.WriteLine("Ping response is null!");

Console.WriteLine("Fetching 10 random songs...\n------------------------------------------------------------");
var rndSongsResp = await naviClient.GetRandomSongs();
Console.WriteLine("GetRandomSongs finished!");
if (rndSongsResp?.RandomSongs?.Songs is not null)
{
	Console.WriteLine("Songs:");
	foreach (Song randomSong in rndSongsResp.RandomSongs.Songs)
	{
		Console.WriteLine($"ID: {randomSong.Id}");
		Console.WriteLine($"Parent: {randomSong.Parent}");
		Console.WriteLine($"Title: {randomSong.Title}");
		Console.WriteLine($"Album: {randomSong.Album}");
		Console.WriteLine($"Artist: {randomSong.Artist}");
		Console.WriteLine($"Year: {randomSong.Year}");
		Console.WriteLine($"Genre: {randomSong.Genre}");
		Console.WriteLine($"Duration: {randomSong.Duration}");
		Console.WriteLine("------------------------------------------------------------");
	}
}
else Console.WriteLine("Random songs response is null!");

public class NavidromeClient
{
	private readonly HttpClient _http;
	private readonly string _baseUrl;
	private readonly string _username;
	private readonly string _password;

	public NavidromeClient(string serverUrl, string username, string password)
	{
		_baseUrl = serverUrl.TrimEnd('/');
		_username = username;
		_password = password;
		_http = new HttpClient();
	}



	/// <summary>
	/// For each REST call to the OpenSubsonic API, if we are to use the token (MD5) for authentication,
	/// we must generate a random string called the 'salt', which we send as parameter 's'.
	/// The salt must be at least six characters.
	/// </summary>
	/// <returns></returns>
	private string GetSalt() =>
		// Take 6 bytes in hexadecimal representation and convert it to a lowercase string.
		Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(6)).ToLower();
	
	/// <summary>
	/// Get the MD5-hashed token for authentication.
	/// </summary>
	/// <param name="salt">The salt to use</param>
	/// <returns>A lowercase string representing the MD5-hashed token.</returns>
	private string GetToken(string salt)
	{
		// Create an instance of the MD5 hashing algorithm
		using var md5 = MD5.Create();
		// Hash the password and salt
		var hash = md5.ComputeHash(Encoding.UTF8.GetBytes(_password + salt));
		return Convert.ToHexString(hash).ToLower();
	}
	

	/// <summary>
	/// Construct the URL that the client is to send to the API
	/// </summary>
	/// <param name="endpoint">The API endpoint</param>
	/// <param name="extraParams">An optional dictionary of extra parameters, null by default</param>
	/// <returns>A string representing the URL that will be sent to the API</returns>
	private string BuildUrl(string endpoint, Dictionary<string, string>? extraParams = null)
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
		var query = $"u={_username}&t={token}&s={salt}&v=1.16.1&c=myapp&f=json";
		// Add any extra parameters
		if (extraParams is not null)
			query += "&" + string.Join("&", extraParams.Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value)}"));

		return $"{_baseUrl}/rest/{endpoint}?{query}";
	}



	/// <summary>
	/// Ping the server to test connectivity.
	/// </summary>
	/// <returns>The JsonElement with the data</returns>
	public async Task<SubsonicResponse?> Ping()
	{
		// The '.view' suffic allows clients to explicitly request a structured view of the data.
		// It signals to the server to return a standardised XML or JSON response rather than
		// binary data or some other format.
		// var response = await _http.GetStringAsync(BuildUrl("ping.view"));
		// Console.WriteLine(response);

		var response = await _http.GetFromJsonAsync<SubsonicRoot<SubsonicResponse>>(BuildUrl("ping.view"));
		return response?.SubsonicResponse;
	}

	/// <summary>
	/// Get a number of random songs from the server.
	/// </summary>
	/// <param name="size">Optional parameter, the number of songs to retrive. 10 by default</param>
	/// <returns>The JsonElement with the data</returns>
	public async Task<SubsonicResponse_RandomSongs?> GetRandomSongs(int size = 10)
	{
		var url = BuildUrl("getRandomSongs.view", new() { ["size"] = size.ToString() });
		var response = await _http.GetFromJsonAsync<SubsonicRoot<SubsonicResponse_RandomSongs>>(url);
		return response?.SubsonicResponse;
	}
}

#endregion
