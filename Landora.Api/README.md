# Landora API

## Notification matrix

| Event | Raised when | Recipient | Template | Delivery |
|---|---|---|---|---|
| `TripPlanCreated` | A visitor successfully creates a trip plan | The authenticated visitor's seeded or registered account email | `trip-plan-confirmed` (HTML and plain text) | `.eml` file written to the gitignored `outbox/` directory |

The trip-plan service publishes `TripPlanCreated`; `TripPlanCreatedEmailHandler` performs rendering and email delivery outside the service. The HTML and plain-text templates use the visitor, destination, reference, trip date, and budget placeholders. Values are HTML-encoded for HTML output, Addis Ababa time is UTC+3, and budgets use ETB with two decimal places.

## Authorization

| Endpoint | Anonymous | Visitor | TourismEditor | Administrator |
|---|---:|---:|---:|---:|
| Auth register/login | 201/200 or 400/401/409 | Same | Same | Same |
| Destination search/details | 200/404 | 200/404 | 200/404 | 200/404 |
| Destination create/update | 401 | 403 | 201/200/404 | 201/200/404 |
| Trip-plan create | 401 | 201/400/404/409 | 201/400/404/409 | 201/400/404/409 |
| Trip-plan read | 401 | Own: 200; other visitor: 403 | 200 | 200 |

Live verification:

- Public destination search: `200 OK`
- Trip plan without a token: `401 Unauthorized`
- Hana reads her plan `1`: `200 OK`
- Hana reads Marie's plan `2`: `403 Forbidden`
- Marie reads her plan `2`: `200 OK`
- Marie reads Hana's plan `1`: `403 Forbidden`
- Visitor creates a destination: `403 Forbidden`
- Tourism editor creates a destination: `201 Created`
- Administrator creates a destination: `201 Created`

This project exposes destination search and trip-plan endpoints. See the [repository route review](../README.md) for the segment analysis and rationale.

## Route table

| Method | Path | Purpose | Success | Failure codes |
|---|---|---|---|---|
| GET | `/api/v1/destinations` | List destinations with optional filters and pagination | 200 OK | 400 invalid query, 405 method not allowed, 500 unexpected server error |
| GET | `/api/v1/destinations/{id:int}` | Get one destination by ID | 200 OK | 404 unknown ID or non-integer path segment, 405 method not allowed, 500 unexpected server error |
| POST | `/api/v1/destinations/{id:int}/photos` | Upload a JPEG or PNG destination photo (tourism editor or administrator) | 201 Created | 400 invalid upload, 401 unauthenticated, 403 unauthorized, 404 unknown destination |
| GET | `/api/v1/destinations/{id:int}/photos/{photoId:guid}` | Retrieve a public destination photo | 200 OK | 404 unknown destination or photo |
| GET | `/api/v1/trip-plans/{id:int}` | Get one trip plan by ID | 200 OK | 404 unknown ID or non-integer path segment, 405 method not allowed, 500 unexpected server error |
| POST | `/api/v1/trip-plans` | Create a trip plan and return its URI in `Location` | 201 Created | 400 invalid request or amount, 404 destination not found, 405 method not allowed, 409 destination unavailable, 415 unsupported media type, 500 unexpected server error |
| POST | `/api/v1/trip-plans/{id:int}/attachments` | Upload a private trip-plan attachment | 201 Created | 400 invalid upload, 401 unauthenticated, 403 not authorized for the plan, 404 unknown plan |
| GET | `/api/v1/trip-plans/{id:int}/attachments/{attachmentId:guid}` | Retrieve a private trip-plan attachment | 200 OK | 401 unauthenticated, 403 not authorized for the plan, 404 unknown plan or attachment |

Uploads accept JPEG (`.jpg`/`.jpeg`) and PNG (`.png`) files up to five mebibytes. The extension, declared media type, and file signature must agree. Files and their metadata are stored under the operating system's local application data directory, outside the project folder, with generated GUID names. Destination photo reads follow the existing public destination-read behavior and are cached publicly for seven days. Trip-plan attachment reads use the trip-plan owner authorization requirement and are marked `private, no-store`.

## Path segments and filters

