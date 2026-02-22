using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PhotoSplitExpress.Models;
using PhotoSplitExpress.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace PhotoSplitExpress.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly SplitService _splitService;
    private readonly UpdateService _updateService;
    private readonly LanguageService _languageService;
    private readonly LicenseService _licenseService;
    private string? _lastProcessedFolder;

    [ObservableProperty]
    private ObservableCollection<string> _folders = new ObservableCollection<string>();

    [ObservableProperty]
    private bool _includeJpeg = true;

    [ObservableProperty]
    private bool _includeRaw = true;

    [ObservableProperty]
    private bool _processSubfolders = false;

    [ObservableProperty]
    private ObservableCollection<LogEntry> _logs = new ObservableCollection<LogEntry>();

    [ObservableProperty]
    private bool _isProcessing;

    [ObservableProperty]
    private double _progressValue; 

    public bool HasNoFolders => Folders.Count == 0;

    public MainViewModel()
    {
        _splitService = new SplitService();
        _updateService = new UpdateService();
        _languageService = new LanguageService();
        _licenseService = new LicenseService();

        _splitService.OnLog += (entry) => 
        {
            Application.Current.Dispatcher.Invoke(() => 
            {
                Logs.Add(entry);
            });
        };
        
        _splitService.OnProgress += (current, total) =>
        {
             Application.Current.Dispatcher.Invoke(() => 
             {
                 if (total > 0)
                    ProgressValue = (double)current / total * 100;
             });
        };

        Folders.CollectionChanged += (s, e) => OnPropertyChanged(nameof(HasNoFolders));

        // Initialize Update Service
        try {
            _updateService.Initialize();
            _updateService.CheckForUpdatesInBackground();
        } catch {}
    }
    
    [RelayCommand]
    private void AddFolder()
    {
        var dialog = new Microsoft.Win32.OpenFolderDialog();
        dialog.Multiselect = true;
        dialog.Title = "Select Folders";
        if (dialog.ShowDialog() == true)
        {
            foreach (var name in dialog.FolderNames)
            {
                AddFolderPath(name);
            }
        }
    }

    public void AddFolderPath(string path)
    {
        if (!Folders.Contains(path))
        {
            Folders.Add(path);
            _lastProcessedFolder = path;
        }
    }

    [RelayCommand]
    private void RemoveFolder(string folder)
    {
        if (Folders.Contains(folder)) Folders.Remove(folder);
    }

    [RelayCommand]
    private void ClearFolders()
    {
        Folders.Clear();
    }

    [RelayCommand]
    private async Task SplitNow()
    {
        if (IsProcessing) return;
        if (Folders.Count == 0)
        {
            Logs.Add(new LogEntry(GetLocalizedString("LogNoFolders", "Tidak ada folder yang dipilih."), LogType.Warning));
            return;
        }

        IsProcessing = true;
        ProgressValue = 0;
        
        var settings = new AppSettings
        {
            LastSelectedFolders = new List<string>(Folders),
            IncludeJpeg = IncludeJpeg,
            IncludeRaw = IncludeRaw,
            ProcessSubfolders = ProcessSubfolders
        };
        
        _lastProcessedFolder = Folders.FirstOrDefault();
        await _splitService.SplitFilesAsync(settings);
        
        IsProcessing = false;
    }

    [RelayCommand]
    private void ClearLog()
    {
        Logs.Clear();
    }
    
    [RelayCommand]
    private void CheckUpdates()
    {
        _updateService.CheckForUpdatesAsync();
    }

    [RelayCommand]
    private void OpenDestination()
    {
        if (!string.IsNullOrEmpty(_lastProcessedFolder) && System.IO.Directory.Exists(_lastProcessedFolder))
        {
            Process.Start(new ProcessStartInfo(_lastProcessedFolder) { UseShellExecute = true });
        }
        else if (Folders.Count > 0 && System.IO.Directory.Exists(Folders[0]))
        {
            Process.Start(new ProcessStartInfo(Folders[0]) { UseShellExecute = true });
        }
    }

    private string GetLocalizedString(string key, string fallback)
    {
        try
        {
            var value = Application.Current.FindResource(key);
            return value?.ToString() ?? fallback;
        }
        catch
        {
            return fallback;
        }
    }
}
