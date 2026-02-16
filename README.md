# Simple Todo List Web Application (.NET 8 + ASP.NET Core MVC)

A beginner-friendly Todo List web app built with:

- .NET 8
- ASP.NET Core MVC
- Entity Framework Core (Code First)
- SQL Server Express
- Razor Views
- Bootstrap 5

It supports:

- Add task
- View all tasks
- Edit task
- Delete task
- Mark task as completed
- Show task status (Pending / Completed)

---

## 1) Prerequisites

Install the following software first:

1. **Visual Studio 2022**
   - During installation, select workload: **ASP.NET and web development**.
2. **.NET 8 SDK**
   - Download from Microsoft official site.
3. **SQL Server Express**
   - Default instance is usually `SQLEXPRESS`.
4. **SQL Server Management Studio (SSMS)**
   - For checking and managing databases visually.

---

## 2) Clone Repository

Open terminal (Command Prompt / PowerShell / Git Bash) and run:

```bash
git clone <repository-url>
```

Then go into the project folder:

```bash
cd simpleToDo
```

---

## 3) Open Project in Visual Studio

1. Open **Visual Studio 2022**.
2. Click **Open a project or solution**.
3. Select `SimpleTodo.sln`.
4. Visual Studio will automatically restore NuGet packages.

If restore does not happen automatically:
- Right-click solution → **Restore NuGet Packages**.

---

## 4) Configure Database

Open `SimpleTodo.Web/appsettings.json` and find:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=TodoDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

### What this means

- `Server=.\SQLEXPRESS` → SQL Server Express instance name.
- `Database=TodoDb` → database to create/use.
- `Trusted_Connection=True` → Windows authentication.
- `TrustServerCertificate=True` → avoids SSL cert trust issues in local dev.

### If your server name is different

Replace `Server=.\SQLEXPRESS` with your local SQL instance, examples:

- `Server=localhost\SQLEXPRESS`
- `Server=DESKTOP-ABC123\SQLEXPRESS`
- `Server=.\MSSQLSERVER`

---

## 5) Run Migration

In Visual Studio:

1. Go to **Tools → NuGet Package Manager → Package Manager Console**.
2. Ensure **Default project** is `SimpleTodo.Web`.
3. Run commands:

```powershell
Add-Migration InitialCreate
Update-Database
```

### Simple explanation

- `Add-Migration InitialCreate`
  - Creates migration files based on your C# model classes.
  - Think of this as a "database change script" generated from code.

- `Update-Database`
  - Applies migration to SQL Server.
  - Creates the `TodoDb` database and `TodoItems` table.

> Note: This repo already includes an initial migration. If it already exists on your machine, you can run only `Update-Database`.

---

## 6) Verify Database in SSMS

1. Open **SQL Server Management Studio (SSMS)**.
2. Connect to your SQL Server Express instance (`.\SQLEXPRESS` by default).
3. Expand **Databases**.
4. Confirm database **TodoDb** exists.
5. Expand `TodoDb → Tables` and confirm table **dbo.TodoItems** exists.

---

## 7) Run the Application

1. In Visual Studio, press **F5** (or click **IIS Express** / project run button).
2. Browser should open automatically.
3. You should see:
   - A navbar with links: **All Tasks**, **Add Task**
   - A task list table
   - Buttons for **Edit**, **Mark Complete / Mark Pending**, **Delete**

Try this quick flow:

1. Click **Add Task**
2. Enter title and optional description
3. Save task
4. Mark it complete
5. Edit it
6. Delete it

---

## 8) Project Folder Structure Explanation

```text
simpleToDo/
├── SimpleTodo.sln
├── README.md
├── .gitignore
└── SimpleTodo.Web/
    ├── Controllers/
    │   └── TodoItemsController.cs
    ├── Data/
    │   └── ApplicationDbContext.cs
    ├── Models/
    │   └── TodoItem.cs
    ├── Migrations/
    │   ├── 20240801000000_InitialCreate.cs
    │   └── ApplicationDbContextModelSnapshot.cs
    ├── Views/
    │   ├── Shared/
    │   │   ├── _Layout.cshtml
    │   │   └── _ValidationScriptsPartial.cshtml
    │   ├── TodoItems/
    │   │   ├── Index.cshtml
    │   │   ├── Create.cshtml
    │   │   ├── Edit.cshtml
    │   │   └── Delete.cshtml
    │   ├── _ViewImports.cshtml
    │   └── _ViewStart.cshtml
    ├── wwwroot/
    │   └── css/site.css
    ├── appsettings.json
    └── Program.cs
```

### What each main part does

- `Models` → C# classes representing data (`TodoItem`).
- `Data` → EF Core DbContext (`ApplicationDbContext`) for database access.
- `Controllers` → handles requests and contains CRUD logic.
- `Views` → Razor pages for UI.
- `appsettings.json` → stores connection string.
- `Program.cs` → app startup and service registration.

---

## 9) How CRUD Works (Simple MVC Explanation)

### Create
- User opens `Create` page.
- Submits form.
- Controller validates input and saves to database using EF Core.

### Read
- `Index` action loads all tasks from database asynchronously.
- View renders a table of tasks.

### Update
- User clicks `Edit`.
- Existing task data is loaded into form.
- On submit, controller updates the row in database.

### Delete
- User clicks `Delete`.
- Confirmation page appears.
- On confirm, controller removes row from database.

### Mark as completed
- `ToggleComplete` action flips `IsCompleted` true/false.
- Status badge updates in list.

---

## 10) Future Improvements

You can enhance this project by adding:

- Authentication and user accounts
- Search/filter tasks
- Pagination for large task lists
- Due dates and priority levels
- API endpoints for mobile apps
- Unit tests

---

## Important Files (Quick Reference)

- `SimpleTodo.Web/Models/TodoItem.cs`
- `SimpleTodo.Web/Data/ApplicationDbContext.cs`
- `SimpleTodo.Web/Controllers/TodoItemsController.cs`
- `SimpleTodo.Web/Views/TodoItems/Index.cshtml`
- `SimpleTodo.Web/appsettings.json`
- `SimpleTodo.Web/Program.cs`

---

## Build and Run (CLI Alternative)

If .NET SDK is installed, you can also run:

```bash
cd SimpleTodo.Web
dotnet restore
dotnet build
dotnet run
```

Then open browser URL shown in terminal.

---

## GitHub Notes

- Repository includes a `.gitignore` suitable for .NET/Visual Studio.
- Use clean commits when adding features.
- After creating your own GitHub repo, push code using:

```bash
git remote add origin <your-new-repo-url>
git branch -M main
git push -u origin main
```

Replace `<your-new-repo-url>` with your actual GitHub repository URL.
