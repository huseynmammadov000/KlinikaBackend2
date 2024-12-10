using VuqarDoctorBackend.Models.DTOs.Appointment;
using VuqarDoctorBackend.Models.DTOs.Treatment;

namespace VuqarDoctorBackend.Models.DTOs.Patient;

public class GetPatientByIdResponse
{
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Insurance { get; set; } = string.Empty;
    public string DoctorReferral { get; set; } = string.Empty;
    public int HospitalId { get; set; }
    public string HospitalName { get; set; } = string.Empty;
    public List<AppointmentDto> Appointments { get; set; } = [];
    public List<TreatmentDto> Treatments { get; set; } = [];
    public int DoctorFormId { get; set; }
    public string DoctorId { get; set; } = string.Empty;
}
