# Employee Management – ASP.NET Core MVC

An Employee Management web application built for the ASP.NET Core MVC technical assessment.

**Tech stack:** ASP.NET Core MVC (.NET 9) · C# · SQL Server · Entity Framework Core 9 (Code First) · Razor Views · jQuery · Bootstrap 5

---

## 1. Features

| Task | What is implemented |
|---|---|
| **1. Registration** | Name, Email, Department (dropdown from DB), Pincode, City, State, Country. Server + client validation, unique email (instant check with `[Remote]` + server check + unique index). |
| **2. Cascading location** | Typing a 6-digit pincode calls `/Location/ByPincode` (AJAX). One city → auto-selected; several cities → user picks one. State & Country fill automatically. Changing the pincode clears the old location. Invalid/unknown pincode shows a message. Server re-checks that the city belongs to the pincode. |
| **3. Past experience** | Add / Remove experience rows on the same form (jQuery). Edit supports adding, editing and removing rows. Date rules: End ≥ Start, no future dates (client + server + DB check constraint). One-to-many table with cascade delete. |
| **4. Photo upload** | JPG/JPEG/PNG, max 2 MB, preview before saving, replace existing photo. Server checks size, extension **and file signature (magic bytes)**. Stored outside `wwwroot` with a GUID file name and served through a controller action. |
| **5. Listing** | Photo, Name, Email, Department, City, State, Actions. Partial name search + department filter (combined), server-side pagination (10/20/50), total count, filters kept while paging, View/Edit/Delete (delete is POST + confirmation). |
| **6. Notifications** | Email + In-App channels for Created / Updated / Deleted using the **Strategy pattern** + DI. Status saved per channel (Pending → Sent/Failed), failures never undo the employee save, Retry button for failed ones, unread bell in the navbar. |
| **7. Code quality** | Controller → Service → Repository layers, ViewModels, async EF Core, Fluent API configuration, global error page + logging. |

---

## 2. How to run

### Prerequisites
- .NET 9 SDK
- SQL Server (Express / LocalDB / full)
- Visual Studio 2022 (17.12+) or VS Code

### Steps
1. **Set the connection string** in `EmployeeManagement/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER\\SQLEXPRESS; Database=EmployeeManagementDb; Trusted_Connection=True; TrustServerCertificate=True;"
   }
   ```
   (For LocalDB: `Server=(localdb)\\MSSQLLocalDB; ...`)

2. **Create the database** (tables + sample master data) – choose one:
   - Visual Studio → *Package Manager Console* → `Update-Database`
   - Command line, from the solution folder:
     ```
     dotnet tool restore
     cd EmployeeManagement
     dotnet ef database update
     ```
   - Or run `Database.sql` in SQL Server Management Studio (create an empty `EmployeeManagementDb` first).

3. **Run** – press F5 in Visual Studio, or `dotnet run --project EmployeeManagement`, then open the URL shown (e.g. `http://localhost:5288`).

### Sample data to try
| Pincode | Result |
|---|---|
| `411033` | 2 cities: **Pimpri**, **Chinchwad** (Maharashtra) – user must choose |
| `500003` | 2 cities: **Hyderabad**, **Secunderabad** (Telangana) |
| `411001` | Pune · `400001` Mumbai · `560001` / `560066` Bengaluru · `110001` New Delhi · `380001` Ahmedabad · `600001` Chennai |
| `999999` | "No location found for this pincode." |

Departments: Human Resources, Information Technology, Finance, Sales, Marketing, Operations.

### Where files go
| What | Folder (inside `EmployeeManagement/`) | Configured in |
|---|---|---|
| Employee photos | `App_Data/EmployeePhotos` | `PhotoStorage:Folder` |
| Demo emails (`.eml`, open with Outlook) | `App_Data/Emails` | `EmailSettings:PickupDirectory` |

**Real SMTP:** set `EmailSettings:UsePickupDirectory` to `false` and fill `Host`, `Port`, `UserName`, `Password`.
**See a failure:** set `UsePickupDirectory=false` with a wrong `Host` → the employee is still saved, the Email notification shows **Failed** on the Notifications page, In-App shows **Sent**. Fix the setting and press **Retry**.

---

## 3. Project structure

