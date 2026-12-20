
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;

namespace VarietyAudioPlayerSample.Services.Dialog;

/// <summary>
/// A helper class to manage dialogs via extension methods.
/// </summary>
public static class DialogHelper
{
	
	/// <summary>
	/// Opens a file dialog for a registered context and allows the user to select files.
	/// </summary>
	/// <param name="context">A registered IDialogParticipant DataContext.</param>
	/// <param name="title">The title of the file dialog.</param>
	/// <param name="selectMany">If the user can select multiple files.</param>
	/// <param name="filePickerFileType">The types of files that are allowed to be selected.</param>
	/// <returns>An enumerable of storage files selected by the user.</returns>
	/// <exception cref="InvalidOperationException">If no TopLevel could be resolved for the context.</exception>
	public static async Task<IEnumerable<IStorageFile>?> OpenFileDialogAsync(this IDialogParticipant? context,
		string? title = null,
		bool selectMany = true,
		FilePickerFileType? filePickerFileType = null
	)
	{
		ArgumentNullException.ThrowIfNull(context);

		// Look up the TopLevel for the context
		var topLevel = DialogManager.GetTopLevelForContext(context)
			?? throw new InvalidOperationException("No TopLevel was resolved for the given context");

		// Open the file dialog and return the result
		var storageFiles = await topLevel.StorageProvider.OpenFilePickerAsync(
			new FilePickerOpenOptions()
			{
				AllowMultiple = selectMany,
				Title = title ?? (selectMany ? "Select some files" : "Select a file"),
				FileTypeFilter = filePickerFileType is null ? null : new[] { filePickerFileType }
			}
		);

		return storageFiles;
	}

	public static async Task<IStorageFolder?> OpenFolderDialogAsync(this IDialogParticipant? context,
		string? title = null,
		bool selectMany = false
	)
	{
		ArgumentNullException.ThrowIfNull(context);

		// Look up the TopLevel for the context
		var topLevel = DialogManager.GetTopLevelForContext(context)
			?? throw new InvalidOperationException("No TopLevel was resolved for the given context");
		
		// Open the folder dialog and return the result
		var storageFolders = await topLevel.StorageProvider.OpenFolderPickerAsync(
			new FolderPickerOpenOptions()
			{
				AllowMultiple = false,
				Title = title ?? (selectMany ? "Select any folders" : "Select a folder")
			}
		);
		if (storageFolders.Count > 1)
			throw new InvalidOperationException("User should only be able to select one folder");

		return storageFolders.Count > 0 ? storageFolders[0] : null;
	}
}
