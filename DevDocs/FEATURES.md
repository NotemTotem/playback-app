# Feature List
## Fundamental
### Song Upload/Storage
We should have multiple options for selecting where the songs are sourced from.
The most obvious is local storage (just taking the songs from a folder). We should accept songs of various file formats (.mp3, .mp4, .wav, .ogg, .aiff, .flac, .m4a, .alac, .aac) and they should be able to play on all three main operating systems.\
When sourcing a file from local storage, we should give the user the option to either import the file into the app (and it will be moved into a directory accessible by the app) or to have the app scan/monitor a directory already on the system for music.

The other option is to source the music from a media server. We should have this capability for various media server services, such as Subsonic-based services (e.g. Navidrome), Jellyfin, Plex, Roon, Lyrion, Ampache, and Airsonic. Ideally, we should be able to support all of these, but I wouldn't be surprised if interfacing with some of these options may be more difficult or require payment (I haven't looked into it yet), so perhaps not. If the music is sourced from a media server, the user should also always have the option to refresh where relevant (e.g. library, playlists).

### Playlists
The user should be able to organise their songs into playlists. The songs should be able to be moved around in the playlist and removed from the playlist. The user should be able to name the playlist, and attach an image and a description. By default, the image could be one or multiple of the album covers for songs in the playlist (like Spotify), or it could be a template image (like Apple Music).\
By default, the UI should display (for each of the songs in the playlist):
- The song's position in the playlist
- The song's title, artist, album, and album cover
- The song's length

The user should also have the options to show:
- The song's genre
- The song's release year
- The song's disc and track numbers
- The song's BPM
- The date the song was added
- The play count of the song
- The size of the song
- The rating of the song

The user should be able to sort the playlist by the relevant descriptors above, ascending and descending.\
The user should also be able to filter the playlist by tag, rating, favourites, and artists, and the user should be able to search through the playlist.

The user should have the option to display the songs in the playlist as an infinite scroll or in pages (with control over how many items are displayed per page).

### Queue/Playback History
The user should be able to add songs or a collection of songs (e.g. playlists, albums, discographies) to the queue of songs to be played next. When adding to the queue, the user should have the option to play the song/collection directly after the currently playing song (play next), or play the song/collection after everything else in the queue has finished playing (play last). The user should also have the option to randomly shuffle song collections, and also to repeat songs/collections (whether a specified number of times or infinitely).\
The user should also have the ability to search through the queue and to clear the queue.\
Like playlists, the user should be able to choose what details are shown about the songs. By default, the details shown are:
- The song's position in the queue.
- The song's title, artist, and album cover.
- The song's length.

The user should be able to view their playback history. Like the queue, they should be able to search through and clear the playback history (note that this will not reset any data/statistics).

### Track Metadata and Information
By default, each track has the following attached editable metadata:
- Title
- Album
- Album cover
- Artist
- Album artist
- Composer
- Grouping
- Genre
- Year of release
- Position in album
- Disc number
- Compilation flag (is this song part of a compilation?)
- Rating
- BPM
- Play count (should be capable of being reset)
- Comments

The user should also be able to view the following file information:
- File type
- Duration
- File size
- Bit rate
- Sample rate
- Channels
- ID3 tag
- Encoded by
- Date modified
- Date added
- File location

The playback app also adds the following editable information to be stored alongside the music:
- Start time
- Stop time
- Skip when shuffling flag
- Volume adjustment (by default, song volume should be normalised; the user can disable this if they wish)
- Favourited

Any text descriptors that may be used for sorting should have modifiable sorting representations (e.g. changing 'The Beatles' to 'Beatles').

The user should also be able to write lyrics for the song, and they should be able to match each line to the correct time. If there are no attached lyrics, the app should fetch the lyrics from an API. At a glance, [Lyrica](https://github.com/Wilooper/Lyrica) looks good, but we'll need to look at options.

### Album Metadata
By default, each album has the following attached editable metadata:
- Title
- Album cover
- Artist
- Composer
- Grouping
- Genre
- Year of release
- Track count
- Disc count
- Compilation flag (is this song part of a compilation?)
- Rating
- BPM
- Play count (should be capable of being reset)
- Comments

The playback app also adds the following editable information to be stored alongside the album:
- Skip when shuffling flag
- Volume adjustment (by default, song volume should be normalised; the user can disable this if they wish)
- Favourited

Any text descriptors that may be used for sorting should have modifiable sorting representations (e.g. changing 'The Beatles' to 'Beatles').

### Playback Settings
Basic playback settings that the user should have control over are:
- Playback speed
- Pitch control (should have the option to preserve pitch for speed)
- Volume control

## Additional
### Stats and Breakdown
Relevant statistics should be able to accessed by the user.\
The user should have the option to have data collected locally, or to have the data be sourced from a service such as Last.fm, Libre.fm, or ListenBrainz.\
The basic data to be collected and analysed is:
- Play count of each song
- Artist plays
- Artist plays
- Genre plays
- Years
- Song mood

The user should have the option to reset locally stored data. The user should also have the choice to display data from up to a certain time frame (e.g. a week, month, year).

### Mood Analysis
Songs should have their mood analysed.\
I think this would be fun to attempt making ourselves, but if it proves to difficult (or impossible to actually do well), then we also have the option of using a tool like [Essentia](https://essentia.upf.edu/index.html) (if we take this route, this [GitHub repo](https://github.com/WB2024/Essentia-to-Metadata) looks good).

### Sleep Timer
The user should be able to set a sleep timer for an amount of time, a number of song plays, or a specific time, after which playback will pause.

### Playlist Folders
The user should be able to sort playlists into folders. These folders should be able to have names and attached images.

### Tags
The user should be able to create custom tags for songs, playlists, folders, albums, and artists. The user will then have the option to filter by these tags where relevant.

### Equaliser
The user should have control over the equaliser. They should have the option to completely control the equaliser or use a preset.\
There should be an equaliser that applies for all playback, and a equaliser for each song or song collection to be saved alongside it.