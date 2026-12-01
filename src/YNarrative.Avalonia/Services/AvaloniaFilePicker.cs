using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace YNarrative.Avalonia.Services;

public sealed class AvaloniaFilePicker : IFilePicker
{
    private readonly TopLevel _topLevel;

    public AvaloniaFilePicker(TopLevel topLevel)
    {
        _topLevel = topLevel;
    }

    public async Task<string?> PickFolderAsync(string title)
    {
        FolderPickerOpenOptions options = new()
        {
            Title = title,
            AllowMultiple = false
        };

        IReadOnlyList<IStorageFolder> folders =
            await _topLevel.StorageProvider.OpenFolderPickerAsync(options);

        if (folders.Count == 0)
        {
            return null;
        }

        return folders[0].TryGetLocalPath();
    }

    public async Task<string?> PickProjectDatabaseAsync()
    {
        FilePickerFileType databaseFiles = new("SQLite 数据库")
        {
            Patterns =
            [
                "*.sqlite",
                "*.sqlite3",
                "*.db",
                "*.db3"
            ]
        };

        FilePickerOpenOptions options = new()
        {
            Title = "打开项目数据库",
            AllowMultiple = false,
            FileTypeFilter = [databaseFiles]
        };

        IReadOnlyList<IStorageFile> files =
            await _topLevel.StorageProvider.OpenFilePickerAsync(options);

        if (files.Count == 0)
        {
            return null;
        }

        return files[0].TryGetLocalPath();
    }
}
