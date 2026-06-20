# Skill: Minimal APIs

Use Minimal APIs as the preferred API style.

Endpoints must remain thin.

Endpoint responsibilities:

* Receive request
* Validate request
* Send command/query
* Return response

Never place business logic in endpoints.

Prefer endpoint grouping.

Prefer feature-based organization.

Use typed results whenever possible.

Always support cancellation tokens.

Never catch exceptions in endpoints; unhandled exceptions are handled globally (see error-handling skill).
