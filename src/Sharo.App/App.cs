namespace Sharo.App;

public class App : Application
{
    private readonly MainPage _mainPage;

    public App(MainPage mainPage) => _mainPage = mainPage;

    protected override Window CreateWindow(IActivationState? activationState) =>
        new(new NavigationPage(_mainPage)) { Title = "Sharo" };
}
