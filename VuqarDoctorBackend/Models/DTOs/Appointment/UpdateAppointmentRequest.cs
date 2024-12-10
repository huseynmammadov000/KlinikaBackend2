using VuqarDoctorBackend.Models.Enums;

namespace VuqarDoctorBackend.Models.DTOs.Appointment;

public class UpdateAppointmentRequest
{
    public int PatientId { get; set; }
    public List<int> ServiceIds { get; set; } = [];
    public int ReabitoloqId { get; set; }
    public int HospitalId { get; set; }
    public double? Price { get; set; }
    public double? DoctorPrice { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly Time { get; set; }
    public Appeal Appeal { get; set; }
    public Payment Payment { get; set; }
    public string Status { get; set; } = null!;
}
