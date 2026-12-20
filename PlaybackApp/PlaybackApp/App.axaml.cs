using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using PlaybackApp.Services.AudioManagement;
using PlaybackApp.Services.MediaServer;
using PlaybackApp.ViewModels;
using PlaybackApp.Views;

namespace PlaybackApp;

public partial class App : Application
{

	private ServiceProvider? _services;


    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
#if DEBUG
        this.AttachDeveloperTools();
#endif
    }

    public override void OnFrameworkInitializationCompleted()
    {

		// Create the container configuration for dependency injection
		// This contains the services for dependency injection 
		ServiceCollection diContainer = new();
		// The media server state should be a singleton
		diContainer.AddSingleton<MediaServerState>();
		// The LibVLCSharp audio player should be a singleton
		diContainer.AddSingleton<LibVLCPlayer>();

		// Page view models
		diContainer.AddSingleton<MainViewModel>();
		diContainer.AddSingleton<DELETE_DevTestPageViewModel>(); // TODO: DELETE

		// Build the container into an actual service provider
		// This will resolve the registered service instances
		_services = diContainer.BuildServiceProvider();

		// Get the MainViewModel service
		MainViewModel mainViewModel = _services.GetRequiredService<MainViewModel>();


        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = mainViewModel
            };
        }
        else if (ApplicationLifetime is IActivityApplicationLifetime singleViewFactoryApplicationLifetime)
        {
            singleViewFactoryApplicationLifetime.MainViewFactory = () => new MainView { DataContext = mainViewModel };
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = new MainView
            {
                DataContext = mainViewModel
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}