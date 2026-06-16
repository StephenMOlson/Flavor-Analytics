# 🪐 FlavorAnalytics.Domain Layer

This layer forms the core enterprise domain. Following Clean Architecture guidelines:
* It contains the pure entity definitions (`Recipe.cs`, `Ingredient.cs`, `Instruction.cs`, `Category.cs`, and `Unit.cs`).
* It has **zero dependencies** on external frameworks, database providers, or third-party ORMs.
* Modifications occur here only when core business definitions or fundamental entity relationships alter.