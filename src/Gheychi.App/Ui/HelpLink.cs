namespace Gheychi.App.Ui;

// [Helin Offline] External GitHub Issues and Privacy Policy links disabled.
internal static class HelpLink
{
    public static readonly string IssuesUrl = string.Empty;
    public static readonly string PrivacyPolicyUrl = string.Empty;

    public static Task OpenAsync() => Task.CompletedTask;

    public static Task OpenPrivacyPolicyAsync() => Task.CompletedTask;
}