| Segment | Classification | Meaning |
|---|---|---|
| `api` | API prefix | API route namespace |
| `v1` | Version | API version, not an identifier or filter |
| `destinations` | Collection resource | Destination collection |
| `trip-plans` | Collection resource | Trip-plan collection |
| `{id:int}` | Identifier | Integer resource identifier |

`region`, repeated `regions`, `category`, `maxEntryFeeEtb`, `page`, and `limit` are query-string filters or pagination inputs. No filter is embedded in a path and no path segment needs moving.

## Verb review

There are no verbs in the current route paths; `GET` and `POST` are HTTP methods, not path segments. For a hypothetical `/api/v1/trip-plans/create`, possible REST forms are:

1. `POST /api/v1/trip-plans` - create a server-identified resource in the collection.
2. `PUT /api/v1/trip-plans/{id}` - create or replace a resource with a client-supplied ID.
3. `POST /api/v1/accounts/{accountId}/trip-plans` - create a nested resource under an account.

The current `POST /api/v1/trip-plans` is retained because IDs are server-assigned and the API has no account resource.

## Error catalogue

This proposed local catalogue is also in the [repository README](../README.md). The pair's route table was unavailable, so it has not been peer-reviewed or agreed. Service errors and unhandled exceptions include the catalogue code in ProblemDetails; automatic request-validation responses use ASP.NET Core's standard validation ProblemDetails.

| Code | Status | Message |
|---|---:|---|
| `INVALID_QUERY` | 400 | One or more query values are invalid. |
| `INVALID_TRIP_PLAN` | 400 | The trip plan request is invalid. |
| `DESTINATION_NOT_FOUND` | 404 | No destination matches the requested ID. |
| `DESTINATION_UNAVAILABLE` | 409 | The destination cannot currently be included in a trip plan. |
| `AMOUNT_INVALID` | 400 | The ETB amount must be positive, have at most two decimal places, and cover known entry fees. |
| `TRIP_PLAN_NOT_FOUND` | 404 | No trip plan matches the requested ID. |
| `ROUTE_NOT_FOUND` | 404 | No API route matches the requested path. |
| `METHOD_NOT_ALLOWED` | 405 | This HTTP method is not supported for the route. |
| `UNSUPPORTED_MEDIA_TYPE` | 415 | Use `application/json` for the request body. |
| `INTERNAL_SERVER_ERROR` | 500 | An unexpected error occurred while processing the request. |

Open Swagger during development at `/swagger`.

## Logging policy

- `Landora.Api` logs at Debug; `Microsoft` and `Microsoft.EntityFrameworkCore` log at Warning.
- Use structured message templates with named placeholders. Do not concatenate values into log messages.
- Correlation IDs are carried in a logging scope so logs written by services include the request ID without depending on HTTP middleware.
- Avoid recording personal or secret values; the MVC audit filter redacts sensitive-named fields.

## API documentation

XML comments describe the destination and trip-plan endpoints, and the trip-plan creation operation includes a valid request example. The generated OpenAPI document is checked in at `docs/openapi.json`; import it into Postman as an OpenAPI definition.

## Middleware and filters exercise

- Correlation IDs are accepted from `X-Correlation-Id` or generated; the response echoes the ID.
- Request timing logs method, path, status, elapsed milliseconds, and the correlation ID. Durations above 1000 ms log at Warning; other requests log at Information.
- The `/admin` branch requires a non-empty `X-Api-Key` header and returns 401 when it is absent. This exercise checks header presence only; it does not validate a secret and is not production authentication.
- `AuditActionFilter` logs the controller action and its bound arguments, redacting values with sensitive property names. An action filter can inspect the selected MVC action and model-bound arguments; middleware runs earlier and has neither.

To confirm correlation and timing, send a request with `X-Correlation-Id: class-check-123`; the response must contain the same header and the timing log line must include `CorrelationId: class-check-123`. Omit the header and confirm the response supplies a generated ID.

To confirm the branch is scoped, request `/admin` without `X-Api-Key` and expect 401; repeat with a non-empty header and expect 200. A request to `/api/v1/destinations` should remain unaffected.

The supplied authorization-order scratch branch and protected endpoint are not present in this checkout (`main` has no authentication scheme or `UseAuthentication`). The authorization-order experiment is therefore not recorded; it needs the class scratch branch or a configured test authentication scheme and protected endpoint.
