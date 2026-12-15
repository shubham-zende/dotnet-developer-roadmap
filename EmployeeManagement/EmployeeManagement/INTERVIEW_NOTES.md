# Interview Notes – Employee Management Assessment

How to explain every part of this project in the technical discussion.
Answers are kept in simple, honest language. Speak about **what you did, why, and what you would improve**.

> Tip: open the file mentioned in each answer while practising. Interviewers often say "show me where".

---

## 0. The 30-second overview (say this first)

"It's an ASP.NET Core MVC app on .NET 9 with SQL Server and EF Core Code First.
I split it into three layers: **controllers** only handle HTTP, **services** hold business rules, and **repositories** do the EF Core queries.
Forms use **ViewModels**, never entities directly.
Location is a Pincode → City → State → Country cascade from master tables, using AJAX.
Experiences are a one-to-many table, edited with dynamic rows on the same form.
Photos are validated (size, extension, file signature) and stored outside wwwroot.
The listing has server-side search, filter and pagination.
Notifications use the **Strategy pattern**: each channel (Email, In-App) implements one interface, and a notification service loops over all registered channels and saves a status for each."

---

## 1. "Why did you choose this notification design pattern?"

**Pattern:** Strategy pattern (with Dependency Injection).
**Files:** `Notifications/INotificationChannel.cs`, `EmailNotificationChannel.cs`, `InAppNotificationChannel.cs`, `NotificationService.cs`, `Program.cs`

**Answer:**
"Email and In-App do the same job – deliver a message – but in different ways. So I made one interface, `INotificationChannel`, with a `SendAsync` method, and one class per channel. That's the Strategy pattern: interchangeable behaviours behind one interface.

All channels are registered in DI against the same interface. ASP.NET Core can inject them all as `IEnumerable<INotificationChannel>`, so `NotificationService` just loops over them. It doesn't know if it's sending an email or saving an in-app message."

**Why not just call email code directly inside EmployeeService?**
"Then EmployeeService would need to change every time we add a channel. It would also mix employee logic with SMTP code. With the interface, EmployeeService only calls `NotifyAsync(...)` and doesn't care about channels."

**Is it the Observer pattern?**
"It's similar in idea – one event, many receivers. But the receivers here are interchangeable delivery strategies picked through DI, not objects subscribing to events at runtime, so I'd call it Strategy. If we needed other parts of the app to react to employee events, e.g. an audit log, I'd consider domain events / Observer."

**SOLID principles you can mention:**
- **Open/Closed:** add a channel without modifying existing classes.
- **Single Responsibility:** each channel only knows how to deliver; NotificationService only coordinates and records status.
- **Dependency Inversion:** NotificationService depends on the interface, not concrete classes.

---

## 2. "How would you add a new notification channel, e.g. SMS?"

**Answer:** two steps, no existing class changes:

```csharp
// 1. New class
public class SmsNotificationChannel : INotificationChannel
{
    public string Name => "Sms";
    public async Task SendAsync(Notification notification)
    {
        // call the SMS provider's API here; throw if it fails
    }
}

// 2. One line in Program.cs
builder.Services.AddScoped<INotificationChannel, SmsNotificationChannel>();
```

"NotificationService automatically gets it in the `IEnumerable`, creates an 'Sms' row with Pending/Sent/Failed status, and the Notifications page shows it. Retry also works because it finds the channel by `Name`."

---

## 3. "How do you make sure a notification failure doesn't undo the employee save?"

**Files:** `Services/EmployeeService.cs` (CreateAsync / UpdateAsync / DeleteAsync), `Notifications/NotificationService.cs`

**Answer:**
1. **Order:** EmployeeService calls `SaveChangesAsync()` first. Only after it succeeds does it call `NotifyAsync`. The employee is already committed in SQL Server.
2. **NotifyAsync never throws:** each channel is inside its own `try/catch`. If SMTP fails, the row is set to **Failed** with the error message and the loop continues to the next channel.
3. **Status tracking:** every notification row goes Pending → Sent or Failed, with `Attempts` and `LastError`.
4. **Retry:** the Notifications page shows a Retry button for Failed rows (`NotificationService.RetryAsync`).

**Demo:** set `EmailSettings:UsePickupDirectory=false` and a wrong `Host` → add an employee → the employee is saved, Email shows Failed, In-App shows Sent → fix the setting → Retry → Sent.

**Possible follow-up – "what would you improve?"**
"Right now notifications are sent during the same request, so a slow SMTP server makes the user wait. In a bigger system I'd save the Pending rows and let a `BackgroundService` (or Hangfire) send them and retry automatically. That's like the outbox pattern."

