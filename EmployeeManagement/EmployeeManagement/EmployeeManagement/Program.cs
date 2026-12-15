using EmployeeManagement.Data;
using EmployeeManagement.Notifications;
using EmployeeManagement.Repositories;
using EmployeeManagement.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- MVC + database
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// ---------- Repositories (data access)
// Scoped = one instance per HTTP request, same lifetime as AppDbContext.
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<ILookupRepository, LookupRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();

// ---------- Services (business logic)
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<ILocationService, LocationService>();
builder.Services.AddScoped<IPhotoService, PhotoService>();

// ---------- Notifications (Strategy pattern)
// Every channel is registered against the same interface. NotificationService receives
// IEnumerable<INotificationChannel> and sends through all of them.
// To add SMS: create SmsNotificationChannel : INotificationChannel and add ONE line here.
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddScoped<INotificationChannel, EmailNotificationChannel>();
builder.Services.AddScoped<INotificationChannel, InAppNotificationChannel>();
builder.Services.AddScoped<INotificationService, NotificationService>();

var app = builder.Build();

// ---------- HTTP pipeline
if (app.Environment.IsDevelopment())
{
    // Detailed error page with stack trace - only for developers.
    app.UseDeveloperExceptionPage();
}
else
{
    // Friendly error page for users; the exception is logged in HomeController.Error.
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Employee}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
