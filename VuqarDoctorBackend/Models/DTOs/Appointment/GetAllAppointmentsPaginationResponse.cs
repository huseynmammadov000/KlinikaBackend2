namespace VuqarDoctorBackend.Models.DTOs.Appointment;

public class GetAllAppointmentsPaginationResponse
{
    public int Id { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public List<string> ServiceNames { get; set; } = [];
    public string Date { get; set; } = string.Empty;
    public string Time { get; set; } = string.Empty;
    public string Hospital { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int Payment { get; set; }
}