**Why is there no foreign key from Notification to Employee?**
"Because we also notify when an employee is *deleted*. With a foreign key, we'd have to delete or null the notification history. I store `EmployeeId` and `EmployeeName` as plain values instead."

---

## 4. "How did you manage the Employee and Experience relationship?"

**Files:** `Models/Entities/EmployeeExperience.cs`, `Data/Configurations/EmployeeConfiguration.cs`, `Services/EmployeeService.cs` (`SyncExperiences`), `wwwroot/js/employee-form.js`, `Views/Employee/_ExperienceRow.cshtml`

**Database:** one-to-many. `EmployeeExperiences.EmployeeId` is a foreign key to `Employees.Id` with **cascade delete**: deleting an employee deletes their experiences. There's also a **check constraint** `EndDate >= StartDate` as a last safety net.

**Form (how the list binds):**
- Each row's fields are named `Experiences[0].CompanyName`, `Experiences[1].CompanyName`, ... MVC model binding turns these into `List<ExperienceViewModel>`.
- **Add:** a hidden `<template>` contains one row with the placeholder `__index__`. JavaScript copies it and replaces `__index__` with the next number.
- **Remove:** JS removes the row and **renumbers** the rest to 0, 1, 2... because MVC stops binding at the first missing index.
- After add/remove I call `$.validator.unobtrusive.parse` so the new fields get client-side validation.

**Saving on Create:** experiences are added to `employee.Experiences` and saved with **one** `SaveChangesAsync`. EF wraps that in one transaction, so the employee and all experiences are saved together or not at all.

**Saving on Edit (`SyncExperiences`):**
- Each row has a hidden `Id` (0 = new row).
- Existing rows not posted any more → removed from the collection, and EF deletes them.
- Posted rows with `Id > 0` → updated.
- Posted rows with `Id = 0` → added.
- An `Id` that doesn't belong to this employee is ignored (security: you can't edit someone else's experience).

**Date validation (3 levels):**
1. Browser: custom jQuery validation rules (`endAfterStart`, `notFuture`).
2. Server: `ExperienceViewModel` implements `IValidatableObject` (End ≥ Start, no future dates).
3. Database: check constraint.

---

## 5. "How did you implement server-side pagination?"

**Files:** `Repositories/EmployeeRepository.cs` (`GetPagedAsync`), `Services/EmployeeService.cs` (`GetListAsync`), `Views/Employee/Index.cshtml`

**Answer:**
"I build an `IQueryable` step by step: optional `Where(e => e.Name.Contains(search))`, then optional `Where(DepartmentId == ...)`. Nothing runs in SQL yet.
Then two queries:
1. `CountAsync()` with the same filters → total records, used for total pages.
2. `Skip((page - 1) * pageSize).Take(pageSize)` → EF generates `OFFSET ... FETCH NEXT ...`, so SQL Server returns **only the rows of the current page**, not the whole table."

- **Partial match:** `Contains` becomes `LIKE '%text%'`.
- **Page sizes 10/20/50:** anything else from the query string falls back to 10. Page < 1 becomes 1. If the page is past the end (e.g. after deleting the last record on the last page), it goes to the last page.
- **Filters kept while paging:** the filter form uses **GET**, so filters are in the URL. Every pager link uses `asp-all-route-data` with the current search, department and page size. Delete also posts a `returnUrl`, so you come back to the same page with the same filters.
- **Sorting** is newest first (`OrderByDescending(Id)`). Skip/Take always needs an `OrderBy`, otherwise the page contents are not guaranteed.
- **Index:** there is an index on `Employees.Name`. Note: a `LIKE '%x%'` (leading wildcard) can't fully use it; for big tables, full-text search would be better.

**Why not load all and page in C# / DataTables?**
"With 1 lakh employees that would load everything into memory on every request. Server-side paging keeps each request small."

---

## 6. "How did you handle photo upload validation and security?"

**Files:** `Services/PhotoValidator.cs`, `Services/PhotoService.cs`, `EmployeeController.Photo`, `wwwroot/js/employee-form.js`

**Validation (server – the one that matters):**
1. File not empty.
2. Size ≤ 2 MB.
3. Extension is `.jpg`, `.jpeg` or `.png`.
4. **File signature (magic bytes):** the first bytes must be the real JPG (`FF D8 FF`) or PNG (`89 50 4E 47 ...`) header. This stops someone renaming `virus.exe` to `photo.jpg`. The extension and Content-Type are sent by the browser and can be faked.

**Client side (just for user experience):** `accept=".jpg,.jpeg,.png"`, a JS size/extension check, and a preview with `URL.createObjectURL`.

