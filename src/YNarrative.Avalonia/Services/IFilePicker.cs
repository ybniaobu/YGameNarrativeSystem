using System.Threading.Tasks;

namespace YNarrative.Avalonia.Services;

public interface IFilePicker
{
    Task<string?> PickFolderAsync(string title);

    Task<string?> PickProjectDatabaseAsync();
}
