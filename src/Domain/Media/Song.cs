using SonderborgLibrary.Domain.Interfaces;

namespace SonderborgLibrary.Domain.Media;

public class Song : Media, IPlayable, IDownloadable
{
    public string Composer { get; set; }
    public string Singer { get; set; }
    public string Genre { get; set; }
    public string FileType { get; set; }
    public int Duration { get; set; }
    public string Language { get; set; }

    public Song(int id, string title, string composer, string singer, string genre, string fileType, int duration, string language)
        : base(id, title)
    {
        Composer = composer;
        Singer = singer;
        Genre = genre;
        FileType = fileType;
        Duration = duration;
        Language = language;
    }

    public string Play() { return "Playing " + Title + " by " + Singer + "."; }
    public string Download() { return "Downloading " + Title + "."; }

    public override string GetDetails()
    {
        return base.GetDetails() + "\nSinger: " + Singer + " | Composer: " + Composer + " | Genre: " + Genre + " | Format: " + FileType + " | " + Duration + "s | Lang: " + Language;
    }
}