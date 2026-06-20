# Skill: C# & .NET Conventions

## Language style

* Use the latest stable C# features: file-scoped namespaces, primary constructors, collection expressions, pattern matching, switch expressions, records, readonly/required properties, expression-bodied members when they improve readability.
* Avoid regions, legacy syntax, unnecessary inheritance, static helper classes for business logic.
* Prefer immutable objects. Use explicit types when it improves readability, `var` when the type is obvious.

## .NET practices

* Use async/await for I/O; pass CancellationToken through.
* Prefer constructor injection; respect DI, avoid Service Locator and static state.
* Single responsibility per class/method; small, readable methods with clear names.
* Avoid God Services, long methods, deep nesting.
* Favor clarity over cleverness.
