using LightsOutGame.Wpf.ViewModels;
using System.ComponentModel;
using System.Windows;

namespace LightsOutGame.Wpf;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    /// <summary>true — окно закрыто кнопкой «Сменить игрока», и надо снова показать вход.</summary>
    public bool SwitchPlayerRequested { get; private set; }

    private MainWindowViewModel ViewModel => (MainWindowViewModel)DataContext;

    protected override void OnClosing(CancelEventArgs e)
    {
        ViewModel.SaveOnExit();
        base.OnClosing(e);
    }

    private void SwitchPlayer_Click(object sender, RoutedEventArgs e)
    {
        SwitchPlayerRequested = true;
        Close();
    }

    private void Continue_Click(object sender, RoutedEventArgs e)
    {
        // после загрузки партии переходим на вкладку «Игра»
        Tabs.SelectedIndex = 0;
    }
}
