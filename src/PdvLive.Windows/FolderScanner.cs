namespace PdvLive.Windows;
public sealed record FolderCount(int Files, bool SpecialMarkers);
public static class FolderScanner
{
    public static FolderCount Scan(string path)
    {
        int count = 0; bool special = false;
        foreach (string file in Directory.EnumerateFiles(path, "*", SearchOption.TopDirectoryOnly))
        {
            string ext = Path.GetExtension(file);
            if (!ext.Equals(".jpg", StringComparison.OrdinalIgnoreCase) && !ext.Equals(".jpeg", StringComparison.OrdinalIgnoreCase)) continue;
            count++;
            string name = Path.GetFileNameWithoutExtension(file);
            if (System.Text.RegularExpressions.Regex.IsMatch(name, @"^(\d+x|\d*c|\d*polaroid|g\d+[ab]+|ch\d+[ab]+)\s", System.Text.RegularExpressions.RegexOptions.IgnoreCase)) special = true;
        }
        return new(count, special);
    }
}
