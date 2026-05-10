using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PVT.Core.Models;

namespace PVT.Wpf.ViewModels;

public partial class StepEditViewModel : ObservableObject
{
    [ObservableProperty] private Step? _step;
    [ObservableProperty] private string _note = string.Empty;
    [ObservableProperty] private int _delayTime;
    [ObservableProperty] private bool _isExcuted = true;
    [ObservableProperty] private string _operationType = string.Empty;
    [ObservableProperty] private string _cmdParam = string.Empty;
    [ObservableProperty] private bool _isSaved;
    [ObservableProperty] private bool _isDisplayed;
    [ObservableProperty] private string _keyName = string.Empty;
    [ObservableProperty] private string _passCondition = string.Empty;
    [ObservableProperty] private int _onPass;
    [ObservableProperty] private int _onFail;
    [ObservableProperty] private bool _checkResult = true;
    [ObservableProperty] private Device? _selectedDevice;
    [ObservableProperty] private ObservableCollection<Device> _devices = new();

    public void LoadStep(Step step)
    {
        Step = step;
        Note = step.Note;
        DelayTime = step.DelayTime;
        IsExcuted = step.IsExcuted;
        SelectedDevice = step.Device;
        OnPass = step.OnPass;
        OnFail = step.OnFail;
        CheckResult = step.CheckResult;
    }

    [RelayCommand]
    private void Save()
    {
        if (Step == null) return;
        Step.Note = Note;
        Step.DelayTime = DelayTime;
        Step.IsExcuted = IsExcuted;
        Step.OnPass = OnPass;
        Step.OnFail = OnFail;
        Step.CheckResult = CheckResult;
        if (SelectedDevice != null) Step.Device = SelectedDevice;
    }
}
