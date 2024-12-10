using VuqarDoctorBackend.Models.Enums;

namespace VuqarDoctorBackend.Models.Entities;

public class Patient : BaseEntity
{
    public string FullName { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public DateTime? BirthDate { get; set; }
    public Gender Gender { get; set; }
    public string? Insurance { get; set; }
    public string? DoctorReferral { get; set; }
    public string DoctorId { get; set; } = null!;
    public virtual Doctor Doctor { get; set; } = null!;
    public int HospitalId { get; set; }
    public int? DoctorFormId { get; set; }
    public virtual Hospital Hospital { get; set; } = null!;
    public virtual DoctorForm? DoctorForm { get; set; }
    public List<Appointment>? Appointments { get; set; }
    public List<Treatment>? Treatments { get; set; }
}