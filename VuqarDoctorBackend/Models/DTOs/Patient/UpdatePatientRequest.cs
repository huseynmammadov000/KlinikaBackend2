using VuqarDoctorBackend.Models.Enums;

namespace VuqarDoctorBackend.Models.DTOs.Patient;

public class UpdatePatientRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime? BirthDay { get; set; }
    public Gender? Gender { get; set; }
    public int HospitalId { get; set; }
    public string? Insurance { get; set; }
    public string? DoctorReferral { get; set; }
}
