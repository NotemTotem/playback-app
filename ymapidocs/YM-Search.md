# Searching
For searching, we use the `search` endpoint:
```
https://music.youtube.com/youtubei/v1/search?prettyPrint=false
```

## Request
When we search, we must have the `query` field in the body.
```json
{
	"context": {
	},
	"query": "..."
}
```

## Response
Note that when you search something on YM, we see numerous sections.\
At the top of the page is the tab header, with the tabs "YT MUSIC" and "LIBRARY".\
Below this is a list of buttons which filter the results. YM calls these filter buttons 'chips', with a list of chips being called a 'chip cloud'.\
Below this may be what is called a card shelf. A 'card' is a UI element that highlights some music item (e.g. song, album, artist). A 'shelf' is essentially just a list of music items. So, a card shelf is when both a card and a shelf are considered as one cohesive element by YM.\
Below this is what may be the 'Listen again' shelf.\
Below this is the set of results. Depending on what appears above this section, it may be labelled 'More results' or it may be unlabelled.\
All of the data and content here is sent in a JSON object when YM responds to our request. Let's look at this object.
```json
{
	"responseContext": {
	},
	"contents": {
	},
	"trackingParams": "..."
}
```

Throughout the response, we may see a `searchEndpoint` object, which seems to contain details about the search input. These typically have a `query` field (self-explanatory), and may have some sort of encoded `params` field, which likely refers to any filters.

### `contents`
Typically, when we see a `contents` object, it is exactly what it sounds like: it contains details regarding the actual content of the UI element being presented.\
In this case, the `contents` object contains details about the tabs.\
Within the `contents` object is a singular `tabbedSearchResultsRenderer` object, which holds within it a singular `tabs` array. This array holds two objects, one for each of the two tabs.\
Both of these objects contain only a `tabRenderer` object. This `tabRenderer` object may contain the following fields:
- `title`: the title of the tab
- `selected`: a boolean flag indicating if the tab is selected
- `tabIdentifier`: some string that identifies the tab (typically by a human-readable name, e.g. "music_search_catalog", "music_search_library")
- `endpoint`: an object that contains data regarding what should happen when the tab is interacted with (e.g. a `clickTrackingParams` field, a `searchEndpoint` object).
Each tab object also has a `content` object, both with a `sectionListRenderer` object within them.
```json
"contents": {
	"tabbedSearchResultsRenderer": {
		"tabs": [
			{
				"tabRenderer": {
					"title": "...",
					"selected": true,
					"content": {
					},
					"tabIdentifier": "...",
					"trackingParams": "..."
				}
			},
			// ... other tabs
		]
	}
}
```

#### `sectionListRenderer`
In our example, considering the 'YT MUSIC' tab, the `sectionListRenderer` contains a `contents` array, consisting of numerous objects holding renderer objects that describe the content to be displayed.\
We have three different types of renderer objects here: a `musicCardShelfRenderer` (for the card shelf at the top), a `musicShelfRenderer` (for the 'Listen again' section), and `itemSectionRenderer` (for the actual result items, individually).
```json
"content": {
	"selectionListRenderer": {
		"contents": [
			{
				"musicCardShelfRenderer": {
				}
			},
			{
				"musicShelfRenderer": {
				}
			},
			{
				"itemSectionRenderer": {
				}
			},
			// ... other objects containing an itemSectionRenderer object
		],
		"trackingParams": "...",
		"header": {
			"chipCloudRenderer": {
			}
		}
	}
}
```

In this case, the `musicCardShelfRenderer`'s `contents` array contains the the objects in the shelf, with the card content being described by the `thumbnail`, `title`, and `subtitle` objects. Each item in the shelf is represented by an object with a `musicResponsiveListItemRenderer` in the `contents` array.\
The `musicShelfRenderer` is essentially the same, just without the `subtitle` and `thumbnail`.\
Inside the `contents` array of each item's corresponding `itemSectionRenderer` object is an object with a `musicResponsiveListItemRenderer` object.

The `header` contains a chip cloud, with `chipCloudChipRenderer` objects for each filter button in the header.
