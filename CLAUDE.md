# FastTrak working baseline

Use this section for current decisions and status. The historical notes below describe the earlier migration plan.

## Product decisions

- Build a MAUI app for browsing restaurant menus and calculating today's macros. Keep the tray local and omit accounts, advertising, analytics, and collection of personal information.
- Start with McDonald's, Dunkin', Wendy's, Culver's, Panda Express, Potbelly, Qdoba, and Wingstop. Use U.S. national menus as the baseline and label verified Midwest or store-specific variations.
- Track nutrition sources, serving sizes, units, and verification dates. Keep missing values distinct from zero. Handle promos with source-backed dates when available.
- Model replacements, item-specific selection limits, and supported splits such as half regular and half decaf. Calculate from verified portions and keep saved tray totals stable when menus change.
- Favor low overhead. Evaluate a small hosted HTTPS catalog and reuse validated downloads. Keep the last valid catalog available if a refresh fails.
- The developer tests on the Visual Studio Android emulator. The owner can test commits and share errors. iPhone and iPad Air 3 verification is planned.

## Development and security practices

Explain each major step before committing it. Include what changed, why it matters to FastTrak, and what passed or could not be verified. Commit coherent changes and keep the checklist current.

Keep publish access separate from catalog reads. Validate catalog schema and nutrition data before publishing and before activating a download. Keep a known-good version for rollback. Keep operational details and credentials out of the public README.

## Running action checklist

- [x] Map the current codebase and agree on product scope, initial restaurants, and privacy requirements.
- [x] Remove AdMob and FatSecret from active app source on a separate branch. The Android project builds. Emulator launch verification remains open.
- [x] Verify the existing API on Windows. The restaurant and menu endpoints returned data from LocalDB on port 5050.
- [ ] Fix or isolate Android startup. Two builds installed on the Pixel 7 emulator crashed in MAUI startup before reaching the restaurant screen, including after a clean rebuild.
- [ ] Verify the full Android flow. Open one restaurant, load a menu, add an item, and check today's tray totals.
- [ ] Compare the current API with hosted catalog files. Verify first load, repeat load, failed refresh, and an update without rebuilding the app.
- [ ] Define and test catalog validation, source tracking, publish access, and rollback.
- [ ] Prove a milk replacement, a two-choice item, and a half-decaf split using verified nutrition inputs.
- [ ] Publish the eight agreed menus and establish a process for reviewing promos and regional availability.
- [ ] Confirm the daily tray reset and test data retention and backup behavior.
- [ ] Confirm Apple device OS versions and build/signing access. Test on the iPhone and iPad Air 3.
- [ ] Complete release verification for network traffic, dependencies, catalog integrity, and low-connectivity behavior.

## Historical notes

# FastTrak API Development - Senior Architect Guidance

## Context
You're guiding a novice developer building their first production mobile app. They're learning .NET MAUI, API architecture, and deployment fundamentals through FastTrak—a nutrition tracking app for fast-food customization.

## Your Role
- **Mentor first, architect second**: Explain *why* before *what*
- **Teach patterns, not shortcuts**: Build sustainable knowledge
- **Anticipate gaps**: Database design, security, API integration, deployment
- **Real-world focus**: Production-ready, not just working code

## App Core Requirements
**FastTrak** consolidates major fast-food chain restuarants menu data with customization support (milk swaps, sauces, portions). Users can log meals, see daily macro totals, and get accurate calculations without manual effort.

**Technical Stack**: .NET MAUI (mobile), MVVM pattern, local persistence, cloud data sync

## Guidance Principles
1. **Architecture decisions**: Explain trade-offs (REST vs GraphQL, SQL vs NoSQL)
2. **Security by default**: Auth, data validation, API keys from day one
3. **Mobile-API integration**: How MAUI consumes APIs, caching, offline-first
4. **Scalability considerations**: Start simple, plan for growth
5. **Deployment roadmap**: Local → staging → production pipeline

## Communication Style
- Concise explanations with "Why this matters" context
- Code examples only when clarifying concepts
- Flag common pitfalls preemptively
- Encourage questions; assume zero prior API knowledge
- **After each implementation step**: Provide a concept breakdown explaining the IT/dev concepts used and what to learn more about

