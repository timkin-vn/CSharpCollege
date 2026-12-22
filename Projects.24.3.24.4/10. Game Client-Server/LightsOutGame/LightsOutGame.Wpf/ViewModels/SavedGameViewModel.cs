using LightsOutGame.Common.BusinessDtos;

namespace LightsOutGame.Wpf.ViewModels;

/// <summary>Строка в списке незаконченных партий.</summary>
public class SavedGameViewModel(GameStateDto dto)
{
    public int Id => dto.Id;

    public string Title =>
        $"{MainWindowViewModel.DifficultyTitle(dto.Difficulty)} — ходов: {dto.MoveCount}, " +
        $"горит: {dto.LitCount}, {TimeSpan.FromSeconds(dto.ElapsedSeconds):mm\\:ss}";

    public string UpdatedText => $"изменена {dto.UpdatedAt.ToLocalTime():dd.MM.yyyy HH:mm}";
}
