using System.Collections.ObjectModel;
using YNarrative.Avalonia.Models;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels.Tables;

public sealed record ChapterTableRow
{
    public required long Uid { get; init; }
    public required string Id { get; init; }
    public required string Title { get; init; }
    public required string Status { get; init; }
    public required string UpdatedAt { get; init; }
    public required string Description { get; init; }
    public required string Note { get; init; }
}

public partial class ChapterTableViewModel : ViewModelBase
{
    private readonly ChapterService _chapterService;
    private readonly ProjectSession _projectSession;
    
    public ChapterTableViewModel(ChapterService chapterService, ProjectSession projectSession)
    {
        _chapterService = chapterService;
        _projectSession = projectSession;

        _projectSession.ProjectOpenedOrClosed += OnProjectStateChanged;
    }
    
    // ================================================================================
    // 观察字段
    // ================================================================================
    
    public ObservableCollection<ChapterTableRow> Rows { get; } = new();
    
    // ================================================================================
    // 私有方法
    // ================================================================================

    private void OnProjectStateChanged(bool isOpen)
    {
        if (isOpen) LoadChapters();
        else Rows.Clear();
    }

    private void LoadChapters()
    {
        Rows.Clear();

        try
        {
            foreach (ChapterInfo chapter in _chapterService.GetChapters())
            {
                Rows.Add(new ChapterTableRow
                {
                    Uid = chapter.Uid,
                    Id = chapter.Id,
                    Title = chapter.Title,
                    Status = chapter.Status,
                    UpdatedAt = chapter.UpdatedAt
                        .ToLocalTime()
                        .ToString("yyyy-MM-dd HH:mm:ss"),
                    Description = chapter.Description ?? string.Empty,
                    Note = chapter.Note ?? string.Empty
                });
            }
        }
        catch
        {
            Rows.Clear();
        }
    }
}