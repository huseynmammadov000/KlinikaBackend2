using Microsoft.EntityFrameworkCore;
using VuqarDoctorBackend.Data;
using VuqarDoctorBackend.Models.DTOs.Expense;
using VuqarDoctorBackend.Models.Entities;
using VuqarDoctorBackend.Providers;

namespace VuqarDoctorBackend.Services.ExpenseServices;

public class ExpenseService(CRMDbContext context, IDoctorProvider doctorProvider) : IExpenseService
{
    private readonly CRMDbContext _context = context;
    private readonly IDoctorProvider _doctorProvider = doctorProvider;

    public async Task<List<GetExpensesResponse>> GetExpensesAsync()
    {
        var doctorId = _doctorProvider.GetDoctorId();
        return await _context.Expenses
            .Where(e => e.DoctorId == doctorId)
            .Select(e => new GetExpensesResponse
            {
                Id = e.Id,
                Name = e.Name,
                Price = e.Price,
                CreatedTime = e.CreatedTime.Date
            })
            .ToListAsync();
    }

    public async Task<int> CreateExpenseAsync(CreateExpenseRequest request)
    {
        try
        {
            var doctorId = _doctorProvider.GetDoctorId();
            var newExpense = new Expense
            {
                Name = request.Name,
                Price = request.Price,
                CreatedTime = request.CreatedTime ?? DateTime.Now,
                DoctorId = doctorId
            };
            _context.Expenses.Add(newExpense);
            await _context.SaveChangesAsync();
            return newExpense.Id;
        }
        catch (Exception)
        {
            return 0;
        }
    }

    public async Task<bool> UpdateExpenseAsync(int id, UpdateExpenseRequest request)
    {

        try
        {
            var doctorId = _doctorProvider.GetDoctorId();
            var existingExpense = await _context.Expenses
                .FirstOrDefaultAsync(e => e.Id == id && e.DoctorId == doctorId);

            if (existingExpense == null) return false;

            existingExpense.Name = request.Name;
            existingExpense.Price = request.Price;
            existingExpense.CreatedTime = request.CreatedTime;

            _context.Entry(existingExpense).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
    }

    public async Task<bool> DeleteExpenseAsync(int id)
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var expense = await _context.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.DoctorId == doctorId);
        if (expense == null) return false;

        _context.Expenses.Remove(expense);
        await _context.SaveChangesAsync();
        return true;
    }


}
