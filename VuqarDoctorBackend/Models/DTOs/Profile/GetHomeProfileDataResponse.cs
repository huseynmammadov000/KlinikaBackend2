namespace VuqarDoctorBackend.Models.DTOs.Profile;

public class GetHomeProfileDataResponse
{
    public string ProfileImage { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public List<string> Hospitals { get; set; } = [];
}
