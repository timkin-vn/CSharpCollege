using LightsOutGame.Common.Dtos;

namespace LightsOutGame.Wpf.ViewModels;

/// <summary>Строка таблицы рекордов.</summary>
public class RecordViewModel(int place, RecordDto dto)
{
    public int Place => place;

    public string PlayerName => dto.PlayerName;

    public string SizeText => $"{dto.Size}×{dto.Size}";

    public string DifficultyText => MainWindowViewModel.DifficultyTitle(dto.Difficulty);

    public int MoveCount => dto.MoveCount;

    public string TimeText => TimeSpan.FromSeconds(dto.ElapsedSeconds).ToString(@"mm\:ss");

    public string DateText => dto.FinishedAt.ToLocalTime().ToString("dd.MM.yyyy");
}
