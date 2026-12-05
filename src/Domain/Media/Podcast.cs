using SonderborgLibrary.Domain.Interfaces;

namespace SonderborgLibrary.Domain.Media;

public class Podcast : Media, IPlayable, IDownloadable, ICompletable
{
    public int ReleaseYear { get; set; }
    public List<string> Hosts { get; set; }
    public List<string> Guests { get; set; }
    public int EpisodeNumber { get; set; }
    public string Language { get; set; }

    public Podcast(int id, string title, int releaseYear, List<string> hosts, List<string> guests, int episodeNumber, string language)
        : base(id, title)
    {
        ReleaseYear = releaseYear;
        Hosts = hosts;
        Guests = guests;
        EpisodeNumber = episodeNumber;
        Language = language;
    }

    public string Play() { return "Playing " + Title + " ep " + EpisodeNumber + "."; }
    public string Download() { return "Downloading " + Title + " ep " + EpisodeNumber + "."; }
    public string Complete() { return "Completed " + Title + " ep " + EpisodeNumber + "."; }

    public override string GetDetails()
    {
        return base.GetDetails() + "\nEp: #" + EpisodeNumber + " (" + ReleaseYear + ") | Hosts: " + string.Join(", ", Hosts) + " | Guests: " + string.Join(", ", Guests) + " | Lang: " + Language;
    }
}