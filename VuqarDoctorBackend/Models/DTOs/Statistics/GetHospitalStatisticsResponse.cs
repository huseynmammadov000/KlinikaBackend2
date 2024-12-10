namespace VuqarDoctorBackend.Models.DTOs.Statistics;

public class GetHospitalStatisticsResponse
{
    public string HospitalName { get; set; } = null!;
    public int TotalAppointments { get; set; }
    public int TotalTreatments { get; set; }
    public int TotalPatients { get; set; }
    public int SocialMedia { get; set; }
    public int DoctorReferral { get; set; }
    public int ClinicReferral { get; set; }
    public int Personal { get; set; }
    public double? TotalPrice { get; set; }
}
