This file contains a definition and detailing of various UI elements.

# Control Structure
If you are unfamiliar with creating custom controls, check out [this tutorial](https://github.com/AvaloniaUI/Avalonia.Samples/tree/main/src/Avalonia.Samples/CustomControls/RatingControlSample).\
Essentially, each custom control should have its own class in the Controls namespace. This class is where we will define the control's Avalonia properties and event handlers.\
Somewhere in the project, we have a `ResourceDictionary` Avalonia object that contains a `ControlTheme` with a `TargetType` of the target control. This `ControlTheme` has a `Template` property, which we can set to a `ControlTemplate` containing a description of how the control will be presented.\
Then, in a high-level `Visual`, we can just add a tag to present the custom control.

The only property that is shared by all of our custom controls is the fact that they should be adaptive and resizable, so it may be best for each of our custom controls to inherit from an interface that requires them to implement such a method, which can be called whenever the parent `Visual` resizes.\
When it comes to minimum dimensions, it is also worth considering the platform this is on. For desktop, it would be best to have a minimum width/height that the app window itself must be, so many of the 'minimum size' considerations that are discussed for the controls below may not need to implemented. For mobile, app sizes are fixed to the screen's aspect ratio, and so controls should be designed such that they render nicely on mobile. If this is not possible, however, then this is when the minimum sizing considerations will be useful.

Let's look at how each custom control should probably be implemented. Feel free to deviate where you feel it is necessary or would be better in actual development.

**Icon**
An icon can either be defined by StreamGeometry or an Image.\
Icons can also be buttons that lead to another page or open a pop-up.

An icon should be defined either by some StreamGeometry path or an Image, and so it should have appropriate getters and setters for each of these properties. Only one should ever be defined at a given time.\
Icons may also be buttons that redirect to another page, open a pop-up, or trigger an action. If it is possible for this be one property, this would be nice, but it may be cleaner to have this be three properties and (like with StreamGeometry and Image) only have one be allowed to have a definition at any given time.

**Label**
A label is comprised of an icon (optional) and text (required).\
The icon can be positioned either to the left or right of the text.\
Labels may also be buttons that redirect to other pages.\
When the space is not wide enough to display the text, shrink the label to show only the icon (if present).

Labels must have text and may have an icon, so these properties should be defined.\
The positioning of the icon (left or right) and the alignment of the text (left, right, and centre) should all also be available properties.\
Labels may also be buttons that redirect to other pages, open pop-ups, or trigger actions, like icons. It would be nice to ensure that if a label is a button, its icon should not be.\
When resizing a label, the text and icon should shrink in size. If there is an icon and some minimum text size threshold is reached, then the label should only display the icon. If there is no icon, then the text should stop shrinking in size and (if necessary and able to) wrap.

**Search Bar**
A search bar should always be bound to some collection of music items. These are the items that it will search through.

A search bar could pretty easily be handled by Avalonia's own text input control, `TextBox`, if not for the fact that we want to bind the search bar to a source and a `Visual`.\
The source should be some collection of music items. It is likely that this could simply be a list, enumerable, or array of music items, but it may be easier to have this container held by a specific class. This is because a specific collection of music items may need to show up multiple times on different pages, so have its own class could be a natural solution.\
The `Visual` is where the results should be displayed. When a search bar is part of a pane, it makes sense for this to be the pane's body. For the search bar in the panel, we have a number of potential solutions. This `Visual` could just be a table/grid that replaces the page context, it could be a pop-up window or tooltip, or something else.\
When resized horizontally, if the search bar goes past a minimum width threshold, it should show only the magnifying glass icon. When this icon is clicked, perhaps a pop-up overlay is opened, or the search bar stretches out; something of the sort.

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

Music items are attached to different audio sources. There should be some sort of audio source class that contains reference to where it is sourced from (e.g. imported file, local folder, media server), where in that origin it can found (e.g. file name, relative folder path, media server file ID), and there should be methods for extracting relevant metadata and information.\
When textual information is presented, it should either be the primary label (the name of the item), a secondary label (stacked metadata), or a tertiary label (listed metadata), with font size decreasing as we move down the hierarchy. The collective alignment of these labels and their icons should be a property.\
The optional image displayed alongside the item should also be able to be positioned on top of or beside (to the left or right) of the textual information.\
There are also optional buttons with a positioning and alignment property.

**Pop-Up**
A pop-up is an overlaid window.\
Pop-ups may be positioned in the centre of the screen (pop-up window), or they may be positioned next to the button that opens them (pop-up tooltip).

Pop-ups should be typically Avalonia dialogs or windows, they should be placed on the `OverlayLayer` to ensure mobile compatibility.\
Because of this, we'll probably have to create pop-up `Visuals` with our own menu bar. This menu bar should include a title and a close button.

**Table, Grid, Carousel**
All of these should probably implement some sort of collection interface. Each of these have a menu bar with a search bar, sort button, filter button, and configure button. The only configuration settings shared by all three are those that regard the music item presentation (e.g. image size, font size) and what information is shown.\
Note that the design plans do not make reference to how the user can hide and show the menu bar. Likely, this should be a fixed property set by the developer rather than one that can be customised by the user, but feel free to make this accessible to the user if you think it would be better.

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

Panes only consist of a header bar and a body.\
The header bar contains only a title, which should be a label. The design plans do not make reference to how the user can hide and show the header bar. Unlike the menu bar for tables, grids, and carousels, it would probably be better for the user to choose if they want the header bar or not. I'll leave it to you to choose a way you think is best. Perhaps you could add a button somewhere, or maybe leave it behind a context menu.
The body can be a collection, but it can also be another object, like a graph, statistic, lyrics, etc. Each object that may be a body needs its own custom control class that inherits from some marker interface.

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

There are two panels, though the only functionality they share is that they can be resized and hidden. The interface they should both inherit from should also include the relevant methods for collapsing the panel, though with the current design of the app, this will only be used by one of our panels.\
I know I also said in other design documents that the panels can be placed on the bottom/top as well as left/right, but I'll leave it to you to determine if you think this is actually worth implementing.\
When a panel is collapsed, you'll probably want to choose the content control template based on some sort of theme dictionary, or perhaps by using classes.

**Footer**
The footer is a floating dock at the bottom of the screen.\
On its left-most side are the media control buttons.\
On its right-most side are the buttons for hiding/collapsing/showing the panels, and to open the settings pop-up window.\
In the middle is the music item being played. There is also a playback bar beneath the music item.
