using VuqarDoctorBackend.Models.DTOs.Pagination;
using VuqarDoctorBackend.Models.DTOs.Treatment;

namespace VuqarDoctorBackend.Services.TreatmentServices;

public interface ITreatmentService
{
    Task<PaginatedListDto<GetTreatmentsResponse>> GetTreatmentsAsync(PaginationRequest paginationRequest);
    Task<GetTreatmentByIdResponse> GetTreatmentByIdAsync(int id);
    Task<bool> CreateTreatmentAsync(CreateTreatmentRequest request);
    Task<bool> UpdateTreatmentAsync(int id, UpdateTreatmentRequest request);
    Task<bool> DeleteTreatmentAsync(int id);
}
