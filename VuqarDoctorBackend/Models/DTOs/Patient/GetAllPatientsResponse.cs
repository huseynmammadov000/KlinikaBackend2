namespace VuqarDoctorBackend.Models.DTOs.Patient;

public class GetAllPatientsResponse
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Hospital { get; set; } = string.Empty;
}

