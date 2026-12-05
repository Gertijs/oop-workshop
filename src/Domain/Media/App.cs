using SonderborgLibrary.Domain.Interfaces;

namespace SonderborgLibrary.Domain.Media;

public class App : Media, IExecutable, IDownloadable
{
    public string Version { get; set; }
    public string Publisher { get; set; }
    public List<string> Platforms { get; set; }
    public double FileSize { get; set; }

    public App(int id, string title, string version, string publisher, List<string> platforms, double fileSize)
        : base(id, title)
    {
        Version = version;
        Publisher = publisher;
        Platforms = platforms;
        FileSize = fileSize;
    }

    public string Execute() { return "Running " + Title + " v" + Version + "."; }
    public string Download() { return "Downloading " + Title + "."; }

    public override string GetDetails()
    {
        return base.GetDetails() + "\nVersion: " + Version + " | Publisher: " + Publisher + " | Platforms: " + string.Join(", ", Platforms) + " | Size: " + FileSize + " MB";
    }
}