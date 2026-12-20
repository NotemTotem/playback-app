
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace VarietyAudioPlayerSample.Services.ServerClients;

public interface IClient
{
	
	static abstract void Configure(string serverUrl, Dictionary<string, string> parameters);

	HttpClient GetClient();

	string BuildUrl(string endpoint, Dictionary<string, string>? parameters);


	Task<IResponse?> GetRandomSongs(int size);
}
