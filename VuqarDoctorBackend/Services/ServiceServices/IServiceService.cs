using VuqarDoctorBackend.Models.DTOs.Service;

namespace VuqarDoctorBackend.Services.ServiceServices;

public interface IServiceService
{
    Task<List<GetServicesResponse>> GetServicesAsync();
    Task<int> CreateServiceAsync(CreateServiceRequest request);
    Task<bool> UpdateServiceAsync(int id, UpdateServiceRequest request);
    Task<bool> DeleteServiceAsync(int id);
}
