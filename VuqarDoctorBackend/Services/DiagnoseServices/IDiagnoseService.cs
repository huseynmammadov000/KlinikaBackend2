using VuqarDoctorBackend.Models.DTOs.Diagnose;

namespace VuqarDoctorBackend.Services.DiagnoseServices;

public interface IDiagnoseService
{
    Task<List<GetDiagnosesResponse>> GetDiagnosesAsync();
    Task<int> CreateDiagnoseAsync(CreateDiagnoseRequest request);
    Task<bool> UpdateDiagnoseAsync(int id, UpdateDiagnoseRequest request);
    Task<bool> DeleteDiagnoseAsync(int id);
}
