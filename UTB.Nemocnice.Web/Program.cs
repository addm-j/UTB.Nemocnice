using System.Data.Common;
using UTB.Nemocnice.Infrastructure.Database;
using UTB.Nemocnice.Domain.Interfaces.Repository;
using UTB.Nemocnice.Infrastructure.Repository;
using UTB.Nemocnice.Application.Abstraction;
using UTB.Nemocnice.Application.Implementation;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using UTB.Nemocnice.Web.Validations.Providers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("MySql");
var serverVersion = ServerVersion.AutoDetect(connectionString);

builder.Services.AddDbContext<NemocniceDbContext>(optionBuilder => optionBuilder.UseMySql(connectionString, serverVersion));

builder.Services.AddSingleton<ValidationAttributeAdapterProvider>();
builder.Services.AddSingleton<IValidationAttributeAdapterProvider, ClientValidationAttributeAdapterProvider>();

builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IPatientRepository, PatientRepository>();
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
builder.Services.AddScoped<IMedicalRecordRepository, MedicalRecordRepository>();
builder.Services.AddScoped<IVaccinationRepository, VaccinationRepository>();


builder.Services.AddScoped<UTB.Nemocnice.Application.Abstraction.IDepartmentAppService, UTB.Nemocnice.Application.Implementation.DepartmentAppService>();
builder.Services.AddScoped<UTB.Nemocnice.Application.Abstraction.IDoctorAppService, UTB.Nemocnice.Application.Implementation.DoctorAppService>();
builder.Services.AddScoped<UTB.Nemocnice.Application.Abstraction.IHomeService, UTB.Nemocnice.Application.Implementation.HomeService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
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
