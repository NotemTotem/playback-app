
using Avalonia.Controls.Notifications;
using PlaybackApp.Models.Dialogs;

namespace PlaybackApp.ViewModels.Shared;

public class NotificationContext : IDialogParticipant
{
	
	/// <summary>
	/// Shows a notification with information character
	/// </summary>
	public void ShowInfo(string title, string? message = null)
	{
		this.ShowNotificationMessage(title, message ?? "");
	}
	/// <summary>
	/// Shows a notification with error character
	/// </summary>
	public void ShowError(string title, string? message = null)
	{
		this.ShowNotificationMessage(title, message ?? "", NotificationType.Error);
	}
	/// <summary>
	/// Shows a notification with success character
	/// </summary>
	public void ShowSuccess(string title, string? message = null)
	{
		this.ShowNotificationMessage(title, message ?? "", NotificationType.Success);
	}
	/// <summary>
	/// Shows a notification with warning character
	/// </summary>
	public void ShowWarning(string title, string? message = null)
	{
		this.ShowNotificationMessage(title, message ?? "", NotificationType.Warning);
	}

}
