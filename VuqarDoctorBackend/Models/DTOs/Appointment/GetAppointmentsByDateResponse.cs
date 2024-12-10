namespace VuqarDoctorBackend.Models.DTOs.Appointment;

public class GetAppointmentsByDateResponse
{
    public int Id { get; set; }
    public string PatientFullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Time { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
