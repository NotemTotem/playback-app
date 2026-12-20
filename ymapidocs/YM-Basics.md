
This document contains descriptions of various basic UI elements, which are used to build up more complex UI elements.

# `accessibility`
The `accessibility` object (and related objects) typically contain an `accessibilityData` object with a `label` field, which contains a strings that is to shown as the tooltip and used for accessibility.
```json
"accessibility": {
	"accessibilityData": {
		"label": "..."
	}
}
```

# `actions`
The `actions` array is used to contain an array of actions the client should execute. There are various actions that can be executed. For instance:
- `hideEnclosingAction`: tells the client to hide the enclosing UI element
- `addToToastAction`: display a toast notification
```json
"actions": [
	{
		"clickTrackingParams": "...",
		"hideEnclosingAction": {
			"hack": true
		}
	},
	{
		"clickTrackingParams": "...",
		"addToToastAction": {
			"item": {
				"notificationTextRenderer": {
				}
			}
		}
	}
]
```

# `background`
The `background` object is used to style the background of some UI element.
```json
"background": {
	"verticalGradient": {
		"gradientLayerColors": [
		]
	}
}
```

# `browseEndpoint`
A `browseEndpoint` object holds within it a `browseId` (the ID for the page to redirect to) and a `browseEndpointContextSupportConfigs` object, which holds a `browseEndpointContextMusicConfig` object with a `pageType` field (to identify the type of the page that is being redirected to).
```json
"browseEndpoint": {
	"browseId": "...",
	"browseEndpointContextSupportedConfigs": {
		"browseEndpointContextMusicConfig": {
			"pageType": "..."
		}
	}
}
```

# `buttons`
The `buttons` array is used to display a list of buttons, and it contains objects, typically each with a `buttonRenderer` object within them. These `buttonRenderer` objects typically have a `style` field (a string that describes the background colour and text/icon colour), a `size` field (a string that describes the size of the button), a `text` object, an `icon` object, an `accessibility` object, and a `command` object identifying the action/service to be executed when clicked.
```json
"buttons": [
	{
		"buttonRenderer": {
			"style": "...",
			"size": "...",
			"text": {
			},
			"icon": {
			},
			"accessibility": {
			},
			"trackingParams": "...",
			"accessibilityData": {
			},
			"command": {
			}
		}
	},
	// ... more buttons
]
```

# `chipCloudRenderer`
A `chipCloudRenderer` object is used to display a set of small, selectable UI elements (like buttons) called 'chips'. It has a `chips` array, and may have a `collapsedRowCount` field (describing how many rows there should be when in collapsed state) and a `horiztonalScrollable` boolean indicator flag.\
Within the `chips` array are numerous objects, one for each chip. Each of these objects typically contain a renderer object.
```json
"chipCloudRenderer": {
	"chips": [
		{
			"chipCloudChipRenderer": {
			}
		},
		// ... other chips
	],
	"collapsedRowCount": ...,
	"trackingParams": "...",
	"horizontalScrollable": true
}
```

## `chipCloudChipRenderer`
This is a renderer object used for a specific chip in a chip cloud. It typically has a `style` object, a `text` object, a `navigationEndpoint` (or some action endpoint), an `isSelected` boolean indicator flag, and a `uniqueId` (a usually human-readable identifier for the chip).
```json
"chipCloudChipRenderer": {
	"style": {
	},
	"text": {
	},
	"navigationEndpoint": {
	},
	"trackingParams": "...",
	"accessibilityData": {
	},
	"isSelected": false,
	"uniqueId": "..."
}
```

# `command`
A `command` object identifies some action/service that is to be executed when the command is triggered. It typically has a `clickTrackingParams` field and some endpoint object identifying the action.
```json
"command": {
	"clickTrackingParams": "...",
	"watchPlaylistEndpoint": {
		"playlistId": "...",
		"params": "..."
	}
}
```

# `flexColumns`
A `flexColumns` array contains objects that are to be displayed in the columns of some responsive flex container. These objects typically have within them a `musicResponsiveListItemFlexContainer`, which holds the content and a `displayPriority` field.
```json
"flexColumns": [
	{
		"musicResponsiveListItemFlexColumnRenderer": {
			"text": {
			},
			"displayPriority": "..."
		}
	},
	// ...
]
```

