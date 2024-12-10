using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VuqarDoctorBackend.Data;
using VuqarDoctorBackend.Models.DTOs.Profile;
using VuqarDoctorBackend.Models.Entities;
using VuqarDoctorBackend.Providers;

namespace VuqarDoctorBackend.Services.ProfileServices;

public class ProfileService(UserManager<Doctor> userManager, IDoctorProvider doctorProvider, CRMDbContext context) : IProfileService
{
    private readonly UserManager<Doctor> _userManager = userManager;
    private readonly IDoctorProvider _doctorProvider = doctorProvider;
    private readonly CRMDbContext _context = context;

    public async Task<bool> ChangePasswordAsync(ChangePasswordRequest request)
    {
        var doctorId = _doctorProvider.GetDoctorId();

        var doctor = await _userManager.FindByIdAsync(doctorId);
        if (doctor is null) { throw new Exception("Doctor not found"); }
        var result = await _userManager.ChangePasswordAsync(doctor, request.CurrentPassword!, request.NewPassword!);

        return result.Succeeded;
    }


    public async Task<GetHomeProfileDataResponse> GetHomeProfileDataAsync()
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var doctor = await _context.Users.Include(d => d.Hospitals).FirstOrDefaultAsync(d => d.Id == doctorId)
             ?? throw new Exception("Doctor not found");

        var hospitals = new List<string>();
        foreach (var hospital in doctor.Hospitals!) hospitals.Add(hospital.Name);


        var data = new GetHomeProfileDataResponse
        {
            FullName = $"{doctor.Name} {doctor.Surname}",
            Specialization = doctor.Specialization!,
            ProfileImage = doctor.ProfileImageUrl!,
            Hospitals = hospitals
        };

        return data;
    }

    public async Task<GetProfileDataResponse> GetProfileDataAsync()
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var doctor = await _userManager.FindByIdAsync(doctorId);
        return doctor == null
            ? throw new Exception("Doctor not found")
            : new GetProfileDataResponse
            {
                FullName = $"{doctor.Name} {doctor.Surname}",
                Specialization = doctor.Specialization!,
                Email = doctor.Email!,
                Phone = doctor.PhoneNumber!,
                WorkPhone = doctor.WorkPhone!,
                ProfileImageUrl = doctor.ProfileImageUrl!,
                AppointmentDuration = doctor.AppointmentDuration
            };
    }

    public async Task<bool> UpdateProfileDataAsync(UpdateProfileRequest request)
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var doctor = await _userManager.FindByIdAsync(doctorId);
        if (doctor == null) throw new Exception("Doctor not found");

        if (!string.IsNullOrWhiteSpace(request.Email)) doctor.Email = request.Email;
        if (!string.IsNullOrWhiteSpace(request.WorkPhone)) doctor.WorkPhone = request.WorkPhone;
        if (!string.IsNullOrWhiteSpace(request.Specialization)) doctor.Specialization = request.Specialization;

        if (!string.IsNullOrWhiteSpace(request.ProfilePictureImageUrl))
        {
            if (!string.IsNullOrWhiteSpace(doctor.ProfileImageUrl) && doctor.ProfileImageUrl != request.ProfilePictureImageUrl)
            {
                // Remove the old profile image file
                var oldProfileImageUrl = doctor.ProfileImageUrl;
                var uri = new Uri(oldProfileImageUrl);
                var fileName = Path.GetFileName(uri.LocalPath);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "uploads", fileName);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }

            doctor.ProfileImageUrl = request.ProfilePictureImageUrl;
        }

        var result = await _userManager.UpdateAsync(doctor);
        return result.Succeeded;
    }

}

