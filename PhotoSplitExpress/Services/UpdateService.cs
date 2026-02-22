using AutoUpdaterDotNET;
using System;
using System.Windows.Threading;

namespace PhotoSplitExpress.Services;

public class UpdateService
{
    private DispatcherTimer? _timer;

    public void Initialize()
    {
        AutoUpdater.ShowSkipButton = true;
        AutoUpdater.ShowRemindLaterButton = true;
        AutoUpdater.ReportErrors = false;
        AutoUpdater.Start(Configuration.AppcastURL);
    }

    public void CheckForUpdatesAsync()
    {
        // Manual check: show feedback even if no update available
        AutoUpdater.ReportErrors = true;
        AutoUpdater.Start(Configuration.AppcastURL);
    }

    public void CheckForUpdatesInBackground()
    {
        _timer = new DispatcherTimer { Interval = TimeSpan.FromHours(24) };
        _timer.Tick += (s, e) =>
        {
            AutoUpdater.ReportErrors = false;
            AutoUpdater.Start(Configuration.AppcastURL);
        };
        _timer.Start();
    }

    public void Cleanup()
    {
        _timer?.Stop();
        _timer = null;
    }
}
