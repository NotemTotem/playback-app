# Search Suggestions
When searching, YM will provide suggestions for what you may be searching.\
The URL to retrieve these search suggestions is:
```
https://music.youtube.com/youtubei/v1/music/get_search_suggestions?prettyPrint=false
```

## Request
When we search, we must have the `query` field and the `params` field.
```json
{
	"context": {
	},
	"params": "...",
	"query": "..."
}
```

## Response
The `contents` key of this response message refers to an array of objects instead of a singular object (like the search request, for instance). Each object in this array contains a `searchSuggestionsSectionRenderer`.\
When you begin entering input into the YM search bar and you see suggestions, you'll notice that there are multiple types of suggestions. There are queries that you have searched before, potential query suggestions, and music item suggestions. Inside each `searchSuggestionsSectionRenderer` is a single `contents` array, which itself contains objects holding a description of an appropriate renderer. Corresponding to the types of suggestions above, we have `historySuggestionRenderer`, `searchSuggestionRenderer`, and `musicResponsiveListItemRenderer`. Different types may be held in the `contents` array of a single `searchSuggestionsSectionRenderer`. For instance, the response's `contents` array may hold two `searchSuggestionsSectionRenderer` objects, the first of which storing both `historySuggestionRenderer` suggestions and `searchSuggestionRenderer` suggestions, and the second of which storing only `musicResponsiveListItemRenderer` suggestions.
```json
"contents": [
	{
		"searchSuggestionsSectionRenderer": {
			"contents": [
				{
					"historySuggestionRenderer": {
					}
				},
				{
					"searchSuggestionRenderer": {}
				},
				// ... other renderers
			]
		}
	},
	{
		"searchSuggestionsSectionRenderer": {
			"contents": [
				{
					"musicResponsiveListItemRenderer": {
					}
				},
				// ... other renderers
			]
		}
	}
]
```

## `historySuggestionRenderer` and `searchSuggestionRenderer`
Both of these renderers typically contain an `icon` object, a `suggestion` object, a `navigationEndpoint` object.\
The `suggestion` object contains a `runs` array, which typically contains two objects with a `text` field and styling fields where necessary. These two objects, collectively, form the suggestion name. There are two of them so that the part matching the query can be bolded (i.e. if you type 'be' into the search bar, it will bold 'be' in the suggestion 'beatles').\
The `navigationEndpoint` contains a `clickTrackingParams` field and a `searchEndpoint` object with the appropriate `query` field, as expected.\
`historySuggestionRenderer` objects (not `searchSuggestionRenderer` objects) also typically contain a `serviceEndpoint` that allow you to remove the item from your history.
