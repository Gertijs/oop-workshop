using SonderborgLibrary.Domain.Interfaces;

namespace SonderborgLibrary.Domain.Media;

public class EBook : Media, IReadable, IDownloadable
{
    public string Author { get; set; }
    public string Language { get; set; }
    public int Pages { get; set; }
    public int Year { get; set; }
    public string Isbn { get; set; }

    public EBook(int id, string title, string author, string language, int pages, int year, string isbn)
        : base(id, title)
    {
        Author = author;
        Language = language;
        Pages = pages;
        Year = year;
        Isbn = isbn;
    }

    public string Read() { return "Reading " + Title + " by " + Author + "."; }
    public string Download() { return "Downloading " + Title + "."; }

    public override string GetDetails()
    {
        return base.GetDetails() + "\nAuthor: " + Author + " | Lang: " + Language + " | Pages: " + Pages + " | Year: " + Year + " | ISBN: " + Isbn;
    }
}