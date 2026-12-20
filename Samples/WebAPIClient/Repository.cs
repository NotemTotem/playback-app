
// This class is used to represent the JSON object returned from the GitHub API. You'll use this
// to display a list of repository names.
// The JSON for a repository object contains dozens of properties, but only the Name property will
// be deserialised. The serialiser automatically ignores JSON properties for which there is no match
// in the target class.
using System.Text.Json.Serialization;

public record class Repository(
	string Name,
	string Description,
	[property: JsonPropertyName("html_url")] Uri GitHubHomeUrl,
	Uri Homepage,
	int Watchers,
	[property: JsonPropertyName("pushed_at")] DateTime LastPushUtc
	)
{
	public DateTime LastPush => LastPushUtc.ToLocalTime();
}
