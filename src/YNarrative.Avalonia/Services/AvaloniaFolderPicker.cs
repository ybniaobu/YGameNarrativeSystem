using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace YNarrative.Avalonia.Services;

public class AvaloniaFolderPicker : IFolderPicker
{
    private readonly TopLevel _topLevel;

    public AvaloniaFolderPicker(TopLevel topLevel)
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

}