using Microsoft.AspNetCore.Mvc;
using VuqarDoctorBackend.Models.DTOs.DoctorForm;
using VuqarDoctorBackend.Models.DTOs.Pagination;
using VuqarDoctorBackend.Models.Entities;

namespace VuqarDoctorBackend.Services.DoctorFormServices
{
    public interface IDoctorFormService
    {
        Task<(List<GetDoctorFormDto>, PaginationMeta)> GetAllForms([FromQuery] PaginationRequest paginationRequest);
        Task<GetDoctorFormDto?> GetFormById(int id);
        Task<GetDoctorFormDto> CreateForm([FromBody] CreateDoctorFormDto form);
        Task UpdateFormAsync(int id, [FromBody] DoctorForm updatedForm);
        Task DeleteForm(int id);
    }
}
