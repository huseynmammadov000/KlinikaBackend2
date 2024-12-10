using VuqarDoctorBackend.Models.DTOs.Reabitoloq;

namespace VuqarDoctorBackend.Services.ReabitoloqServices;

public interface IReabitoloqService
{
    Task<List<GetReabitoloqsResponse>> GetReabitoloqsAsync();
    Task<int> CreateReabitoloqAsync(CreateReabitoloqRequest request);
    Task<bool> UpdateReabitoloqAsync(int id, UpdateReabitoloqRequest request);
    Task<bool> DeleteReabitoloqAsync(int id);
}
