using Microsoft.EntityFrameworkCore;
using VuqarDoctorBackend.Data;
using VuqarDoctorBackend.Models.DTOs.Category;
using VuqarDoctorBackend.Models.Entities;
using VuqarDoctorBackend.Providers;

namespace VuqarDoctorBackend.Services.CategoryServices;

public class CategoryService(CRMDbContext context, IDoctorProvider doctorProvider) : ICategoryService
{
    private readonly CRMDbContext _context = context;
    private readonly IDoctorProvider _doctorProvider = doctorProvider;

    public async Task<List<GetCategoriesResponse>> GetCategoriesAsync()
    {
        var doctorId = _doctorProvider.GetDoctorId();
        return await _context.Categories
            .Where(c => c.DoctorId == doctorId)
            .Select(c => new GetCategoriesResponse { Id = c.Id, Name = c.Name })
            .ToListAsync();
    }

    public async Task<int> CreateCategoryAsync(CreateCategoryRequest request)
    {
        try
        {
            var doctorId = _doctorProvider.GetDoctorId();
            var newCategory = new Category
            {
                Name = request.Name,
                DoctorId = doctorId
            };
            _context.Categories.Add(newCategory);
            await _context.SaveChangesAsync();
            return newCategory.Id;

        }
        catch (Exception)
        {
            return 0;
        }
    }

    public async Task<bool> UpdateCategoryAsync(int id, UpdateCategoryRequest request)
    {
        var doctorId = _doctorProvider.GetDoctorId();

        var existingCategory = await _context.Categories
           .FirstOrDefaultAsync(c => c.Id == id && c.DoctorId == doctorId);

        if (existingCategory == null) return false;

        existingCategory.Name = request.Name;

        _context.Entry(existingCategory).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await CategoryExists(existingCategory.Id)) return false;

            else throw;

        }
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.DoctorId == doctorId);
        if (category == null) return false;


        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        return true;
    }

    private async Task<bool> CategoryExists(int id) => await _context.Categories.AnyAsync(e => e.Id == id);
}