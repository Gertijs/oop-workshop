# oop-workshop

Console application for Sønderborg's library: a digital platform to manage and share a collection of digital media (e-books, movies, songs, video games, apps, podcasts and images).

**Team:** Martin Kolář, Janis Davids Smits, Domantas Narmantas

**Course:** Object-Oriented Programming Workshop, SDU, November 2026

# Functional and Non-Functional requirements

**Functional requirements** :
| ID | Requirement | Priority |
| :---- | :---- | :---- |
| 1 | The system shall manage seven media types: e-book, movie, song, video game, app, podcast and image. | Must have |
| 2 | The system shall store the specific information of each media type (for example author and ISBN for an e-book, or resolution and date taken for an image). | Must have |
| 3 | The system shall provide the actions specific to each media type: read, watch, play, listen, execute, display, complete and download. - The system shall allow users to borrow any media item. | Must have |
| 4 | The system shall allow only users who have borrowed an item to rate it. | Must have |
| 5 | The system shall support three user categories (Admin, Employee and Borrower), each with a name, age and social security number. |Must have |
| 6 | The system shall allow a Borrower to list items by type, select an item, preview its details and rate it. | Must have |
| 7 | The system shall allow an Employee to add and remove media items. | Must have |
| 8 | The system shall allow an Admin to do everything an Employee can, and additionally to view, create, update and delete Borrowers and Employees. | Must have |
| 9 | The system shall validate all user inputs and handle errors and invalid actions without crashing. | Must have |
| 10 | The system should save and load media and user data from external files, so the state is reconstructed on startup. | Should have |
| 11 | The system could require users to log in with stored credentials. | Could have |
| 12 | The system does not play, display or download real media files (actions are simulated by console messages). | Will not have |

**Non-Functional Requirements** :
| ID | Requirement | Priority |
| :---- | :---- | :---- |
| 1 | The system shall be developed in C#. | Must have |
| 2 | The system shall operate in a console environment. | Must have |
| 3 | The system shall follow a three-layer architecture: Presentation, Domain and Persistence. | Must have |
| 4 | The system shall be extensible: new media types or user roles can be added without changing existing functionality. | Must have |
| 5 | The system should be covered by unit tests for its key classes. | Should have |

# Noun and Verb analysis

The main class is **ConsoleUI**, started from `Program.cs`. It asks the user for their role, shows the menu of that role, forwards the chosen actions to the rest of the program and handles propagated errors. Together with **InputValidator** it forms the Presentation layer.

**Library** is the central class of the Domain layer. It stores all media items and all users, and it is the only way for the UI to add, remove, list and update them. This is the noun that appears in the system description and the verbs *add*, *remove*, *list*, *create*, *update* and *delete* belong to it.

**Media** is an abstract class, because all seven media types share the same core: an id, a title, a list of borrowers and a list of ratings. The seven concrete classes **EBook**, **Movie**, **Song**, **VideoGame**, **App**, **Podcast** and **Image** extend it and add only their own attributes.

The verbs *read*, *watch*, *play*, *listen*, *execute*, *display*, *complete*, *download* and *rate* describe abilities, not kinds of objects. They are therefore modelled as the interfaces **IReadable**, **IWatchable**, **IPlayable**, **IExecutable**, **IDisplayable**, **ICompletable**, **IDownloadable** and **IRatable**. A media class implements exactly the interfaces that fit it (a video game is playable, downloadable and completable), and a new ability can be added without changing existing media classes.

**User** is an abstract class holding the name, age and social security number shared by all roles. **Borrower** and **Employee** extend it, and **Admin** extends **Employee**, because an Admin has all the rights of an Employee and adds the management of users.

**Rating** is a small class that stores a score and the Borrower who gave it. It is created only when the Borrower has borrowed the item.

# CRC Cards

| ConsoleUI |  |
| :---: | :---: |
| Responsibilities | Collaborators |
| Top-level console class. Asks for the user's role, shows the menu for that role, calls Library and media actions, prints results, and handles errors. | Library, InputValidator, User |

