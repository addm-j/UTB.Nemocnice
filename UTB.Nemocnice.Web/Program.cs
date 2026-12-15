using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.Implementation;
using UTB.Nemocnice.Domain.Entities.Interfaces.Managers;
using UTB.Nemocnice.Domain.Interfaces.Managers;
using UTB.Nemocnice.Domain.Interfaces.Repository;
using UTB.Nemocnice.Infrastructure.Database;
using UTB.Nemocnice.Infrastructure.Identity;
using UTB.Nemocnice.Infrastructure.Managers;
using UTB.Nemocnice.Infrastructure.Repository;
using UTB.Nemocnice.Web.Validations.Providers;
using UTB.Nemocnice.Domain.Storage;
using UTB.Nemocnice.Infrastructure.Storage;
using UTB.Nemocnice.Web.File.Providers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("MySql");
var serverVersion = ServerVersion.AutoDetect(connectionString);

builder.Services.AddDbContext<NemocniceDbContext>(optionBuilder => optionBuilder.UseMySql(connectionString, serverVersion));

builder.Services.AddIdentity<User, Role>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 4;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;

    options.User.RequireUniqueEmail = true;
    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
})
.AddEntityFrameworkStores<NemocniceDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.LoginPath = "/Security/Account/Login";
    options.LogoutPath = "/Security/Account/Logout";
    options.AccessDeniedPath = "/Security/Account/Login";
    options.SlidingExpiration = true;
});

builder.Services.AddControllersWithViews(options =>
{
    options.ModelBinderProviders.Insert(0, new FileModelBinderProvider());
});

builder.Services.AddSingleton<ValidationAttributeAdapterProvider>();
builder.Services.AddSingleton<IValidationAttributeAdapterProvider, ClientValidationAttributeAdapterProvider>();

builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IPatientRepository, PatientRepository>();
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
builder.Services.AddScoped<IMedicalRecordRepository, MedicalRecordRepository>();
builder.Services.AddScoped<IVaccinationRepository, VaccinationRepository>();
builder.Services.AddScoped<IAppointmentAppService, AppointmentAppService>();
builder.Services.AddScoped<IMedicalRecordAppService, MedicalRecordAppService>();
builder.Services.AddScoped<IVaccinationAppService, VaccinationAppService>();
builder.Services.AddScoped<IUserManager, UserIdentityManager>();
builder.Services.AddScoped<IUserAppService, UserAppService>();
builder.Services.AddScoped<IProfileAppService, ProfileAppService>();


builder.Services.AddScoped<UTB.Nemocnice.Application.Abstraction.IDepartmentAppService, UTB.Nemocnice.Application.Implementation.DepartmentAppService>();
builder.Services.AddScoped<UTB.Nemocnice.Application.Abstraction.IDoctorAppService, UTB.Nemocnice.Application.Implementation.DoctorAppService>();
builder.Services.AddScoped<UTB.Nemocnice.Application.Abstraction.IPatientAppService, UTB.Nemocnice.Application.Implementation.PatientAppService>();
builder.Services.AddScoped<UTB.Nemocnice.Application.Abstraction.IHomeService, UTB.Nemocnice.Application.Implementation.HomeService>();

builder.Services.AddScoped<IAccountManager, AccountIdentityManager>();
builder.Services.AddScoped<IAccountService, AccountService>();

builder.Services.AddScoped<IFileStorage>(serviceProvider =>
{
    var env = serviceProvider.GetService<IWebHostEnvironment>();
    string webRootPath = env?.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
    return new FileStorage(webRootPath);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/HandleStatusCode", "?code={0}");

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
