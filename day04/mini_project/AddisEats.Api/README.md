# Addis Eats Menu API — Day 04 Mini-Project

## Endpoints

| Method | Path | Description | Success Status | Failure Status |
|---|---|---|---|---|
| `GET` | `/api/v1/menu` | List menu items with optional `?category=` filter | `200 OK` | `400 Bad Request` |
| `GET` | `/api/v1/menu/{id}` | Retrieve a specific menu item by ID | `200 OK` | `404 Not Found` |
| `POST` | `/api/v1/menu` | Create a new menu item with Location header | `201 Created` | `400 Bad Request` |

## Self-Check Validation Checklist
- [x] `MenuService` sits behind `IMenuService` registered as scoped.
- [x] No `new` calls on service classes in controllers.
- [x] `MenuOptions` bound to `Menu` section in `appsettings.json` and injected via `IOptions<MenuOptions>`.
- [x] `POST /api/v1/menu` validates non-positive ETB price and returns `400 Bad Request`.
- [x] `GET /api/v1/menu/{id}` returns `404 Not Found` when item does not exist.
- [x] Currency prices use `decimal` with `m` suffix.
