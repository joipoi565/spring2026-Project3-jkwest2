using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using spring2026_Project3_jkwest2.Data;
using spring2026_Project3_jkwest2.Models;
using spring2026_Project3_jkwest2.Options;
using spring2026_Project3_jkwest2.Services;

var builder = WebApplication.CreateBuilder(args);

var azureSqlConnection = builder.Configuration.GetConnectionString("AzureSqlConnection");
var sqliteConnection = builder.Configuration.GetConnectionString("SqliteConnection") ?? "Data Source=movieactors.db";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (!string.IsNullOrWhiteSpace(azureSqlConnection))
    {
        options.UseSqlServer(azureSqlConnection);
    }
    else
    {
        options.UseSqlite(sqliteConnection);
    }
});

builder.Services
    .AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 6;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.Configure<AiFoundryOptions>(
    builder.Configuration.GetSection(AiFoundryOptions.SectionName));

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddScoped<IEntertainmentAiService, EntertainmentAiService>();
builder.Services.AddScoped<ISentimentService, VaderSentimentService>();

var app = builder.Build();

await DatabaseInitializer.InitializeAsync(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
