using SonderborgLibrary.Domain.Interfaces;

namespace SonderborgLibrary.Domain.Media;

public class VideoGame : Media, IPlayable, IDownloadable, ICompletable
{
    public string Genre { get; set; }
    public string Publisher { get; set; }
    public int ReleaseYear { get; set; }
    public List<string> Platforms { get; set; }

    public VideoGame(int id, string title, string genre, string publisher, int releaseYear, List<string> platforms)
        : base(id, title)
    {
        Genre = genre;
        Publisher = publisher;
        ReleaseYear = releaseYear;
        Platforms = platforms;
    }

    public string Play() { return "Playing " + Title + "."; }
    public string Download() { return "Downloading " + Title + "."; }
    public string Complete() { return "Completed " + Title + "."; }

    public override string GetDetails()
    {
        return base.GetDetails() + "\nGenre: " + Genre + " | Publisher: " + Publisher + " | Year: " + ReleaseYear + " | Platforms: " + string.Join(", ", Platforms);
    }
}