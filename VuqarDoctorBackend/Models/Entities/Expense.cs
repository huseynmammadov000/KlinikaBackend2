namespace VuqarDoctorBackend.Models.Entities;

public class Expense : BaseEntity
{
    public string Name { get; set; } = null!;
    public double Price { get; set; }
    public string DoctorId { get; set; } = null!;
    public virtual Doctor Doctor { get; set; } = null!;
}
