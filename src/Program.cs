using SonderborgLibrary.Domain;
using SonderborgLibrary.Domain.Media;
using SonderborgLibrary.Domain.User;
using SonderborgLibrary.Presentation;

Library library = new Library();

library.AddUser(new Borrower("Domantas", 19, "6767-6767"));

InputValidator validator = new InputValidator();
ConsoleUI ui = new ConsoleUI(library, validator);
ui.Run();
