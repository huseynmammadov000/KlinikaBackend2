using VuqarDoctorBackend.Models.DTOs.Pagination;
using VuqarDoctorBackend.Models.DTOs.Patient;
using VuqarDoctorBackend.Models.Entities;

namespace VuqarDoctorBackend.Services.PatientServices;

public interface IPatientService
{
    Task<PaginatedListDto<GetAllPatientsResponse>> GetPatientsAsync(PaginationRequest paginationRequest);
    Task<List<GetAllSearchPatientsResponse>> GetSearchPatientsAsync();
    Task<GetPatientByIdResponse> GetPatientByIdAsync(int id);
    Task<Patient> CreatePatientAsync(CreatePatientDto patientDto);
    Task<bool> UpdatePatientAsync(int id, UpdatePatientRequest request);
    Task<bool> DeletePatientAsync(int id);
}
