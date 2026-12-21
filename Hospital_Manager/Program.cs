
using Data_Hospital_Manager;
using Microsoft.EntityFrameworkCore;
using Business.Services;
using Business.Interfaces;
using Data_Hospital_Manager.Entities;
using Microsoft.AspNetCore.Identity;
using Data_Hospital_Manager.Configurations;
using Hospital_Manager.Core.Interfaces;
using Hospital_Manager.Core.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<HospitalDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<User, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<HospitalDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddScoped<IHospitalService, HospitalService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IAdminService, AdminService>();

var app = builder.Build();

// Apply migrations and seed Identity
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var context = services.GetRequiredService<HospitalDbContext>();

    // IMPORTANT: Create/update database tables first
    await context.Database.MigrateAsync();

    var roleManager = services
        .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

    var userManager = services
        .GetRequiredService<UserManager<User>>();

    // Seed roles
    await IdentitySeeder.SeedRolesAsync(roleManager);

    // Seed admin
    await IdentitySeeder.SeedAdminAsync(
        userManager,
        app.Configuration["Admin:Password"]!);
}

// Configure HTTP pipeline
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
    pattern: "{controller=Hospital}/{action=Index}/{id?}");

app.Run();