**Storage security:**
- Stored in `App_Data/EmployeePhotos`, **outside wwwroot**, so nobody can open files by guessing a URL. Photos are served only through `/Employee/Photo/{id}`.
- **New GUID file name.** The user's file name is never used, so there are no overwrites, no `../../` path tricks and no strange characters.
- Database stores only the file name, not a full path.
- `Path.GetFileName` is used when building paths, as an extra guard against path traversal.

**Replace photo:** save the new file → update the DB → **only then** delete the old file. If the DB save fails, the new file is deleted, so no orphan files are left.

**Improvement ideas:** resize/re-encode images (e.g. ImageSharp) to strip metadata and reduce size; store in Azure Blob Storage / S3 for multiple servers; virus scanning.

---

## 7. "How did you structure the MVC application?"

```
Browser → Controller → Service → Repository → EF Core (AppDbContext) → SQL Server
```

| Layer | Responsibility | Example |
|---|---|---|
| **Controller** | HTTP only: read input, check `ModelState`, call service, return View/Redirect | `EmployeeController` |
| **ViewModel** | Data the form/page needs + DataAnnotations validation | `EmployeeFormViewModel` |
| **Service** | Business rules: unique email, city belongs to pincode, photo rules, experience sync, notifications | `EmployeeService` |
| **Repository** | EF Core queries only | `EmployeeRepository.GetPagedAsync` |
| **Entities + Fluent API** | Table structure, keys, indexes, relationships | `Data/Configurations/*` |

**Why ViewModels instead of entities in views?**
- **Over-posting protection:** a user can't post `CreatedAt` or `PhotoFileName`.
- A form needs things the table doesn't have (dropdown lists, the uploaded `IFormFile`, State/Country text).
- Validation messages belong to the form, not the table.

**Why a service layer?** "Controllers stay thin and readable. Rules are in one place and can be unit tested without HTTP."

**Why repositories when DbContext is already a repository/unit of work?**
"Honestly, DbContext could be used directly in a small app. I used repositories so all EF queries are in one place and the service only talks to interfaces. That made the service easy to test. I didn't create a generic repository because each entity needs different queries."

**Dependency Injection lifetimes:** everything is `AddScoped` – one instance per HTTP request, the same lifetime as `AppDbContext`. A singleton must not depend on a scoped DbContext.

**Why Code First?** "The model is in C#, migrations are version-controlled, seed data goes in with `HasData`, and the submission accepts migrations. I also generated `Database.sql` from the migrations."

**Async:** all DB calls use `async/await` (`ToListAsync`, `SaveChangesAsync`...). The request thread is freed while waiting for SQL, so the server can handle more requests.

---

## 8. "How did you handle validation and database failures?"

**Validation layers:**
| Level | What | Where |
|---|---|---|
| Client | jQuery Unobtrusive Validation from DataAnnotations, `[Remote]` email check, custom date rules, pincode/photo JS checks | `_ValidationScriptsPartial`, `employee-form.js` |
| Server – attributes | `[Required]`, `[EmailAddress]`, `[StringLength]`, `[RegularExpression]` (6-digit pincode) | ViewModels |
| Server – object rules | `IValidatableObject` for date comparisons | `ExperienceViewModel` |
| Server – business rules | unique email, city belongs to pincode, photo checks | `EmployeeService.ValidateBusinessRulesAsync` |
| Database | unique index on Email, FKs, check constraint, max lengths | Fluent API configurations |

"Client validation is only for user experience – it can be bypassed with Postman, so the server always validates again."

**Unique email – three layers:**
1. `[Remote]` calls `IsEmailAvailable` while typing. `AdditionalFields = Id` means that on Edit your own email isn't flagged.
2. The service checks again before saving.
3. A unique index in SQL. If two people submit the same email at the same moment, both pass step 2, but SQL rejects the second one. I catch that `DbUpdateException` and show "already registered".

**ServiceResult:** services return `Success` or `Fail(field, message)`. The controller adds it to `ModelState` with `AddModelError(field, message)`, so the error appears next to the right field.

**Database failures:**
- `DbUpdateException` is caught in `EmployeeService.TrySaveAsync`. It's logged with `ILogger`, and the user sees a friendly message instead of a crash. Any photo already saved for that request is deleted.
- **Unexpected exceptions:** `UseExceptionHandler("/Home/Error")` in production shows a friendly page with a request id, and the exception is logged in `HomeController.Error`. In Development, the developer exception page shows the stack trace.
- `NotFound()` is returned for missing employees.

