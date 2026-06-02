# GameStore Stabilization Report

**Date:** 2026-05-19  
**Scope:** Incremental stabilization without architectural rewrite  
**Solution:** `Gamap.sln`

---

## Summary of changes applied

### Phase 1 — Build + wiring
- Added `Database.Migrate()` before seeding in `Gamap/Program.cs`.
- Removed orphan legacy handler sources under `GameStore.Services/` (not in solution); added `README.md` marking folder deprecated.
- Deleted duplicate AutoMapper profiles from `GameStore.Core/Mapping/` (Infrastructure profiles are the single active set).

### Phase 2 — DTO + AutoMapper alignment
- Merged missing maps into `GameStore.Infrastructure/Mapping/GameProfile.cs`:
  - `CreateGameRequest` → `Game` (covers `AddGameCommand`)
  - `UpdateGameRequest` → `Game` (covers `UpdateGameCommand`)
- Fixed Web `OrderDto` property: `Items` → `OrderItems` to match API/Data JSON.
- Made `UpdateUserRequest` fields nullable for partial profile/avatar updates.
- Fixed `UserProfile` update mapping for nullable fields and explicit `AvatarUrl` mapping.

### Phase 3 — Runtime stability
- `OrderService.BuyGamesAsync` now reloads the order with `Include(OrderItems).ThenInclude(Game)` before returning (fixes `GameTitle` mapping after purchase).

### Phase 4 — Auth + error handling
- `ExceptionMiddleware` now maps `UnauthorizedAccessException` → **401** (login/reset invalid credentials no longer return 500).
- Session + JWT flow unchanged: Web stores `JwtToken` in session; API validates Bearer token on protected routes.

### Phase 5 — Static files + avatars
- Added `GameStore.Web/wwwroot/avatars/.gitkeep` so upload folder exists in repo.
- Web already uses `UseStaticFiles()`; avatars saved as `/avatars/{file}` on Web host.

### Phase 6–7 — Safe cleanup
- Removed debug `Console.WriteLine` from `GamesController`.
- Fixed legacy `Gamap/Controllers/AccountController` login to send `Password` (was missing).

---

## Architecture kept intact

```
Controller → Handler (MediatR) → Service → Repository → AppDbContext
```

Layers **not** removed: Api, Web, Core, Service, Infrastructure, Data.

---

## Remaining architectural issues

| Issue | Impact | Recommendation |
|--------|--------|----------------|
| **Duplicate DTO definitions** (`Data.Commons`, `Core.Features.*.Responses`, `Web.Models.ApiModels`) | Contract drift (e.g. past `OrderItems` bug) | Introduce shared contracts project or have Web reference `GameStore.Data` DTOs only |
| **Hybrid Api host** (`AddControllersWithViews` + JWT + session + legacy MVC in `Gamap/`) | Two UIs, confusion | Keep `GameStore.Web` as sole UI; deprecate `Gamap/Views` when ready |
| **JWT + session** | Web uses session to hold JWT for API calls | Acceptable for now; document clearly |
| **Service layer pass-through** | Extra hop, little logic | Keep until stable, then thin handlers or enrich services |
| **`GameStore.Data` referenced by Web** | Web tied to data shapes | OK short-term; prefer API contracts long-term |
| **Migrations in Infrastructure, DbContext in Data** | Common pattern but split | Fine; document `dotnet ef` startup project = Api, migrations assembly = Infrastructure |
| **`GameStore.Services/` folder** | obj/bin artifacts remain | Delete folder entirely when convenient |
| **Duplicate `LibraryGameDto` / `LibraryItemDto` in Data** | Identical types | Consolidate to one DTO |
| **Unused `CreateOrderHandler`** | Dead code | Remove when no route planned |

---

## Unnecessary abstractions (future)

- Duplicate AutoMapper profile *names* across assemblies (resolved for Core; watch new copies).
- `ModuleDataDependencies` empty stub.
- `IUnitOfWork` wrapping single `SaveChanges` (fine for transactions later).
- Core `Features/*/Responses` DTOs overlapping `Data.Commons`.

---

## Future CQRS cleanup opportunities

- Collocate commands/queries with handlers; remove unused handlers (`CreateOrderHandler`).
- Return consistent `ApiResponse` from all controllers (some return raw `Ok` on errors).
- Use pipeline behaviors for validation/logging instead of controller checks.
- Standardize “get user id from claims” via filter or base controller.

---

## Future simplification opportunities

- Remove `GameStore.Services` orphan directory completely.
- Single UI project (`GameStore.Web`).
- Consolidate DTOs to `GameStore.Data.Commons` (or dedicated `GameStore.Contracts`).
- Register AutoMapper once with explicit profile list (avoid assembly scan surprises).

---

## Performance concerns

| Area | Note |
|------|------|
| Game list Web client | Hardcoded `pageSize=100` — OK for demo, not for large catalogs |
| `GetActiveByIdsAsync` | No `Include(Category)` — OK for buy flow |
| Seeder | New GUIDs per seed run can invalidate client-held IDs after DB reset |
| N+1 | Repositories generally use `Include`; keep auditing new queries |

---

## Recommended next refactor steps (priority order)

1. **Run full manual test matrix** (register, login, profile, avatar, wishlist, library, buy, orders, browse).
2. **Consolidate DTOs** — Web uses `Data.Commons` types or shared JSON source generator.
3. **Add integration tests** for API routes + `ApiResponse` envelope.
4. **Deprecate Gamap MVC views** if only Web is used.
5. **Thin Service layer** only after tests exist — move real rules out of handlers or into domain services.
6. **Optional:** API avatar endpoint if avatars must work when Web and Api are on different hosts.

---

## Build verification

Run locally:

```powershell
dotnet build "C:\Users\asser.ahmed\source\repos\Gamap\Gamap.sln"
dotnet run --project "C:\Users\asser.ahmed\source\repos\Gamap\Gamap\GameStore.Api.csproj"
dotnet run --project "C:\Users\asser.ahmed\source\repos\Gamap\GameStore.Web\GameStore.Web.csproj"
```

Ensure API HTTPS URL matches `GameStore.Web/appsettings.json` → `Api:BaseUrl` (`https://localhost:7271/`).

---

## Feature verification checklist

| Feature | API route | Web client | Notes |
|---------|-----------|------------|-------|
| Register | `POST api/users/register` | AuthController | OK |
| Login | `POST api/users/login` | AuthController + session JWT | 401 on bad credentials |
| Profile GET | `GET api/users/profile/{id}` | ProfileController | OK |
| Profile PUT | `PUT api/users/profile/{id}` | ProfileController | Partial update supported |
| Avatar | Web upload → PUT profile | `wwwroot/avatars` | Served from Web host |
| Wishlist | `GET/POST/DELETE api/wishlist` | GamesController | JWT required |
| Library | `GET api/library` | LibraryController | JWT required |
| Buy | `POST api/order/buy` | GamesController.Buy | JWT required |
| Order history | `GET api/order/history` | OrdersController | `OrderItems` aligned |
| Games | `GET api/games` | page=1&pageSize=100 | Search params available on API |
