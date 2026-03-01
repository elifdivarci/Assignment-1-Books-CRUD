# CetStudentBook

ASP.NET Core MVC project with Entity Framework Code First.

## Requirements
- .NET 9 SDK or later

## How to Run

1. Clone the repository
2. Open the project in Rider or Visual Studio
3. Run the following command in the terminal to apply migrations:
```
   dotnet ef database update
```
4. Run the application:
```
   dotnet run
```
5. Navigate to `https://localhost:{port}/Books`

---


### What I Implemented

- **List**: `/Books` — shows all books in a table, each row has Edit and Delete buttons
- **Create**: `/Books/Create` — a form to add a new book, validation messages are shown if the form is invalid
- **Edit**: `/Books/Edit/{id}` — opens the book in a form, updates it in the database when saved
- **Delete**: `/Books/Delete/{id}` — shows the book details and asks for confirmation before deleting

### How to Run Locally

1. Clone the repository
2. Open in Rider or Visual Studio
3. Apply migrations:
```
   dotnet ef database update
```
4. Run the project:
```
   dotnet run
```
5. Go to `https://localhost:{port}/Books`

### Database / Migration Steps
```
dotnet ef migrations add AddBookTable
dotnet ef database update
```

### Screenshots

#### Books List Page
![Books](ScreenShots/books.png)

#### Create Page
![Create](ScreenShots/create.png)

#### Edit Page
![Edit](ScreenShots/edit.png)

#### Edit After Save
![Edit After Save](ScreenShots/edit_sonrasi.png)

#### Delete Confirmation
![Delete](ScreenShots/delete.png)

#### After Delete
![After Delete](ScreenShots/delete_sonrasi.png)



#### Validation Error Example
![Validation](ScreenShots/validation.png)