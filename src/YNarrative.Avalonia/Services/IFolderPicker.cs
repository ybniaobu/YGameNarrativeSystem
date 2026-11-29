using System.Threading.Tasks;

namespace YNarrative.Avalonia.Services;

public interface IFolderPicker
{
    Task<string?> PickFolderAsync(string title);
}