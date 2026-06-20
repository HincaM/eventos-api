# Skill: EF Core & Persistence

## DbContext

* DbContext lives in Eventos.Infrastructure; never referenced from Application, Domain, or Presentation.
* Repositories are the only classes that use DbContext; access it through repository implementations of Application-defined ports.
* Use `AsNoTracking()` for read-only queries; track only entities that will be modified.
* Prefer explicit `Include`/projection over lazy loading; keep lazy loading disabled.

## Entity configurations

* One `IEntityTypeConfiguration<TEntity>` class per entity, in `Eventos.Infrastructure/Persistence/Configurations`, named `{Entity}Configuration`.
* Load all configurations with `modelBuilder.ApplyConfigurationsFromAssembly(typeof(...).Assembly)` in `OnModelCreating`.
* Configure keys, required/max-length properties, indexes, and table/column names via Fluent API only.
* Value objects map via `OwnsOne`/`HasConversion`; the Domain model stays free of EF Core attributes (`[Key]`, `[Required]`, etc.).
* Migrations are generated from Infrastructure and reviewed before applying; never hand-edit generated migration code.
