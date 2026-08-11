# FoodOrderingAPI

A simple backend service (an "API") for a food ordering app. This document is written so that **both technical (IT) and non-technical (non-IT) readers** can understand what this project is, why each piece exists, and how to run it.

---

## 1. What is this, in plain English?

Think of this project as the **kitchen and order desk** behind a food ordering app (like the counter you don't see, but which prepares and hands over your order).

- The **mobile/web app** (the menu screen you tap on) is the "front of house" — it's not part of this project.
- **This project (FoodOrderingAPI)** is the "back office" — it stores orders, prices, and menu items, and answers questions like "what orders exist?" so the app can display them.
- It talks to a **database** (a digital filing cabinet) to permanently store that information so it isn't lost when the service restarts.

### Why do we need it?
- An app needs somewhere to save data permanently (orders, menu items, prices). A phone app alone can't safely store shared data for everyone — a central service is needed.
- It also lets multiple apps (web, mobile, admin dashboard) reuse the same data and rules, instead of duplicating logic everywhere.

---

## 2. What technology is this built with?

| Piece | What it is | Why it's used |
|---|---|---|
| **.NET 8 / ASP.NET Core** | A Microsoft framework for building web APIs | Fast, well-supported, free, cross-platform (runs on Windows, Mac, Linux) |
| **C#** | The programming language | The language .NET is written in |
| **Entity Framework Core (EF Core)** | A library that lets code talk to a database without writing raw SQL by hand | Saves development time and reduces database bugs |
| **SQL Server (Azure SQL)** | The actual database that stores the data | A reliable, widely-used database engine; here it's hosted on Microsoft Azure |
| **Swagger / Swashbuckle** | Auto-generates a web page listing all API endpoints, so you can test them in a browser | Makes the API easy to explore without extra tools |
| **NuGet** | .NET's package manager (explained below) | Lets us reuse code libraries instead of writing everything from scratch |

---

## 3. What is a "package manager" and why do we need one?

A **package manager** is a tool that downloads and manages reusable pieces of code ("packages" or "libraries") that other people have already written and tested — for example, code that talks to SQL Server, or code that builds the Swagger documentation page.

**Analogy:** Instead of building a car engine from raw metal every time, you buy a ready-made engine and bolt it in. A package manager is how you "order" and "install" that engine into your project.

For a .NET project like this one, the package manager is called **NuGet**, and it is normally driven through the **`dotnet` command-line tool** (already installed as part of the .NET SDK).

- The list of packages this project uses lives in **`FoodOrderingAPI.csproj`** (see the `<PackageReference>` entries).
- Currently installed packages:
  - `Microsoft.EntityFrameworkCore.SqlServer` — lets the app talk to SQL Server.
  - `Microsoft.AspNetCore.OpenApi` — describes the API shape.
  - `Swashbuckle.AspNetCore` — builds the Swagger test page.

### How to add a new package
```bash
dotnet add package <PackageName>
```
Example — adding a package (only if/when needed):
```bash
dotnet add package Microsoft.EntityFrameworkCore.Tools
```
This automatically updates `FoodOrderingAPI.csproj` and downloads the package.

### How to install/restore all packages already listed in the project
```bash
dotnet restore
```
Run this after cloning the project for the first time, or whenever `FoodOrderingAPI.csproj` changes.

---

## 4. Prerequisites (things to install before running this project)

- **.NET 8 SDK** — download from https://dotnet.microsoft.com/download (this project was built/tested with SDK version `8.0.129`).
- (Optional, for database work) **SQL Server** access — either a local SQL Server / SQL Server Express instance, or the Azure SQL Database this project already points to.

Check it's installed:
```bash
dotnet --version
```

---

## 5. Commands to run the application

Run these from inside the `FoodOrderingAPI` folder (where `FoodOrderingAPI.csproj` is located):

```bash
# 1. Download/install all required packages (only needed once, or after changes)
dotnet restore

# 2. Compile the project (checks for errors without running it)
dotnet build

# 3. Run the application
dotnet run

# (Alternative) Run and auto-restart whenever you change a file — useful during development
dotnet watch run
```

Once running, the API is available at:
- `http://localhost:5100` (see `Properties/launchSettings.json` for exact ports)
- Swagger test page (if enabled): `http://localhost:5100/swagger`

**In plain terms:** `dotnet restore` = "gather the ingredients", `dotnet build` = "check the recipe compiles", `dotnet run` = "start cooking / open for business".

---

## 6. How to connect this project to a SQL Database

This project already has the building blocks in place to store data in a SQL Server database. Here's what each part does, and which files are involved:

| File | Role |
|---|---|
| **`appsettings.json`** | Holds the **connection string** — the address, database name, and login details the app uses to reach the database. |
| **`Data/ApplicationDbContext.cs`** | The "translator" class that EF Core uses to convert C# objects into database rows and back. |
| **`Models/Order.cs`** | Describes what an "Order" looks like (Id, Item, Price) — this becomes a database table. |
| **`Program.cs`** | Where the app is wired together at startup — this is where the database connection gets registered so the rest of the app can use it. |
| **`FoodOrderingAPI.csproj`** | Lists the EF Core / SQL Server packages needed for any of this to work. |

### Step-by-step: how the pieces connect

1. **`appsettings.json`** currently contains:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=tcp:foodcenterdb.database.windows.net,1433;Initial Catalog=food-center-data;...Password={your_password};..."
   }
   ```
   Replace `{your_password}` with the real password before running against the live database. **Never commit a real password to source control** — see the `.gitignore` notes below.

2. **`Program.cs`** needs to read that connection string and register the database context so the app can use it, e.g.:
   ```csharp
   builder.Services.AddDbContext<ApplicationDbContext>(options =>
       options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
   ```
   > **Note (current status):** as of this writing, `Program.cs` does **not yet** contain this registration line — the `ApplicationDbContext` class exists, but the app isn't actually wired up to the database yet. This is the next step needed before database features will work.

3. Once wired up, EF Core needs to create the actual tables in the database from the C# models (`Order.cs`). This is done with **migrations**:
   ```bash
   # (one-time) install the EF Core CLI tool
   dotnet tool install --global dotnet-ef

   # generate a migration file describing the database changes
   dotnet ef migrations add InitialCreate

   # apply that migration to the real database (creates/updates tables)
   dotnet ef database update
   ```

### Summary of files impacted when connecting to SQL
- `appsettings.json` — where the DB address/credentials live.
- `Program.cs` — where the DB connection gets switched on.
- `Data/ApplicationDbContext.cs` — defines what tables exist.
- `Models/*.cs` — defines what columns/fields each table has.
- `FoodOrderingAPI.csproj` — must include the `Microsoft.EntityFrameworkCore.SqlServer` package (already present).

---

## 7. What is `.gitignore` and why does this project have one?

`.gitignore` tells Git (the version control tool used to track code history / share code with a team) **which files and folders to ignore** — i.e., not save into the project's history.

**Why it matters (in plain terms):**
- Folders like `bin/`, `obj/`, and `publish/` are **automatically regenerated** every time the project is built — like exhaust from a car engine. Saving them wastes space and causes confusing conflicts between team members.
- Files with real passwords or secrets should **never** be shared/stored in code history, because anyone with access to the code history could read them.
- Personal editor settings (e.g. Visual Studio's `.vs/` folder) are specific to one person's computer and are meaningless to anyone else.

This project's `.gitignore` excludes:
- `bin/`, `obj/`, `publish/` — build output folders (auto-generated).
- `.vs/`, `.vscode/`, `.idea/`, `*.user` — personal editor/IDE settings.
- `secrets.json`, `appsettings.*.local.json`, `*.pfx`, `*.pem` — files meant to hold real secrets/certificates.
- OS junk files like `.DS_Store` (Mac) and `Thumbs.db` (Windows).

---

## 8. Quick glossary (for non-IT readers)

- **API** — a set of doors ("endpoints") other programs can knock on to ask for or send data.
- **Database** — a structured filing cabinet for data that survives restarts.
- **Package / Library** — pre-written, reusable code someone else built, so we don't reinvent it.
- **Package manager (NuGet / `dotnet`)** — the tool that fetches those packages for us.
- **Connection string** — the "address + login" the app uses to find and unlock the database.
- **Migration** — an instruction telling the database "please create/update these tables to match our code".
- **`.gitignore`** — a do-not-save list, so junk and secrets don't get shared with everyone.
