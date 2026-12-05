using SonderborgLibrary.Domain;
using SonderborgLibrary.Domain.Interfaces;
using SonderborgLibrary.Domain.Media;
using SonderborgLibrary.Domain.User;

namespace SonderborgLibrary.Presentation;

public class ConsoleUI
{
    private readonly Library _library;
    private readonly InputValidator _validator;

    public ConsoleUI(Library library, InputValidator validator)
    {
        _library = library;
        _validator = validator;
    }

    public void Run()
    {
        Console.WriteLine("=== Sonderborg Digital Library ===");

        while (true)
        {
            try
            {
                Console.WriteLine("\n1. Borrower\n2. Employee\n3. Admin\n0. Exit");
                int role = _validator.ReadInt("Choice", 0, 3);
                if (role == 0)
                {
                    Console.WriteLine("Bye!");
                    return;
                }

                string name = _validator.ReadText("Name");
                int age = _validator.ReadInt("Age", 0, 130);
                string ssn = _validator.ReadText("SSN");

                User user;
                if (role == 1) user = new Borrower(name, age, ssn);
                else if (role == 2) user = new Employee(name, age, ssn);
                else user = new Admin(name, age, ssn);

                if (user is Borrower borrower) BorrowerMenu(borrower);
                else if (user is Employee) StaffMenu(false);
                else if (user is Admin) StaffMenu(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    private void BorrowerMenu(Borrower borrower)
    {
        while (true)
        {
            Console.WriteLine("\n--- Borrower (" + borrower.Name + ") ---");
            Console.WriteLine("1. List media\n2. Borrow & rate media\n0. Back");
            int choice = _validator.ReadInt("Choice", 0, 2);
            if (choice == 0) return;

            if (choice == 1)
            {
                PrintAllMedia();
            }
            else if (choice == 2)
            {
                PrintAllMedia();
                int id = _validator.ReadInt("Media ID", 1, int.MaxValue);
                Media item = _library.GetMediaById(id);

                Console.WriteLine(item.GetDetails());
                Console.WriteLine("1. Borrow\n2. Rate (1-5)\n3. Use/Complete/Download");
                int action = _validator.ReadInt("Action", 1, 3);

                if (action == 1)
                {
                    item.Borrow(borrower);
                    Console.WriteLine("Borrowed.");
                }
                else if (action == 2)
                {
                    int score = _validator.ReadInt("Score", 1, 5);
                    item.Rate(borrower, score);
                    Console.WriteLine("Rated.");
                }
                else if (action == 3)
                {
                    if (item is IReadable r) Console.WriteLine(r.Read());
                    else if (item is IWatchable w) Console.WriteLine(w.Watch());
                    else if (item is IPlayable p) Console.WriteLine(p.Play());
                    else if (item is IExecutable e) Console.WriteLine(e.Execute());
                    else if (item is IDisplayable d) Console.WriteLine(d.Display());
                    else if (item is ICompletable c) Console.WriteLine(c.Complete());
                    else if (item is IDownloadable dl) Console.WriteLine(dl.Download());
                }
            }
        }
    }

    private void StaffMenu(bool isAdmin)
    {
        while (true)
        {
            Console.WriteLine(isAdmin ? "\n--- Admin ---" : "\n--- Employee ---");
            Console.WriteLine("1. List media\n2. Add media\n3. Remove media");
            if (isAdmin) Console.WriteLine("4. View users\n5. Add user\n6. Remove user");
            Console.WriteLine("0. Back");
            int max = isAdmin ? 6 : 3;
            int choice = _validator.ReadInt("Choice", 0, max);
            if (choice == 0) return;

            if (choice == 1) PrintAllMedia();
            else if (choice == 2) AddMedia();
            else if (choice == 3) _library.RemoveMedia(_validator.ReadInt("Media ID", 1, int.MaxValue));
            else if (choice == 4)
            {
                foreach (User u in _library.GetAllUsers())
                {
                    Console.WriteLine(u.GetSummary());
                }
            }
            else if (choice == 5) AddUser();
            else if (choice == 6) _library.RemoveUser(_validator.ReadText("SSN"));
        }
    }

    private void PrintAllMedia()
    {
        foreach (Media m in _library.GetAllMedia())
        {
            Console.WriteLine(m.Id + ": [" + m.GetType().Name + "] " + m.Title + " (Avg: " + m.GetAverageRating().ToString("0.0") + ")");
        }
    }

    private void AddMedia()
    {
        Console.WriteLine("1. EBook  2. Movie  3. Song  4. VideoGame  5. App  6. Podcast  7. Image");
        int t = _validator.ReadInt("Type", 1, 7);
        int id = _validator.ReadInt("ID", 1, int.MaxValue);
        string title = _validator.ReadText("Title");

        Media item;
        if (t == 1)
        {
            item = new EBook(id, title, _validator.ReadText("Author"), _validator.ReadText("Language"),
                _validator.ReadInt("Pages", 1, 100000), _validator.ReadInt("Year", 1000, 2100), _validator.ReadText("ISBN"));
        }
        else if (t == 2)
        {
            List<string> genres = new List<string>(_validator.ReadText("Genres (comma separated)").Split(','));
            item = new Movie(id, title, _validator.ReadText("Director"), genres,
                _validator.ReadInt("Year", 1880, 2100), _validator.ReadText("Language"), _validator.ReadInt("Minutes", 1, 1000));
        }
        else if (t == 3)
        {
            item = new Song(id, title, _validator.ReadText("Composer"), _validator.ReadText("Singer"),
                _validator.ReadText("Genre"), _validator.ReadText("Format"), _validator.ReadInt("Seconds", 1, 10000),
                _validator.ReadText("Language"));
        }
        else if (t == 4)
        {
            List<string> platforms = new List<string>(_validator.ReadText("Platforms (comma separated)").Split(','));
            item = new VideoGame(id, title, _validator.ReadText("Genre"), _validator.ReadText("Publisher"),
                _validator.ReadInt("Year", 1950, 2100), platforms);
        }
        else if (t == 5)
        {
            List<string> platforms = new List<string>(_validator.ReadText("Platforms (comma separated)").Split(','));
            double size = double.Parse(_validator.ReadText("Size MB"));
            item = new App(id, title, _validator.ReadText("Version"), _validator.ReadText("Publisher"), platforms, size);
        }
        else if (t == 6)
        {
            List<string> hosts = new List<string>(_validator.ReadText("Hosts (comma separated)").Split(','));
            List<string> guests = new List<string>(_validator.ReadText("Guests (comma separated)").Split(','));
            item = new Podcast(id, title, _validator.ReadInt("Year", 1990, 2100), hosts, guests,
                _validator.ReadInt("Episode", 1, 100000), _validator.ReadText("Language"));
        }
        else
        {
            double size = double.Parse(_validator.ReadText("Size MB"));
            DateTime date = DateTime.Parse(_validator.ReadText("Date (yyyy-MM-dd)"));
            item = new Image(id, title, _validator.ReadText("Resolution"), _validator.ReadText("Format"), size, date);
        }

        _library.AddMedia(item);
        Console.WriteLine("Added.");
    }

    private void AddUser()
    {
        Console.WriteLine("1. Borrower  2. Employee  3. Admin");
        int role = _validator.ReadInt("Role", 1, 3);
        string name = _validator.ReadText("Name");
        int age = _validator.ReadInt("Age", 0, 130);
        string ssn = _validator.ReadText("SSN");

        if (role == 1) _library.AddUser(new Borrower(name, age, ssn));
        else if (role == 2) _library.AddUser(new Employee(name, age, ssn));
        else _library.AddUser(new Admin(name, age, ssn));
        Console.WriteLine("User added.");
    }
}
