# 🎨 FlavorAnalytics.Web Layer

The user interaction system for FlavorAnalytics:
* Built as an interactive **Blazor Web App** leveraging component isolation.
* Interfaces completely via API proxy service classes (`RecipeService`, `UnitService`) to safely decouple frontend rendering from database implementations.
* Implements client-side in-memory caching mechanisms to decrease network latency over repeated lookups.