| InputValidator |  |
| :---: | :---: |
| Responsibilities | Collaborators |
| Reads input from the console and validates numbers in a range, non-empty text, and menu choices. | ConsoleUI |

| Library |  |
| :---: | :---: |
| Responsibilities | Collaborators |
| Stores all media items and users. Adds, removes, updates, lists, filters, and sorts them. | Media, User |

| Media (abstract) |  |
| :---: | :---: |
| Responsibilities | Collaborators |
| Holds id, title, genre label, and optional duration. Tracks borrowers, stores ratings, calculates average rating, formats details, and implements IRatable. | Rating, Borrower |

| EBook |  |
| :---: | :---: |
| Responsibilities | Collaborators |
| Stores author, language, pages, year, and ISBN. Can be read and downloaded. | Media, IReadable, IDownloadable |

| Movie |  |
| :---: | ----- |
| Responsibilities | Collaborators |
| Stores director, genres, release year, language, and duration. Can be watched and downloaded. | Media, IWatchable, IDownloadable  |

| Song |  |
| :---: | ----- |
| Responsibilities | Collaborators |
| Stores composer, singer, genre, file type, duration, and language. Can be played and downloaded. | Media, IPlayable, IDownloadable  |

| VideoGame |  |
| :---: | ----- |
| Responsibilities | Collaborators |
| Stores genre, publisher, release year, and platforms. Can be played, downloaded, and completed. | Media, IPlayable, IDownloadable, ICompletable  |

| App |  |
| :---: | ----- |
| Responsibilities | Collaborators |
| Stores version, publisher, platforms, and file size. Can be executed and downloaded. | Media, IExecutable, IDownloadable  |

| Podcast |  |
| :---: | ----- |
| Responsibilities | Collaborators |
| Stores release year, hosts, guests, episode number, and language. Can be played, downloaded, and completed. | Media, IPlayable, IDownloadable, ICompletable  |

| Image |  |
| :---: | ----- |
| Responsibilities | Collaborators |
| Stores resolution, file format, file size, and date taken. Can be displayed and downloaded. | Media, IDisplayable, IDownloadable  |

| Capability interfaces (IRatable, IDownloadable, IReadable, IWatchable, IPlayable, IExecutable, IDisplayable, ICompletable) |  |
| :---: | ----- |
| Responsibilities | Collaborators |
| Define specific capabilities so the UI can check and run matching actions on media items. | Media, Media subclasses, ConsoleUI  |

| Rating |  |
| :---: | ----- |
| Responsibilities | Collaborators |
| Stores a score (1 to 5) and the Borrower who gave it. | Borrower, Media  |

| User (abstract) |  |
| :---: | ----- |
| Responsibilities | Collaborators |
| Holds name, age, and social security number common to all user roles.|  |

| Borrower |  |
| :---: | ----- |
| Responsibilities | Collaborators |
| Browses and sorts media, previews details, borrows items, rates borrowed items, and uses/completes/downloads media. | Library, Media, Rating  |

| Employee |  |
| :---: | ----- |
| Responsibilities | Collaborators |
| Adds, removes, and lists media items in the library. | Library, Media  |

| Admin |  |
| :---: | ----- |
| Responsibilities | Collaborators |
| Does everything an Employee can do, plus views, creates, updates, and deletes users. | Library, User  |

