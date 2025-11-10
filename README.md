# DiaryApp

A simple ASP.NET Core MVC application for managing a personal diary.

## Description

This application allows users to create, read, update, and delete diary entries. It's built with .NET and follows the MVC pattern for a clear separation of concerns.

## Features

*   **Create Entries**: Add new diary entries with a title and content.
*   **View Entries**: See a list of all entries, sorted by creation date.
*   **Edit Entries**: Modify existing entries.
*   **Delete Entries**: Remove entries you no longer need.

## Technologies Used

*   ASP.NET Core MVC
*   .NET 9.0
*   C# 13.0
*   Entity Framework Core
*   Razor Views
*   Bootstrap for styling

## Getting Started

To get the project up and running on your local machine, follow these steps:

### Prerequisites

*   [.NET SDK](https://dotnet.microsoft.com/download)
*   A .NET IDE like [JetBrains Rider](https://www.jetbrains.com/rider/) or [Visual Studio](https://visualstudio.microsoft.com/)

### Installation

1.  **Clone the repository:**
```textmate
git clone <repository-url>
```

2.  **Navigate to the project directory:**
```textmate
cd DiaryApp
```

3.  **Restore dependencies:**
```textmate
dotnet restore
```

4.  **Database Setup:**
    The project is configured to use a local database file. To set up the database, run the following command to apply the Entity Framework migrations:
```textmate
dotnet ef database update
```

5.  **Run the application:**
```textmate
dotnet run
```

    The application will be available at `https://localhost:5001` or `http://localhost:5000`.

## Project Structure

The project is organized as follows:

```
DiaryApp/
├── Controllers/
│   └── DiaryEntriesController.cs  # Handles user requests
├── Data/
│   └── ApplicationDbContext.cs    # EF Core database context
├── Migrations/
│   └── ...                        # Database migration files
├── Models/
│   └── DiaryEntry.cs              # The data model for a diary entry
├── Views/
│   ├── DiaryEntries/
│   │   ├── Index.cshtml           # View for listing entries
│   │   └── Upsert.cshtml          # View for creating/editing entries
│   └── Shared/
│       └── ...                    # Shared layout and partial views
├── wwwroot/
│   └── ...                        # Static files (CSS, JS, images)
├── appsettings.json               # Application configuration
└── Program.cs                     # Main entry point
```
