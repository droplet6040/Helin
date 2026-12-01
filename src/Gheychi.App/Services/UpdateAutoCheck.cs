namespace Gheychi.App.Services;

// [Helin Offline] Startup/resume update auto-check disabled (eliminates idle 5s timer).
internal static class UpdateAutoCheck
{
    public static Task RunAsync() => Task.CompletedTask;
}
