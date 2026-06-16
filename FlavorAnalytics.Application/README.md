# ⚙️ FlavorAnalytics.Application Layer

This layer acts as the orchestrator of application use cases and business logic rules:
* Defines the interfaces for repository contracts (`IRecipeRepository`, etc.) implemented by outer infrastructure layers.
* Contains data transfer representations (`DTOs`) to safely boundary network traffic.
* Implements core system behaviors—such as the intelligent ingredient unit normalization matrix during scaling operations.