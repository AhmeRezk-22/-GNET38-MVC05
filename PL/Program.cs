using BLL.Mappings;
using BLL.Services.Implementations;
using BLL.Services.Interfaces;
using DAL.Data;
using DAL.Entities;
using DAL.Repositories.Implementations;
using DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// ── Database ──────────────────────────────────────────────────────────────────
builder.Services.AddDbContext<GymDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Identity ──────────────────────────────────────────────────────────────────
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit           = true;
    options.Password.RequiredLength         = 8;
    options.Password.RequireUppercase       = true;
    options.Password.RequireNonAlphanumeric = false;
})
.AddEntityFrameworkStores<GymDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath        = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// ── AutoMapper ────────────────────────────────────────────────────────────────
builder.Services.AddAutoMapper(typeof(MappingProfile));

// ── DAL ───────────────────────────────────────────────────────────────────────
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ── BLL ───────────────────────────────────────────────────────────────────────
builder.Services.AddScoped<IPlanService,       PlanService>();
builder.Services.AddScoped<IMemberService,     MemberService>();
builder.Services.AddScoped<ITrainerService,    TrainerService>();
builder.Services.AddScoped<ISessionService,    SessionService>();
builder.Services.AddScoped<IMembershipService, MembershipService>();
builder.Services.AddScoped<IBookingService,    BookingService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// ── Seed Admin User ───────────────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var services    = scope.ServiceProvider;
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var db          = services.GetRequiredService<GymDbContext>();

    // Seed Admin role + user
    if (!await roleManager.RoleExistsAsync("Admin"))
        await roleManager.CreateAsync(new IdentityRole("Admin"));

    if (await userManager.FindByEmailAsync("admin@gym.com") is null)
    {
        var admin = new ApplicationUser
        {
            FirstName = "Admin",
            LastName  = "User",
            UserName  = "admin@gym.com",
            Email     = "admin@gym.com"
        };
        await userManager.CreateAsync(admin, "Admin@1234");
        await userManager.AddToRoleAsync(admin, "Admin");
    }

    // ── Seed Plans from plans.json ────────────────────────────────────────────
    if (!db.Plans.Any())
    {
        var jsonPath = Path.Combine(app.Environment.WebRootPath, "plans.json");
        if (File.Exists(jsonPath))
        {
            var json  = await File.ReadAllTextAsync(jsonPath);
            var plans = JsonSerializer.Deserialize<List<Plan>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (plans is not null)
            {
                await db.Plans.AddRangeAsync(plans);
                await db.SaveChangesAsync();
            }
        }
    }
}

// ── Middleware ────────────────────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
