using ClinicManagement.Context;
using ClinicManagement.DbConfigurations;
using ClinicManagement.Models;
using ClinicManagement.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// In This area we include the services 
builder.Services.AddScoped<DbInitializer>();

// including services for database operations
builder.Services.AddScoped<AnimalServices>();
builder.Services.AddScoped<AppointmentServices>();
builder.Services.AddScoped<BreedServices>();
builder.Services.AddScoped<ClinicServices>();
builder.Services.AddScoped<ClinicServiceServices>();
builder.Services.AddScoped<ProfessionServices>();
builder.Services.AddScoped<RoleServices>();
builder.Services.AddScoped<ServiceServices>();
builder.Services.AddScoped<SpeciesServices>();
builder.Services.AddScoped<UserServices>();
builder.Services.AddScoped<VaccinationRecordServices>();
builder.Services.AddScoped<VeterinarianAvailabilityServices>();
builder.Services.AddScoped<VeterinarianServices>();

builder.Services.AddScoped<GeminiAssistantServices>();

// Settings the Mcp

// Gemini API configuration
var geminiApiKey = builder.Configuration["Gemini:ApiKey"];

if (string.IsNullOrWhiteSpace(geminiApiKey))
    throw new InvalidOperationException("Gemini API key bulunamadı.");

builder.Services.AddHttpClient("Gemini", client =>
{
    client.BaseAddress = new Uri(
        "https://generativelanguage.googleapis.com/"
    );

    client.DefaultRequestHeaders.Add(
        "x-goog-api-key",
        geminiApiKey
    );
});

builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();



// cookie and authorization
builder.Services
    .AddAuthentication(
        CookieAuthenticationDefaults.AuthenticationScheme
    )
    .AddCookie(options =>
    {
        options.Cookie.Name = "ClinicManagement.Auth";

        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;

        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";

        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
// including Mcp to App

// default değerleri program build edildikten sonra yapıyoruz.
using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider
        .GetRequiredService<DbInitializer>();

    await initializer.InitializeAsync();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication(); // Kimlik doğrulama
app.UseAuthorization();

app.MapMcp("/mcp");

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
