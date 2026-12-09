using LightsOutGame.Common.Dtos;

namespace LightsOutGame.Wpf.ViewModels;

/// <summary>Строка в списке незаконченных партий.</summary>
public class SavedGameViewModel(GameDto dto)
{
    public int Id => dto.Id;

    public string Title =>
        $"{MainWindowViewModel.DifficultyTitle(dto.Difficulty)} — ходов: {dto.MoveCount}, " +
        $"горит: {dto.Lights.Count(c => c == '1')}, {TimeSpan.FromSeconds(dto.ElapsedSeconds):mm\\:ss}";

    public string UpdatedText => $"изменена {dto.UpdatedAt.ToLocalTime():dd.MM.yyyy HH:mm}";
}
