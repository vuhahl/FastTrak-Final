# FastTrak

FastTrak brings restaurant menus into one mobile app so you can compare nutrition and total the items on today's tray. The tray lives on the device. Browsing requires no account. Android is the primary development target. iPhone and iPad testing is planned.

## What you can try

Use **Menu** to browse the development restaurant database, customize an item and add it to **My Tray**. The separate **Catalog preview** demonstrates how reviewed restaurant menus can be delivered and refreshed independently. Its entries are samples of national U.S. menus. Local availability and promotions can differ.

## Run on an Android emulator

Use Windows with Visual Studio, a MAUI Android toolchain targeting .NET 8, an Android emulator, the .NET 9 SDK for the API and SQL Server LocalDB for its development database. The API initializes the development database at startup. From the repository root run:

```powershell
dotnet run --project FastTrak.Api/FastTrak.Api.csproj --launch-profile http --urls http://127.0.0.1:5050
```

Leave that process running. Open `FastTrak.sln` in Visual Studio, select the FastTrak mobile project, Debug configuration and Android emulator, then start debugging. The Android preview contacts the host through the emulator address `10.0.2.2` on port 5050. Run a single catalog server on that port.

## Build and validate

```powershell
dotnet build FastTrak.Api/FastTrak.Api.csproj
dotnet build FastTrak.csproj -f net8.0-android
py -3 FastTrak.Api/Catalog/validate_catalog.py FastTrak.Api/Catalog/dunkin.pilot.json
py -3 FastTrak.Api/Catalog/validate_catalog.py FastTrak.Api/Catalog/panda-express.pilot.json
```

The Python 3 validator checks structure, serving information, dates, nutrition and choice references. Source review is a separate step. Check each serving and value against the restaurant publication before updating a snapshot. Keep missing nutrients distinct from a measured zero.

## Multi-restaurant catalog preview

In a Debug build with the development API running, open Home, choose **Catalog preview**, select a restaurant, and tap **Refresh menu**. Dunkin' has five reviewed rows. Panda Express has eight standard entree portions from its [U.S. nutrition table](https://www.pandaexpress.com/nutritioninformation). Coverage is partial. A listed entree can vary by location. Each menu keeps its own last validated copy. This preview is separate from the daily tray.

The development index at `/api/v1/catalog/pilot` returns available snapshots, paths, versions and row counts. The standalone Python rehearsal server continues to serve Dunkin' only.

## Project layout

- `Views/` and `ViewModels/` implement the mobile screens and interactions.
- `Services/` contains the mobile catalog reader, cache and shared restaurant directory.
- `FastTrak.Api/` contains the development API and database-backed menu endpoints.
- `FastTrak.Api/Catalog/` holds reviewed snapshots and offline validation tools.

See the [API reference](FastTrak.Api/README.md) and [restaurant source inventory](FastTrak.Api/CATALOG-SOURCES.md).
