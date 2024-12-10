using VuqarDoctorBackend.Models.DTOs.Category;

namespace VuqarDoctorBackend.Services.CategoryServices;

public interface ICategoryService
{
    Task<List<GetCategoriesResponse>> GetCategoriesAsync();
    Task<int> CreateCategoryAsync(CreateCategoryRequest request);
    Task<bool> UpdateCategoryAsync(int id, UpdateCategoryRequest request);
    Task<bool> DeleteCategoryAsync(int id);
}
