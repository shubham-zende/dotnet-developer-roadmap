# Employee Management – Machine Test Checklist

**Stack:** ASP.NET Core MVC (.NET 9) · C# · SQL Server Express (`SHUBHAM_ZENDE\SQLEXPRESS`, DB `EmployeeManagementDb`) · EF Core 9 (Code First)
**Status legend:** `[ ]` not started · `[~]` partly done / needs rework · `[x]` done

**Current phase:** Phase 2 – Employee Registration (repository + service layer next)
**Last updated:** 2026-12-10 (Phase 1 done)

---

## Phase 0 – Project Setup (~30 min)
- [x] Create ASP.NET Core MVC project (+ solution)
- [x] Install NuGet: `Microsoft.EntityFrameworkCore.SqlServer`, `.Tools`, `.Design` (9.0.11)
- [x] Add connection string in `appsettings.json` (`DefaultConnection`)
- [x] Retarget to .NET 9 (no .NET 10 SDK on this PC)
- [x] `dotnet-ef` 9.0.11 as local tool (`.config/dotnet-tools.json`) – run `dotnet tool restore` on a new machine
- [~] Create folders: `Models/Entities`, `Models/Enums`, `ViewModels`, `Data` done; `Repositories`, `Services`, `Notifications` come in later phases
- [ ] Commit project to git (branch `feature/employee-management-test` created, nothing committed yet)
- [x] Remove template leftovers: `WeatherForecastController.cs`, `WeatherForecast.cs` (moved to `_old-practice-files/`)

## Phase 1 – Database & Entities (~60 min) · *Task 7*
- [x] Entities: `Country`, `State`, `City`, `Pincode`, `Department`
- [x] Entity `Employee` (replaces `NewEmployee`): `DepartmentId` FK, `Pincode`, `CityId` FK, `PhotoFileName`, `CreatedAt`, `UpdatedAt`
- [x] Entities: `EmployeeExperience`, `Notification` (+ `NotificationEventType`, `NotificationStatus` enums)
- [x] `AppDbContext` + Fluent API configurations in `Data/Configurations` (PKs, FKs, max lengths, Restrict deletes on masters)
- [x] Unique index on `Employee.Email` (`nvarchar(256)`)
- [x] Cascade delete Employee → Experiences; DB check constraint `EndDate >= StartDate`
- [x] Seed data (`Data/Seed/SeedData.cs`): 6 departments, India, 6 states, 13 cities, 15 pincodes (411033 and 500003 map to 2 cities each)
- [x] Clean `Initial` migration created & applied (old 6 migrations moved to `_old-practice-files/`)
- [x] Register DbContext in `Program.cs`
- [x] Controller + views adapted; Create / List / Details / Edit / Delete verified in browser

## Phase 2 – Employee Registration (~45 min) · *Task 1 – 15 marks*
- [x] `EmployeeFormViewModel` with DataAnnotations (entities never bound directly)
- [ ] `IEmployeeRepository` / `EmployeeRepository`
- [ ] `IEmployeeService` / `EmployeeService` (controller currently uses DbContext directly)
- [x] Department dropdown loaded from DB
- [~] Unique email: server-side check done (verified); `[Remote]` client-side check still to add
- [x] Meaningful validation messages (client + server via `_ValidationScriptsPartial`)
- [x] Create action saves to SQL Server (async, anti-forgery token)

## Phase 3 – Cascading Location (~45 min) · *Task 2 – 15 marks*
- [ ] `LocationService.GetByPincodeAsync`
- [ ] `LocationController` JSON endpoint (`/Location/ByPincode?code=`)
- [ ] JS: on pincode entry → fetch → fill City dropdown
- [ ] Multiple cities → user selects one
- [ ] State & Country auto-populate on city select
- [ ] Changing pincode clears City/State/Country
- [ ] Invalid / not-found pincode message
- [ ] Server-side check that selected City belongs to Pincode

## Phase 4 – Past Experience (~60 min) · *Task 3 – 15 marks*
- [ ] `ExperienceViewModel` in form VM as `List<>`
- [ ] JS: Add Experience row (indexed names `Experiences[i].X`)
- [ ] JS: Remove Experience row + re-index
- [ ] Date validation: End ≥ Start, no future start (`IValidatableObject`) + client-side
- [ ] Save experiences with employee
- [ ] Edit: sync list (update existing / add new / delete removed)

