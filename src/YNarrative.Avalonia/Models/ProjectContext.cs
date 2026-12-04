using System.Collections.Generic;

namespace YNarrative.Avalonia.Models;

public sealed class ProjectContext
{
    public ProjectInfo ProjectInfo { get; set; } = new();
    
    public List<ChapterInfo> Chapters { get; } = new();

    public Dictionary<long, ChapterInfo> ChaptersByUid { get; } = new();

    public void AddChapter(ChapterInfo chapter)
    {
        if (ChaptersByUid.ContainsKey(chapter.Uid))
        {
            return;
        }

        Chapters.Add(chapter);
        ChaptersByUid.Add(chapter.Uid, chapter);
    }

    public void ClearChapters()
    {
        Chapters.Clear();
        ChaptersByUid.Clear();
    }

    public ChapterInfo? FindChapter(long uid)
    {
        return ChaptersByUid.GetValueOrDefault(uid);
    }
}