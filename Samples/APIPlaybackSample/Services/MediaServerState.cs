
using CommunityToolkit.Mvvm.ComponentModel;

namespace APIPlaybackSample.Services;

/// <summary>
/// MediaServerState holds the currently authenticated media server client.
/// This is a singleton.
/// </summary>
public partial class MediaServerState : ObservableObject
{
	[ObservableProperty] public partial IMediaServerClient? SelectedClient { get; set; }
	[ObservableProperty] public partial ServerType? ServerType { get; set; }

	[ObservableProperty] public partial string? ClientName { get; set; }
	[ObservableProperty] public partial string? Version { get; set; }

	[ObservableProperty] public partial string? ServerUrl { get; set; }
	[ObservableProperty] public partial string? Username { get; set; }
	[ObservableProperty] public partial string? Password { get; set; }
	[ObservableProperty] public partial string? ApiKey { get; set; }
}
