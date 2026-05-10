using PVT.Core.Interfaces;

namespace PVT.Wpf.Services;

public class NavigationService : INavigationService
{
    private readonly Stack<(Type ViewType, object? Parameter)> _history = new();
    private Type? _currentViewType;

    public bool CanGoBack => _history.Count > 0;
    public event Action? NavigationChanged;

    private object? _currentView;
    public object? CurrentView
    {
        get => _currentView;
        private set { _currentView = value; NavigationChanged?.Invoke(); }
    }

    public void NavigateTo<TView>() where TView : class
    {
        NavigateTo<TView>(null!);
    }

    public void NavigateTo<TView>(object parameter) where TView : class
    {
        if (_currentViewType != null)
            _history.Push((_currentViewType, parameter));

        var viewModel = App.Current.Services.GetService(typeof(TView))
            ?? Activator.CreateInstance<TView>();

        _currentViewType = typeof(TView);
        CurrentView = viewModel;
    }

    public void GoBack()
    {
        if (!CanGoBack) return;
        var (viewType, parameter) = _history.Pop();
        _currentViewType = viewType;
        CurrentView = parameter != null
            ? App.Current.Services.GetService(viewType)
            : Activator.CreateInstance(viewType);
    }
}
