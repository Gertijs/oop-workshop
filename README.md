# oop-workshop

Console application for Sønderborg's library: a digital platform to manage and share a collection of digital media (e-books, movies, songs, video games, apps, podcasts and images).

**Team:** Martin Kolář, Janis Davids Smits, Domantas Narmantas

**Course:** Object-Oriented Programming Workshop, SDU, November 2026

# Functional and Non-Functional requirements

**Functional requirements** :

1. The system shall manage seven media types: e-book, movie, song, video game, app, podcast and image. - Must have -
2. The system shall store the specific information of each media type (for example author and ISBN for an e-book, or resolution and date taken for an image). - Must have -
3. The system shall provide the actions specific to each media type: read, watch, play, listen, execute, display, complete and download. - The system shall allow users to borrow any media item. - Must have -
4. The system shall allow only users who have borrowed an item to rate it. - Must have -
5. The system shall support three user categories (Admin, Employee and Borrower), each with a name, age and social security number. - Must have -
6. The system shall allow a Borrower to list items by type, select an item, preview its details and rate it. - Must have -
7. The system shall allow an Employee to add and remove media items. - Must have -
8. The system shall allow an Admin to do everything an Employee can, and additionally to view, create, update and delete Borrowers and Employees. - Must have -
9. The system shall validate all user inputs and handle errors and invalid actions without crashing. - Must have -
10. The system should save and load media and user data from external files, so the state is reconstructed on startup. - Should have -
11. The system could require users to log in with stored credentials. - Could have -
12. The system does not play, display or download real media files (actions are simulated by console messages). - Will not have -

**Non-Functional Requirements** :

1. The system shall be developed in C#. - Must have -
2. The system shall operate in a console environment. - Must have -
3. The system shall follow a three-layer architecture: Presentation, Domain and Persistence. - Must have -
4. The system shall be extensible: new media types or user roles can be added without changing existing functionality. - Must have -
5. The system should be covered by unit tests for its key classes. - Should have -