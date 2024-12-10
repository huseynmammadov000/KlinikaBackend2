using Microsoft.AspNetCore.Mvc;
using VuqarDoctorBackend.Models.DTOs.Category;
using VuqarDoctorBackend.Services.CategoryServices;

namespace VuqarDoctorBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryController(ICategoryService categoryService) : ControllerBase
{
    private readonly ICategoryService _categoryService = categoryService;

    [HttpGet("get-categories")]
    public async Task<ActionResult<List<GetCategoriesResponse>>> GetCategories()
    {
        var categories = await _categoryService.GetCategoriesAsync();
        return Ok(categories);
    }

    [HttpPost("create-category")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest request)
    {
        var result = await _categoryService.CreateCategoryAsync(request);
        if (result == 0) return BadRequest();
        return Ok(new { id = result });
    }

    [HttpPut("update-category/{id}")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryRequest request)
    {

        var result = await _categoryService.UpdateCategoryAsync(id, request);
        if (!result) return NotFound();

        return Ok(result);
    }

    [HttpDelete("delete-category/{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var result = await _categoryService.DeleteCategoryAsync(id);

        if (!result) return NotFound();

        return Ok("Deleted");
    }
}
