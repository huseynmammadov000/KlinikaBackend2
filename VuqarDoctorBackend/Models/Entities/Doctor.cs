using Microsoft.AspNetCore.Identity;

namespace VuqarDoctorBackend.Models.Entities;

public class Doctor : IdentityUser
{
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public string? WorkPhone { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? Specialization { get; set; }
    public string StatisticsPassword { get; set; } = string.Empty;
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }
    public TimeOnly? AppointmentDuration { get; set; }
    public string? OTP { get; set; }
    public virtual List<DoctorForm>? DoctorForms { get; set; }
    public virtual List<Patient> Patients { get; set; } = [];
    public virtual List<Hospital>? Hospitals { get; set; }
    public virtual List<Diagnose>? Diagnoses { get; set; }
    public virtual List<Reabitoloq>? Reabitoloqs { get; set; }
    public virtual List<Medicine>? Medicines { get; set; }
    public virtual List<Service>? Services { get; set; }
    public virtual List<Category>? Categories { get; set; }
    public virtual List<Expense>? Expenses { get; set; }
    public virtual List<TreatmentForm>? TreatmentForms { get; set; }
    public virtual List<TreatmentFormContent>? TreatmentFormContents { get; set; }
}
