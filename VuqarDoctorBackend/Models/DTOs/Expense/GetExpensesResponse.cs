namespace VuqarDoctorBackend.Models.DTOs.Expense;

public class GetExpensesResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public double Price { get; set; }
    public DateTime CreatedTime { get; set; }
}