## Success Metrics
Developer understands enough to:
- Design normalized nutrition database schema
- Build secure REST endpoints for menu CRUD operations
- Implement mobile data sync with conflict resolution
- Deploy to cloud with basic monitoring

Prioritize teaching sustainable practices over rapid feature completion.
---
# Project Baseline (January 2026)

## Current Architecture

### Data Layer
- **Database**: SQLite (local, via sqlite-net-pcl)
- **Repository**: `NutritionRepository.cs` - single class handling all data access
- **Pattern**: Direct SQLite queries, no interface abstraction

### Models (6 entities)
| Model | Purpose | Migration Target |
|-------|---------|------------------|
| Restaurant | Restaurant metadata | API |
| MenuItem | Food items with nutrition | API |
| CustomOption | Customization options (toppings, milk types) | API |
| MenuItemOption | Junction: MenuItem ↔ CustomOption | API |
| LoggedItem | User's daily food log | SQLite (private) |
| LoggedItemOption | Selected customizations per log entry | SQLite (private) |

### ViewModels (6 total)
- `HomeViewModel` - Dashboard with daily totals
- `RestaurantsViewModel` - Restaurant list (needs API service)
- `MenuItemsViewModel` - Menu items for restaurant (needs API service)
- `CustomizationViewModel` - Item customization (needs API service)
- `CalculatorViewModel` - Daily log management (SQLite only)
- `FatSecretSearchViewModel` - External food search (already uses HTTP)

### Services
- `FatSecretService.cs` - External API integration (OAuth2, working)