#UML Class Diagram
````mermaid
classDiagram
    direction TB

    class Program {
        +Main()
    }

    class Library {
        -List<Media> _media
        -List<User> _users
        +GetAllMedia() List<Media>
        +GetAllUsers() List<User>
        +GetMediaById(int id) Media
        +AddMedia(Media item) void
        +RemoveMedia(int id) void
        +AddUser(User user) void
        +RemoveUser(string ssn) void
    }

    class Rating {
        +int Score
        +Borrower Author
        +Rating(int score, Borrower author)
    }

    class User {
        <<abstract>>
        +string Name
        +int Age
        +string SocialSecurityNumber
        +string RoleName*
        #User(string name, int age, string socialSecurityNumber)
        +GetSummary() string
    }

    class Borrower {
        +string RoleName
        +Borrower(string name, int age, string socialSecurityNumber)
    }

    class Employee {
        +string RoleName
        +Employee(string name, int age, string socialSecurityNumber)
    }

    class Admin {
        +string RoleName
        +Admin(string name, int age, string socialSecurityNumber)
    }

    class Media {
        <<abstract>>
        -List<Borrower> _borrowedBy
        -List<Rating> _ratings
        +int Id
        +string Title
        #Media(int id, string title)
        +Borrow(Borrower borrower) void
        +Rate(Borrower borrower, int score) void
        +GetAverageRating() double
        +GetDetails() string
    }

    class Movie {
        +string Director
        +List<string> Genres
        +int ReleaseYear
        +string Language
        +int Duration
        +Watch() string
        +Download() string
        +GetDetails() string
    }

    class Podcast {
        +int ReleaseYear
        +List<string> Hosts
        +List<string> Guests
        +int EpisodeNumber
        +string Language
        +Play() string
        +Download() string
        +Complete() string
        +GetDetails() string
    }

    class Song {
        +string Composer
        +string Singer
        +string Genre
        +string FileType
        +int Duration
        +string Language
        +Play() string
        +Download() string
        +GetDetails() string
    }

    class VideoGame {
        +string Genre
        +string Publisher
        +int ReleaseYear
        +List<string> Platforms
        +Play() string
        +Download() string
        +Complete() string
        +GetDetails() string
    }

    class App {
        +string Version
        +string Publisher
        +List<string> Platforms
        +double FileSize
        +Execute() string
        +Download() string
        +GetDetails() string
    }

    class EBook {
        +string Author
        +string Language
        +int Pages
        +int Year
        +string Isbn
        +Read() string
        +Download() string
        +GetDetails() string
    }

    class Image {
        +string Resolution
        +string FileFormat
        +double FileSize
        +DateTime DateTaken
        +Display() string
        +Download() string
        +GetDetails() string
    }

    class ConsoleUI {
        +Run() void
    }

    class InputValidator {
    }

    class IRatable {
        <<interface>>
        +Rate(Borrower borrower, int score) void
    }

    class IWatchable {
        <<interface>>
        +Watch() string
    }

    class IDownloadable {
        <<interface>>
        +Download() string
    }

    class IPlayable {
        <<interface>>
        +Play() string
    }

    class ICompletable {
        <<interface>>
        +Complete() string
    }

    class IExecutable {
        <<interface>>
        +Execute() string
    }

    class IReadable {
        <<interface>>
        +Read() string
    }

    class IDisplayable {
        <<interface>>
        +Display() string
    }

    User <|-- Borrower
    User <|-- Employee
    Employee <|-- Admin

    Media <|-- Movie
    Media <|-- Podcast
    Media <|-- Song
    Media <|-- VideoGame
    Media <|-- App
    Media <|-- EBook
    Media <|-- Image

    Media ..|> IRatable
    Movie ..|> IWatchable
    Movie ..|> IDownloadable
    Podcast ..|> IPlayable
    Podcast ..|> IDownloadable
    Podcast ..|> ICompletable
    Song ..|> IPlayable
    Song ..|> IDownloadable
    VideoGame ..|> IPlayable
    VideoGame ..|> IDownloadable
    VideoGame ..|> ICompletable
    App ..|> IExecutable
    App ..|> IDownloadable
    EBook ..|> IReadable
    EBook ..|> IDownloadable
    Image ..|> IDisplayable
    Image ..|> IDownloadable

    Program --> Library
    Program --> InputValidator
    Program --> ConsoleUI
    ConsoleUI --> Library
    ConsoleUI --> InputValidator
    Library --> Media
    Library --> User
    Media --> Rating
    Media --> Borrower
    Rating --> Borrower
````
