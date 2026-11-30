# FastTrak action plan and work log

Use this file for delivery status. [CLAUDE.md](CLAUDE.md) preserves earlier proposals and project background. The API work is on feature/api-migration.

## Done

- [x] Read the codebase and agree on the product scope.
- [x] Remove advertising and external food search on the integration-removal branch.
- [x] Verify that the existing API returns restaurant and menu data from LocalDB on Windows.
- [x] Record the owner's successful Pixel 7 Pro emulator launch and four-item My Tray result.
- [x] Inventory official menu and nutrition entry points for all eight restaurants in [Catalog sources](FastTrak.Api/CATALOG-SOURCES.md).

- [x] Create a versioned, source-linked Dunkin' pilot and validate it offline. The pilot covers three sizes of one documented seasonal drink.

- [x] Add and verify the development-only catalog endpoint. It serves the pilot and revalidates unchanged snapshots.

- [x] Add a Debug-only Android catalog preview with client-side validation and storage of the last valid snapshot.

- [x] Rehearse static catalog publication on loopback. Verify conditional reads, a live version change, rejection of an invalid candidate, and rollback.

- [x] Verify the exact app catalog client against the local publication server. A temporary .NET harness confirmed download, revalidation, live update, invalid publication rejection, and rollback.
- [x] Review official Dunkin' seasonal listing and customization evidence. Leave unverified combinations unavailable.

- [x] Verify the live revision update on the Pixel 7 Pro Android emulator. The owner confirmed version .2 appeared.
- [x] Add two source-verified Medium Hot Coffee variants to the Dunkin' preview snapshot.

- [x] Verify revision .3 on Android. The owner confirmed the five-item snapshot appeared.
- [x] Add a catalog-defined single-choice milk picker with publisher and client validation.

- [x] Verify the one-choice milk picker on the Pixel 7 Pro API 33 emulator. Cream showed 90 kcal, Oatmilk replaced it with 30 kcal, and an unchanged refresh retained Oatmilk.
- [x] Compare the static and ASP.NET pilot over local HTTP. Both returned the same snapshot and ETag, and both returned an empty HTTP 304 on revalidation.

## In progress

- [ ] Verify store-level availability before making a location-specific claim. The pilot has a national seasonal listing.
- [x] Verify the first download and save on the Pixel 7 Pro Android emulator. The owner confirmed all three sizes were displayed.
- [x] Verify revalidation on the Android emulator. The owner confirmed the saved menu was reported up to date.
- [x] Verify that the Android preview retains the saved menu while the API is stopped. The owner confirmed the expected fallback message.

## Next

- [ ] Stage the static catalog over HTTPS and compare first load, repeat load, and failed refresh on a device. Keep the existing ASP.NET restaurant routes available during evaluation.
- [ ] Verify Android rollback by returning to a previously validated catalog. The local publisher and app client harness already passed this check.
- [ ] Verify an ingredient replacement, item-specific choice limits, and a split drink using source-backed portions and availability.
- [ ] Add the other seven restaurants and establish a review routine for promos and verified Midwest differences.
- [ ] Confirm daily tray reset, local retention, and backup behavior.
- [ ] Verify iPhone and iPad Air 3 builds and finish network, privacy, dependency, and catalog-integrity checks.

## Scope and release checks

The eight initial chains are McDonald's, Dunkin', Wendy's, Culver's, Panda Express, Potbelly, Qdoba, and Wingstop. Use national U.S. menus as the baseline and label regional availability when verified. Keep today's tray on-device. The app requires no accounts, analytics, advertising, or device location.

Keep missing nutrition distinct from zero. Catalog publication requires source and portion review, validation, and a known-good version for rollback. Publish access stays separate from app-facing reads.

## Work log

| Date | Change | Verification or follow-up |
|---|---|---|
| 2026-11-30 | Removed advertising and food search on the separate integration-removal branch. | Android compiled. The owner later confirmed the app ran on their emulator and shared My Tray output. |
| 2026-11-30 | Created a separate checkout of the existing API branch and documented eight official source entry points in commit ee4b99b. | No menu rows were imported. Dunkin' is the first source to validate. |
| 2026-11-30 | Moved delivery tracking into this file and kept CLAUDE.md for historical context. | The next engineering deliverable is a validated Dunkin' sample and a catalog format. |

| 2026-11-30 | Added the versioned Dunkin' snapshot and offline validator. | The valid sample passed. Invalid fields, dates, URLs, IDs, and nutrient values were rejected. The snapshot is not publicly served. |

| 2026-11-30 | Added the development-only Dunkin catalog endpoint. | Exact snapshot returned with HTTP 200, unchanged snapshot returned 304, and Production returned 404. Existing restaurant reads passed in both environments. |

| 2026-11-30 | Added a Debug catalog preview and client-side validation. | The client parser verified the three rows and rejected seven malformed cases. Emulator verification is pending. |

| 2026-11-30 | The owner verified the first pilot download on the Pixel 7 Pro Android emulator. | Screenshot showed all three sizes and the successful save message. A second refresh confirmed the saved menu was up to date. The owner confirmed the expected API-down fallback message. |

| 2026-11-30 | Verified Android outage fallback and rehearsed a static catalog update locally. | One running server served two versions, rejected an invalid candidate, and rolled back. The Android live-update check and production HTTPS hosting remain open. |

| 2026-11-30 | Verified the exact app client against a live local catalog server and reviewed official Dunkin sources. | The harness saw revision .2 and rollback to .1. Android screen automation could not independently confirm the version update. Added AGENTS.md for future chats. |

| 2026-11-30 | The owner confirmed Android loaded revision .2. Added the first Medium Hot Coffee milk variants in revision .3. | Cross-checked the cream and oatmilk values against the original PDF table columns. The variants remain separate rows in the preview. |

| 2026-11-30 | The owner confirmed Android loaded .3. Added the one-choice milk preview and snapshot .4. | Both validators accepted current and older snapshots and rejected seven malformed group cases. The picker still needs an Android interaction check. |

| 2026-11-30 | Verified the milk picker on the Pixel 7 Pro API 33 emulator and compared static and ASP.NET delivery. | Both returned identical snapshot bytes and ETags. The picker switched 90 to 30 kcal and retained its selection. Hosted HTTPS and Android rollback are open. |

Update this checklist and work log when a major step changes status. Before committing, explain the scope, why it matters, and verification. Include recovery notes in the commit message and request approval before pushing.

- [x] Share a reviewed restaurant list between the debug app and development API. Each restaurant has its own route, cache and identity check.
- [ ] Add a second official source and exercise switching restaurants.

### November 30 overnight review

- [x] Add Panda Express as the second pilot using eight adult entree rows. Check serving size and all five nutrition values against the official table.
- [x] Record the table section and review date. Represent its unknown publication date explicitly.
- [ ] Verify both previews on the emulator, including an offline switch between previously cached menus.
- [ ] Expand reviewed coverage, then integrate the catalog with the normal menu and daily tray.
- [x] Both builds passed (Android reported 12 warnings). A loopback host tested the actual endpoint and client parser for index consistency, both downloads, wrong identity rejection, conditional 304 responses and unknown route 404.
