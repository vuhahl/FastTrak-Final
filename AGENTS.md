# FastTrak project context

- Start with [ACTION-PLAN.md](ACTION-PLAN.md) for current work, verification, and next steps. Update its checklist and dated work log as milestones change.
- [CLAUDE.md](CLAUDE.md) records earlier proposals and completed work. Consult it as historical context and verify current behavior in the code.
- Catalog work is on feature/api-migration. Check the active branch and working tree before editing. Preserve unrelated local Android changes.
- FastTrak is a personal MAUI restaurant menu and daily macro tray. Keep the tray on-device. The app requires no accounts, ads, analytics, personal information, or device location.
- Start with McDonald's, Dunkin', Wendy's, Culver's, Panda Express, Potbelly, Qdoba, and Wingstop. Use U.S. national menus and label Midwest or store-specific availability when verified.
- Use official sources and record serving units, source dates, and review dates. Keep unavailable values distinct from zero. Publish only verified options and use finished-drink values when available. Favor lightweight, secure delivery with validation, last-good caching, and rollback.
- The owner tests on the Android emulator and plans to test on an iPhone and iPad Air 3. Distinguish build, HTTP, and actual device results.
- Explain each major step before committing. Write detailed commit bodies covering scope, rationale, verification, and recovery. Ask for approval before every push. After a push, report what changed and propose the next milestone.

The overnight review branch starts at b3a6947. PilotRestaurants.Available lists the published pilot menus. The development API index is /api/v1/catalog/pilot.
