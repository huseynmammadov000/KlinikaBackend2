namespace VuqarDoctorBackend.Models.DTOs.Treatment;

public class TreatmentDto
{
    public int Id { get; set; }
    public List<string> ServicesName { get; set; } = [];
    public DateTime? Date { get; set; }
}
