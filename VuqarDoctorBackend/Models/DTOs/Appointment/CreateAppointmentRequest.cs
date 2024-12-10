using VuqarDoctorBackend.Models.Enums;

namespace VuqarDoctorBackend.Models.DTOs.Appointment;

public class CreateAppointmentRequest
{
    public int PatientId { get; set; }
    public List<int> ServicesId { get; set; } = [];
    public int HospitalId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly Time { get; set; }
    public Appeal? Appeal { get; set; }
    public Payment? Payment { get; set; }
}
