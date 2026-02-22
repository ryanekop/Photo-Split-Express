using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Navigation;
using PhotoSplitExpress.Services;
using PhotoSplitExpress.ViewModels;

namespace PhotoSplitExpress;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void BtnLanguage_Click(object sender, RoutedEventArgs e)
    {
        BtnLanguage.ContextMenu.IsOpen = true;
    }

    private void IndonesianMenuItem_Click(object sender, RoutedEventArgs e)
    {
        SetLanguage("id-ID");
    }

    private void EnglishMenuItem_Click(object sender, RoutedEventArgs e)
    {
        SetLanguage("en-US");
    }

    private void SetLanguage(string culture)
    {
        var dict = new ResourceDictionary();
        switch (culture)
        {
            case "en-US":
                dict.Source = new Uri("Resources/Strings/Strings.en-US.xaml", UriKind.Relative);
                break;
            default:
                culture = "id-ID";
                dict.Source = new Uri("Resources/Strings/Strings.id-ID.xaml", UriKind.Relative);
                break;
        }

        // Find and remove old language dictionary, then add new one
        var oldDict = Application.Current.Resources.MergedDictionaries
            .FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains("Strings."));
        
        if (oldDict != null)
        {
            Application.Current.Resources.MergedDictionaries.Remove(oldDict);
        }
        Application.Current.Resources.MergedDictionaries.Add(dict);
        
        // Save language preference
        SettingsService.Language = culture;
    }

    private void Window_Drop(object sender, DragEventArgs e)
    {
        HideDragOverlay();
        HandleDrop(e);
    }

    private void Window_DragOver(object sender, DragEventArgs e)
    {
        HandleDragOver(e);
        if (e.Effects == DragDropEffects.Copy)
        {
            ShowDragOverlay();
        }
    }
    
    private void Window_DragLeave(object sender, DragEventArgs e)
    {
        HideDragOverlay();
    }

    private void FolderList_Drop(object sender, DragEventArgs e)
    {
        HideDragOverlay();
        HandleDrop(e);
    }

    private void FolderList_DragOver(object sender, DragEventArgs e)
    {
        HandleDragOver(e);
    }
    
    private void ShowDragOverlay()
    {
        DragDropOverlay.Visibility = Visibility.Visible;
    }
    
    private void HideDragOverlay()
    {
        DragDropOverlay.Visibility = Visibility.Collapsed;
    }

    private void HandleDragOver(DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            var paths = (string[])e.Data.GetData(DataFormats.FileDrop);
            // Check if at least one is a folder
            bool hasFolder = false;
            foreach (var path in paths)
            {
                if (Directory.Exists(path))
                {
                    hasFolder = true;
                    break;
                }
            }
            e.Effects = hasFolder ? DragDropEffects.Copy : DragDropEffects.None;
        }
        else
        {
            e.Effects = DragDropEffects.None;
        }
        e.Handled = true;
    }

    private void HandleDrop(DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            var paths = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (DataContext is MainViewModel vm)
            {
                foreach (var path in paths)
                {
                    if (Directory.Exists(path))
                    {
                        vm.AddFolderPath(path);
                    }
                }
            }
        }
        e.Handled = true;
    }

    private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
        Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
        e.Handled = true;
    }
}