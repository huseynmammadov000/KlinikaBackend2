using VuqarDoctorBackend.Models.DTOs.Profile;

namespace VuqarDoctorBackend.Services.ProfileServices;

public interface IProfileService
{
    Task<GetHomeProfileDataResponse> GetHomeProfileDataAsync();
    Task<GetProfileDataResponse> GetProfileDataAsync();
    Task<bool> UpdateProfileDataAsync(UpdateProfileRequest request);
    Task<bool> ChangePasswordAsync(ChangePasswordRequest request);
}
