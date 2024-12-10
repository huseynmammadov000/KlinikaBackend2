namespace VuqarDoctorBackend.Models.DTOs.Statistics;

public class ChangeStatisticsPasswordRequest
{
    public string CurrentPassword { get; set; } = null!;
    public string NewPassword { get; set; } = null!;
}
