using VuqarDoctorBackend.Models.DTOs.Service;
using VuqarDoctorBackend.Models.Enums;

namespace VuqarDoctorBackend.Models.DTOs.Appointment;

public class GetAppointmentByIdResponse
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public List<GetServicesResponse> Services { get; set; } = [];
    public int? ReabitoloqId { get; set; }
    public int HospitalId { get; set; }
    public string HospitalName { get; set; } = null!;
    public double? Price { get; set; }
    public double? DoctorPrice { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly Time { get; set; }
    public Appeal? Appeal { get; set; }
    public Payment? Payment { get; set; }
    public string Status { get; set; } = string.Empty;
}
