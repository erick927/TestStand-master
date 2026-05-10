namespace PVT.Core.Interfaces;

public interface INavigationService
{
    void NavigateTo<TView>() where TView : class;
    void NavigateTo<TView>(object parameter) where TView : class;
    void GoBack();
    bool CanGoBack { get; }
    event Action? NavigationChanged;
}
