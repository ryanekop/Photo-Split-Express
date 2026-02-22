using System.Diagnostics;
using System.Windows;
using PhotoSplitExpress.Services;

namespace PhotoSplitExpress;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        
        // Prevent app from shutting down when the verification/activation window closes
        ShutdownMode = ShutdownMode.OnExplicitShutdown;
        
        // Load saved language preference
        LoadSavedLanguage();
        
        try
        {
            var licenseService = new LicenseService();
            
            // Check if we have a local license
            if (licenseService.IsLicensed())
            {
                // Show verification dialog while checking online
                await VerifyLicenseWithDialog(licenseService);
            }
            else
            {
                // No local license - show activation window
                ShowActivationWindow();
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Startup error: {ex.Message}");
            ShowActivationWindow();
        }
    }
    
    private async Task VerifyLicenseWithDialog(LicenseService licenseService)
    {
        while (true)
        {
            // Show a verification window with ModernWPF styling
            var verifyWindow = new VerificationWindow();
            verifyWindow.Show();
            
            LicenseCheckResult result;
            try
            {
                // Verify with server
                result = await licenseService.CheckLicenseAsync();
                Debug.WriteLine($"License check result: {result}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"License check exception: {ex.Message}");
                result = LicenseCheckResult.NetworkError;
            }
            
            verifyWindow.Close();
            
            switch (result)
            {
                case LicenseCheckResult.Valid:
                    // Valid - show main window
                    ShowMainWindow();
                    return;
                    
                case LicenseCheckResult.NetworkError:
                    // No internet - show retry dialog
                    SoundService.PlayError();
                    var noInternetTitle = GetString("NoInternetTitle", "No Internet Connection");
                    var noInternetMessage = GetString("NoInternetMessage", "Internet connection is required to verify your license. Please check your connection and try again.");
                    
                    var dialogResult = MessageBox.Show(
                        noInternetMessage,
                        noInternetTitle,
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);
                    
                    if (dialogResult == MessageBoxResult.Yes)
                    {
                        // Retry - loop continues
                        continue;
                    }
                    else
                    {
                        // Quit app
                        Shutdown();
                        return;
                    }
                    
                case LicenseCheckResult.Locked:
                    // License is active on another device - force logout
                    SoundService.PlayError();
                    licenseService.RevokeLicense();
                    var lockedTitle = GetString("LicenseLockedTitle", "License Locked");
                    var lockedMessage = GetString("LicenseLockedMessage", "This license has been activated on another device. Please contact admin to transfer your license.");
                    MessageBox.Show(
                        lockedMessage,
                        lockedTitle,
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    ShowActivationWindow();
                    return;
                    
                case LicenseCheckResult.Invalid:
                case LicenseCheckResult.NoLicense:
                default:
                    // Invalid license - revoke and show activation
                    SoundService.PlayError();
                    licenseService.RevokeLicense();
                    ShowActivationWindow();
                    return;
            }
        }
    }
    
    private void ShowMainWindow()
    {
        var mainWindow = new MainWindow();
        MainWindow = mainWindow;
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        mainWindow.Show();
    }
    
    private string GetString(string key, string fallback)
    {
        return TryFindResource(key) as string ?? fallback;
    }
    
    private void ShowActivationWindow()
    {
        var activationWindow = new ActivationWindow();
        MainWindow = activationWindow;
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        activationWindow.Show();
    }
    
    private void LoadSavedLanguage()
    {
        try
        {
            var savedLanguage = SettingsService.Language;
            var dict = new ResourceDictionary();
            
            switch (savedLanguage)
            {
                case "en-US":
                    dict.Source = new System.Uri("Resources/Strings/Strings.en-US.xaml", System.UriKind.Relative);
                    break;
                default:
                    dict.Source = new System.Uri("Resources/Strings/Strings.id-ID.xaml", System.UriKind.Relative);
                    break;
            }
            
            // Remove default and add saved preference
            var oldDict = Resources.MergedDictionaries
                .FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains("Strings."));
            
            if (oldDict != null)
            {
                Resources.MergedDictionaries.Remove(oldDict);
            }
            Resources.MergedDictionaries.Add(dict);
        }
        catch { }
    }
}
