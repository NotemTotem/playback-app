
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Metadata;
using PlaybackApp.Services.MediaServer;

namespace PlaybackApp.ViewModels;

public class ControlTemplateSelector : IDataTemplate
{
	[Content]
	public Dictionary<string, IDataTemplate> Templates { get; set; } = new();

	public Control? Build(object? param)
	{
		if (param is null || param.ToString()is null) return null;

		return Templates[param.ToString()!].Build(param);
	}

	public bool Match(object? data)
	{
		return data is not null && data.ToString() is not null
			   && Templates.ContainsKey(data.ToString()!);
	}
}
