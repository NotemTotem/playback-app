
YouTube (YT) has its own API, but is not well-suited for out purposes as it centres on videos rather than audio tracks. Instead, we'll be looking at YouTube Music (YM). We can communicate with YM through HTTP requests/responses, as we do with the media servers.\
Unfortunately, Google has not published any documentation regarding the endpoints that YM uses, nor how YM requests and responses are constructed and what we should expect to find in them, so we need to figure this out for ourself.\
Some information in this and other related documents has been sourced from:
- The [ytmusicapi docs](https://ytmusicapi.readthedocs.io/en/stable/)
- This [InnerTube description](https://github.com/IarChep/MeeTube/blob/master/docs/INNERTUBE_API.md)

All official YT surfaces use InnerTube (IT), also known as 'youtubei'. This is the API used to manage the requests and responses, particularly the JSON data sent and received.\
When it comes to transporting data, we must send it to some host URL, depending on the surface. For our purposes, we will be using `music.youtube.com`. From this, we construct a HTTPS link: `https://<host>/youtubei/v1/<endpoint>?prettyPrint=false` (note that `prettyPrint` simply refers to the styling/spacing of the JSON output, not anything actually functional).

The basic actions that a client may implement are:
- Searching a query and getting search suggestions
- Getting artist information and releases
- Getting user information
- Getting albums
- Getting song metadata
- Getting queues
- Getting lyrics
- Getting moods and genres playlists
- Getting latest charts
- Getting library contents: playlists, songs, artists, albums, subscriptions, podcasts, channels
- Adding/removing library content: rating songs, albums, and playlists, and subscring/unsubscribing to and from artists
- Getting and modifying play history
- Creating and deleting playlists
- Modifying playlists: editing metadata, adding/moving/removing tracks
- Getting playlist contents

# Requests
When we send a request, we need to send the URL, the headers, and the paylod.\
The URL is `https://<host>/youtubei/v1/<endpoint>?prettyPrint=false`, as described earlier.\
There are lots of different headers that may be included. The ones that are likely necessary (or at least generally required) are:
- `Content-Type`: identifies that the body is JSON. The value for this is `application/json`
- `X-YouTube-Client-Name`: this is a number that identifies the client context sending the request (e.g. the YT website, the YM website, the Android app). For WEB_REMIX (the YM website), we use the number 67. Refer to [here](https://github.com/IarChep/MeeTube/blob/master/docs/INNERTUBE_API.md) for others
- `X-YouTube-Client-Version`: the client version, e.g. 1.20261208.11.00
- `User-Agent`: identifies the browser/client
- `Origin` or `X-Origin`: identifies the YM origin, i.e. "https://music.youtube.com"
- `Referer`: the referring page, i.e. "https://music.youtube.com"
- `X-Goog-Visitor-Id`: the visitor/session context
- For authorisation: `Authorization:` (Bearer or SAPISIDHASH), `X-Goog-AuthUser:0`, `X-Goog-PageId`, `X-Origin`, `X-YouTube-Bootstrap-Logged-In:true`

When we send a request, we must also have a `context` JSON object in the body.\
The minimum viable object we need to send ([source](https://github.com/IarChep/MeeTube/blob/master/docs/INNERTUBE_API.md)):
```json
{
	"context": {
		"client": {
			"clientName": "IOS",
			"clientVersion": "20.49.6",
			"hl": "en", "gl": "US",
			// mobile clients also send: deviceMake, deviceModel, osName, osVersion,
			// androidSdkVersion (ANDROID), platform ("MOBILE"/"TV"/"DESKTOP")
			"visitorData": "<optional base64-protobuf>"
		},
		"user": { "lockedSafetyMode": false },
		"request": { "useSsl": true, "internalExperimentFlags": [] }
	}
}
```
We may also have an `adSignalsInfo` object or a `clickTracking` object in the `context` object, but these typically aren't necessary. We may also have a `suggestStats` object next to the `context` object, but this similarly isn't typically necessary.

For the `params` strings, we use hard-coded known constants.\
For instance, for search filters, we have:
- Artists: `EgWKAQIg`
- Albums: `EgWKAQIY`
- Songs: `EgWKAQII`
- Videos: `EgWKAQIQ`
- Episodes: `EgWKAQJIA`
- Profiles: `EgWKAQJYA`
- Playlists: `EgIQAw`
- Podcasts: `EgWKAQJQA`

Note that when using the params field for searching, we see that it has the structure of `<filter_code><enc_query>%3D%3D`, where `<filter_code>` is one of the codes defined above and `<enc_query>` is the query encoded. To find this encoded query, we can just take it from the HTTP response.

# Responses
Let's break down the basic elements of what we can expect to see in a response.

Throughout a response object, you may see some fields with relatively vague names attached to some string value that looks like an ID (some of which are Base64 encoded).\
These fields are usually some sort of tracking/telemetry used by YT to identify and measure interactions, and are generally used for analytics, experimentation, and interaction tracking. When it comes to making a YM client, it is unlikely that most of these will be used.\
These fields are:
- `trackingParams`: used to identify and measure interaction with particular UI elements or content
- `clickTrackingParams`: tracking context associated with a clickable action
- `impressionEndpoints`: endpoints associated with impression tracking (recording each time a digital ad or other unit of content is displayed to a user)
- `feedbackEndpoints`: endpoints for reporting feedback
- `serviceEndpoint`: backend endpoint for performing some action/service
- `navigationEndpoint`: contains details about some action that is used for navigation or content-opening

Responses typically have a `responseContext` object within them, which typically have a `responseId` field.\
We may also have:
- `visitorData`: identifies a visitor/session context
- `serviceTrackingParams`: a list metadata objects used to provide tracking/telemetry information to backend services (e.g. feedback, client-side performance metrics, error reporting)
- `mainAppWebResponseContext`: context specific to the main web application response
- `webResponseContextExtensionData`: additional response metadata
- `maxAgeSeconds`: cache lifetime information
- `consistencyTokenJar`: consistency tokens
- `clickTrackingParams`: mentioned earlier, used to track information associated with interactions.

Inside a respone object, you may find a `continuations` array, which typically contains within it one object which holds data that may be used to 'continue' the response, so to speak. By 'continue', we mean retrieving more content from the current page/section without actually having to repeat the original request.\
This object is may be a `nextContinuationData` object (which retrieves subsequent content), a `reloadContinuationData` object (which reloads or refreshes content using a continuation token), or a `timedContinuationData` object (which requests additional content according to some timing interval). These objects typically contain a `continuation` field (which holds the continuation token) and a `clickTrackingParams` field. The token tells YM's backend which content/continuation state to retrieve, and we can use it by simply including a `continuation` field with the token in our request.

# Endpoints
The relevant endpoints, as described [in this project](https://github.com/IarChep/MeeTube/blob/master/docs/INNERTUBE_API.md), are reiterated here. All of these use `POST`.

| Endpoint | Purpose | Key body fields |
| -------- | ------- | --------------- |
| `player` | Used for playback | `videoId`, `contentCheckOk:true`, `racyCheckOk:true`, `playbackContext.contentPlaybackContext.signatureTimestamp`, `serviceIntegrityDimensions.poToken`, `params`
| `next` | Related videos, comments entry, playlist panel, metadata | `videoId`, `playlistId`, `params`, `continuation` |
| `browse` | Channels, playlists, home/feed, library/history/subscriptions, community posts | `browseId`, `params`, `continuation` |
| `search` | Search results + suggestions | `query`, `params`, `continuation` |
| `get_transcript` | Captions/transcript | `params` |
| `navigation/resolve_url` | Resolve a vanity/handle URL -> `browseId`/UCID | `url` |
| `account/accounts_list` | List owner/brand accounts (authed) | `accountReadMask`
| `subscription/subscribe`, `unsubscribe` | Channel sub toggle (authed) | `channelIds`
| `notification/get_notification_menu`, `/get_unseen_count` | Notifications (authed) | `continuation`
| `music/get_search_suggestions`, `music/get_queue` | YM-specific | `input` / `videoIds`, `playlistId`
| `att/get` | Fetch BotGuard attestation challenge | `engagementType`

# Client Contexts
`context.client.clientName` is a string in JSON (e.g. `"WEB"`, `"ANDROID"`); the matching numeric client ID goes in the `X-YouTube-Client-Name` header. Version below are as of Jan-Jun 2026.

| clientName | id | clientVersion ($\approx$ 2026) | User-Agent |
| ---------- | -- | ------------------------------ | ---------- |
| WEB | 1 | 2.20260114.08.00 | desktop Chrome |
| WEB (Safari UA) | 1 | same | Mac Safari 15.5 |
| WEB_EMBEDDED_PLAYER | 56 | 1.20260115.01.00 | desktop |
| WEB_REMIX (Music) | 67 | 1.20260114.03.00 | desktop |
| WEB_CREATOR | 62 | 1.20260114.05.00 | desktop |
| MWEB | 2 | 2.20260115.01.00 | mobile Safari/iPad |
| ANDROID | 3 | 21.02.35-21.03.36 | `com.google.android.youtube/<v> (Linux; U; Android <n>) gzip` |
| ANDROID_VR | 28 | 1.65.10 | `com.google.android.apps.youtube.vr.oculus/1.65.10 (... Quest 3 ...) gzip` |
| IOS | 5 | 20.49.6-21.03.2 | `com.google.ios.youtube/<v> (iPhone16,2; U; CPU iOS 18_...)` |
| TVHTML5 | 7 | 7.20260114.12.00 | Cobalt/SmartTV |
| TVHTML5 (downgraded) | 7 | 5.20260114 | Cobalt |
| TVHTML5_SIMPLY_EMBEDDED_PLAYER | 85 | 2.0 | TV |
| TVHTML5_SIMPLY | 75 | 1.0 | TV |
| VISIONOS | 101 | 1.02 | `com.google.ios.youtube...RealityDevice...` |

Other useful IDs are:
- `ANDROID_MUSIC=21`
- `IOS_MUSIC=26`
- `ANDROID_EMBEDDED_PLAYER=55`
- `WEB_KIDS=76`
- `ANDROID_CREATOR=14`
- `WEB_UNPLUGGED=41`

Public API keys (only needed if you send `?key=`):
- WEB: `AIzaSyAO_FJ2SlqU8Q4STEHLGCilw_Y9_11qcW8`
- WEB_REMIX: `AIzaSyC9XL3ZjWddXya6X74dJoCTL-WEYFDNX30`
- ANDROID: `AIzaSyA8eiZmM1FaDVjRy-df2KTyQ_vz_yYM39w`
- ANDROID_MUSIC: `AIzaSyAOghZGza2MQSZkY_zfZ370N-PUdXEo8AI`
- IOS: `AIzaSyB-63vPrdThhKuerbB2N_l7Kwwcxj6yUAc`
- TVHTML5: `AIzaSyDCU8hByM-4DrUqRUYnGn-3llEO78bcxq8`
