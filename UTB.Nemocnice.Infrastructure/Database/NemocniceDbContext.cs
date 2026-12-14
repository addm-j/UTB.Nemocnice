using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UTB.Nemocnice.Domain.Entities;
using UTB.Nemocnice.Infrastructure.Database.Seeding;
using UTB.Nemocnice.Infrastructure.Identity;

namespace UTB.Nemocnice.Infrastructure.Database
{
    public class NemocniceDbContext : IdentityDbContext<User, Role, int>
    {
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<MedicalRecord> MedicalRecords { get; set; }
        public DbSet<Vaccination> Vaccinations { get; set; }

        public NemocniceDbContext(DbContextOptions<NemocniceDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Doctor>()
                .HasOne(d => d.Department)
                .WithMany(dep => dep.Doctors)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Patient>()
                .HasOne<User>()
                .WithOne()
                .HasForeignKey<Patient>(p => p.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Doctor>()
                .HasOne<User>()
                .WithOne()
                .HasForeignKey<Doctor>(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            DepartmentInit departmentInit = new DepartmentInit();
            DoctorInit doctorInit = new DoctorInit();
            PatientInit patientInit = new PatientInit();

            modelBuilder.Entity<Department>().HasData(departmentInit.GetDepartments());
            modelBuilder.Entity<Doctor>().HasData(doctorInit.GetDoctors());
            modelBuilder.Entity<Patient>().HasData(patientInit.GetPatients());

            RoleInit roleInit = new RoleInit();
            UserInit userInit = new UserInit();
            UserRoleInit userRoleInit = new UserRoleInit();

            modelBuilder.Entity<Role>().HasData(roleInit.GetRoles());
            modelBuilder.Entity<User>().HasData(userInit.GetUsers());
            modelBuilder.Entity<IdentityUserRole<int>>().HasData(userRoleInit.GetUserRoles());
        }
    }
}