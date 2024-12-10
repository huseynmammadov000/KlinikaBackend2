using Microsoft.EntityFrameworkCore;
using VuqarDoctorBackend.Data;
using VuqarDoctorBackend.DoctorConfiguration;
using VuqarDoctorBackend.Models.DTOs.Hospital;
using VuqarDoctorBackend.Models.Entities;
using VuqarDoctorBackend.Providers;

namespace VuqarDoctorBackend.Services.HospitalServices;

public class HospitalService(CRMDbContext context, IDoctorProvider doctorProvider, DoctorConfig config) : IHospitalService
{
    private readonly CRMDbContext _context = context;
    private readonly IDoctorProvider _doctorProvider = doctorProvider;
    private readonly DoctorConfig _config = config;

    public async Task<int> CreateHospitalAsync(CreateHospitalRequest request)
    {
        try
        {
            var doctorId = _doctorProvider.GetDoctorId();
            var newHospital = new Hospital
            {
                Name = request.Name,
                DoctorId = doctorId
            };
            _context.Hospitals.Add(newHospital);
            await _context.SaveChangesAsync();
            return newHospital.Id;

        }
        catch (Exception)
        {
            return 0;
        }
    }

    public async Task<bool> DeleteHospitalAsync(int id)
    {
        var doctorForms = await _context.DoctorForms
      .Where(df => _context.Patients
          .Any(p => p.HospitalId == id && p.Id == df.PatientId))
      .ToListAsync();
        _context.DoctorForms.RemoveRange(doctorForms);
        await _context.SaveChangesAsync();

        var patients = await _context.Patients
            .Where(p => p.HospitalId == id)
            .ToListAsync();
        _context.Patients.RemoveRange(patients);
        await _context.SaveChangesAsync();

        var treatments = await _context.Treatments
            .Where(t => t.HospitalId == id)
            .ToListAsync();
        _context.Treatments.RemoveRange(treatments);
        await _context.SaveChangesAsync();

        var doctorId = _doctorProvider.GetDoctorId();
        var hospital = await _context.Hospitals
            .FirstOrDefaultAsync(h => h.Id == id && h.DoctorId == doctorId);

        if (hospital == null) return false;

        _context.Hospitals.Remove(hospital);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<GetHospitalResponse>> GetHospitalsAsync()
    {
        var doctorId = _doctorProvider.GetDoctorId();
        return await _context.Hospitals
            .Where(s => s.DoctorId == doctorId)
            .Select(s => new GetHospitalResponse { Id = s.Id, Name = s.Name })
            .ToListAsync();
    }

    public async Task<bool> UpdateHospitalAsync(int id, UpdateHospitalRequest request)
    {
        var doctorId = _doctorProvider.GetDoctorId();

        var existingHospital = await _context.Hospitals
           .FirstOrDefaultAsync(h => h.Id == id && h.DoctorId == doctorId);

        if (existingHospital == null) return false;

        existingHospital.Name = request.Name;

        _context.Entry(existingHospital).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await HospitalExists(existingHospital.Id)) return false;

            else throw;

        }
    }

    private async Task<bool> HospitalExists(int id) => await _context.Hospitals.AnyAsync(e => e.Id == id);
}
