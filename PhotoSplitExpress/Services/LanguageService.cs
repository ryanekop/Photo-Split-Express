using System.Globalization;
using System.Threading;

namespace PhotoSplitExpress.Services;

public class LanguageService
{
    public void SetLanguage(string languageCode)
    {
        try 
        {
            var culture = new CultureInfo(languageCode);
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
        }
        catch
        {
            // Fallback or ignore invalid culture
        }
    }
}
