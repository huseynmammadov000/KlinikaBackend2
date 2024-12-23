namespace VuqarDoctorBackend.Models.DTOs.Treatment;

public class GetTreatmentsResponse
{
    public int Id { get; set; }
    public string PatientName { get; set; } = null!;
    public DateTime? Date { get; set; }
	public string? Hour { get; set; }
	public string? Minute { get; set; }
	public List<string> ServiceNames { get; set; } = [];
    public List<string> DiagnoseNames { get; set; } = [];
}
