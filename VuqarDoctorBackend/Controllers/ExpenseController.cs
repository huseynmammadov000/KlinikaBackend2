using Microsoft.AspNetCore.Mvc;
using VuqarDoctorBackend.Models.DTOs.Expense;
using VuqarDoctorBackend.Services.ExpenseServices;

namespace VuqarDoctorBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ExpenseController(IExpenseService expenseService) : ControllerBase
{
    private readonly IExpenseService _expenseService = expenseService;

    [HttpGet("get-expenses")]
    public async Task<ActionResult<List<GetExpensesResponse>>> GetExpenses()
    {
        var expenses = await _expenseService.GetExpensesAsync();
        return Ok(expenses);
    }

    [HttpPost("create-expense")]
    public async Task<IActionResult> CreateExpense([FromBody] CreateExpenseRequest request)
    {
        var result = await _expenseService.CreateExpenseAsync(request);
        if (result == 0) return BadRequest();
        return Ok(new { id = result });
    }

    [HttpPut("update-expense/{id}")]
    public async Task<IActionResult> UpdateExpense(int id, [FromBody] UpdateExpenseRequest request)
    {
        var result = await _expenseService.UpdateExpenseAsync(id, request);
        if (!result) return NotFound();

        return Ok(result);
    }

    [HttpDelete("delete-expense/{id}")]
    public async Task<IActionResult> DeleteExpense(int id)
    {
        var result = await _expenseService.DeleteExpenseAsync(id);
        if (!result) return NotFound();

        return Ok("Deleted");
    }
}
