namespace VuqarDoctorBackend.Models.DTOs.Statistics;

public class HospitalAppointmentPriceDto
{
    public string HospitalName { get; set; } = string.Empty;
    public double? TotalPrice { get; set; }
    public double? TotalDoctorPrice { get; set; }
}