```
EmployeeManagement/
├─ Controllers/        EmployeeController, LocationController (JSON), NotificationController, HomeController (error page)
├─ Services/           EmployeeService (business rules), LocationService, PhotoService, PhotoValidator, ServiceResult
├─ Repositories/       EmployeeRepository, LookupRepository, NotificationRepository (all EF Core queries)
├─ Notifications/      INotificationChannel, EmailNotificationChannel, InAppNotificationChannel, NotificationService, EmailSettings
├─ Data/               AppDbContext, Configurations/ (Fluent API per entity), Seed/SeedData.cs
├─ Models/Entities/    Employee, EmployeeExperience, Department, Country, State, City, Pincode, Notification
├─ Models/Enums/       NotificationEventType, NotificationStatus
├─ ViewModels/         EmployeeFormViewModel, ExperienceViewModel, EmployeeListViewModel, CityOptionViewModel
├─ ViewComponents/     NotificationBellViewComponent (unread count in navbar)
├─ Views/              Employee (Index, Create, Edit, Details, _EmployeeForm, _ExperienceRow), Notification, Shared
├─ wwwroot/js/         employee-form.js (pincode lookup, experience rows, photo preview)
└─ Migrations/         EF Core migrations
Database.sql               Same schema + seed data as the migrations, as a SQL script
```

**Request flow:** `Controller` (HTTP, ModelState, views) → `Service` (business rules) → `Repository` (EF Core) → SQL Server.

---

## 4. Database design

```
Country 1──* State 1──* City 1──* Pincode          (one pincode code can map to several cities)
Department 1──* Employee *──1 City
Employee 1──* EmployeeExperience                   (cascade delete)
Notification                                       (no FK, so history survives an employee delete)
```

- `Employees.Email` – **unique index**.
- `EmployeeExperiences` – check constraint `EndDate >= StartDate`.
- Master tables use `DeleteBehavior.Restrict` (a department/city in use cannot be deleted).
- State and Country are **not** stored on Employee – they come from City → State → Country (normalised).

---

## 5. Notification design pattern – Strategy

**Problem:** the same event (employee created/updated/deleted) must go out through several channels, and adding a new channel later should need minimal changes.

**Solution – Strategy pattern + Dependency Injection:**

```csharp
public interface INotificationChannel            // the "strategy"
{
    string Name { get; }
    Task SendAsync(Notification notification);
}

public class EmailNotificationChannel : INotificationChannel { ... }   // SMTP
public class InAppNotificationChannel : INotificationChannel { ... }   // row in DB + navbar bell
```

```csharp
// Program.cs – all channels registered against the same interface
builder.Services.AddScoped<INotificationChannel, EmailNotificationChannel>();
builder.Services.AddScoped<INotificationChannel, InAppNotificationChannel>();
builder.Services.AddScoped<INotificationService, NotificationService>();
```

`NotificationService` receives `IEnumerable<INotificationChannel>` and, for each channel:
1. saves a `Notification` row with status **Pending**,
2. calls `channel.SendAsync(...)`,
3. sets **Sent**, or **Failed** + error message if an exception was thrown.

Each channel has its own `try/catch`, so one failure does not stop the others, and `NotifyAsync` never throws.
`EmployeeService` calls it **only after** `SaveChangesAsync()` succeeded, so a notification failure can never roll back the employee.

**Why Strategy?** Each channel is a separate, interchangeable class behind one interface. `NotificationService` doesn't know how email or in-app works.
**Adding SMS:** create `SmsNotificationChannel : INotificationChannel` and add one `AddScoped` line in `Program.cs`. No existing class changes (Open/Closed Principle).

---

## 6. Known limitations / possible improvements

- Location data comes from local master tables with sample pincodes only (no external pincode API).
- If server-side validation fails after a photo was chosen, the browser cannot keep the selected file – the user has to choose it again (an on-screen hint explains this).
- Notifications are sent in the same request. For high volume, a background queue (e.g. `BackgroundService` / Hangfire) with automatic retries would be better.
- No login/authorization – not part of the assessment.
- `SmtpClient` is used because it is built in; for production, MailKit or a provider like SendGrid is recommended.
- Overlapping experience dates are allowed.
