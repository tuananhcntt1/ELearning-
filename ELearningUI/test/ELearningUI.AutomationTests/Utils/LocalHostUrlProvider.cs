using Newtonsoft.Json.Linq;

namespace ELearningUI.AutomationTests.Utils;

public static class LocalHostUrlProvider
{
    public static string GetApplicationUrl()
    {
        // Start from base directory of test project (e.g., bin/Debug/net7.0/)
        var currentDir = AppContext.BaseDirectory;

        // Traverse up to solution root (adjust level as needed)
        var solutionRoot = Directory.GetParent(currentDir)?.Parent?.Parent?.Parent?.Parent?.Parent;

        if (solutionRoot == null)
            throw new DirectoryNotFoundException("Unable to locate solution root directory.");

        // Build path to launchSettings.json in web app
        var launchSettingsPath = Path.Combine(
            solutionRoot.FullName,
            "src", "WebApp", "Properties", "launchSettings.json");

        if (!File.Exists(launchSettingsPath))
            throw new FileNotFoundException($"launchSettings.json not found at {launchSettingsPath}");

        var json = File.ReadAllText(launchSettingsPath);
        var jObject = JObject.Parse(json);

        //var profile = jObject["profiles"]
        //    .Children<JProperty>()
        //    .FirstOrDefault(p => p.Value["applicationUrl"] != null);
        var profile = jObject["profiles"]["https"];
        var applicationUrl = profile?["applicationUrl"]?.ToString();

        if (applicationUrl == null)
            throw new InvalidDataException("applicationUrl not found in launchSettings.json");

        // Prefer HTTPS if available
        var urls = applicationUrl.Split(';');
        var httpsUrl = urls.FirstOrDefault(u => u.StartsWith("https"));
        return httpsUrl ?? urls.First();
    }
}
