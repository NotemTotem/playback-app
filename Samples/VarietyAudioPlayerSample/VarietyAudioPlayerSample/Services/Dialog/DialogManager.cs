
using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;

namespace VarietyAudioPlayerSample.Services.Dialog;

/// <summary>
/// DialogManager allows ViewModels and Visuals to use dialogs managed by the Dialog service classes.
/// </summary>
public class DialogManager
{
	
	// A dictionary that maps a ViewModel implementing IDialogParticipant to a Visual
	private static readonly Dictionary<IDialogParticipant, Visual> RegistrationMapper = [];

	// Creates a new attached property that allows Visuals to register IDialogParticipant ViewModels.
	// Typically, the Visual will register its own DataContext.
	public static readonly AttachedProperty<IDialogParticipant?> RegisterDialogProperty =
		AvaloniaProperty.RegisterAttached<DialogManager, Visual, IDialogParticipant?>("RegisterDialog");
	public static void SetRegisterDialog(AvaloniaObject element, IDialogParticipant value)
	{
		element.SetValue(RegisterDialogProperty, value);
	}
	public static IDialogParticipant? GetRegisterDialog(AvaloniaObject element)
	{
		return element.GetValue(RegisterDialogProperty);
	}

	static DialogManager()
	{
		RegisterDialogProperty.Changed.AddClassHandler<Visual>(OnRegisterDialogChanged);
	}


	/// <summary>
	/// This is fired whenever the Register property changes on any Visual instance
	/// </summary>
	/// <param name="sender">The visual whose property was changed</param>
	/// <param name="e"></param>
	private static void OnRegisterDialogChanged(Visual sender, AvaloniaPropertyChangedEventArgs e)
	{
		if (sender is null)
			throw new InvalidOperationException("The DialogManager can only be registered on a Visual");
		
		// If there is an old value...
		if (e.GetOldValue<IDialogParticipant>() is { } oldValue)
		{
			// If the old value has a registered visual, and that visual is the same as the current visual...
			if (RegistrationMapper.TryGetValue(oldValue, out var registeredVisual) && registeredVisual == sender)
				// Remove the old registration
				RegistrationMapper.Remove(oldValue);
		}

		// If there is a new value...
		if (e.GetNewValue<IDialogParticipant>() is { } newValue)
		{
			// Store the new registration
			RegistrationMapper[newValue] = sender;

			// Attach a handler to dispose of the registration if the Visual is removed from the visual tree
			EventHandler<VisualTreeAttachmentEventArgs>? disposeHandler = null;
			disposeHandler = (_, _) =>
			{
				RegistrationMapper.Remove(newValue);
				sender.DetachedFromVisualTree -= disposeHandler;
			};
			sender.DetachedFromVisualTree += disposeHandler;
		}
	}



	/// <summary>
	/// Get the Visual registered to the given IDialogParticipant context
	/// </summary>
	/// <param name="context"></param>
	/// <returns>The Visual if there is a registration, or null if there isn't</returns>
	public static Visual? GetVisualForContext(IDialogParticipant context)
	{
		return RegistrationMapper.TryGetValue(context, out var result) ? result : null;
	}

	/// <summary>
	/// Get the TopLevel given an IDialogParticipant context
	/// </summary>
	/// <param name="context"></param>
	/// <returns>The TopLevel</returns>
	public static TopLevel? GetTopLevelForContext(IDialogParticipant context)
	{
		return TopLevel.GetTopLevel(GetVisualForContext(context));
	}
}
