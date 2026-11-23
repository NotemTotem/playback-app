# Terms
First, let me clearly define what some specific terminology means.
A 'page' is exactly what it sounds like, dipshit.\
A 'menu' is a pop-up window. It should be layered over everything else and allows the user to interact with it (e.g. a pop-up settings menu).\
A 'dialog' is a specific type of menu that requires some type of interaction.\
A 'pane' is a movable window that displays some sort of content that can be posititioned on specific pages (and perhaps panels as well).\
A 'panel' is a collapsible, resizable collection of content that can be placed on the bottom, left, and right sides of the screen. There are only two panels, which are to be located on the left and right side of the screen by default (like sidebars). By default, the left panel contains the menu selector (which cannot be removed or changed), a search bar (also cannot be removed), forward and backward navigation arrows (cannot be changed), and a playlists widget (can be removed).

# Pages
## Home Page
This is the landing page.\
The home page should contain a number of panes displaying content. The user should be able to customise the position, size, and appearance of these panes.\
The types of panes are:
- Highlighted songs; perhaps recommendations, highly rated songs, or top songs
- Highlighted albums; same as above, but with albums
- Highlighted artists; same as above, but with artists
- Playlists; a list, grid, or carousel of playlists
- Genres; a list of genres
- Explore library; a list of randomly selected albums from the library
- Recently played; tracks that were most recently played
- Recently released; the most recently released albums
- Curated collections; playlists of similar songs (in terms of mood and genre)
- Spectrum analyser; the spectrum analyser of the currently playing song.
- Lyrics; the lyrics of the currently playing song.

When statistics are added, we can also add the statistics panes.

## Favourites Page
Displays the songs, albums, or artists that have been favourited by the user.

## Albums
Displays the user's library of albums.

## Tracks
Displays the user's library of tracks.

## Artists
Displays the user's library of artists. They should have the ability to list the artists, album artists (default option), or composers, based on track metadata.

## Genres
Displays a list of the user's genres, also including the number of unique tracks, albums, and artists in each genre.

## Playlists
Displays the user's library of playlists.

## Statistics
There are a variety of statistics that the user can view. If the user has chosen to have the statistics collected locally rather than sourced from a service like Last.fm and Libre.fm, then they also have to option to disable the collection of any of these statistics.\
Like the home page, statistics are displayed in panes, which are able to be positioned, sized, and styled by the user.

The statistics to be displayed to the user are:
- Top tracks
- Number of tracks listened to
- Top albums
- Number of albums listened to
- Top artists
- Number of artists listened to
- Distinct tracks
- Distinct albums
- Distinct artists
- Listening fingerprint (like Last.fm)
	- Concentration (how long you spend listening to your favourite artists)
	- Replay rate (how often you replay your favourite tracks)
	- Consistency (how regular your music listening patterns are)
	- Discovery rate (how many new artists were listened to)
	- Variance (how diverse is the listening, in terms of genre and mood)
- Genre chart
- Top decades
- Busiest hours

## Full-Screen Mode
This uses the whole screen to display the currently playing track, alongside selected metadata and information. All panels are collapsed and cannot be opened in this mode. The playback bar is also made inaccessible.\
All elements can either be positioned in thirds (left, middle, right) or halves (left, right).
Regarding what is displayed and how, the user has many options:
- Track information
	- The album cover
		- Can be masked to basic shapes, such as a square, circle, triangle, pentagon, etc.
		- Can be resized
	- Any track data, positioned below the album cover.
- Track lyrics
- Queue
- Related songs
- Spectrum visualiser
	- Can be separate or can be wrapped around album cover.

The background can either be based on the album cover colours or some colours associated with the mood of the currently playing song.

# Customisation and Style Rules
Most elements of the UI is to be coloured using a primary colour, a secondary colour, and a tertiary colour, which the user should be able to select. Text has its own primary, secondary, and tertiary colours which the user should also be able to select.

Any time there is a collection of songs, albums, or artists, it should be viewable in either list format (each item gets its own row, with relevant metadata displayed alongside it in different columns), grid format (items are placed in a row-column format), or carousel format (each item is displayed alone, with the user being able to scroll through them).\
For the list format, the user should be able to customise what columns of information are displayed alongside the item, and they should also be able to style basic parts of the list (e.g. adding visible line breaks, alternating row colour). Lists can also either be in a scroll or paginated format.\
For the grid format, the user should be able to customise what metadata is shown in each grid cell, and they should be able to style basic parts of the grid (e.g. adding visible cell lines, alternating cell colour). All grid cells must be the same size. Grids can also either be in a scroll or paginated format.\
For the carousel format, the user should be able to customise what metadata is shown for each item. The should be able to scroll by either side scrolling with the mouse or by using arrow buttons on either side of the carousel.\
Collections of songs, albums, and artists should also always have the option to filter, to sort, and to search the collection.\
The user should be able to refresh any collection if it is sourced from a server.