## Phase 5 – Photo Upload (~45 min) · *Task 4 – 10 marks*
- [ ] `IPhotoService` / `PhotoService`
- [ ] Allow only .jpg / .jpeg / .png
- [ ] Max 2 MB (server + client)
- [ ] Magic-byte (file signature) check on server
- [ ] Save with GUID filename outside `wwwroot`
- [ ] Serve via controller action (`/Employee/Photo/{id}`)
- [ ] JS preview before save (`FileReader`)
- [ ] Replace photo on edit (delete old file)
- [ ] Show photo on Details & Listing

## Phase 6 – Listing, Search & Pagination (~60 min) · *Task 5 – 15 marks*
- [ ] `EmployeeListViewModel` (items, page, pageSize, totalCount, filters)
- [~] Columns – Name, Email, Department, City, State done; Photo comes in Phase 5
- [ ] Partial name search (`Contains`)
- [ ] Department filter
- [ ] Combined search + filter
- [ ] Server-side pagination (`CountAsync` + `Skip/Take`)
- [ ] Page size options 10 / 20 / 50
- [ ] Total record count shown
- [ ] Filters preserved across pages (GET query string)
- [~] View / Edit / Delete actions – work (links fixed with `asp-action`), but:
  - Delete runs on GET with no confirmation → make it POST + anti-forgery + confirm

## Phase 7 – Notification System (~60 min) · *Task 6 – 20 marks*
- [x] `NotificationEventType` enum: Created / Updated / Deleted (+ `NotificationStatus`), `Notification` table ready
- [ ] `INotificationChannel` interface (Strategy)
- [ ] `EmailNotificationChannel`
- [ ] `InAppNotificationChannel`
- [ ] `INotificationService` / `NotificationService` (Observer – loops `IEnumerable<INotificationChannel>`)
- [ ] Register channels in DI
- [ ] Persist `Notification` rows: Pending → Sent / Failed (+ error, attempts)
- [ ] Per-channel try/catch – failure never rolls back employee save
- [ ] Trigger on Create / Update / Delete (after SaveChanges)
- [ ] In-app notifications page / bell count
- [ ] (Bonus) `BackgroundService` retry for Failed

## Phase 8 – Quality & Polish (~45 min) · *Task 7 – 10 marks*
- [ ] Thin controllers – logic in services
- [x] All DB calls async
- [~] Global exception handling – template `UseExceptionHandler` (non-dev only); add custom handling + friendly error view
- [ ] Handle `DbUpdateException` (e.g. duplicate email) gracefully
- [ ] Logging (`ILogger`)
- [x] Responsive Bootstrap UI (basic grid/cards in place)
- [x] Small UI fixes: Edit heading, invalid `type="text area"` (shared `_EmployeeForm` partial now)
- [ ] (Bonus) xUnit tests: EmployeeService, NotificationService, PhotoService validation

## Phase 9 – Submission (~15 min)
- [ ] Solution builds & runs clean
- [ ] Migrations included (optional: `dotnet ef migrations script` → `Database.sql`)
- [ ] README: setup steps, connection string, `Update-Database`, run
- [ ] README: notification design pattern explanation
- [ ] README: known gaps / incomplete items
- [x] Sample master data present (seeded via migration)

---

## Interview Prep (answer ready?)
- [ ] Why Strategy + Observer for notifications?
- [ ] How to add a new channel (SMS) – 1 class + 1 DI line
- [ ] Employee ↔ Experience relationship (1-to-many, cascade)
- [ ] How server-side pagination works
- [ ] Photo validation & security
- [ ] MVC structure / separation of concerns
- [ ] Validation & DB failure handling

---

## Notes / Decisions Log
- Code First chosen (migrations + seed data = submission deliverables)
- State/Country derived via City FK (not stored on Employee)
- 2026-12-10: Phase 1 done. Retargeted to .NET 9 (no .NET 10 SDK installed). Old practice code (NewEmployee, 6 migrations, WeatherForecast) moved to `_old-practice-files/` at solution root – delete when no longer needed.
- City dropdown on the form temporarily lists all cities; Phase 3 replaces it with the Pincode → City cascade.
