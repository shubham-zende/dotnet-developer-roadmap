# Employee Management – Machine Test Checklist

**Stack:** ASP.NET Core MVC (.NET 9) · C# · SQL Server Express (`SHUBHAM_ZENDE\SQLEXPRESS`, DB `EmployeeManagementDb`) · EF Core 9 (Code First)
**Status legend:** `[ ]` not started · `[~]` partly done / needs rework · `[x]` done

**Current phase:** All tasks implemented. Remaining: commit, final review, interview practice
**Last updated:** 2026-12-14

---

## Phase 0 – Project Setup
- [x] Create ASP.NET Core MVC project (+ solution)
- [x] NuGet: EF Core SqlServer / Tools / Design 9.0.11
- [x] Connection string `DefaultConnection`
- [x] Retarget to .NET 9 (no .NET 10 SDK on this PC)
- [x] `dotnet-ef` 9.0.11 as local tool (`.config/dotnet-tools.json`) – run `dotnet tool restore` on a new machine
- [x] Folders: `Models/Entities`, `Models/Enums`, `ViewModels`, `Data`, `Repositories`, `Services`, `Notifications`, `ViewComponents`
- [~] Commit to git – branch `feature/employee-management-test`; Phase 2–9 work not committed yet
- [x] Template leftovers removed (moved to `_old-practice-files/`)

## Phase 1 – Database & Entities · *Task 7*
- [x] Entities: `Country`, `State`, `City`, `Pincode`, `Department`, `Employee`, `EmployeeExperience`, `Notification`
- [x] `AppDbContext` + Fluent API configurations (PKs, FKs, max lengths, Restrict on masters)
- [x] Unique index on `Employee.Email`
- [x] Cascade delete Employee → Experiences; check constraint `EndDate >= StartDate`
- [x] Seed data: 6 departments, India, 6 states, 13 cities, 15 pincodes (411033 and 500003 map to 2 cities)
- [x] `Initial` migration applied; `Database.sql` generated

## Phase 2 – Employee Registration · *Task 1 – 15 marks*
- [x] `EmployeeFormViewModel` with DataAnnotations
- [x] `IEmployeeRepository` / `EmployeeRepository`
- [x] `IEmployeeService` / `EmployeeService` (controller has no DB code)
- [x] Department dropdown from DB
- [x] Unique email: `[Remote]` live check + service check + unique index (race condition handled)
- [x] Meaningful validation messages (client + server)
- [x] Save to SQL Server (async)

## Phase 3 – Cascading Location · *Task 2 – 15 marks*
- [x] `LocationService.GetCitiesByPincodeAsync` (+ `LookupRepository`)
- [x] `LocationController.ByPincode` JSON endpoint
- [x] JS: 6-digit pincode → AJAX → City dropdown
- [x] Multiple cities → user selects one (single city auto-selected)
- [x] State & Country auto-populate
- [x] Changing pincode clears City/State/Country
- [x] Invalid / not-found pincode message
- [x] Server-side check that selected City belongs to Pincode

## Phase 4 – Past Experience · *Task 3 – 15 marks*
- [x] `ExperienceViewModel` list on the form VM
- [x] JS Add row (from `<template>`), Remove row + re-index
- [x] Date validation: End ≥ Start, no future dates – client (jQuery rules) + server (`IValidatableObject`) + DB check
- [x] Saved with employee in one transaction
- [x] Edit: update existing / add new / delete removed (`SyncExperiences`)

## Phase 5 – Photo Upload · *Task 4 – 10 marks*
- [x] `IPhotoService` / `PhotoService` + `PhotoValidator`
- [x] Only .jpg / .jpeg / .png
- [x] Max 2 MB (server + client)
- [x] Magic-byte (file signature) check
- [x] GUID file name, stored outside `wwwroot` (`App_Data/EmployeePhotos`)
- [x] Served via `/Employee/Photo/{id}` (placeholder image when none)
- [x] JS preview before save
- [x] Replace photo on edit (old file deleted after DB update)
- [x] Photo on Details & Listing

## Phase 6 – Listing, Search & Pagination · *Task 5 – 15 marks*
- [x] `EmployeeListViewModel`
- [x] Columns: Photo, Name, Email, Department, City, State, Actions
- [x] Partial name search (`Contains` → `LIKE`)
- [x] Department filter, combined with search
- [x] Server-side pagination (`CountAsync` + `Skip/Take`)
- [x] Page sizes 10 / 20 / 50 (invalid values fall back to 10)
- [x] Total record count ("Showing 11–20 of 45 employees")
- [x] Filters preserved across pages and after delete (`returnUrl`)
- [x] View / Edit / Delete – Delete is POST + anti-forgery + confirm

## Phase 7 – Notification System · *Task 6 – 20 marks*
- [x] `NotificationEventType`: Created / Updated / Deleted
- [x] `INotificationChannel` (Strategy pattern)
- [x] `EmailNotificationChannel` (SMTP, or `.eml` pickup folder for demo)
- [x] `InAppNotificationChannel` (+ navbar bell `NotificationBellViewComponent`)
- [x] `NotificationService` loops `IEnumerable<INotificationChannel>`
- [x] Channels registered in DI (`Program.cs`) – SMS = 1 class + 1 line
- [x] Status per channel: Pending → Sent / Failed (+ error, attempts)
- [x] Per-channel try/catch – failure never rolls back the employee (tested with a broken SMTP host)
- [x] Triggered after SaveChanges on Create / Update / Delete
- [x] Notifications page: in-app list, mark all read, delivery log
- [x] Retry button for Failed (instead of a background retry job)

## Phase 8 – Quality & Polish · *Task 7 – 10 marks*
- [x] Thin controllers – logic in services
- [x] All DB calls async
- [x] Global exception handling (`UseExceptionHandler` + friendly error page + logging)
- [x] `DbUpdateException` handled (duplicate email → field error, other → friendly message)
- [x] Logging (`ILogger`) in services
- [x] Responsive Bootstrap UI
- [x] xUnit tests – 19 passing (`EmployeeManagement.Tests`)

## Phase 9 – Submission
- [x] Solution builds & runs clean; tests pass
- [x] Migrations + `Database.sql`
- [x] README: setup, connection string, `Update-Database`, run, sample pincodes
- [x] README: notification design pattern explanation
- [x] README: known limitations
- [x] Sample master data (seeded)
- [ ] Delete `_old-practice-files/` before submitting
- [ ] Final manual run-through on your machine

---

## Interview Prep (see INTERVIEW_NOTES.md)
- [ ] Why Strategy for notifications?
- [ ] How to add SMS – 1 class + 1 DI line
- [ ] Employee ↔ Experience (1-to-many, cascade, SyncExperiences, re-indexing)
- [ ] Server-side pagination (IQueryable, Count, Skip/Take, GET filters)
- [ ] Photo validation & security (magic bytes, outside wwwroot, GUID names)
- [ ] MVC structure (Controller → Service → Repository, ViewModels, DI lifetimes)
- [ ] Validation & DB failure handling (layers, ServiceResult, DbUpdateException, error page)

---

## Notes / Decisions Log
- Code First chosen (migrations + seed data = submission deliverables)
- State/Country derived via City FK (not stored on Employee)
- 2026-12-10: Phase 1 done; retargeted to .NET 9; old practice code moved to `_old-practice-files/`
- 2026-12-14: Phases 2–9 done. Location uses local master tables (no external API). Email demo mode writes `.eml` files to `App_Data/Emails`. `App_Data/` is git-ignored.
