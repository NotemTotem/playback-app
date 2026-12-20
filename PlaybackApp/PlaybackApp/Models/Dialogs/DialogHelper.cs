
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls.Notifications;
using Avalonia.Platform.Storage;

namespace PlaybackApp.Models.Dialogs;

/// <summary>
/// A helper class to manage dialogs via extension methods
/// </summary>
public static class DialogHelper
{
	
	#region File Picker Dialogs

	/// <summary>
	/// Open a file dialog for a registered context, allowing the user to select files
	/// </summary>
	/// <exception cref="InvalidOperationException">If the TopLevel could not be resolved</exception>
	public static async Task<IEnumerable<IStorageFile>?> SelectFilesDialog(this IDialogParticipant? context,
		string? title = null, bool selectMany = true, FilePickerFileType? filePickerFileType = null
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

	/// <summary>
	/// Open a file dialog for a registered context, allowing the user to select folders
	/// </summary>
	/// <exception cref="InvalidOperationException">If the TopLevel could not be resolved</exception>
	public static async Task<IEnumerable<IStorageFolder>?> SelectFoldersDialog(this IDialogParticipant? context,
		string? title = null, bool selectMany = false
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
		
		return storageFolders;
	}

	#endregion

	#region Notification Messages

	/// <summary>
	/// Adds a Notification to the WindowNotificationManager registered with the given IDialogParticipant data context
	/// </summary>
	public static void ShowNotificationMessage(this IDialogParticipant? context,
		Notification notification
	)
	{
		ArgumentNullException.ThrowIfNull(context);

		var notificationManager = DialogManager.GetVisualForContext(context) as WindowNotificationManager
								  ?? throw new InvalidOperationException(
								  	 "The method ShowNotificationMessage must be used on a WindowNotificationManager");
		
		notificationManager.Show(notification);
	}
	/// <summary>
	/// Adds a Notification to the WindowNotificationManager registered with the given IDialogParticipant data context
	/// </summary>
	public static void ShowNotificationMessage(this IDialogParticipant? context,
		string title, string message,
		NotificationType notificationType = NotificationType.Information,
		TimeSpan? expiration = null
	)
	{
		ShowNotificationMessage(context,
			new Notification(title, message, notificationType, expiration ?? TimeSpan.FromSeconds(5))
		);
	}

	#endregion

}
