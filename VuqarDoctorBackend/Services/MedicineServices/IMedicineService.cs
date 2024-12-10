using VuqarDoctorBackend.Models.DTOs.Medicine;

namespace VuqarDoctorBackend.Services.MedicineServices;
public interface IMedicineService
{
    Task<List<GetMedicinesResponse>> GetMedicinesAsync();
    Task<int> CreateMedicineAsync(CreateMedicineRequest request);
    Task<bool> UpdateMedicineAsync(int id, UpdateMedicineRequest request);
    Task<bool> DeleteMedicineAsync(int id);
}