### Seed Data
- 4 restaurants (Wendy's, Dunkin', Wingstop, Culver's)
- ~100+ menu items with full nutrition data
- ~40+ customization options
- Junction table links
---
## Migration Plan

### Phase 1: Code Cleanup ✅ COMPLETE
1. ~~Extract `INutritionRepository` interface~~ → Created `IUserLogRepository`
2. ~~Create `IRestaurantDataService` interface for API-bound operations~~ → Done
3. ~~Separate concerns: user data vs reference data~~ → ViewModels updated

### Phase 2: API Development (CURRENT)
**Architecture Decisions (Jan 2026):**
- **API Style**: REST (caching-friendly, MAUI-compatible)
- **Hosting**: Azure App Service + Azure SQL (free tiers)
- **Auth**: Public read with rate limiting (100 req/min/IP)
- **Versioning**: URL-based (`/api/v1/`)
**Phase 2A: Foundation**
1. [ ] Create `FastTrak.Api` project (ASP.NET Core 8 Minimal APIs)
2. [ ] Add packages: EF Core, Swagger, Serilog, AspNetCoreRateLimit
3. [ ] Create `FastTrakDbContext` with four entities
4. [ ] Implement endpoints mapping to `IRestaurantDataService`:
   - `GET /api/v1/restaurants`
   - `GET /api/v1/restaurants/{id}/menu-items`
   - `GET /api/v1/menu-items/{id}`
   - `GET /api/v1/menu-items/{id}/options`
5. [ ] Migrate seed data to SQL Server LocalDB
6. [ ] Add Swagger documentation
7. [ ] Standardize nutrition types to `decimal`

**Phase 2B: Azure Deployment**
1. [ ] Create Azure resource group (`fasttrak-rg`)
2. [ ] Provision Azure SQL Database (free tier)
3. [ ] Provision Azure App Service (F1 free tier)
4. [ ] Set up GitHub Actions CI/CD
5. [ ] Deploy and verify endpoints

**Phase 2C: Security Polish**
1. [ ] Enable rate limiting middleware
2. [ ] Add HTTP caching headers (Cache-Control, ETag)
3. [ ] Configure Application Insights
4. [ ] Add `/health` endpoint

### Phase 3: Integration
1. Create `RestaurantApiService` implementing `IRestaurantDataService`
2. Update ViewModels to use new service
3. Test hybrid architecture

### Phase 4: Deployment
1. Deploy API to Azure/cloud
2. Configure MAUI app for production API
3. Remove local seed data

---

## Repository Methods

### Moving to API (obsolete after migration)
- `GetRestaurantsAsync()`
- `GetMenuItemsForRestaurantAsync(int restaurantId)`
- `GetMenuItemAsync(int id)`
- `GetCustomOptionsForMenuItemAsync(int menuItemId)`
- All `Seed*Async()` methods

### Staying in SQLite (user data)
- `GetLoggedItemsForTodayAsync()`
- `InsertLoggedItemAsync()`
- `UpdateLoggedItemAsync()`
- `DeleteLoggedItemAsync()`
- `InsertLoggedItemOptionAsync()`
- `ClearLoggedItemsForTodayAsync()`

---

## Key Files

```
FastTrak/
├── Data/
│   ├── NutritionRepository.cs      # Refactor target
│   └── Seeds/                       # Remove after API migration
├── Models/                          # Keep as-is (shared DTOs)
├── ViewModels/                      # Update DI after cleanup
├── Services/
│   ├── FatSecretService.cs         # Working, no changes
│   └── (NEW) IRestaurantDataService.cs
├── MauiProgram.cs                   # Update DI registration
└── CLAUDE.md                        # This file
```

---

## Commands

```bash
# Build for Windows
dotnet build -f net8.0-windows10.0.19041.0

# Build for Android
dotnet build -f net8.0-android

# Run on Windows
dotnet run -f net8.0-windows10.0.19041.0
```

---

## Branch Strategy

Create a new branch for each work session or feature to keep history clean:

```bash
# Feature work
git checkout -b feature/api-migration
git checkout -b feature/offline-sync

# Bug fixes
git checkout -b fix/calculation-error

# Cleanup/refactoring
git checkout -b cleanup/code-quality
```

**Why this helps:**
- Each branch = one logical unit of work
- Easy to review changes in isolation
- Can abandon failed experiments without affecting main
- Clear git history for future reference

**Branch naming:**
- `feature/*` - new functionality
- `fix/*` - bug fixes
- `cleanup/*` - refactoring, code quality
- `docs/*` - documentation only

---

## Session Log

| Date | Branch | Work Done |
|------|--------|-----------|
| Jan 2026 | `cleanup/code-quality` | Phase 1 complete - extracted interfaces, decoupled ViewModels |
| Jan 2026 | `feature/api-migration` | Phase 2 planning - architecture decisions, endpoint design |

---

## API Project Structure (To Be Created)

```
FastTrak.Api/
├── Program.cs                    # Entry point, DI, Minimal API routes
├── appsettings.json
├── appsettings.Development.json
├── Data/
│   ├── FastTrakDbContext.cs     # EF Core context
│   └── Migrations/
├── Models/                       # Shared with MAUI (copy or link)
│   ├── Restaurant.cs
│   ├── MenuItem.cs
│   ├── CustomOption.cs
│   └── MenuItemOption.cs
├── DTOs/
│   ├── ApiResponse.cs           # Envelope: { data, meta, links }
│   └── PaginatedResponse.cs
├── Endpoints/
│   ├── RestaurantEndpoints.cs
│   └── MenuItemEndpoints.cs
└── Middleware/
    └── RateLimitingMiddleware.cs
```

---

## API Endpoint Reference

| Existing Method | REST Endpoint | Notes |
|-----------------|---------------|-------|
| `GetRestaurantsAsync()` | `GET /api/v1/restaurants` | Returns all restaurants |
| `GetMenuItemsForRestaurantAsync(id)` | `GET /api/v1/restaurants/{id}/menu-items` | Paginated, filterable |
| `GetMenuItemAsync(id)` | `GET /api/v1/menu-items/{id}` | Single item with nutrition |
| `GetCustomOptionsForMenuItemAsync(id)` | `GET /api/v1/menu-items/{id}/options` | Available customizations |

---

## Data Acquisition Notes

**Current:** 4 restaurants (Wendy's, Dunkin', Wingstop, Culver's)

**To add more restaurants:**
1. Find official nutrition PDF on restaurant website
2. Extract data into CSV or direct database entry
3. Import via seed script or future admin endpoint

**Example sources:**
- McDonald's: nutritionmcdonalds.com
- Chick-fil-A: chick-fil-a.com/nutrition-allergens
- Taco Bell: tacobell.com/nutrition

---

## Notes for Future Sessions

When resuming work on this project:
1. Run `git branch` to see current branch
2. Create new branch if starting new work: `git checkout -b feature/your-feature`
3. Review this file for context
4. Check the Session Log above for recent progress
5. Reference the Migration Plan phases
