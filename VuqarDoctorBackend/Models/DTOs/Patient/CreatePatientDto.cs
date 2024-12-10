using VuqarDoctorBackend.Models.Enums;

namespace VuqarDoctorBackend.Models.DTOs.Patient;


public class CreatePatientDto
{
    public string FullName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public int HospitalId { get; set; }
    public DateTime? Birthday { get; set; }
    public Gender Gender { get; set; }
    public string? Insurance { get; set; }
    public string? DoctorReferral { get; set; }
}