# `feedbackEndpoint`
A `feedbackEndpoint`is an object that describes some action for submitting feedback about a piece of content or a user interaction to the backend, such as removing a recommendation or reporting content. It typically contains a `feedbackToken` field, which is used to identify the feedback operation. It may also contain a `uiActions` object.

# `icon`
An `icon` object is used to display an icon. It typically has an `iconType` field, containing a string which identifies the icon to be displayed.
```json
"icon": {
	"iconType": "..."
}
```

## `endIcon`
An `endIcon` object is like an `icon` object, but is to appear at the end (right-hand side) of a particular UI element.
```json
"endIcon": {
	"iconType": "..."
}
```

# `itemSectionRenderer`
An `itemSectionRenderer` object is used to display an item as its own section. It typically contains a `contents` array.
```json
"itemSectionRenderer": {
	"contents": [
	],
	"trackingParams": "..."
}
```

# `menu`
A `menu` object is used display menu options when a menu button (kebab button, typically) is clicked. The `menu` object typically contains only a `menuRenderer` object, which has an `items` array. This `items` array contains various objects which handle with some sort of menu item. Menu items typically contain a `text` object, an `icon` object, and a `trackingParams` field.
```json
"menu": {
	"menuRenderer": {
		"items": [
			{
				"menuNavigationItemRenderer": {
				}
			},
			// .. other menu items
		]
	}
}
```

## `menuNavigationItemRenderer`
This is a menu item with a `navigationEndpoint` that will, when triggered, direct the user to this page.
```json
"menuNavigationItemRenderer": {
	"text": {
	},
	"icon": {
	},
	"navigationEndpoint": {
	},
	"trackingParams": "..."
}
``` 

## `toggleMenuServiceItemRenderer`
This is a menu item which, when triggered, executes some service. It also has a default state and a toggled state, which change how it is displayed.
```json
"toggleMenuServiceItemRenderer": {
	"defaultText": {
	},
	"defaultIcon": {
	},
	"defaultServiceEndpoint": {
	},
	"toggledText": {
	},
	"toggledIcon": {
	},
	"toggledServiceEndpoint": {
	},
	"trackingParams": "..."
}
```

# `musicCardShelfRenderer`
The `musicCardShelfRenderer` object is used to display a music card shelf. It typically contains a `thumbnail` object, `title` object, `subtitle` object, `contents` array, `buttons` array, `menu` object, `onTap` object, and `endIcon` object.
```json
"musicCardShelfRenderer": {
	"trackingParams": "...",
	"thumbnail": {
	},
	"title": {
	},
	"subtitle": {
	},
	"contents": [
	],
	"buttons": [
	],
	"menu": {
	},
	"onTap": {
	},
	"endIcon": {
	}
}
```

# `musicPlayButtonRenderer`
This object is used to render a play/pause button.
```json
"musicPlayButtonRenderer": {
	"playNavigationEndpoint": {
		"clickTrackingParams": "...",
		"watchPlaylistEndpoint": {
		}
	},
	"trackingParams": "...",
	"playIcon": {
	},
	"pauseIcon": {
	},
	"iconColor": ...,
	"backgroundColor": ...,
	"activeBackgroundColor": ...,
	"loadingIndicatorColor": ...,
	"playingIcon": {
	},
	"iconLoadingColor": ...,
	"activeScaleFactor": ...,
	"buttonSize": "...",
	"rippleTarget": "...",
	"accessibilityPlayData": {
	},
	"accessibilityPauseData": {
	}
}
```

# `musicResponsiveListItemRenderer`
The `musicResponsiveListItemRenderer` is used to display an item in a response list. It typically contains a `thumbnail` object, an `overlay` object, a `flexColumns` array, a `menu` object, a `flexColumnDisplayStyle` field, and an `itemHeight` field.
```json
"musicResponsiveListItemRenderer": {
	"trackingParams": "...",
	"thumbnail": {
	},
	"overlay": {
	},
	"flexColumns": [
	],
	"menu": {
	},
	"flexColumnDisplayStyle": "...",
	"itemHeight": "..."
}
```

# `musicShelfRenderer`
The `musicShelfRenderer` object is used to display a music shelf, which is essentially a list of music items. It typically contains a `title` object, a `contents` array, and a `shelfDivider` object (which describes how the divider should be styled).
```json
"musicShelfRenderer": {
	"title": {
	},
	"contents": [
	],
	"trackingParams": "...",
	"shelfDivider": {
		"musicShelfDividerRenderer": {
			"hidden": true
		}
	}
}
```

