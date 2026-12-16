using System.Text;

namespace StudentCrud;

public static class AppLogger
{
    public static void Log(string level, string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(level);
        ArgumentNullException.ThrowIfNull(message);

        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "StudentRecords");
        Directory.CreateDirectory(folder);

        string file = Path.Combine(folder, "application.log");
        string safeLevel = Sanitize(level);
        string safeMessage = Sanitize(message);
        string entry =
            DateTimeOffset.Now.ToString("O") + " | " +
            safeLevel + " | " +
            Application.ProductVersion + " | " +
            safeMessage + Environment.NewLine;

        File.AppendAllText(file, entry, Encoding.UTF8);
    }

    private static string Sanitize(string value) =>
        value.Replace('\r', ' ').Replace('\n', ' ').Replace('|', '/');
}
