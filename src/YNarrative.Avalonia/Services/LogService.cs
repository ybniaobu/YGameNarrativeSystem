using System;
using System.Collections.ObjectModel;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Services;

public sealed class LogService
{
    public ObservableCollection<ConsoleEntry> Entries { get; } = new();
    
    public void Info(string message)
    {
        Add("INFO", message);
    }
    
    public void Error(string message)
    {
        Add("ERROR", message);
    }
    
    public void Clear()
    {
        Entries.Clear();
    }
    
    private void Add(string level, string message)
    {
        Entries.Add(new ConsoleEntry(DateTimeOffset.Now, level, message));
    }
}