using VuqarDoctorBackend.Models.DTOs.Hospital;

namespace VuqarDoctorBackend.Services.HospitalServices;

public interface IHospitalService
{
    Task<List<GetHospitalResponse>> GetHospitalsAsync();
    Task<int> CreateHospitalAsync(CreateHospitalRequest request);
    Task<bool> UpdateHospitalAsync(int id, UpdateHospitalRequest request);
    Task<bool> DeleteHospitalAsync(int id);
}