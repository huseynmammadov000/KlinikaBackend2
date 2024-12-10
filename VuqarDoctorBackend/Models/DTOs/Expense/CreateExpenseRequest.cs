namespace VuqarDoctorBackend.Models.DTOs.Expense;

public class CreateExpenseRequest
{
    public string Name { get; set; } = null!;
    public double Price { get; set; }
    public DateTime? CreatedTime { get; set; }
}
