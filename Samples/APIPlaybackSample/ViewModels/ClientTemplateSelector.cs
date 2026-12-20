
using System;
using System.Collections.Generic;
using System.Diagnostics;
using APIPlaybackSample.Services;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Metadata;

namespace APIPlaybackSample.ViewModels;

public class ClientTemplateSelector : IDataTemplate
{

	// Data templates for each server will be added to the template selector reference in the XAML
	// with the server name in the key.
	// This dictionary holds a mapping from the key to the template.
	[Content]
	public Dictionary<string, IDataTemplate> Templates { get; set { Debug.WriteLine(this); } } = new();

	public Control? Build(object? param)
	{
		if (param is null) return null;
		
		ServerType serverType = (ServerType) param;

		return Templates[serverType.ToString()].Build(param);
	}

	public bool Match(object? data)
	{
		return data is ServerType serverType
			   && Templates.ContainsKey(serverType.ToString());
	}
}
