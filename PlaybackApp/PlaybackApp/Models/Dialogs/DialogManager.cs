
using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;

namespace PlaybackApp.Models.Dialogs;

public class DialogManager
{
	
	// To use dialogs with the dialog manager, an Avalonia object (typically a ViewModel) must be registered
	// The dictionary maps the IDialogParticipant object to its corresponding View
	private static readonly Dictionary<IDialogParticipant, Visual> RegistrationMapper = [];

	// Any Avalonia object has a 'Register' property, which it can use to register itself alongside
	// an IDialogParticipant object
	// Typically, we expect a View object to have this Register property in its opening tag, setting
	// the value to its own data context (i.e. a view model inheriting IDialogParticipant)
	public static readonly AttachedProperty<IDialogParticipant?> RegisterProperty =
		AvaloniaProperty.RegisterAttached<DialogManager, Visual, IDialogParticipant?>("Register");
	public static void SetRegister(AvaloniaObject element, IDialogParticipant value)
	{
		element.SetValue(RegisterProperty, value);
	}
	public static IDialogParticipant? GetRegister(AvaloniaObject element)
	{
		return element.GetValue(RegisterProperty);
	}

	private static void RegisterChanged(Visual sender, AvaloniaPropertyChangedEventArgs e)
	{
		if (sender is null) return;

		// If the Register property has an old value, suggesting that it has been previously registered,
		// remove the old registration
		if (e.GetOldValue<IDialogParticipant>() is { } oldValue)
		{
			if (RegistrationMapper.TryGetValue(oldValue, out var storedVisual) && storedVisual == sender)
				RegistrationMapper.Remove(oldValue);
		}

		// Register with the new value
		if (e.GetNewValue<IDialogParticipant>() is { } newValue)
		{
			RegistrationMapper[newValue] = sender;

			// Remove the registration if the sender Visual is ever detached from the visual tree.
			EventHandler<VisualTreeAttachmentEventArgs>? detachmentHandler = null;
			detachmentHandler = (_, _) =>
			{
				RegistrationMapper.Remove(newValue);
				sender.DetachedFromVisualTree -= detachmentHandler;
			};
			sender.DetachedFromVisualTree += detachmentHandler;
		}
	}



	static DialogManager()
	{
		RegisterProperty.Changed.AddClassHandler<Visual>(RegisterChanged);
	}



	/// <summary>
	/// Given an IDialogParticipant data context, get the registered Visual
	/// </summary>
	public static Visual? GetVisualForContext(IDialogParticipant context)
	{
		return RegistrationMapper.TryGetValue(context, out var result) ? result : null;
	}
	/// <summary>
	/// Given an IDialogParticipant data context, get the associated TopLevel
	/// </summary>
	public static TopLevel? GetTopLevelForContext(IDialogParticipant context)
	{
		return TopLevel.GetTopLevel(GetVisualForContext(context));
	}

}
