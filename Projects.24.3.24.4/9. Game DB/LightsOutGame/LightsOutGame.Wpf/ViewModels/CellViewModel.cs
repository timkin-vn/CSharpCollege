using LightsOutGame.Business.Models;
using LightsOutGame.Wpf.Infrastructure;
using System.Windows.Input;

namespace LightsOutGame.Wpf.ViewModels;

public class CellViewModel : ViewModelBase
{
    private bool _isOn;

    private bool _isHint;

    public CellViewModel(CellPosition position, Action<CellPosition> press)
    {
        Position = position;
        PressCommand = new RelayCommand(() => press(Position));
    }

    public CellPosition Position { get; }

    public bool IsOn
    {
        get => _isOn;
        set => SetField(ref _isOn, value);
    }

    public bool IsHint
    {
        get => _isHint;
        set => SetField(ref _isHint, value);
    }

    public ICommand PressCommand { get; }
}
