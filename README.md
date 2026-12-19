# Landora API route review

## Notification matrix

| Event | Raised when | Recipient | Template | Delivery |
|---|---|---|---|---|
| `TripPlanCreated` | A visitor successfully creates a trip plan | The authenticated visitor's seeded or registered account email | `trip-plan-confirmed` (HTML and plain text) | `.eml` file written to the gitignored `Landora.Api/outbox/` directory |

The notification is raised outside the trip-plan service by `TripPlanCreatedEmailHandler`. It renders HTML and plain-text bodies with the visitor name, destination names, trip-plan reference, Addis Ababa-local trip date, and ETB budget.

## Authorization permission matrix

| Endpoint | Anonymous | Visitor | TourismEditor | Administrator |
|---|---:|---:|---:|---:|
| `POST /api/v1/auth/register` | 201/409/400 | 201/409/400 | 201/409/400 | 201/409/400 |
| `POST /api/v1/auth/login` | 200/401/400 | 200/401/400 | 200/401/400 | 200/401/400 |
| `GET /api/v1/destinations` | 200 | 200 | 200 | 200 |
| `GET /api/v1/destinations/{id}` | 200/404 | 200/404 | 200/404 | 200/404 |
| `POST /api/v1/destinations` | 401 | 403 | 201 | 201 |
| `PUT /api/v1/destinations/{id}` | 401 | 403 | 200/404 | 200/404 |
| `POST /api/v1/destinations/{id}/photos` | 401 | 403 | 201/400/404 | 201/400/404 |
| `GET /api/v1/destinations/{id}/photos/{photoId}` | 200/404 | 200/404 | 200/404 | 200/404 |
| `POST /api/v1/trip-plans` | 401 | 201/400/404/409 | 201/400/404/409 | 201/400/404/409 |
| `GET /api/v1/trip-plans/{id}` | 401 | 200 when owner; 403 for another visitor | 200 | 200 |
| `POST /api/v1/trip-plans/{id}/attachments` | 401 | 201/400 when owner; 403 for another visitor | 201/400/404 | 201/400/404 |
| `GET /api/v1/trip-plans/{id}/attachments/{attachmentId}` | 401 | 200 when owner; 403 for another visitor | 200/404 | 200/404 |
| `GET /admin` | 401 | 401 | 401 | 401 |

The fallback policy requires authentication for every endpoint that does not have `[AllowAnonymous]`. Public browse endpoints explicitly use `[AllowAnonymous]` on the destination search and details actions.

## Authorization verification results

| Test | Recorded response |
|---|---:|
| Public destination search without a token | `200 OK` |
| Trip-plan read without a token | `401 Unauthorized` |
| Visitor `hana@gmail.com` reads seeded own plan `1` | `200 OK` |
| Hana reads Marie's seeded plan `2` | `403 Forbidden` |
| Visitor `marie@gmail.com` reads seeded own plan `2` | `200 OK` |
| Marie reads Hana's seeded plan `1` | `403 Forbidden` |
| Visitor creates a destination | `403 Forbidden` |
| Tourism editor creates a destination | `201 Created` |
| Administrator creates a destination | `201 Created` |

The two seeded visitor accounts are `hana@gmail.com` and `marie@gmail.com`, both with password `1234`. Seeded private trip plans `1` and `2` belong to Hana and Marie respectively.

The API uses nouns for resources and HTTP methods for actions. The route table and error catalogue below are duplicated in the [API README](./Landora.Api/README.md).

## Route table

| Method | Path | Purpose | Success | Failure codes |
|---|---|---|---|---|
| GET | `/api/v1/destinations` | List destinations with optional filters and pagination | 200 OK | 400 invalid query, 405 method not allowed, 500 unexpected server error |
| GET | `/api/v1/destinations/{id:int}` | Get one destination by ID | 200 OK | 404 unknown ID or non-integer path segment, 405 method not allowed, 500 unexpected server error |
| POST | `/api/v1/destinations/{id:int}/photos` | Upload a JPEG or PNG destination photo | 201 Created | 400 invalid upload, 401 unauthenticated, 403 unauthorized, 404 unknown destination |
| GET | `/api/v1/destinations/{id:int}/photos/{photoId:guid}` | Retrieve a public destination photo | 200 OK | 404 unknown destination or photo |
| GET | `/api/v1/trip-plans/{id:int}` | Get one trip plan by ID | 200 OK | 404 unknown ID or non-integer path segment, 405 method not allowed, 500 unexpected server error |
| POST | `/api/v1/trip-plans` | Create a trip plan and return its URI in `Location` | 201 Created | 400 invalid request or amount, 404 destination not found, 405 method not allowed, 409 destination unavailable, 415 unsupported media type, 500 unexpected server error |
| POST | `/api/v1/trip-plans/{id:int}/attachments` | Upload a private attachment to an authorized trip plan | 201 Created | 400 invalid upload, 401 unauthenticated, 403 unauthorized, 404 unknown trip plan |
| GET | `/api/v1/trip-plans/{id:int}/attachments/{attachmentId:guid}` | Retrieve a private trip-plan attachment | 200 OK | 401 unauthenticated, 403 unauthorized, 404 unknown trip plan or attachment |

Uploads accept JPEG and PNG files up to five mebibytes. The extension, declared media type, and file signature must agree. Files and their original-name metadata are stored outside the project folder using generated GUID names. Destination photo reads follow the existing public destination-read behavior and use a seven-day public cache; trip-plan attachment reads require trip-plan authorization and use `private, no-store`.

## Path segment review

| Segment | Classification | Meaning |
|---|---|---|
| `api` | API prefix | API route namespace |
| `v1` | Version | API version, not an identifier or filter |
| `destinations` | Collection resource | Destination collection |
| `trip-plans` | Collection resource | Trip-plan collection |
| `{id:int}` | Identifier | Integer resource identifier |

Filters and pagination belong in the query string, not in the path: `region`, repeated `regions`, `category`, `maxEntryFeeEtb`, `page`, and `limit`. No current path segment is a filter, and no path segment is misplaced.

## Verb review

No action verb appears in the current paths. `GET` and `POST` are HTTP methods, while `destinations` and `trip-plans` are resource nouns. There is no existing verb route to rewrite.

For comparison, these are three REST-style alternatives for a hypothetical `POST /api/v1/trip-plans/create`:

1. `POST /api/v1/trip-plans` - create a server-identified trip plan in the collection.
2. `PUT /api/v1/trip-plans/{id}` - create or replace a plan when the client supplies its ID.
3. `POST /api/v1/accounts/{accountId}/trip-plans` - create a plan nested under an account resource.

The current `POST /api/v1/trip-plans` is the best fit: this API assigns the ID and has no account resource.

## Error catalogue

This is a proposed local catalogue. The pair's route table was not available, so peer review and agreement are still pending. Service errors and unhandled exceptions include the catalogue code in ProblemDetails; automatic request-validation responses use ASP.NET Core's standard validation ProblemDetails.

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
