namespace VuqarDoctorBackend.Models.Entities;

public class Document : BaseEntity
{
    public string? Url { get; set; }
    public string DoctorId { get; set; } = null!;
    public virtual Doctor Doctor { get; set; } = null!;
    public int TreatmentId { get; set; }
    public virtual Treatment Treatment { get; set; } = null!;
}
