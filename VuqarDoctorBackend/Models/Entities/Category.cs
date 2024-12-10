namespace VuqarDoctorBackend.Models.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = null!;
    public string DoctorId { get; set; } = null!;
    public virtual Doctor Doctor { get; set; } = null!;
    public virtual List<Treatment>? Treatments { get; set; }
}
