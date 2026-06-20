# Skill: Error Handling (ErrorOr + Validation + Exceptions)

## Result pattern

* All Commands and Queries return `ErrorOr<T>` (e.g. `ErrorOr<Created>`, `ErrorOr<Updated>`, `ErrorOr<Deleted>`, `ErrorOr<TResponse>`).
* Application Services also return `ErrorOr<T>`; handlers just propagate the result.
* Business/validation errors are values, never exceptions:
  * `Error.Validation(...)`
  * `Error.NotFound(...)`
  * `Error.Conflict(...)` (e.g. duplicate email, capacity exceeded)
  * `Error.Unauthorized(...)` / `Error.Forbidden(...)`
* Never: return null, throw ValidationException/BusinessException, return Tuple<bool,string> or custom Result classes.
* Endpoints translate ErrorOr into HTTP responses (match on error type); business errors are never converted into exceptions.

## Validation

* Every Command/Request with validation rules has a FluentValidation validator in the Application layer.
* Business invariants stay in the Domain; input/shape validation stays in validators.
* Validation failures surface as `Error.Validation`, never a thrown `ValidationException`.
* Avoid validation duplication; prefer rule composition; use clear validation messages.

## Unhandled exceptions

Exceptions are reserved for unexpected technical failures (DB unavailable, network failure, bugs) — never for business rules.

* A single class, `GlobalExceptionHandler : IExceptionHandler` (Eventos.Api), is the only place that catches unhandled exceptions.
* Register via `AddExceptionHandler<GlobalExceptionHandler>()` + `AddProblemDetails()`, and `app.UseExceptionHandler()` in the pipeline.
* It logs the exception and returns a `ProblemDetails` response (500 by default); it must not contain business logic or know about specific use cases.
* No try/catch for business flow in handlers, services, or endpoints — only ErrorOr.
