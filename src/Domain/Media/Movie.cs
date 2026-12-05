using SonderborgLibrary.Domain.Interfaces;

namespace SonderborgLibrary.Domain.Media;

public class Movie : Media, IWatchable, IDownloadable
{
    public string Director { get; set; }
    public List<string> Genres { get; set; }
    public int ReleaseYear { get; set; }
    public string Language { get; set; }
    public int Duration { get; set; }

    public Movie(int id, string title, string director, List<string> genres, int releaseYear, string language, int duration)
        : base(id, title)
    {
        Director = director;
        Genres = genres;
        ReleaseYear = releaseYear;
        Language = language;
        Duration = duration;
    }

    public string Watch() { return "Watching " + Title + " (" + Duration + " min)."; }
    public string Download() { return "Downloading " + Title + "."; }

    public override string GetDetails()
    {
        return base.GetDetails() + "\nDirector: " + Director + " | Genres: " + string.Join(", ", Genres) + " | Year: " + ReleaseYear + " | Lang: " + Language + " | " + Duration + " min";
    }
}
