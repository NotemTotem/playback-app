
using System.Text.Json.Serialization;

namespace PlaybackApp.Services.MediaServer.Jellyfin;


#region Base Objects

public record JF_NameGuidPair(
	string? Name = null, string Id = ""
);

/// <summary>
/// Represents an item for some sort of scheduling, typically used for controlling access
/// </summary>
public record JF_AccessSchedules(
	int? Id = null, string? UserId = "",
	JF_DayOfWeek? DayOfWeek = null, 
	double? StartHour = null, double? EndHour = null
);

/// <summary>
/// Days of the week, including options for the type of day
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_DayOfWeek
{
	Sunday, Monday, Tuesday, Wednesday, Thursday, Friday, Saturday,
	Everyday, Weekday, Weekend
}

/// <summary>
/// Types of items that may be unrated
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_UnratedItem
{
	Movie, Trailer, Series,
	Music, Book, 
	LiveTvChannel, LiveTvProgram,
	ChannelContent, Other
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_PlayAccess
{
	Full, None
}
/// <summary>
/// Options for Jellyfin's SyncPlay feature (to synchronise playback across multiple users
/// on the same server)
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_SyncPlayAccess
{
	CreateAndJoinGroups, JoinGroups, None
}

/// <summary>
/// Basic Jellyfin commands
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_GeneralCommandType
{
	MoveUp, MoveDown, MoveLeft, MoveRight,
	PageUp, PageDown,
	PreviousLetter, NextLetter,
	ToggleOsd, ToggleOsdMenu, ToggleContextMenu, ToggleStats,
	Select, Back, Guide,
	TakeScreenshot,
	SendKey, SendString,
	GoHome, GoToSettings, GoToSearch,
	VolumeUp, VolumeDown, Mute, Unmute, ToggleMute, SetVolume,
	SetAudioStreamIndex,
	ToggleFullscreen,
	DisplayContent, DisplayMessage,
	PlayMediaSource, PlayState, PlayNext, Play,
	SetShuffleQueue, SetRepeatMode, SetPlaybackOrder,
	SetMaxStreamingBitrate
}

/// <summary>
/// The type of a Jellyfin media item
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_MediaType
{
	Unknown, Video, Audio, Photo, Book
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_DLNAProfileType
{
	Audio, Video, Photo, Subtitle, Lyric
}
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_DLNACodecType
{
	Video, VideoAudio, Audio
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_Protocol
{
	File, Http, Rtmp, Rtsp, Udp, Rtp, Ftp
}
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_StreamingProtocol
{
	http, hls
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_TranscodeSeekInfoMode
{
	Auto, Bytes
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_EncodingContext
{
	Streaming, Static
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_Condition
{
	Equals, NotEquals, LessThanEqual, GreaterThanEqual, EqualsAny
}
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_Property
{
	AudioChannels, AudioBitrate, AudioProfile,
	Width, Height, Has64BitOffsets,
	PacketLength,
	VideoBitDepth, VideoBitrate, VideoFramerate, VideoLevel, VideoProfile, VideoTimestamp,
	IsAnamorphic, RefFrames,
	NumAudioStreams, NumVideoStreams, NumStreams,
	IsSecondaryAudio, AudioSampleRate, AudioBitDepth,
	VideoCodecTag,
	IsAvc, IsInterlaced,
	VideoRangeType, VideoRotation
}

/// <summary>
/// Info that Jellyfin uses for transcoding
/// </summary>
public record JF_TranscodingInfo(
	string? AudioCodec = null, string? VideoCodec = null,
	string? Container = null,
	bool? IsVideoDirect = null, bool? IsAudioDirect = null,
	int? Bitrate = null, float? Framerate = null, double? CompletionPercentage = null,
	int? Width = null, int? Height = null,
	int? AudioChannels = null,
	JF_HardwareAccelerationType? HardwareAccelerationType = null,
	JF_TranscodeReason[]? TranscodeReasons = null
);
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_TranscodeReason
{
	ContainerNotSupported,
	VideoCodecNotSupported, AudioCodecNotSupported, SubtitleCodecNotSupported,
	AudioIsExternal, SecondaryAudioNotSupported,
	VideoProfileNotSupported, VideoLevelNotSupported, VideoResolutionNotSupported,
	VideoBitDepthNotSupported, VideoFramerateNotSupported, 
	RefFramesNotSupported, AnamorphicVideoNotSupported, InterlacedVideoNotSupported,
	AudioChannelsNotSupported, AudioProfileNotSupported, 
	AudioSampleRateNotSupported, AudioBitDepthNotSupported,
	ContainerBitrateExceedsLimit,
	VideoBitrateNotSupported, AudioBitrateNotSupported,
	UnknownVideoStreamInfo, UnknownAudioStreamInfo,
	DirectPlayError,
	VideoRangeTypeNotSupported, VideoCodecTagNotSupported, VideoRotationNotSupported,
	StreamCountExceedsLimit,
}
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_HardwareAccelerationType
{
	none, amf, qsv, nvenc, v412m2m, vaapi, videotoolbox, rkmpp
}

public record JF_ExternalUrl(
	string? Name = null, string? Url = null
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_Audio
{
	Mono, Stereo, Dolby, DolbyDigital, Thx, Atmos
}
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_AudioSpatialFormat
{
	None, DolbyAtmos, DTSX
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_MetadataField
{
	Cast, Genres, ProductionLocations, Studios,
	Tags, Name, Overview, Runtime, OfficialRating
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_LocationType
{
	FileSystem, Remote, Virtual, Offline
}

#endregion


#region Settings

/// <summary>
/// Configuration details for the Jellyfin environment
/// </summary>
public record JF_Configuration(
	bool? PlayDefaultAudioTrack = null,
	bool? DisplayCollectionsView = null,  bool? HidePlayedInLatest = null,
	bool? EnableLocalPassowrd = null,
	bool? RememberAudioSelections = null,
	string[]? GroupedFolders = null, string[]? OrderedViews = null, string[]? LatestItemsExcludes = null, string[]? MyMediaExcludes = null
);

/// <summary>
/// Settings for an object or item
/// </summary>
public record JF_Policy(
	string AuthenticationProviderId, string PasswordProviderId,
	bool? IsAdministrator = null, bool? IsHidden = null, bool? IsDisabled = null,
	bool EnableCollectionManagement = false, bool EnableLyricManagement = false, bool? EnableUserPreferenceAccess = null,
	bool? EnableRemoteControlOfOtherUsers = null, bool? EnableSharedDeviceControl = null, bool? EnableRemoteAccess = null,
	bool? EnableMediaPlayback = null, bool? EnableAudioPlaybackTranscoding = null, bool? EnablePlaybackRemuxing = null,
	bool? EnableContentDeletion = null, string[]? EnableContentDeletionFromFolders = null, bool? EnableContentDownloading = null,
	bool? EnableSyncTranscoding = null, bool? EnableMediaConversion = null,
	bool? ForceRemoteSourceTranscoding = null, bool? EnablePublicSharing = null,
	string[]? EnabledDevices = null, bool? EnableAllDevices = null,
	string[]? EnabledFolders = null, bool? EnableAllFolders = null,
	int? MaxParentalRating = null, int? MaxParentalSubRating = null,
	string[]? BlockedTags = null, string[]? AllowedTags = null,
	JF_AccessSchedules[]? AccessSchedules = null,
	JF_UnratedItem[]? BlockUnratedItems = null, string[]? BlockedMediaFolders = null,
	int? InvalidLoginAttemptCount = null, int? LoginAttemptsBeforeLockout = null, int? MaxActiveSessions = null,
	int? RemoteClientBitrateLimit = null,
	JF_SyncPlayAccess? SyncPlayAccess = null
);

#region Profiles

public record JF_ProfileCondition(
	JF_Condition? Condition = null, JF_Property? Property = null,
	string? Value = null, bool? IsRequired = null
);

public record JF_DirectPlayProfile(
	string? Container = "", 
	string? AudioCodec = null, string? VideoCodec = null,
	JF_DLNAProfileType? Type = null
);

public record JF_TranscodingProfile(
	string? Container = null, JF_DLNAProfileType? Type = null,
	string? VideoCodec = null, string? AudioCodec = null,
	JF_StreamingProtocol? Protocol = null,
	bool EstimateContentLength = false, bool EnableMpegtsM2TsMode = false,
	JF_TranscodeSeekInfoMode? TranscodeSeekInfo = null,
	bool CopyTimestamps = false,
	JF_EncodingContext? Context = null,
	string? MaxAudioChannels = null, int MinSegments = 0, int SegmentLength = 0,
	JF_ProfileCondition[]? Conditions = null,
	bool EnableAudioVbrEncoding = true
);

public record JF_ContainerProfile(
	JF_DLNAProfileType? Type = null,
	JF_ProfileCondition[]? Conditions = null,
	string? Container = null, string? SubContainer = null
);

public record JF_CodecProfile(
	JF_DLNACodecType? Type = null,
	JF_ProfileCondition[]? Conditions = null, JF_ProfileCondition[]? ApplyConditions = null,
	string? Codec = null,
	string? Container = null, string? SubContainer = null
);

public record JF_DeviceProfile(
	string? Name = null, string? Id = null,
	int? MaxStreamingBitrate = null, int? MaxStaticBitrate = null,
	int? MusicStreamingTranscodingBitrate = null, int? MaxStaticMusicBitrate = null,
	JF_DirectPlayProfile[]? DirectPlayProfiles = null, JF_TranscodingProfile[]? TranscodingProfiles = null,
	JF_ContainerProfile[]? ContainerProfiles = null, JF_CodecProfile[]? CodecProfiles = null
);

#endregion

#endregion

#region Session

/// <summary>
/// Contains information about the current Jellyfin session
/// </summary>
public record JF_SessionInfoDto(
	JF_PlayState? PlayState = null,
	JF_SessionUserInfo[]? AdditionalUsers = null,
	JF_Capabilities? Capabilities = null,
	string? RemoteEndPoint = null,
	JF_MediaType[]? PlayableMediaTypes = null,
	string? Id = "", string UserId = "", string? UserName = "",
	string? Client = "",
	string? LastActivityDate = null, string? LastPlaybackCheckIn = null, string? LastPausedDate = null,
	string? DeviceName = "", string? DeviceType = "", string? DeviceId = "", bool? HasCustomDeviceName = null,
	string? ApplicationVersion = "",
	JF_Item? NowPlayingItem = null, JF_Item? NowViewingItem = null, JF_QueueItem[]? NowPlayingQueue = null,
	string? PlaylistItemId = null,
	JF_TranscodingInfo? TranscodingInfo = null,
	bool? IsActive = null,
	bool? SupportsMediaControl = null, bool? SupportsRemoteControl = null,
	string? ServerId = null, string? UserPrimaryImageTag = null,
	JF_GeneralCommandType[]? SupportedCommands = null
);

/// <summary>
/// Contains information about the current media playback state
/// </summary>
public record JF_PlayState(
	long? PositionTicks = null,
	bool? CanSeek = null, bool? IsPaused = null, 
	bool? IsMuted = null, int? VolumeLevel = null,
	int? AudioStreamIndex = null, string? MediaSourceId = null,
	JF_PlayMethod? PlayMethod = null, JF_RepeatMode? RepeatMode = null, JF_PlaybackOrder? PlaybackOrder = null
);
/// <summary>
/// The method for playing a media item
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_PlayMethod
{
	Transcode, DirectStream, DirectPlay
}
/// <summary>
/// The mode for repeating a media item
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_RepeatMode
{
	RepeatNone, RepeatAll, RepeatOne
}
/// <summary>
/// The playback order
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_PlaybackOrder
{
	Default, Shuffle
}

/// <summary>
/// The capabilities of the Jellyfin client
/// </summary>
public record JF_Capabilities(
	JF_MediaType[]? PlayableMediaTypes = null,
	JF_GeneralCommandType[]? SupportedCommands = null,
	bool? SupportsMediaControl = null, bool? SupportsPersistentIdentifier = null,
	JF_DeviceProfile? DeviceProfile = null,
	string? AppStoreUrl = null, string? IconUrl = null
);

#endregion

#region Authentication

/// <summary>
/// Expected to be returned from a successful authentication request
/// </summary>
public record JF_AuthenticationResult(
	JF_UserDto? User = null, JF_SessionInfoDto? SessionInfo = null,
	string? AccessToken = null, string? ServerId = null
);

#endregion

#region Users

/// <summary>
/// Represents a basic user object
/// </summary>
public record JF_UserDto(
	string Id = "",
	string? Name = null, string? ServerId = null, string? ServerName = null,
	string? PrimaryImageTag = null,
	string? LastLoginDate = null, string? LastActivityDate = null,
	JF_Configuration? Configuration = null, JF_Policy? Policy = null,
	bool? EnableAutoLogin = null, double? PrimaryImageAspectRatio = null
);

/// <summary>
/// Information about the user in the Jellyfin session
/// </summary>
public record JF_SessionUserInfo(
	string UserId = "", string? Username = null
);

public record JF_BaseItemPerson(
	string? Name = null, string Id = "",
	string? Role = null, JF_PersonType Type = JF_PersonType.Unknown,
	string? PrimaryImageTag = null
);
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_PersonType
{
	Unknown,
	Actor, Director,
	Composer, Writer, GuestStar,
	Producer, Conductor, Lyricist,
	Arranger, Engineer, Mixer, Remixer,
	Creator, Artist, AlbumArtist, Author,
	Illustrator, Penciller, Inker, Colorist,
	Letterer, CoverArtist, Editor, Translator,
	Narrator
}

#endregion

#region Items

public record JF_Item(
	string? Name = null, string? OriginalTitle = null, string Id = "", string? PlaylistItemId = null,
	string? ParentId = null,
	string? SortName = null, string? ForcedSortName = null,
	string? ServerId = null, string? Etag = null, string? SourceType = null,
	string? DateCreated = null, string? DateLastMediaAdded = null,
	bool? CanDelete = null, bool? CanDownload = null,
	bool? HasLyrics = null,
	string? PreferredMetadataLanguage = null, string? PreferredMetadataCountryCode = null,
	string? Container = null,
	JF_ExternalUrl[]? ExternalUrls = null,
	JF_MediaSourceInfo[]? MediaSources = null, bool? EnableMediaSourceDisplay = null,
	float? CriticRating = null, string? OfficialRating = null, string? CustomRating = null, float? CommunityRating = null,
	string? Path = null,
	string? Overview = null, string[]? Taglines = null, string[]? Genres = null,
	long? CumulativeRunTimeTicks = null, long? RunTimeTicks = null,
	JF_PlayAccess? PlayAccess = null,
	bool? IsPlaceholder = null,
	string? Number = null, 
	int? IndexNumber = null, int? IndexNumberEnd = null, int? ParentIndexNumber = null,
	bool? IsFolder = null,
	JF_BaseItemKind? Type = null,
	JF_BaseItemPerson[]? People = null,
	JF_NameGuidPair[]? GenreItems = null,
	string? ParentLogoItemId = null, string? ParentBackdropItemId = null, string? ParentBackdropImageTags = null,
	JF_UserData? UserData = null,
	int? RecursiveItemCount = null, int? ChildCount = null,
	string? Status = null, string[]? Tags = null,
	double? PrimaryImageAspectRatio = null,
	string[]? Artists = null, JF_NameGuidPair[]? ArtistItems = null,
	JF_CollectionType? CollectionType = null, string? DisplayOrder = null,
	string? AlbumId = null, string? AlbumPrimaryImageTag = null,
	string? AlbumArtist = null, JF_NameGuidPair[]? AlbumArtists = null,
	JF_MediaStream[]? MediaStreams = null,
	int? PartCount = null, int? MediaSourceCount = null,
	JF_LocationType? LocationType = null, JF_MediaType MediaType = JF_MediaType.Unknown,
	string? StartDate = null, string? EndDate = null,
	JF_MetadataField[]? LockedFields = null,
	int? SongCount = null, int? AlbumCount = null, int? ArtistCount = null,
	double? CompletionPercentage = null,
	bool? IsRepeat = null,
	JF_Audio? Audio = null,
	string? TimerId = null,
	float? NormalizationGain = null, float? AlbumNormalizationGain = null,
	string? OriginalLanguage = null
);
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_BaseItemKind
{
	AggregateFolder, BasePluginFolder, CollectionFolder, ManualPlaylistsFolder, PlaylistsFolder,
	Audio, AudioBook, Book,
	BoxSet, Channel, ChannelFolderItem,
	Episode, Folder, Genre, Movie,
	LiveTvChannel, LiveTvProgram,
	MusicAlbum, MusicArtist, MusicGenre, MusicVideo,
	Person, Photo, PhotoAlbum, Playlist,
	Program, Recording, Season, Series, Studio,
	Trailer, TvChannel, TvProgram, UserRootFolder,
	UserView, Video, Year
}
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_CollectionType
{
	unknown,
	movies, tvshows, 
	music, musicvideos, playlists,
	trailers, homevideos, boxsets, 
	books, photos, livetv,
	folders
}

/// <summary>
/// An item in a Jellyfin queue
/// </summary>
public record JF_QueueItem(
	string Id = "", string? PlaylistItemId = null
);

public record JF_MediaStream(
	string? Codec = null, string? Codectag = null,
	string? Language = null,
	string? Title = null, string? DisplayTitle = null, string? Comment = null, 
	string? TimeBase = null, string? CodecTimeBase = null,
	JF_AudioSpatialFormat AudioSpatialFormat = JF_AudioSpatialFormat.None,
	bool? IsAVC = null,
	int? BitRate = null, int? BitDepth = null, int? RefFrames = null, int? PacketLength = null, int? SampleRate = null,
	bool? IsDefault = null, bool? IsForced = null, bool? IsOriginal = null, bool? IsExternal = null,
	string? Profile = null, JF_StreamType? Type = null,
	int? Index = null, int? Score = null,
	JF_DeliveryMethod? DeliveryMethod = null, string? DeliveryUrl = null, bool? IsExternalUrl = null,
	bool? SupportsExternalStream = null, string? Path = null,
	double? Level = null
);
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_StreamType
{
	Audio, Video, Subtitle, EmbeddedImage, Data, Lyric
}
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_DeliveryMethod
{
	Encode, Embed, External, Hls, Drop
}

public record JF_MediaSourceInfo(
	JF_Protocol? Protocol = null, JF_Protocol? EncoderProtocol = null,
	string? Id = null, string? Name = null, 
	string? Path = null, string? EncoderPath = null,
	JF_MediaSourceType Type = JF_MediaSourceType.Default,
	string? Container = null,
	long? Size = null,
	bool? IsRemote = null,
	string? ETag = null,
	long? RunTimeTicks = null,
	bool? IgnoreDts = null, bool? IgnoreIndex = null,
	bool? GenPtsInput = null,
	bool? SupportsTranscoding = null, bool? SupportsDirectStream = null, bool? SupportsDirectPlay = null,
	bool? IsInfiniteStream = null, bool UseMostCompatibleTranscodingProfile = false, 
	bool? RequiresOpening = null, bool? RequiresClosing = null,
	string? OpenToken = null,
	int? BufferMs = null,
	bool? RequiresLooping = null, bool? SupportsProbing = null,
	JF_MediaStream[]? MediaStreams = null, JF_MediaAttachment[]? MediaAttachments = null,
	string[]? Formats = null,
	int? Bitrate = null, int? FallbackMaxStreamingBitrate = null,
	JF_TransportStreamTimestamp? Timestamp = null, 
	string? TranscodingUrl = null, JF_StreamingProtocol? TranscodingSubProtocol = null, string? TranscodingContainer = null,
	int? AnalyzeDurationMs = null, int? DefaultAudioStreamIndex = null,
	bool? HasSegments = null
);
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_TransportStreamTimestamp
{
	None, Zero, Valid
}
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JF_MediaSourceType
{
	Default, Grouping, Placeholder
}

public record JF_MediaAttachment(
	string? Codec = null, string? CodecTag = null,
	string? FileName = null, string? Comment = null, int? Index = null,
	string? MimeType = null, string? DeliveryUrl = null
);

/// <summary>
/// User-specific data/statistics for a Jellyfin item
/// </summary>
public record JF_UserData(
	string Key, string ItemId = "",
	double? Rating = null, double? PlayedPercentage = null,
	int? UnplayedItemCount = null, int? PlayCount = null,
	long? PlaybackPositionTicks = null,
	bool? IsFavorite = null, bool? Likes = null,
	string? LastPlayedDate = null, bool? Played = null
);

#endregion
