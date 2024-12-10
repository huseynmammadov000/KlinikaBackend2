namespace VuqarDoctorBackend.Models.DTOs.Statistics;

public class AppointmentPriceDto
{
    public string PatientName { get; set; } = string.Empty;
    public double? Price { get; set; }
    public double? DoctorPrice { get; set; }
}
