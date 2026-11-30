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

The snapshot contains the three source-reported Cookie Butter Cold Brew sizes on page 1.
The source lists them as limited-time products. Store availability and end dates remain
unverified. Nutrition values use kcal, grams, and milligrams as named in the JSON. Use
null when a source value is unavailable. The validator checks structure and units,
while source comparison and availability review remain manual.

The snapshot is available in the Development environment at `GET /api/v1/catalog/pilot/dunkin`.
The response includes an ETag. Send it in If-None-Match to revalidate a saved copy.
The pilot does not replace the SQL seed. A catalog change requires an API rebuild and restart because the snapshot is embedded. The MAUI app does not consume the pilot yet.
