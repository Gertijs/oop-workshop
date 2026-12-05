using SonderborgLibrary.Domain.Interfaces;

namespace SonderborgLibrary.Domain.Media;

public class Image : Media, IDisplayable, IDownloadable
{
    public string Resolution { get; set; }
    public string FileFormat { get; set; }
    public double FileSize { get; set; }
    public DateTime DateTaken { get; set; }

    public Image(int id, string title, string resolution, string fileFormat, double fileSize, DateTime dateTaken)
        : base(id, title)
    {
        Resolution = resolution;
        FileFormat = fileFormat;
        FileSize = fileSize;
        DateTaken = dateTaken;
    }

    public string Display() { return "Showing " + Title + " (" + Resolution + ")."; }
    public string Download() { return "Downloading " + Title + "."; }

    public override string GetDetails()
    {
        return base.GetDetails() + "\nResolution: " + Resolution + " | Format: " + FileFormat + " | Size: " + FileSize + " MB | Date: " + DateTaken.ToString("yyyy-MM-dd");
    }
}