# `navigationEndpoint`
The `navigationEndpoint` contains details used to direct the user to another page. It typically contains a `clickTrackingParams` field and a `browseEndpoint` object.
```json
"navigationEndpoint": {
	"clickTrackingParams": "...",
	"browseEndpoint": {
	}
}
```

# `notificationTextRenderer`
The `notificationTextRenderer` object is used to render a notification a screen. It may contain another object that indicates the type of notification, like `successResponseText`. This object will typically contain within it a `runs` array holding at least one object with appropriate `text` and styling fields.
```json
"notificationTextRenderer": {
	"successResponseText": {
		"runs": [
			{
				"text": "..."
			}
		]
	}
}
```

# `onTap`
The `onTap` object contains details about what should happen when an element is tapped or clicked.

# `overlay`
An `overlay` object is used to describe what content should be display over another UI element. It typically contains within it an overlay renderer object identifying what element it should be overlaid on top of, with this renderer object typically having a `content` object within it. There may also be a `background` object, a `contentPosition` field, and a `displayStyle` field.\
For instance, we may have a `musicItemThumbnailOverlayRenderer`, which overlays some content (typically a play button) over an item thumbnail.

# `sectionListRenderer`
A `sectionListRenderer` object is used to display content in the form of a list of distinct sections. The main sections are objects held within a `contents` array, with each of these objects having one object within them of a type that identifies what the section is. There may also be a `header` object in the `sectionListRenderer`, containing some content to be displayed in the header.
```json
"sectionListRenderer": {
	"contents": [
	],
	"trackingParams": "...",
	"header": {
	}
}
```

# `subtitle`
The `subtitle` object is used to display some sort of subheading, typically in the form of listed text. It contains a `runs` array, which typically holds more than one object, each with the `text` field. These text objects will be displayed inline, side-by-side. It may also have an `accessibility` object.
```json
"subtitle": {
	"runs": [
		{
			"text": "..."
		},
		{
			"text": "..."
		},
		// ...
	],
	"accessibility": {
	}
}
```

# `text`
A `text` object is used to display basic text, and may be interactive. It typically contains a `runs` array, which holds objects with `text` fields.
```json
"text": {
	"runs": [
		{
			"text": "..."
		}
	]
}
```

# `thumbnail`
The `thumbnail` object is used to display an image attached to a music item, like a song, album, or artist. It typically contains a `musicThumbnailRenderer` object. This typically contains a `thumbnailCrop` field (a string describing how to crop/mask the thumbnail) and a `thumbnailScale` field (a string describing how the thumbnail should be scaled to fill the space). There is also another object, also named `thumbnail`, inside `musicThumbnailRenderer`. Within this object is a `thumbnails` array, which contains objects pointing towards the thumbnail URL and sizing details.
```json
"thumbnail": {
	"musicThumbnailRenderer": {
		"thumbnail": {
			"thumbnails": [
				{
					"url": "...",
					"width": 60,
					"height": 60
				},
				{
					"url": "...",
					"width": 120,
					"height": 120
				}
			]
		},
		"thumbnailCrop": "...",
		"thumbnailScale": "...",
		"trackingParams": "...
	}
}
```

# `title`
The `title` object is used to display some sort of heading, which may be interactive. It typically contains a `runs` array with one object inside it. Within this object is typically the `text` field. This object may also contain a `navigationEndpoint` object.
```json
"title": {
	"runs": [
		"text": "...",
		"navigationEndpoint": {
		}
	]
}
```

# `uiActions`
The `uiActions` object is used to describe a UI-level action. That is, an action that updates the UI rather than interacting with the backend. For instance, a `uiActions` object with a `hideEnclosingContainer` field set to `true` will hide the UI element's enclosing container when triggered.
```json
"uiActions": {
	"hideEnclosingContainer": `true`
}
```

# `watchPlaylistEndpoint`
The `watchPlaylistEndpoint` object contains details used to play a playlist. It has a `playlistId` field and a `params` field.
```json
"watchPlaylistEndpoint": {
	"playlistId": "...",
	"params": "..."
}
```
