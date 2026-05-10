using CommunityToolkit.Mvvm.ComponentModel;

namespace PVT.Core.Models;

public partial class Result : ObservableObject
{
    [ObservableProperty]
    private bool _isSaved;

    [ObservableProperty]
    private bool _isDisplayed;

    [ObservableProperty]
    private string _keyName = string.Empty;

    [ObservableProperty]
    private bool _isPass = true;

    [ObservableProperty]
    private string _resultData = string.Empty;

    [ObservableProperty]
    private string _passCondition = string.Empty;

    [ObservableProperty]
    private string _errorMsg = string.Empty;

    public override string ToString()
    {
        if (!IsPass)
            return $"//失败//{ResultData}//";
        return string.IsNullOrEmpty(ResultData) ? "" : $"//成功//{ResultData}//";
    }
}
