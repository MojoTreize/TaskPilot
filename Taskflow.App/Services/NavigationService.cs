using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Taskflow.App.ViewModels;

namespace Taskflow.App.Services;

/// <summary>
/// Simple page navigation service. View models are registered by key and created
/// on demand; the current view model is bound to a ContentControl in the shell.
/// </summary>
public class NavigationService : INotifyPropertyChanged
{
    private readonly Dictionary<string, Func<BaseViewModel>> _factories = new();
    private BaseViewModel? _currentViewModel;
    private string? _currentKey;

    public event PropertyChangedEventHandler? PropertyChanged;

    public BaseViewModel? CurrentViewModel
    {
        get => _currentViewModel;
        private set
        {
            _currentViewModel = value;
            OnPropertyChanged();
        }
    }

    public string? CurrentKey
    {
        get => _currentKey;
        private set
        {
            _currentKey = value;
            OnPropertyChanged();
        }
    }

    public void Register(string key, Func<BaseViewModel> factory) => _factories[key] = factory;

    public void NavigateTo(string key)
    {
        if (!_factories.TryGetValue(key, out var factory)) return;
        CurrentViewModel = factory();
        CurrentKey = key;
    }

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
