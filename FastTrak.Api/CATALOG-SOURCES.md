# Restaurant catalog sources

Reviewed November 30, 2026. FastTrak will use U.S. national menus as the baseline and label Midwest or store-specific availability only when the restaurant supports that claim. These links identify candidate sources. No menu rows have been imported or published.

| Restaurant | Official sources | Import and review notes |
|---|---|---|
| McDonald's | [U.S. menu](https://www.mcdonalds.com/us/en-us/full-menu.html), [nutrition calculator](https://www.mcdonalds.com/us/en-us/about-our-food/nutrition-calculator.html), [regional availability guidance](https://www.mcdonalds.com/us/en-us/contact-us/help-center/nutrition.html) | Match items and sizes to calculator entries. Check regional availability separately. |
| Dunkin' | [Nutrition and menu links](https://www.dunkindonuts.com/nutrition/), [linked October 28, 2026 nutrition guide](https://assets.ctfassets.net/ubkcphxhphh0/7rROjtYxvOHQdLBTpamhuC/bbe6e300983a1fb1b5beb76ab4879556/DD_W8_nutrition_guide.pdf) | Pilot source. The guide separates permanent, limited-time, and regional items and includes serving sizes. Review PDF columns visually before accepting extracted values. Verify milk variants and half-decaf availability separately. |
| Wendy's | [U.S. menu and features](https://www.wendys.com/), [U.S. ordering catalog](https://order.wendys.com/us/en/national/menu/everyday-value) | Check full nutrition at the item and size level. Promo claims depend on participation. Validate territory before using any company-hosted nutrition PDF. |
| Culver's | [Nutrition and allergen guide](https://www.culvers.com/nutrition-and-allergen-guide) | Verify the serving and item variant in the live guide. Check featured items separately for their availability. |
| Panda Express | [Menu](https://www.pandaexpress.com/?showMenu=true), [nutrition and portion table](https://www.pandaexpress.com/nutritioninformation) | The table includes ounces, regional markers, and some ranges. Preserve portion types. Do not substitute a range endpoint for an exact total. The guide says some promos may be absent. |
| Potbelly | [Menu](https://www.potbelly.com/menu), [location menu with calculator entry point](https://www.potbelly.com/menu?potbellyStoreId=198) | Verify the calculator directly. Public automated access to the general menu returned HTTP 403 on one attempt. Use ordinary manual review where access is limited. Keep store context and sandwich size with every reviewed value. |
| Qdoba | [Menu](https://www.qdoba.com/menu), [nutrition guide landing page](https://www.qdoba.com/nutrition-allergens) | Follow the guide linked from the landing page. Verify component portions, default recipes, and which options belong to a build-your-own order. |
| Wingstop | [Nutrition guide landing page](https://www.wingstop.com/nutrition), [example Kansas City location menu](https://www.wingstop.com/location/wingstop-2942-kansas-city-mo-64118/menu/chicken-sandwich/chicken-sandwich) | Review the downloadable guide directly before import. Keep flavor, piece count, serving basis, and store-level availability distinct. |

## Dunkin' pilot acceptance

- Import a small sample with stable item IDs, serving sizes, source references, source dates, and review dates.
- Compare each imported value with its source row. Record missing values as unavailable and keep promos visibly separate from permanent items.
- Validate the whole candidate before publishing. A failed check leaves the current catalog available. Retain the last known-good version for rollback.
- Verify a menu update reaches FastTrak without a new app build and that a failed refresh preserves the saved menu.
- Treat finished drink variants as measured source entries. Calculate ingredient replacements or half-decaf splits only when portion and availability evidence supports the rule.
- Use a public read-only endpoint over HTTPS. Keep publishing access separate and keep tray data on the device.

## Validate the pilot locally

From the repository root, run:

```powershell
python -B FastTrak.Api/Catalog/validate_catalog.py FastTrak.Api/Catalog/dunkin.pilot.json
```

The snapshot contains the three Cookie Butter Cold Brew sizes on page 1 and two Medium Hot Coffee variants from page 26.
The source lists them as limited-time products. Store availability and end dates remain
unverified. Nutrition values use kcal, grams, and milligrams as named in the JSON. Use
null when a source value is unavailable. The validator checks structure and units,
while source comparison and availability review remain manual.

The snapshot is available in the Development environment at `GET /api/v1/catalog/pilot/dunkin`.
The response includes an ETag. Send it in If-None-Match to revalidate a saved copy.
The pilot does not replace the SQL seed. A catalog change requires an API rebuild and restart because the snapshot is embedded.

## Try the Android preview

Open the solution from the API checkout. Start the API from the repository root with
Development settings and a loopback listener at port 5050. Use an existing migrated
local development database.

```powershell
dotnet run --project .\FastTrak.Api\FastTrak.Api.csproj --launch-profile http --urls http://localhost:5050
```

1. Run the MAUI app in Debug on the Android emulator.
2. On Home, open **Catalog preview** from the toolbar or overflow menu. Tap **Refresh menu**.
3. Confirm that Cookie Butter Cold Brew shows 220, 280, and 390 kcal. Under Medium Hot Coffee, select Cream (90 kcal), then Oatmilk (30 kcal). One set of nutrition values should be visible at a time.
4. Tap **Refresh menu** again. It should say that the saved menu is up to date.
5. Stop the development API and tap **Refresh menu** again. The cold brew rows and milk choice
   should still be displayed with a refresh-failed message.

Only the Debug Android manifest permits cleartext access to the emulator host alias. The
preview does not write to the tray or replace the restaurant menu. A release delivery
path will use HTTPS and needs separate verification.

## Rehearse a live catalog update

The local rehearsal server serves the same pilot URL as the ASP.NET development API.
Use one server at a time on port 5050. Run these commands from the repository root.

```powershell
$pilot = ".\FastTrak.Api\Catalog\dunkin.pilot.json"
$tool = ".\FastTrak.Api\Catalog\catalog_preview.py"
$live = Join-Path $env:TEMP "fasttrak-dunkin-live.json"
python -B $tool publish $pilot $live
python -B $tool serve $live
```

After the emulator loads version 2026-11-30.4, open a second terminal in the repository
root and publish a test revision. This changes the catalog version and preserves the
restaurant's nutrition values.

```powershell
$pilot = ".\FastTrak.Api\Catalog\dunkin.pilot.json"
$tool = ".\FastTrak.Api\Catalog\catalog_preview.py"
$live = Join-Path $env:TEMP "fasttrak-dunkin-live.json"
$candidate = Join-Path $env:TEMP "fasttrak-dunkin-candidate.json"
(Get-Content $pilot -Raw).Replace('"2026-11-30.4"', '"2026-11-30.5"') |
    Set-Content $candidate -Encoding ascii
python -B $tool publish $candidate $live
```

Refresh on the emulator. The new version should appear with the same five servings.
To roll back, run `python -B $tool publish $pilot $live` and refresh again. Keep the
original candidate available for rollback. A failed validation leaves the served
snapshot in place. The publisher replaces the file atomically after validation.

The rehearsal server binds to loopback and serves just the pilot route. It is a local
test tool. Public hosting, HTTPS, publishing access, and the live menu data review are
separate milestones.

## Dunkin menu and customization evidence

Reviewed November 30, 2026.

- [Cookie Butter Cold Brew](https://www.dunkindonuts.com/menu/categories/holiday-faves/cookie-butter-cold-brew/)
  appears on the official seasonal menu. The [holiday announcement](https://news.dunkindonuts.com/news/dunkin-holiday-menu-november-2026)
  confirms its November 4 return. Individual Midwest store stock and a reliable end date remain unverified.
- [The current nutrition guide, page 26](https://assets.ctfassets.net/ubkcphxhphh0/7rROjtYxvOHQdLBTpamhuC/bbe6e300983a1fb1b5beb76ab4879556/DD_W8_nutrition_guide.pdf#page=26)
  lists finished hot coffee variants with cream, oatmilk, skim milk, and whole milk by size.
  [Dunkin's non-dairy menu notes](https://news.dunkindonuts.com/blog/dunkin-non-dairy-menu-items)
  also identify milk choices for hot and iced coffee. Use finished nutrition for the
  same size and recipe when switching the milk choice. A plain hot coffee row and a
  cream-and-sugar row describe different recipes. Do not infer custom pour sizes.
- [Dunkin's FAQ](https://www.dunkindonuts.com/contact-us/) says Cold Brew and Frozen
  Coffee are unavailable in decaf. Keep half-decaf out of this Cold Brew pilot.
  Half regular and half decaf for a separate hot coffee order still needs evidence
  that the combination is offered and that its serving inputs are comparable.

The Medium Hot Coffee picker uses two published finished-drink rows. Selecting an option replaces the visible nutrition. A new Debug build is required for choiceGroups. An older preview rejects the extra field and keeps its last validated copy.

## Pilot delivery decision

The Pixel 7 Pro API 33 emulator displayed 90 kcal for Cream and 30 kcal after
switching to Oatmilk. Only the selected nutrition appeared. An unchanged refresh
retained the selection. If a redeployed app still shows the older separate rows,
rebuild and redeploy from the API checkout. An APK install can leave an older Visual
Studio fast-deployment assembly active on an existing emulator.

For revision .4, the local static rehearsal and development ASP.NET endpoint
returned the same bytes and ETag. Both answered a matching repeat request with
HTTP 304 and no body. The comparison verifies the delivery contract. It does not
measure production latency. The static rehearsal did not need SQL. ASP.NET still
needed its existing database during startup.

Use a hosted HTTPS static catalog for the next staging test. Prepare a small index
and one validated snapshot per restaurant. Keep publish permissions separate from
public reads, preserve an earlier revision for rollback, and confirm how the host
handles ETags and request logs. Keep the existing restaurant API available during
evaluation. No hosting service is configured yet.
