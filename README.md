
### Multi-restaurant catalog preview

In a Debug build with the development API running, open Home, choose **Catalog preview**, select a restaurant, and tap **Refresh menu**. Dunkin' has five reviewed rows. Panda Express has eight standard entree portions from its [U.S. nutrition table](https://www.pandaexpress.com/nutritioninformation). Coverage is partial. A listed entree can vary by location. Each menu keeps its own last validated copy. This preview is separate from the daily tray.

The development index at `/api/v1/catalog/pilot` returns available snapshots, paths, versions and row counts. The standalone Python rehearsal server continues to serve Dunkin' only.
