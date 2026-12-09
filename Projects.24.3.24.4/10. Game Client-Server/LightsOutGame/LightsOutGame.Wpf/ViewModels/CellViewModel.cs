using LightsOutGame.Wpf.Infrastructure;
using System.Windows.Input;

namespace LightsOutGame.Wpf.ViewModels;

public class CellViewModel : ViewModelBase
{
    private bool _isOn;

    private bool _isHint;

    public CellViewModel(int row, int column, Func<int, int, Task> press)
    {
        Row = row;
        Column = column;
        PressCommand = new RelayCommand(async () => await press(Row, Column));
    }

    public int Row { get; }

    public int Column { get; }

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
