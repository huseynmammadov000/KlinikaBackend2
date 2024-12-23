using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VuqarDoctorBackend.Models.Entities;

namespace VuqarDoctorBackend.Data;

public class CRMDbContext(DbContextOptions options) : IdentityDbContext<Doctor>(options)
{
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<Diagnose> Diagnoses { get; set; }
    public DbSet<DoctorForm> DoctorForms { get; set; }
    public DbSet<DiagnoseTreatment> DiagnoseTreatments { get; set; }
    public DbSet<Document> Documents { get; set; }
    public DbSet<Expense> Expenses { get; set; }
    public DbSet<Hospital> Hospitals { get; set; }
    public DbSet<Medicine> Medicines { get; set; }
    public DbSet<MedicineTreatment> MedicineTreatments { get; set; }
    public DbSet<ReabitoloqTreatment> ReabitoloqTreatments { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Treatment> Treatments { get; set; }
    public DbSet<TreatmentForm> TreatmentForms { get; set; }
    public DbSet<TreatmentFormContent> TreatmentFormContents { get; set; }
    public DbSet<Reabitoloq> Reabitoloqs { get; set; }
    public DbSet<ServiceAppointment> ServiceAppointments { get; set; }
    public DbSet<ServiceTreatment> ServiceTreatments { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Doctor>().ToTable("Doctors");
        builder.Entity<IdentityRole>().ToTable("Roles");
        builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
        builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims");
        builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins");
        builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");
        builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens");

		builder.Entity<ReabitoloqTreatment>()
	.HasKey(rt => new { rt.ReabitoloqId, rt.TreatmentId }); 

		builder.Entity<Appointment>()
            .HasOne(a => a.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Appointment>()
            .HasOne(a => a.Reabitoloq)
            .WithMany(s => s.Appointments)
            .HasForeignKey(a => a.ReabitoloqId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Appointment>()
            .HasOne(a => a.Hospital)
            .WithMany(h => h.Appointments)
            .HasForeignKey(a => a.HospitalId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Diagnose>()
            .HasOne(d => d.Doctor)
            .WithMany(d => d.Diagnoses)
            .HasForeignKey(d => d.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Reabitoloq>()
            .HasOne(d => d.Doctor)
            .WithMany(d => d.Reabitoloqs)
            .HasForeignKey(d => d.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Category>()
                    .HasOne(c => c.Doctor)
                    .WithMany(d => d.Categories)
                    .HasForeignKey(d => d.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Treatment>(entity =>
        {
            entity.HasOne(t => t.Category)
                  .WithMany()
                  .HasForeignKey(t => t.CategoryId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(t => t.ReabitoloqTreatments)
                  .WithOne(rt => rt.Treatment)
                  .HasForeignKey(rt => rt.TreatmentId)
                  .OnDelete(DeleteBehavior.Cascade); 
        });

        builder.Entity<Treatment>()
                    .HasOne(t => t.Category)
                    .WithMany()
                    .HasForeignKey(t => t.CategoryId)
                    .OnDelete(DeleteBehavior.SetNull);


        builder.Entity<Expense>()
                    .HasOne(e => e.Doctor)
                    .WithMany(d => d.Expenses)
                    .HasForeignKey(d => d.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Medicine>()
            .HasOne(m => m.Doctor)
            .WithMany(d => d.Medicines)
            .HasForeignKey(m => m.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Patient>()
            .HasOne(p => p.Doctor)
            .WithMany(d => d.Patients)
            .HasForeignKey(p => p.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<DoctorForm>()
               .HasOne(df => df.Doctor)
               .WithMany(d => d.DoctorForms)
               .HasForeignKey(df => df.DoctorId)
               .OnDelete(DeleteBehavior.Restrict);


        builder.Entity<DoctorForm>()
            .HasOne(df => df.Patient)
            .WithOne(p => p.DoctorForm)
            .HasForeignKey<DoctorForm>(df => df.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Patient>()
            .HasOne(p => p.Doctor)
            .WithMany(d => d.Patients)
            .HasForeignKey(p => p.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.Entity<Patient>()
            .HasOne(p => p.Hospital)
            .WithMany(h => h.Patients)
            .HasForeignKey(p => p.HospitalId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Service>()
            .HasOne(s => s.Doctor)
            .WithMany(d => d.Services)
            .HasForeignKey(s => s.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Treatment>()
            .HasOne(t => t.Category)
            .WithMany(c => c.Treatments)
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);


        builder.Entity<Treatment>()
            .HasOne(t => t.Hospital)
            .WithMany(h => h.Treatments)
            .HasForeignKey(t => t.HospitalId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<TreatmentFormContent>()
            .HasOne(tfc => tfc.Treatment)
            .WithMany(t => t.TreatmentFormContents)
            .HasForeignKey(tfc => tfc.TreatmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<TreatmentFormContent>()
            .HasOne(tfc => tfc.TreatmentForm)
            .WithMany(tf => tf.TreatmentFormContent)
            .HasForeignKey(tfc => tfc.TreatmentFormId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<TreatmentForm>()
            .HasOne(tf => tf.Doctor)
            .WithMany(d => d.TreatmentForms)
            .HasForeignKey(tf => tf.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Document>()
            .HasOne(d => d.Treatment)
            .WithMany(t => t.Documents)
            .HasForeignKey(d => d.TreatmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<MedicineTreatment>()
            .HasKey(mt => new { mt.MedicineId, mt.TreatmentId });

        builder.Entity<MedicineTreatment>()
            .HasOne(mt => mt.Medicine)
            .WithMany(m => m.MedicineTreatments)
            .HasForeignKey(mt => mt.MedicineId);

        builder.Entity<ReabitoloqTreatment>()
            .HasOne(mt => mt.Treatment)
            .WithMany(t => t.ReabitoloqTreatments)
            .HasForeignKey(mt => mt.TreatmentId);

		builder.Entity<ReabitoloqTreatment>()
	.HasOne(rt => rt.Reabitoloq)
	.WithMany(r => r.ReabitoloqTreatments)
	.HasForeignKey(rt => rt.ReabitoloqId);

		builder.Entity<ReabitoloqTreatment>()
			.HasOne(rt => rt.Treatment)
			.WithMany(t => t.ReabitoloqTreatments)
			.HasForeignKey(rt => rt.TreatmentId);

		builder.Entity<DiagnoseTreatment>()
            .HasKey(dt => new { dt.DiagnoseId, dt.TreatmentId });

        builder.Entity<DiagnoseTreatment>()
            .HasOne(dt => dt.Diagnose)
            .WithMany(d => d.DiagnoseTreatments)
            .HasForeignKey(dt => dt.DiagnoseId);

        builder.Entity<DiagnoseTreatment>()
            .HasOne(dt => dt.Treatment)
            .WithMany(t => t.DiagnoseTreatments)
            .HasForeignKey(dt => dt.TreatmentId);

        builder.Entity<ServiceTreatment>()
            .HasKey(st => new { st.ServiceId, st.TreatmentId });

        builder.Entity<ServiceTreatment>()
            .HasOne(st => st.Service)
            .WithMany(d => d.ServiceTreatments)
            .HasForeignKey(st => st.ServiceId);

        builder.Entity<ServiceTreatment>()
            .HasOne(st => st.Treatment)
            .WithMany(t => t.ServiceTreatments)
            .HasForeignKey(st => st.TreatmentId);

        builder.Entity<ServiceAppointment>()
            .HasKey(sa => new { sa.ServiceId, sa.AppointmentId });

        builder.Entity<ServiceAppointment>()
            .HasOne(sa => sa.Service)
            .WithMany(a => a.ServiceAppointments)
            .HasForeignKey(sa => sa.ServiceId);

        builder.Entity<ServiceAppointment>()
            .HasOne(sa => sa.Appointment)
            .WithMany(a => a.ServiceAppointments)
            .HasForeignKey(sa => sa.AppointmentId);
    }
}
