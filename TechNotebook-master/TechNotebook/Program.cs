using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TechNotebook.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("dbcs")));

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
})
    // used for password reset, email comformation
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.AccessDeniedPath = "/Post/AccessDenied";
    options.LoginPath = "/Auth/Login";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
});

var app = builder.Build();

// Seed Admin Role and User
await SeedRolesAndAdminAsync(app);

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
    pattern: "{controller=Post}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();

static async Task SeedRolesAndAdminAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    const string roleName = "Admin";
    const string adminEmail = "admin@gmail.com";
    const string adminPassword = "admin123"; // at least 6 chars

    // Create role
    if (!await roleManager.RoleExistsAsync(roleName))
    {
        var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));

        if (!roleResult.Succeeded)
        {
            foreach (var error in roleResult.Errors)
                Console.WriteLine($"Role Error: {error.Description}");

            return;
        }
    }

    // Create user
    var user = await userManager.FindByEmailAsync(adminEmail);

    if (user == null)
    {
        user = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var userResult = await userManager.CreateAsync(user, adminPassword);

        if (!userResult.Succeeded)
        {
            foreach (var error in userResult.Errors)
                Console.WriteLine($"User Error: {error.Description}");

            return;
        }
    }

    // Add role
    if (!await userManager.IsInRoleAsync(user, roleName))
    {
        var addRoleResult = await userManager.AddToRoleAsync(user, roleName);

        if (!addRoleResult.Succeeded)
        {
            foreach (var error in addRoleResult.Errors)
                Console.WriteLine($"Add Role Error: {error.Description}");
        }
    }
}