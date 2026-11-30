# FastTrak

FastTrak brings restaurant menus and nutrition into one app. Browse a menu, see the nutrition for a serving, and add items to today's tray to total calories, protein, carbohydrates, and fat.

FastTrak is designed for personal use. The app has no user accounts and stores the tray locally. The catalog API serves restaurant and nutrition data.

## Restaurant coverage

The current development catalog includes Dunkin', Wendy's, Culver's, and Wingstop. The initial coverage goal adds McDonald's, Panda Express, Potbelly, and Qdoba. The goal is to use U.S. national menus as the baseline and identify Midwest availability where it can be verified.

## How it works

- **App** uses C#, XAML, .NET MAUI, and CommunityToolkit.Mvvm. Android is the primary development target. The project also targets Windows when built on Windows.
- **Catalog API** uses ASP.NET Core Minimal APIs, Entity Framework Core, and SQL Server. The development configuration uses SQL Server LocalDB.
- **Tray** uses on-device SQLite. Logged entries store per-serving nutrition so later catalog edits do not change totals for items already added.
- **Apple devices** are planned targets. The project includes iOS scaffolding and the iOS target still needs to be enabled and verified.

| Path | What it contains |
|---|---|
| [FastTrak.csproj](FastTrak.csproj) | Client build settings and dependencies |
| [MauiProgram.cs](MauiProgram.cs) | App startup, service registration, and catalog base URL |
| [Views](Views) and [ViewModels](ViewModels) | Screens, navigation commands, and nutrition calculations |
| [Services](Services) | Catalog client and service interface |
| [Data](Data) | Local tray persistence and legacy catalog seeds |
| [FastTrak.Api](FastTrak.Api) | API routes, database models, migrations, and catalog seed |

## Local development

Use Windows with Visual Studio configured for .NET MAUI and Android development, an Android emulator, SDK support for the .NET 8 MAUI client and .NET 9 API, and SQL Server LocalDB. Open [FastTrak.sln](FastTrak.sln) in Visual Studio.

### Start the catalog API

On a fresh development database, apply the checked-in schema using an EF Core 9-compatible `dotnet ef` tool. This command updates the local database.

```powershell
dotnet ef database update --project .\FastTrak.Api\FastTrak.Api.csproj --startup-project .\FastTrak.Api\FastTrak.Api.csproj
```

Start the server on the development machine's loopback interface.

```powershell
dotnet run --project .\FastTrak.Api\FastTrak.Api.csproj --launch-profile http --urls http://localhost:5050
```

Open [Swagger](http://localhost:5050/swagger) or check that the API returns catalog entries.

```powershell
Invoke-RestMethod http://localhost:5050/api/v1/restaurants
```

### Run the app

In Visual Studio, select **FastTrak** as the startup project, choose an Android emulator, and start debugging. Keep the API running separately. For the standard Android emulator, confirm that the development base address in `MauiProgram.cs` points to the host alias `http://10.0.2.2:5050`. For Windows development, use the host loopback address on the same port.

To compile without launching the app, run one of the following from the repository root.

```powershell
dotnet build .\FastTrak.csproj -f net8.0-android
dotnet build .\FastTrak.csproj -f net8.0-windows10.0.19041.0
dotnet build .\FastTrak.Api\FastTrak.Api.csproj
```

## Catalog endpoints

| Method | Path | Result |
|---|---|---|
| GET | `/health` | Server status |
| GET | `/api/v1/restaurants` | Restaurants and menu item counts |
| GET | `/api/v1/restaurants/{id}` | One restaurant |
| GET | `/api/v1/restaurants/{id}/menu-items` | Paged menu, with optional category filter |
| GET | `/api/v1/menu-items/{id}` | Item details and base nutrition |
| GET | `/api/v1/menu-items/{id}/options` | Available customization options |

Menu paging accepts `page` and `pageSize`. See the [API README](FastTrak.Api/README.md) for response examples.

## Manual verification

1. Check that the restaurant endpoint returns data.
2. Open the app, select **Menu**, and open a restaurant.
3. Add an item to **My Tray**, then change its quantity and check the totals.
4. Customize an item and compare the tray values against the item and option values shown in the app.
5. Relaunch the app on the same day and confirm the tray is available.

## Project direction

The next goals are verified menu sources and freshness dates, limited-time items, restaurant-specific customization rules, and support for iPhone and iPad. The catalog is intended to grow without requiring an app release for every menu update.
