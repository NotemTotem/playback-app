
There are a number of elements we need to work on for this app.\
The most obvious is the controls. The [design plan](https://whimsical.com/zac-s-workspace526/playback-app-DUG3zsY4hx5o1cgPjXBbeQ) details a design that can be easily built out of numerous custom controls using Avalonia's layouts, so when we design each of these custom controls, it should not be difficult to construct adaptive and visually-pleasing pages.\
We also need the backend. This includes the local backend (e.g. locally-stored data/statistics, locally-stored files/folders) and the server backend (e.g. media server integration).

We will be using an Avalonia Cross-Platform app, following the MVVM structure. We will also need a Services namespace (e.g. for dealing with the server backend) and a Controls namespace (for custom controls).

# First Steps
## Custom Controls
We will need somebody to begin setting up the custom controls.\
This means they will have to set up the Resizable interface that all custom control classes are to implement. After this point, we may begin working on the custom controls.\
At this point in time, it is natural to begin with the basic custom controls, e.g. icons and labels.

## Backend
First and foremost, the backend includes ensuring that the audio player works and is able to source audio files from various places.\
Locally, the user must be able to select a file that the app will store a reference to, a folder that the app will monitor, a file that the app will copy and move into a local directory, or a folder that the app will extract audio files from and copy into a local directory (including the hierarchy, i.e. folder structure).\
Externally, the user must be able to connect to a media server, which will expose their songs, playlists, artists, etc. for the app to work with. At any point in time, the user must also be able to disconnect from this media server. They should have the option for a partial disconect (the app still has knowledge of what songs are sourced from the media server and stores all data) or a full disconnect (the app purges itself of any reference to songs, playlists, etc. that come from the media server).\
In both cases, the user should be able to edit song metadata, playlists, etc. and have these changes persist. Both of these methods of sourcing audio should coexist, so the user should be able to have locally-sourced songs and externally-sourced songs together in their library, in playlists, etc.

Regarding what external sources should be used, we should look into integrating Jellyfin, Subsonic/OpenSubsonic/Navidrome, Plex, Emby, and Lyrion. I think looking into YouTube music would also be worth it as well.

# Second Steps
At this point in time, we should pause and perform tests on everything that was made earlier to ensure that it all works as expected.

It's at this point that the backend and the frontend will begin working with each other for the custom controls.\
For this stage, we could have someone working on pop-ups, someone working on music items, and someone working on music item collections.

Pop-ups will likely be done without any involvement from the other tasks needing doing here. This will include a basic pop-up manager that can appropriate render pop-ups as pop-up overlays or pop-up tooltips, and actually support interaction that affects data and settings that will persist (using the same local data storage system determined in the first steps where relevant).

Music items and music item collections obviously have a tighter relationship with each other, but all the music item collection will depend on is knowledge of functions that can be used to retrieve metadata and information from a music information, so the people working on this should first come up with a class/interface for music items that allows other objects to retrieve this metadata. After this, the two can split up and do their own thing.

## Third Steps
Once again, we'll perform tests and ensure that everything works as expected.

For the third steps, we can have one person developing the panels and footer, one person begin working on on developing the pages, and one person begin working on the statistics and data gathering.

Developing the footer should be straight forward. The first panel should also be pretty straight forward, but you'll need to figure out what you'll want to do with the library search bar in this panel, and you also need to make sure you define an appropriate template for the first panel's collapsed view.

For the person working on the pages, I would recommend starting with the albums/tracks page, the album/playlist page, and the artist page, as these pages mostly consist of displaying panes that should already be developed at this point.\
The full screen mode probably won't be a lot more difficult, as it similarly mainly consists of panes. Note that the full screen mode page also has a setting to make the background some sort of colour/styling based on the mood of the currently playing song, so now would be a good time to implement a mood detector. I think it would be fun to try and work out how to do this ourselves, but for the timebeing, it may be more practical to use an existing library/API, and we can come back to this later if we wish.

For the person developing the statistics, remember that the user should have the choice to have the statistics be tracked locally, or to have statistics taken from a source like Last.fm, Libre.fm, Listenbrainz, etc. I'd recommend looking into the APIs for these and determining what is actually possible for us to do (I heard recently that people now need to pay to use Last.fm's API, but I'm not sure what this 'usage' actually consists of, so we may not be able to use things like this).\
Also remember to keep track of statistics gathered in various timeframes, such as stats from the previous month, previous year, last 365 days, last week, etc.

## Fourth Steps
The only two pages left to develop at this point are the home page and the statistics page. We can have one person working on each.

The third person can try working on implementing a tagging system for songs, albums, etc. I'm not sure which media servers provide this functionality (if any), so it is likely that any tags will have to be stored locally. The filters pane will also need an option for filtering by tag, which is not shown in the design plan.

## Fifth Steps
I believe this is everything! We know just need to test everything, ensure it works, and debug where necessary. Go back and add any comments to code (please), clean up any left-over code, and make changes you think are beneficial.\
After that, we should be finished.
