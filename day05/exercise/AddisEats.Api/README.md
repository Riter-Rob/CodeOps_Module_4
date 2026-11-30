# Addis Eats Web API — Day 05 Capstone (Week 11)

## Endpoints

| Method | Path | Query Parameters | Success Status | Failure Status |
|---|---|---|---|---|
| `GET` | `/api/v1/restaurants` | `area` (optional string), `page` (int, default 1), `limit` (int, default 20) | `200 OK` | `400 Bad Request` |
| `GET` | `/api/v1/restaurants/{id}` | none | `200 OK` | `404 Not Found` |
| `GET` | `/api/v1/restaurants/{id}/menu` | `category` (optional string) | `200 OK` | `404 Not Found` |

## Self-Check Validation Checklist
- [x] Four-folder structure: `Controllers/`, `Services/`, `Models/`, `Data/`.
- [x] `Restaurant` entity separated from `RestaurantDto` via `RestaurantMapping.ToDto()`.
- [x] Sensitive fields `OwnerPhone` and `CommissionRate` omitted from DTOs.
- [x] 12 restaurants seeded across 4 Addis Ababa neighborhoods (Bole, Piassa, Kazanchis, Megenagna).
- [x] At `limit=5`, page 2 produces non-overlapping results from page 1.
- [x] Nested menu returns `404 Not Found` for non-existent restaurant (e.g. `/api/v1/restaurants/9999/menu`) and `200 OK` with `[]` for existing restaurant with no items (e.g. `/api/v1/restaurants/12/menu`).
- [x] CORS configured for `http://localhost:5173`.
- [x] `AddisEats.Api.http` committed with tests.
