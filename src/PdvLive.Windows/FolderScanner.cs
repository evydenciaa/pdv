using System.IO;
using System.Text.RegularExpressions;
namespace PdvLive.Windows;
public sealed record FolderCount(int Files, bool SpecialMarkers);
public static partial class FolderScanner
{
    [GeneratedRegex(@"^\s*(\d+x|\d*c|\d*polaroid|g\d+[ab]+|ch\d+[ab]+)\s", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Marker();
    public static FolderCount Scan(string path, CancellationToken cancellation = default)
    {
        if (Path.GetFileName(Path.TrimEndingDirectorySeparator(path)).Equals("_deletadas_evydencia", StringComparison.OrdinalIgnoreCase))
            throw new IOException("Pasta de descarte não pode ser selecionada.");
        int count = 0; bool special = false;
        foreach (string file in Directory.EnumerateFiles(path, "*", SearchOption.TopDirectoryOnly))
        {
            cancellation.ThrowIfCancellationRequested();
            string ext = Path.GetExtension(file);
            if (!ext.Equals(".jpg", StringComparison.OrdinalIgnoreCase) && !ext.Equals(".jpeg", StringComparison.OrdinalIgnoreCase)) continue;
            count = checked(count + 1);
            if (!special && Marker().IsMatch(Path.GetFileNameWithoutExtension(file))) special = true;
        }
        cancellation.ThrowIfCancellationRequested();
        return new(count, special);
    }
}