**Other security points to mention:**
- `[ValidateAntiForgeryToken]` on every POST (CSRF protection).
- Delete is **POST only** with a confirmation dialog. A GET link could be triggered by a crawler or an image tag.
- `Url.IsLocalUrl(returnUrl)` before redirecting (prevents open-redirect attacks).
- Razor encodes output automatically (XSS protection).
- EF Core uses parameterised queries (SQL injection protection).

---

## 9. Cascading location – likely questions

**Files:** `LocationController.ByPincode`, `LocationService`, `LookupRepository.GetCitiesByPincodeAsync`, `employee-form.js`

- **Data:** master tables `Country → State → City`, and a `Pincode` table mapping a code to a city. The same code can appear for several cities (unique index on `Code + CityId`), which covers "multiple cities for one pincode".
- **Flow:** the user types 6 digits → `$.getJSON('/Location/ByPincode?pincode=...')` → JSON list of `{cityId, cityName, stateName, countryName}` → fill the City dropdown. If there's only one city it is auto-selected, and State/Country fill from `data-` attributes on the option.
- **Clearing:** any change to the pincode immediately clears City, State and Country.
- **Invalid pincode:** a 6-digit check in both JS and the service. Unknown → empty list → "No location found".
- **Security:** the browser could post any `CityId`, so the service checks `IsCityInPincodeAsync` before saving.
- **State/Country never trusted from the form:** they are read-only and recalculated from the city on the server.
- **Why not an external API (e.g. India Post)?** "Master tables are fast, work offline and are reliable for a demo. The assignment allowed either. To switch, only `LocationService` would change – the controller, JS and form stay the same."

---

## 10. Unit tests (bonus)

**Project:** `EmployeeManagement.Tests` (xUnit, 19 tests). Uses the **EF Core InMemory** provider and small hand-written fake classes (no mocking library).

- `NotificationServiceTests` – all channels sent; **one failing channel is marked Failed and doesn't stop the others**; Retry works.
- `EmployeeServiceTests` – create with experiences, duplicate email, city not in pincode, edit/add/remove experiences, allowed page sizes.
- `PhotoValidatorTests` – valid PNG/JPG, wrong extension, too big, fake file renamed to .png.
- `ExperienceViewModelTests` – date rules and required fields.

"Because the service depends on interfaces, I can pass a fake notification service and a fake photo service. That's one of the benefits of DI."
**Limitation:** the InMemory provider doesn't enforce SQL constraints like the unique index, so the race-condition case is only checked against real SQL Server.

---

## 11. Quick-fire questions

| Question | Short answer |
|---|---|
| AddScoped vs AddTransient vs AddSingleton? | Scoped: one per request (DbContext, services). Transient: new every time it's injected. Singleton: one for the app's lifetime (must not use DbContext). |
| What does `AsNoTracking` do? | EF doesn't track the entities for changes – faster for read-only pages (list, details). Edit uses tracking so `SaveChanges` sees the changes. |
| `Include` vs lazy loading? | `Include` = eager loading in the same query. I avoided lazy loading to prevent N+1 queries in the listing. |
| What is N+1? | 1 query for the list + 1 query per row for related data. `Include` fixes it with a JOIN. |
| `IQueryable` vs `IEnumerable`? | IQueryable builds SQL (filter/paging run in the DB). IEnumerable works in memory after the data is loaded. |
| Why `[ValidateAntiForgeryToken]`? | Stops another site from submitting forms using the user's cookies (CSRF). |
| What is model binding? | MVC maps form fields / query string / route values to action parameters by name, e.g. `Experiences[0].CompanyName` → the list item. |
| `TempData` vs `ViewBag`? | TempData survives one redirect (used for the "added successfully" message). ViewBag only lives for the current view. |
| Why `HasData` for seed? | Seed data becomes part of the migration, so every environment gets the same master data. |
| Why `DeleteBehavior.Restrict` on Department/City? | You can't delete a department that still has employees – prevents losing data by accident. |
| What is a ViewComponent? | A reusable mini-controller + view. Used for the navbar notification bell because it needs data on every page. |
| Why IOptions<EmailSettings>? | Strongly-typed settings from appsettings.json. Can be overridden per environment or with environment variables. |
---

## 12. Things to be honest about (if asked "what would you improve?")

- Send notifications in the background with automatic retries (BackgroundService / Hangfire / a queue).
- Use MailKit or SendGrid instead of `SmtpClient`.
- Add authentication/authorization (who may delete employees?).
- Use an external pincode API, or the full India Post dataset.
- Image resizing/re-encoding, and cloud storage for photos.
- Optimistic concurrency (rowversion) so two people editing the same employee don't overwrite each other.
- Integration tests against a real SQL Server (e.g. Testcontainers).
- Full-text search for name search on very large tables.
