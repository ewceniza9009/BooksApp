# BooksApp

A simple ASP.NET Core Web API for managing a collection of books.

-----

## How to Run the Code

1.  **Prerequisites:**

      * [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
      * A code editor like [Visual Studio Code](https://code.visualstudio.com/) or [Visual Studio](https://visualstudio.microsoft.com/).

2.  **Clone the repository:**

    ```bash
    git clone <your-repository-url>
    cd BooksApp
    ```

3.  **Run the application:**
    Open a terminal in the project's root directory and run the following command:

    ```bash
    dotnet run
    ```

    The application will start, and you can access it at `http://localhost:5196`.

-----

## Technical Details

Here's a breakdown of the important files in the project:

  * **`Program.cs`**: The entry point of the application. It sets up the web server, configures dependency injection, and defines the middleware pipeline. It also registers the `BookContext` to use an in-memory database.

  * **`Controllers/BookController.cs`**: This file contains the API controller for handling book-related requests. It defines the API endpoints for creating, reading, updating, and deleting books (CRUD operations).

  * **`Services/BookService.cs`**: This file contains the business logic for managing books. The `BookService` class implements the `IBookService` interface and interacts with the `BookContext` to perform data operations.

  * **`Data/BookContext.cs`**: This is the Entity Framework Core `DbContext` class. It defines the database schema and is configured to use an in-memory database for storing book data. It also seeds the database with some initial data.

  * **`Models/Book.cs`**: This file defines the `Book` data model, which represents a book with properties like `Id`, `Title`, `Author`, and `YearPublished`.

  * **`BooksApp.csproj`**: The project file, which defines project settings, dependencies (like Entity Framework Core InMemory), and other configurations.

-----

## How to Use Postman for Testing

You can use a tool like [Postman](https://www.postman.com/) to test the API endpoints. Here's how to test each endpoint:

### Get All Books

  * **Method**: `GET`
  * **URL**: `http://localhost:5196/api/books`
  * **Description**: Retrieves a list of all books.

### Get Book by ID

  * **Method**: `GET`
  * **URL**: `http://localhost:5196/api/books/{id}` (e.g., `http://localhost:5196/api/books/1`)
  * **Description**: Retrieves a single book by its ID.

### Add a New Book

  * **Method**: `POST`
  * **URL**: `http://localhost:5196/api/books`
  * **Body**:
      * Select `raw` and `JSON` format.
      * Example:
        ```json
        {
          "title": "The Hobbit",
          "author": "J.R.R. Tolkien",
          "yearPublished": 1937
        }
        ```
  * **Description**: Adds a new book to the collection.

### Update a Book

  * **Method**: `PUT`
  * **URL**: `http://localhost:5196/api/books/{id}` (e.g., `http://localhost:5196/api/books/1`)
  * **Body**:
      * Select `raw` and `JSON` format.
      * Example:
        ```json
        {
          "id": 1,
          "title": "The Lord of the Rings: The Fellowship of the Ring",
          "author": "J.R.R. Tolkien",
          "yearPublished": 1954
        }
        ```
  * **Description**: Updates an existing book.

### Delete a Book

  * **Method**: `DELETE`
  * **URL**: `http://localhost:5196/api/books/{id}` (e.g., `http://localhost:5196/api/books/1`)
  * **Description**: Deletes a book by its ID.

---
## Architectural Choices Explained

Here's a breakdown of some of the key architectural decisions made in this project and the reasoning behind them.

### Why `BookContext` over a simple `List<Book>`?

I opted to use Entity Framework Core's `DbContext` with an in-memory provider for a few practical reasons:

* **Paving the Way for a Real Database**: When it's time to get serious, switching to something like SQL Server or PostgreSQL is as simple as swapping out one line of code in the service configuration. The rest of the application, especially the business logic in `BookService`, won't need to change at all.

* **Leveraging EF Core's Power**: I'm letting EF Core do the heavy lifting. It gives me powerful tools for querying data with LINQ, handling data transactions, and managing the database schema.

* **Clear Separation of Concerns**: The `BookContext` acts as a clean boundary between the application's business logic and the data storage mechanism. The `BookService` doesn't need to know *how* the data is stored, just that it can get the data from the context. This makes the code cleaner and easier to reason about.

### The Importance of Dependency Injection

* **Testable Code**: Take a look at the `BookController`. It doesn't create a `new BookService()`. Instead, it asks for an `IBookService` in its constructor. This is huge for testing. When I'm writing unit tests for the controller, I can easily give it a "mock" version of the `IBookService` that returns predictable data. This way, I can test the controller's logic in isolation without having to worry about the database.

* **Centralized Service Management**: All of the application's services are registered in one place: `Program.cs`. This makes it easy to see how the different parts of the application fit together and to manage their lifecycles (e.g., should this service be a singleton, or should a new one be created for each request?).
