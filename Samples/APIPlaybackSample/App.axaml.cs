using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using APIPlaybackSample.ViewModels;
using APIPlaybackSample.Views;
using Microsoft.Extensions.DependencyInjection;
using APIPlaybackSample.Services;

namespace APIPlaybackSample;

public partial class App : Application
{

	private ServiceProvider? _services;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {

		// Create the DI container configuration
		var collection = new ServiceCollection();
		// Register services
		collection.AddSingleton<MediaServerState>();
		// Register ViewModels
		// For each of these ViewModels...
		collection.AddSingleton<MainViewModel>();
		
		collection.AddTransient<ServerLogInPageViewModel>();
		collection.AddTransient<ServerInteractionPageViewModel>();
		// Build the container
		_services = collection.BuildServiceProvider();

		// Ask DI to create MainViewModel
		var mainViewModel =
			_services.GetRequiredService<MainViewModel>();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = mainViewModel,
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}