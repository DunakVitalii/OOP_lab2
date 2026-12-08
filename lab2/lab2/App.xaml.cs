namespace ResourcesCatalogMaui;

public partial class App : Application
{
    private readonly MainViewModel viewModel = new MainViewModel();

    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState activationState)
    {
        Window window = new Window(new MainPage(viewModel))
        {
            Title = "Інформаційні ресурси кафедри",
            Width = 1100,
            Height = 720
        };

#if WINDOWS
        bool hooked = false;
        window.HandlerChanged += (sender, e) =>
        {
            if (hooked || window.Handler?.PlatformView is not Microsoft.UI.Xaml.Window platformWindow)
            {
                return;
            }
            hooked = true;
            platformWindow.AppWindow.Closing += async (appWindow, args) =>
            {
                if (viewModel.ExitConfirmed)
                {
                    return;
                }
                args.Cancel = true;
                await viewModel.ExitAsync();
            };
        };
#endif

        return window;
    }
}