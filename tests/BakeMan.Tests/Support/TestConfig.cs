namespace BakeMan.Tests.Support;

public static class TestConfig
{
    public static string BaseUrl => (Environment.GetEnvironmentVariable("BAKEMAN_URL") ?? "http://localhost:5080").TrimEnd('/');
    public const string User = "admin";
    public const string Password = "Admin123!";
    public static bool Headless => Environment.GetEnvironmentVariable("HEADLESS") == "1";
}
