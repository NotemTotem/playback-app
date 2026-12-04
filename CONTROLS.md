This file contains a definition and detailing of various UI elements.

**Icon**
An icon can either be defined by StreamGeometry or an Image.\
Icons can also be buttons that lead to another page or open a pop-up.

**Label**
A label is comprised of an icon (optional) and text (required).\
The icon can be positioned either to the left or right of the text.\
Labels may also be buttons that redirect to other pages.\
When the space is not wide enough to display the text, shrink the label to show only the icon (if present).

**Music Item**
A music item is used to display some sort of song/song collection item stored on the app (e.g. a song, an album, an artist, a genre).\
A music item is comprised of:
- An image (optional)
- A name (required)
- A dictionary of main metadata, mapping a metadata type to a label; each entry in the dictionary is to be displayed on its own line (optional)
- A dictionary of secondary metadata; each entry in the dictionary is to be displayed inline (e.g. 'value1 | value2 | value3 | ...) (optional)
- Favourite button (optional)
- Rating button (optional)
- Edit metadata button (optional)

The alignment of the image relative to the information (e.g. on top of, beside) should be configurable, as should the alignment of the metadata (e.g. left, centre).\
The buttons, if present, can be placed either horizontally or vertically. Buttons can also be positioned below/above the text (if horizontal) or to the furthest left/right side (if vertical).

**Search Bar**
A search bar should always be bound to some collection of music items. These are the items that it will search through.

**Pop-Up**
A pop-up is an overlaid window.\
Pop-ups may be positioned in the centre of the screen (pop-up window), or they may be positioned next to the button that opens them (pop-up tooltip).

**Table**
A table consists of a menu bar (optional), header (optional) and the body (required).\
It is used to display lists of music items, text (e.g. genre names), or other objects.\
The header contains the column names, whether they be text or icons.\
The menu bar contains a search bar, a button to open configuration options, a button to open filter options, and a button to open sort options. Each of these buttons opens a pop-up window\
The configuration options are:
- Infinite scroll or paginated
	- Items per page
- Size
- Row borders
- Column borders
- Alternate row colours
You can also configure the columns and their sizes based on the relevant metadata:
- Row index (default)
- Image
- Title
- Title (artist)
- Title (combined) (default)
- Duration (default)
- Album (default)
- Artist (default)
- Composer
- Date
- Genre (default)
- Year (default)
- Disc number
- Track number
- Last played
- BPM
- Date added
- Play count
- Size
- Favourite (default)
- Rating

The filter options include (where relevant):
- Is favourited
- Rating
- Artist
- Genre

You can sort by any of the relevant metadata, and a choice of ascending or descending order.

**Grid**
A grid consists of a menu bar (optional) and the body (required).\
The body is a grid of music items.\
The menu bar contains a search bar, a button to open configuration options, a button to open filter options, and a button to open sort options.\

**Carousel**
A carousel consists of a menu bar (optional) and a body (required).\
The body displays only one music item at a time, with buttons for progressing to the previous or the next on either side.\
There are options for how the carousel will utilise extra space. The music item can be left aligned, centre aligned, or right aligned horizontally, and top aligned, centre aligned, or bottom aligned vertically.\
The background can also be styled, either based on the music item's image, the determined mood of a music item, or a solid colour.

**Pane**
All panes consist of a header bar (optional) and a body (required).\
The header bar contains only the title (a label) and is stacked on top of the body. The header may also be a button that redirects to a page.

**Panels**
The panels are the docks which, by default, are on the left and right of the screen.\
The left panel is composed of three non-negotiable elements:
- The menu bar; contains search bar and forward/backward buttons
- The navigation menu
- The playlists widget

The left panel can be collapsed or hidden.\
When collapsed, the left panel will no longer show the search bar, though the forward/backward buttons will still be present. The playlists widget will also become a playlists button instead (part of the navigation menu).

The right panel can be customised with panes by the user.\
Each pane can be sized vertically by the user, though the panes cannot extend beyond the height of the panel itself.\
The right panel can be hidden, but not collapsed.

**Media Controls**
A media control object consists of buttons that, in some way, affect the media being played.\
A media control object may contain the following buttons:
- Repeat (opens a small pop-up asking the user to set the number of repeats or infinite loop)
- Previous song
- Play/pause song
- Next song
- Shufffle
- Full screen mode/minimise
- Sleep timer (opens a pop-up tooltip asking the user to set either a countdown, a number of songs, or a time)
- DJ mode
- Equaliser
- Volume slider
- Play next
- Play after queue

There are two types of media control buttons that determine their position and size in the layout: primary and secondary. Primary buttons are larger and placed inline on top of the smaller, secondary buttons (also inline). Buttons can be left-, centre-, or right-aligned.

**Footer**
The footer is a floating dock at the bottom of the screen.\
On its left-most side are the media control buttons.\
On its right-most side are the buttons for hiding/collapsing/showing the panels, and to open the settings pop-up window.\
In the middle is the music item being played. There is also a playback bar beneath the music item.
