
using System;
using System.Text.Json.Serialization;

public record AuthenticationResult(
	JellyfinUserDto? User = null, JellyfinSessionInfoDto? SessionInfo = null,
	string? AccessToken = null, string? ServerId = null
);

public record ItemsResult(
	JellyfinBaseItemDto[] Items, int TotalRecordCount, int StartIndex
);

public record JellyfinUserDto(
	string Id,
	string? Name = null, string? ServerId = null, string? ServerName = null,
	string? PrimaryImageTag = null, 
	string? LastLoginDate = null, string? LastActivityDate = null,
	JellyfinConfiguration? Configuration = null, JellyfinPolicy? Policy = null,
	bool? EnableAutoLogin = null, double PrimaryImageAspectRatio = -1
);

public record JellyfinConfiguration(
	bool PlayDefaultAudioTrack, bool DisplayMissingEpisodes, bool DisplayCollectionsView, bool EnableLocalPassword,
	bool HidePlayedInLatest, bool RememberAudioSelections, bool RememberSubtitleSelections, bool EnableNextEpisodeAutoPlay,
	string[] GroupedFolders, string[] OrderedViews, string[] LatestItemsExcludes, string[] MyMediaExcludes,
	JellyfinSubtitleMode SubtitleMode,
	string? AudioLanguagePreference = null, string? CastReceiverId = null
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinSubtitleMode
{
	Default,
	Always,
	OnlyForced,
	None,
	Smart
}

public record JellyfinPolicy(
	bool IsAdministrator, bool IsHidden, bool IsDisabled, bool EnableUserPreferenceAccess,
	bool EnableRemoteControlOfOtherUsers, bool EnableSharedDeviceControl, bool EnableRemoteAccess,
	bool EnableLiveTvManagement, bool EnableLiveTvAccess, 
	bool EnableMediaPlayback, bool EnableAudioPlaybackTranscoding, bool EnableVideoPlaybackTranscoding,
	bool EnablePlaybackRemuxing, bool ForceRemoteSourceTranscoding, 
	bool EnableContentDeletion, bool EnableContentDownloading, bool EnableSyncTranscoding, bool EnableMediaConversion,
	bool EnableAllDevices, bool EnableAllChannels, bool EnableAllFolders, bool EnablePublicSharing,
	int InvalidLoginAttemptCount, int LoginAttemptsBeforeLockout, int MaxActiveSessions,
	int RemoteClientBitrateLimit,
	string AuthenticationProviderId, string PasswordResetProviderId,
	JellyfinSyncPlay SyncPlayAccess,
	bool EnableCollectionManagement = false, bool EnableSubtitleManagement = false, bool EnableLyricManagement = false,
	int? MaxParentalRating = null, int? MaxParentalSubRating = null,
	string[]? BlockedTags = null, string[]? AllowedTags = null, 
	string[]? EnableContentDeletionFromFolders = null, string[]? EnabledDevices = null, 
	string[]? EnabledChannels = null, string[]? EnabledFolders = null, string[]? BlockedMediaFolders = null, string[]? BlockedChannels = null,
	JellyfinAccessSchedules[]? AccessSchedules = null, JellyfinUnratedItem[]? BlockUnratedItems = null
);

public record JellyfinAccessSchedules(
	int Id, string UserId,  JellyfinDay DayOfWeek, double StartHour, double EndHour
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinDay
{
	Sunday,
	Monday,
	Tuesday,
	Wednesday,
	Thursday,
	Friday,
	Saturday,
	Everyday,
	Weekday,
	Weekend
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinUnratedItem
{
	Movie,
	Trailer,
	Series,
	Music,
	Book, 
	LiveTvChannel,
	LiveTvProgram,
	ChannelContent,
	Other
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinSyncPlay
{
	CreateAndJoinGroups,
	JoinGroups,
	None
}

public record JellyfinSessionInfoDto(
	string UserId, string LastActivityDate, string LastPlaybackCheckIn,
	JellyfinMediaType[] PlayableMediaTypes,
	bool IsActive, bool SupportsMediaControl, bool SupportsRemoteControl, bool HasCustomDeviceName,
	string? Id = null, string? UserName = null, string? Client = null,
	string? LastPausedDate = null,
	string? DeviceName = null, string? DeviceType = null, string? DeviceId = null,
	JellyfinPlayState? PlayState = null, JellyfinSessionUserInfo[]? AdditionalUsers = null,
	JellyfinClientCapabilities? Capabilities = null,
	JellyfinBaseItemDto? NowPlayingItem = null, JellyfinBaseItemDto? NowViewingItem = null,
	string? ApplicationVersion = null, JellyfinTranscodingInfo? TranscodingInfo = null,
	JellyfinQueueItem[]? NowPlayingQueue = null,
	string? PlaylistItemId = null, string? ServerId = null, string? UserPrimaryImageTag = null,
	JellyfinGeneralCommandType[]? SupportedCommands = null
);

public record JellyfinPlayState(
	bool CanSeek, bool IsPaused, bool IsMuted,
	JellyfinRepeatMode RepeatMode, JellyfinPlaybackOrder PlaybackOrder,
	int? PositionTicks = null, int? VolumeLevel = null, int? AudioStreamIndex = null, int? SubtitleStreamIndex = null,
	string? MediaSourceId = null, JellyfinPlayMethod? PlayMethod = null, string? LiveStreamId = null
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinPlayMethod
{
	Transcode,
	DirectStream,
	DirectPlay
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinRepeatMode
{
	RepeatNone,
	RepeatAll,
	RepeatOne
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinPlaybackOrder
{
	Default,
	Shuffle
}

public record JellyfinSessionUserInfo(
	string UserId, string? UserName = null
);

public record JellyfinClientCapabilities(
	JellyfinMediaType[] PlayableMediaTypes, JellyfinGeneralCommandType[] SupportedCommands,
	bool SupportsMediaControl, bool SupportsPersistentIdentifier,
	JellyfinDeviceProfile? DeviceProfile = null,
	string? AppStoreUrl = null, string? IconUrl = null
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinMediaType
{
	Unknown,
	Video,
	Audio,
	Photo,
	Book
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinGeneralCommandType
{
	MoveUp, MoveDown, MoveLeft, MoveRight,
	PageUp, PageDown, PreviousLetter, NextLetter,
	ToggleOsd, ToggleContextMenu, ToggleStats, Guide,
	Select, Back, GoHome, GoToSettings, GoToSearch,
	TakeScreenshot, SendKey, SendString,
	VolumeUp, VolumeDown, Mute, Unmute, ToggleMute, SetVolume,
	SetAudioStreamIndex, SetSubtitleStreamIndex, SetMaxStreamingBitrate,
	ToggleFullscreen,
	DisplayContent, DisplayMessage, 
	SetRepeatMode, SetShuffleQueue, PlayState, SetPlaybackOrder,
	ChannelUp, ChannelDown,
	PlayMediaSource, PlayTrailers, PlayNext, Play
}

public record JellyfinDeviceProfile(
	JellyfinDirectPlayProfile[] DirectPlayProfiles, JellyfinTranscodingProfile[] TranscodingProfiles,
	JellyfinContainerProfile[] ContainerProfiles, JellyfinCodecProfile[] CodecProfiles, JellyfinSubtitleProfile[] SubtitleProfiles,
	string? Name = null, string? Id = null,
	int? MaxStreamingBitrate = null, int? MaxStaticBitrate = null, int? MusicStreamingTranscodingBitrate = null, int? MaxStaticMusicBitrate = null
);

public record JellyfinDirectPlayProfile(
	string Container, JellyfinProfileType Type,
	string? AudioCodec = null, string? VideoCodec = null
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinProfileType
{
	Audio,
	Video,
	Photo,
	Subtitle,
	Lyric
}

public record JellyfinTranscodingProfile(
	string Container, JellyfinProfileType Type, 
	string VideoCodec, string AudioCodec, JellyfinStreamingProtocol Protocol,
	JellyfinProfileCondition[] Conditions,
	bool EstimateContentLength = false, bool EnableMpegtsM2TsMode = false, bool CopyTimestamps = false,
	bool EnableSubtitlesInManifest = false, bool EnableAudioVbrEncoding = true,
	string? MaxAudioChannels = null, int MinSegments = 0, int SegmentLength = 0,
	JellyfinTranscodeSeekInfo TranscodeSeekInfo = JellyfinTranscodeSeekInfo.Auto, JellyfinEncodingContext Context = JellyfinEncodingContext.Streaming
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinStreamingProtocol
{
	http,
	hls
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinTranscodeSeekInfo
{
	Auto, Bytes
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinEncodingContext
{
	Streaming, Static
}

public record JellyfinProfileCondition(
	JellyfinCondition Condition, JellyfinConidtionProperty Property,
	bool IsRequired, string? Value = null
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinCondition
{
	Equals, NotEquals, LessThanEqual, GreaterThanEqual, EqualsAny
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinConidtionProperty
{
	AudioChannels, AudioBitrate, AudioProfile,
	Width, Height,
	Has64BitOffsets, PacketLength,
	VideoBitDepth, VideoBitrate, VideoFramerate, VideoLevel, VideoProfile, VideoTimestamp,
	IsAnamorphic, RefFrames,
	NumAudioStreams, NumVideoStreams, IsSecondaryAudio,
	VideoCodecTag, IsAvc, IsInterlaced,
	AudioSampleRate, AudioBitDepth, 
	VideoRangeType, NumStreams, VideoRotation
}

public record JellyfinContainerProfile(
	JellyfinProfileType Type, JellyfinProfileCondition[] Conditions,
	string? Container = null, string? SubContainer = null
);

public record JellyfinCodecProfile(
	JellyfinCodecType Type, JellyfinProfileCondition[] Conditions, JellyfinProfileCondition[] ApplyConditions,
	string? Codec = null, string? Container = null, string? SubContainer = null
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinCodecType
{
	Video, VideoAudio, Audio
}

public record JellyfinSubtitleProfile(
	JellyfinDeliveryMethod Method,
	string? Format = null, string? DidlMode = null, string? Language = null, string? Container = null
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinDeliveryMethod
{
	Encode, Embed, External, Hls, Drop
}

public record JellyfinBaseItemDto(
	string Id, JellyfinPlayAccess PlayAccess, JellyfinBaseItemKind Type,
	string? Name = null, string? OriginalTitle = null, string? Serverid = null,
	string? Etag = null, string? SourceType = null, string? PlaylistItemId = null,
	string? DateCreated = null, string? DateLastMediaAdded = null, 
	JellyfinExtraType? ExtraType = null,
	int? AirsBeforeSeasonNumber = null, int? AirsAfterSeeasonNumber = null, int? AirsBeforeEpisodeNumber = null,
	bool? CanDelete = null, bool? CanDownload = null, bool? HasLyrics = null, bool? HasSubtitles = null,
	string? PreferredMetadataLanguage = null, string? PreferredMetadataCountryCode = null,
	string? Container = null, string? SortName = null, string? ForcedSortName = null,
	JellyfinVideo3DFormat? Video3DFormat = null,
	string? PremiereDate = null,
	JellyfinExternalUrl[]? ExternalUrls = null,
	JellyfinMediaSourceInfo[]? MediaSources = null,
	float? CriticRating = null, string? CustomRating = null, string? OfficialRating = null, float? CommunityRating = null,
	string[]? ProductionLocations = null, string? Path = null,
	bool? EnableMediaSourceDisplay = null,
	string? ChannelId = null, string? ChannelName = null,
	string? Overview = null, string[]? Taglines = null, string[]? Genres = null,
	long? CumulativeRunTimeTicks = null, long? RunTimeTicks = null,
	string? AspectRatio = null, int? ProductionYear = null, bool? IsPlaceHolder = null,
	string? Number = null, string? ChannelNumber = null, 
	int? IndexNumber = null, int? IndexNumberEnd = null, int? ParentIndexNumber = null,
	JellyfinMediaUrl[]? RemoteTrailers = null,
	bool? IsHD = null, bool? IsFolder = null, string? ParentId = null,
	JellfyinBaseItemPerson[]? People = null, JellyfinNameGuidPair[]? Studios = null, JellyfinNameGuidPair[]? GenreItems = null,
	string? ParentLogoItemId = null, string? ParentBackdropItemId = null, string[]? ParentBackdropImageTags = null,
	int? LocalTrailerCount = null,
	JellyfinUserData? UserData = null,
	int? RecursiveItemCount = null, int? ChildCount = null,
	string? SeriesName = null, string? SeriesId = null, string? SeasonId = null,
	int? SpecialFeatureCount = null,
	string? DisplayPreferencesId = null, string? Status = null, string? AirTime = null,
	JellyfinDay[]? AirDays = null, string[]? Tags = null,
	double? PrimaryImageAspectRatio = null,
	string[]? Artists = null, JellyfinNameGuidPair[]? ArtistItems = null,
	string? Album = null, string? AlbumId = null, string? AlbumPrimaryImageTag = null,
	JellyfinCollectionType? CollectionType = null, string? DisplayOrder = null, string? SeriesPrimaryImageTag = null,
	string? AlbumArtist = null, JellyfinNameGuidPair[]? AlbumArtists = null,
	string? SeasonName = null, JellyfinMediaStream[]? MediaStreams = null,
	JellyfinVideoType? VideoType = null,
	int? PartCount = null, int? MediaSourceCount = null,
	string[]? BackdropImageTags = null, string[]? ScreenshotImageTags = null,
	string? ParentLogoImageTag = null, string? ParentArtItemId = null, string? ParentArtImageTag = null,
	string? ParentThumbItemId = null, string? ParentThumbImageTag = null, string? ParentPrimaryImageItemId = null, string? ParentPrimaryImageTag = null,
	string? SeriesThumbImageTag = null, string? SeriesStudio = null, 
	JellyfinChapterInfo[]? Chapters = null, 
	JellyfinLocationType? LocationType = null, JellyfinIsoType? IsoType = null, JellyfinMediaType? MediaType = null,
	string? EndDate = null, 
	JellyfinMetadataField[]? LockedFields = null,
	int? TrailerCount = null, int? MovieCount = null, int? SeriesCount = null,
	int? ProgramCount = null, int? EpisodeCount = null, int? SongCount = null,
	int? AlbumCount = null, int? ArtistCount = null, int? MusicVideoCount = null,
	bool? LockData = null,
	int? Width = null, int? Height = null,
	string? CameraMake = null, string? CameraModel = null,
	string? Software = null, double? ExposureTime = null, double? FocalLength = null,
	JellyfinImageOrientation? ImageOrientation = null, double? Aperture = null, double? ShutterSpeed = null,
	double? Latitude = null, double? Longitude = null, double? Altitude = null, int? IsoSpeedRating = null,
	string? SeriesTimerid = null, string? ProgramId = null, string? ChannelPrimaryImageTag = null,
	string? StartDate = null,
	double? CompletionPercentage = null, bool? IsRepeat = null,
	string? EpisodeTitle = null, JellyfinChannelType? ChannelType = null, JellfyinAudioChannelType? Audio = null,
	bool? IsMovie = null, bool? IsSports = null, bool? IsSeries = null, bool? IsLive = null, bool? IsNews = null,
	bool? IsKids = null, bool? IsPremiere = null,
	string? TimerId = null, float? NormalizationGain = null, float? AlbumNormalizationGain = null,
	string? OriginalLanguage = null
)
{
	public override string ToString()
	{
		string retStr = $"Jellyfin BaseItemDto\n-----------------------\nId: {Id}";
		if (Name is not null) retStr += $"\nName: {Name}";
		if (AlbumArtist is not null) retStr += $"\nArtist: {AlbumArtist}";

		return retStr;
	}
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinExtraType
{
	Unknown,
	Clip, Trailer,
	BehindTheScenes, DeletedScene,
	Interview, Scene, Sample,
	ThemeSong, ThemeVideo, Featurette, Short
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinVideo3DFormat
{
	HalfSideBySide, FullSideBySide,
	FullTopAndBottom, HalfTopAndBottom,
	MVC
}

public record JellyfinExternalUrl(
	string? Name = null, string? Url = null
);

public record JellyfinMediaSourceInfo(
	JellyfinProtocol Protocol, JellyfinMediaSourceType Type, JellyfinStreamingProtocol TranscodingSubProtocol,
	bool IsRemote, bool ReadAtNativeFramerate, bool IgnoreDts, bool IgnoreIndex, bool GenPtsInput,
	bool SupportsTranscoding, bool SupportsDirectStream, bool SupportsDirectPlay, bool IsInfiniteStream,
	bool RequiresOpening, bool RequiresClosing, bool RequiresLooping, bool SupportsProbing, bool HasSegments,
	bool UseMostCompatibleTranscodingProfile = false,
	string? Id = null, string? Path = null, string? OpenToken = null, string? LiveStreamId = null,
	string? EncoderPath = null, JellyfinProtocol? EncoderProtocol = null,
	string? Container = null, string? Name = null, string? ETag = null,
	int? Size = null, long? RunTimeTicks = null, int? BufferMs = null,
	JellyfinVideoType? VideoType = null, JellyfinIsoType? IsoType = null, JellyfinVideo3DFormat? Video3DFormat = null,
	JellyfinMediaStream[]? MediaStreams = null, JellyfinMediaAttachment[]? MediaAttachments = null,
	string[]? Formats = null,
	int? Bitrate = null, int? FallbackMaxStreamingBitrate = null,
	JellyfinTimestamp? Timestamp = null,
	string? TranscodingUrl = null, string? TranscodingContainer = null,
	int? AnalyzeDurationMs = null, int? DefaultAudioStreamIndex = null, int? DefaultSubtitleStreamIndex = null
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinProtocol
{
	File, Http, Rtmp, Rtsp, Udp, Rtp, Ftp
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinMediaSourceType
{
	Default,
	Grouping, Placholder
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinVideoType
{
	VideoFile, Iso, Dvd, BluRay
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinIsoType
{
	Dvd, BluRay
}

public record JellyfinMediaStream(
	bool IsInterlaced, bool IsDefault, bool IsForced, bool IsHearingImpaired, bool IsOriginal, bool IsExternal,
	bool IsTextSubtitleStream, bool SupportsExternalStream,
	JellyfinType Type,
	int Index,
	bool? IsAVC = null, bool? IsAnamorphic = null,
	string? Codec = null, string? CodecTag = null, string? Language = null, 
	string? ColorRange = null, string? ColorSpace = null, string? ColorTransfer = null, string? ColorPrimaries = null,
	int? DvVersionMajor = null, int? DvVersionMinor = null, int? DvProfile = null, int? DvLevel = null,
	int? RpuPresentFlag = null, int? ElPresentFlag = null, int? BlPresentFlag = null, int? DvBlSignalCompatibilityId = null,
	int? Rotation = null,
	string? Comment = null, string? TimeBase = null, JellyfinTranscodingProfile? CodecTimeBase = null,
	string? Title = null, string? VideoDoViTitle = null,
	bool? Hdr10PlusPresentFlag = null,
	string? LocalizedUndefined = null, string? LocalizedDefault = null, string? LocalizedForced = null,
	string? LocalizedExternal = null, string? LocalizedHearingImpaired = null, string? LocalizedLanguage = null, string? LocalizedOriginal = null,
	string? DisplayTitle = null, string? NalLengthSize = null, string? ChannelLayout = null,
	int? BitRate = null, int? BitDepth = null, int? RefFrames = null, 
	int? PacketLength = null, int? Channels = null, int? SampleRate = null,
	int? Height = null, int? Width = null, int? Score = null,
	float? AverageFrameRate = null, float? RealFrameRate = null, float? ReferenceFrameRate = null,
	double? Level = null,
	string? Profile = null, string? AspectRatio = null, string? Path = null, string? PixelFormat = null,
	JellyfinDeliveryMethod? DeliveryMethod = null, string? DeliveryUrl = null, bool? IsExternalUrl = null,
	JellyfinVideoRange VideoRange = JellyfinVideoRange.Unknown, JellyfinVideoRangeType VideoRangeType = JellyfinVideoRangeType.Unknown,
	JellyfinAudioSpatialFormat AudioSpatialFormat = JellyfinAudioSpatialFormat.None
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinVideoRange
{
	Unknown, SDR, HDR
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinVideoRangeType
{
	Unknown,
	SDR, HDR10, HLG, 
	DOVI, DOVIWithHDR10, DOVIWithHLG, DOVIWithSDR,
	DOVIWithEL, DOVIWithHDR10Plus, DOVIWithELHDR10Plus,
	DOVIInvalid, HDR10Plus
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinAudioSpatialFormat
{
	None, DolbyAtmos, DTSX
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinType
{
	Audio, Video, Subtitle, EmbeddedImage, Data, Lyric
}

public record JellyfinMediaAttachment(
	int Index,
	string? Codec = null, string? CodecTag = null,
	string? Comment = null, string? FileName = null,
	string? MimeType = null, string? DeliveryType = null
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinTimestamp
{
	None, Zero, Valid
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinPlayAccess
{
	Full, None
}

public record JellyfinMediaUrl(
	string? Url = null, string? Name = null
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinBaseItemKind
{
	AggregateFolder, Audio, AudioBook, BasePluginFolder, Book, BoxSet,
	Channel, ChannelFolderItem, CollectionFolder, Episode, Folder, Genre,
	ManualPlaylistsFolder, Movie, LiveTvChannel, LiveTvProgram,
	MusicAlbum, MusicArtist, MusicGenre, MusicVideo, 
	Person, Photo, PhotoAlbum, Playlist, PlaylistsFolder, Program,
	Recording, Season, Series, Studio, Trailer, TvChannel, TvProgram, 
	UserRootFolder, UserView, Video, Year
}

public record JellfyinBaseItemPerson(
	string Id,
	string? Name = null, string? Role = null, JellyfinPersonType Type = JellyfinPersonType.Unknown,
	string? PrimaryImageTag = null
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinPersonType
{
	Unknown,
	Actor, Director, Composer, Writer, GuestStar, Producer, Conductor, Lyricist,
	Arranger, Engineer, Mixer, Remixer, Creator, Artist, AlbumArtist, Author,
	Illustrator, Penciller, Inker, Colorist, Letterer, CoverArtist, Editor, Translator,
	Narrator
}

public record JellyfinNameGuidPair(
	string Id, string? Name = null
);

public record JellyfinUserData(
	int PlaybackPositionTicks, int PlayCount, bool IsFavorite, bool Played,
	string Key, string ItemId,
	double? Rating = null, double? PlayedPercentage = null, int? UnplayedItemCount = null,
	bool? Likes = null, string? LastPlayedDate = null
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinCollectionType
{
	unknown,
	movies, tvshows, music, musicvideos, trailers,
	homevideos, boxsets, books, photos, livetv, playlists, folders
}

public record JellyfinChapterInfo(
	int StartPositionTicks, string ImageDateModified,
	string? Name = null, string? ImagePath = null, string? ImageTag = null
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinLocationType
{
	FileSystem, Remote, Virtual, Offline
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinMetadataField
{
	Cast, Genres, ProductionLocations,
	Studios, Tags, Name,
	Overview, Runtime, OfficialRating
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinImageOrientation
{
	TopLeft, TopRight, BottomRight, BottomLeft, LeftTop, RightTop, RightBottom, LeftBottom
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinChannelType
{
	TV, Radio
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellfyinAudioChannelType
{
	Mono, Stereo, Dolby, DolbyDigital, Thx, Atmos
}

public record JellyfinTranscodingInfo(
	bool IsVideoDirect, bool IsAudioDirect,
	string? AudioCodec = null, string? VideoCodec = null, string? Container = null,
	int? Bitrate = null, float? Framerate = null, double? CompletionPercentage = null,
	int? Width = null, int? Height = null, int? AudioChannels = null, 
	JellyfinHardwareAccelerationType? HardwareAccelerationType = null,
	JellyfinTranscodeReason[]? TranscodeReasons = null
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinHardwareAccelerationType
{
	none, amf, qsv, nvenc, v412m2m, vaapi, videotoolbox, rkmpp
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinTranscodeReason
{
	ContainerNotSupported,
	VideoCodecNotSupported,
	AudioCodecNotSupported,
	SubtitleCodecNotSupported,
	AudioIsExternal,
	SecondaryAudioNotSupported,
	VideoProfileNotSupported,
	VideoResolutionNotSupported,
	VideoBitDepthNotSupported,
	VideoFramerateNotSupported,
	RefFramesNotSupported,
	AnamorphicVideoNotSupported,
	InterlacedVideoNotSupported,
	AudioChannelsNotSupported,
	AudioProfileNotSupported,
	ContainerBitrateExceedsLimit,
	VideoBitrateNotSupported,
	AudioBitrateNotSupported,
	UnknownVideoStreamInfo,
	UnknownAudioStreamInfo,
	DirectPlayError,
	VideoRangeTypeNotSupported,
	VideoCodecTagNotSupported,
	StreamCountExceedsLimit,
	VideoRotationNotSupported
}

public record JellyfinQueueItem(
	string Id, string? PlaylistItemId = null
);

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinSortOrder
{
	Ascending,
	Descending
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinItemFields
{
	AirTime, CanDelete, CanDownload, ChannelInfo,
	Chapters, Trickplay, ChildCount, CumulativeRunTimeTicks,
	CustomRating, DateCreated, DateLastMediaAdded, DisplayPreferencesId,
	Etag, ExternalUrls, Genres, ItemCounts, MediaSourceCount,
	MediaSources, OriginalTitle, Overview, ParentId, Path, People,
	PlayAccess, ProductionLocations, ProviderIds, PrimaryImageAspectRatio,
	RecursiveItemCount, Settings, SeriesStudio, SortName, SpecialEpisodeNumbers,
	Studios, Taglines, Tags, RemoteTrailers, MediaStreams, SeasonUserData,
	DateLastRefreshed, DateLastSaved, RefreshState,
	ChannelImage, EnableMediaSourceDisplay, Width, Height, ExtraIds,
	LocalTrailerCount, IsHD, SpecialFeatureCount
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinItemFilters
{
	IsFolder, IsNotFolder,
	IsUnplayed, IsPlayed,
	IsFavorite, IsResumable,
	Likes, Dislikes, IsFavoriteOrLikes
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JellyfinItemSortBy
{
	Default, AiredEpisodeOrder, Album, AlbumArtist, Artist,
	DateCreated, OfficialRating, DatePlayed, PremiereDate, StartDate, SortName,
	Name, Random, Runtime, CommunityRating, ProductionYear, PlayCount,
	CriticRating, IsFolder, IsUnplayed, IsPlayed, SeriesSortName,
	VideoBitRate, AirTime, Studio, IsFavoriteOrLiked, DateLastContentAdded, SeriesDatePlayed,
	ParentIndexNumber, IndexNumber
}
