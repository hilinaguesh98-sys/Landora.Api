# Landora API

This project exposes destination search and trip-plan endpoints. See the [repository route review](../README.md) for the segment analysis and rationale.

## Route table

| Method | Path | Purpose | Success | Failure codes |
|---|---|---|---|---|
| GET | `/api/v1/destinations` | List destinations with optional filters and pagination | 200 OK | 400 invalid query, 405 method not allowed, 500 unexpected server error |
| GET | `/api/v1/destinations/{id:int}` | Get one destination by ID | 200 OK | 404 unknown ID or non-integer path segment, 405 method not allowed, 500 unexpected server error |
| GET | `/api/v1/trip-plans/{id:int}` | Get one trip plan by ID | 200 OK | 404 unknown ID or non-integer path segment, 405 method not allowed, 500 unexpected server error |
| POST | `/api/v1/trip-plans` | Create a trip plan and return its URI in `Location` | 201 Created | 400 invalid request or amount, 404 destination not found, 405 method not allowed, 409 destination unavailable, 415 unsupported media type, 500 unexpected server error |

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
