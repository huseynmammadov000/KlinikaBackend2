namespace VuqarDoctorBackend.Services.ExpenseServices;
using VuqarDoctorBackend.Models.DTOs.Expense;

public interface IExpenseService
{
    Task<List<GetExpensesResponse>> GetExpensesAsync();
    Task<int> CreateExpenseAsync(CreateExpenseRequest request);
    Task<bool> UpdateExpenseAsync(int id, UpdateExpenseRequest request);
    Task<bool> DeleteExpenseAsync(int id);
}
