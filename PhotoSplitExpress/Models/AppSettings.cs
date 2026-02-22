using System.Collections.Generic;

namespace PhotoSplitExpress.Models;

public class AppSettings
{
    public List<string> LastSelectedFolders { get; set; } = new List<string>();
    public bool IncludeJpeg { get; set; } = true;
    public bool IncludeRaw { get; set; } = true;
    public bool ProcessSubfolders { get; set; } = false;
    public string SelectedLanguage { get; set; } = "id";
}
