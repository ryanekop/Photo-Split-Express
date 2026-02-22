using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using PhotoSplitExpress.Models;

namespace PhotoSplitExpress.Services;

public class SplitService
{
    private readonly string[] _jpegExtensions = { ".jpg", ".jpeg" };
    private readonly string[] _rawExtensions = { ".arw", ".nef", ".cr2", ".cr3", ".rw2", ".nrw", ".raf", ".dng" };

    public event Action<LogEntry>? OnLog;
    public event Action<int, int>? OnProgress; // current, total

    private string GetLocalizedString(string key, string fallback)
    {
        try
        {
            var value = Application.Current?.FindResource(key);
            return value?.ToString() ?? fallback;
        }
        catch
        {
            return fallback;
        }
    }

    public async Task SplitFilesAsync(AppSettings settings)
    {
        var folders = settings.LastSelectedFolders;
        if (folders == null || folders.Count == 0) return;

        int totalFiles = 0;
        int processedFiles = 0;

        // Calculate total files
        await Task.Run(() =>
        {
            foreach (var folder in folders)
            {
                if (Directory.Exists(folder))
                {
                    totalFiles += CountFiles(folder, settings);
                }
            }
        });

        var startMsg = string.Format(GetLocalizedString("LogStarting", "Memulai proses pemisahan. Total file: {0}"), totalFiles);
        OnLog?.Invoke(new LogEntry(startMsg, LogType.Info));

        await Task.Run(() =>
        {
            foreach (var folder in folders)
            {
                if (!Directory.Exists(folder)) continue;
                
                ProcessFolder(folder, settings, ref processedFiles, totalFiles);
            }
        });

        OnLog?.Invoke(new LogEntry(GetLocalizedString("LogCompleted", "Proses pemisahan selesai."), LogType.Success));
        SoundService.PlaySuccess();
    }

    private int CountFiles(string folderPath, AppSettings settings)
    {
        int count = 0;
        try 
        {
            if (settings.ProcessSubfolders)
            {
                foreach (var subDir in Directory.GetDirectories(folderPath))
                {
                    var name = Path.GetFileName(subDir);
                    if (string.Equals(name, "JPEG", StringComparison.OrdinalIgnoreCase) || 
                        string.Equals(name, "RAW", StringComparison.OrdinalIgnoreCase))
                        continue;
                    count += CountFiles(subDir, settings);
                }
            }
            
            var files = Directory.GetFiles(folderPath);
            count += files.Count(f => IsImageFile(f, settings));
        }
        catch {}
        return count;
    }

    private void ProcessFolder(string folderPath, AppSettings settings, ref int processedFiles, int totalFiles)
    {
        try
        {
            if (settings.ProcessSubfolders)
            {
                foreach (var subDir in Directory.GetDirectories(folderPath))
                {
                    var name = Path.GetFileName(subDir);
                    if (string.Equals(name, "JPEG", StringComparison.OrdinalIgnoreCase) || 
                        string.Equals(name, "RAW", StringComparison.OrdinalIgnoreCase))
                        continue;

                    ProcessFolder(subDir, settings, ref processedFiles, totalFiles);
                }
            }

            var files = Directory.GetFiles(folderPath);
            
            var jpegPath = Path.Combine(folderPath, "JPEG");
            var rawPath = Path.Combine(folderPath, "RAW");
            bool createdJpeg = false;
            bool createdRaw = false;

            int movedCount = 0;

            foreach (var file in files)
            {
                if (ShouldSkip(file)) continue;

                var ext = Path.GetExtension(file).ToLower();
                string? targetFolder = null;

                if (settings.IncludeJpeg && _jpegExtensions.Contains(ext))
                {
                    targetFolder = jpegPath;
                    if (!createdJpeg) { Directory.CreateDirectory(jpegPath); createdJpeg = true; }
                }
                else if (settings.IncludeRaw && _rawExtensions.Contains(ext))
                {
                    targetFolder = rawPath;
                    if (!createdRaw) { Directory.CreateDirectory(rawPath); createdRaw = true; }
                }

                if (targetFolder != null)
                {
                    MoveFile(file, targetFolder);
                    movedCount++;
                    processedFiles++;
                    OnProgress?.Invoke(processedFiles, totalFiles);
                }
            }
            
            if (movedCount > 0)
            {
                var movedMsg = string.Format(
                    GetLocalizedString("LogMoved", "{0}: {1} file dipindahkan"), 
                    Path.GetFileName(folderPath), 
                    movedCount);
                OnLog?.Invoke(new LogEntry(movedMsg, LogType.Success));
                SoundService.PlayNotification();
            }
        }
        catch (Exception ex)
        {
            var errorMsg = string.Format(
                GetLocalizedString("LogError", "Error memproses {0}: {1}"), 
                folderPath, 
                ex.Message);
            OnLog?.Invoke(new LogEntry(errorMsg, LogType.Error));
            SoundService.PlayError();
        }
    }

    private bool IsImageFile(string path, AppSettings settings)
    {
         if (ShouldSkip(path)) return false;
         var ext = Path.GetExtension(path).ToLower();
         if (settings.IncludeJpeg && _jpegExtensions.Contains(ext)) return true;
         if (settings.IncludeRaw && _rawExtensions.Contains(ext)) return true;
         return false;
    }

    private bool ShouldSkip(string path)
    {
        try
        {
            var attr = File.GetAttributes(path);
            if ((attr & FileAttributes.Hidden) == FileAttributes.Hidden) return true;
        }
        catch { return true; } // access denied or other error
        return false;
    }

    private void MoveFile(string source, string targetDir)
    {
        var fileName = Path.GetFileName(source);
        var dest = Path.Combine(targetDir, fileName);

        if (File.Exists(dest))
        {
            var nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
            var ext = Path.GetExtension(fileName);
            var random = new Random().Next(1000, 9999);
            dest = Path.Combine(targetDir, $"{nameWithoutExt}_{random}{ext}");
        }

        File.Move(source, dest);
    }
}
