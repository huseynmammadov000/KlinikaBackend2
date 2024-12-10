using Microsoft.EntityFrameworkCore;
using VuqarDoctorBackend.Data;
using VuqarDoctorBackend.Models.DTOs.Reabitoloq;
using VuqarDoctorBackend.Models.Entities;
using VuqarDoctorBackend.Providers;

namespace VuqarDoctorBackend.Services.ReabitoloqServices;

public class ReabitoloqService(CRMDbContext context, IDoctorProvider doctorProvider) : IReabitoloqService
{
    private readonly CRMDbContext _context = context;
    private readonly IDoctorProvider _doctorProvider = doctorProvider;

    public async Task<List<GetReabitoloqsResponse>> GetReabitoloqsAsync()
    {
        var doctorId = _doctorProvider.GetDoctorId();
        return await _context.Reabitoloqs
            .Where(d => d.DoctorId == doctorId)
            .Select(d => new GetReabitoloqsResponse { Id = d.Id, Name = d.Name })
            .ToListAsync();
    }

    public async Task<int> CreateReabitoloqAsync(CreateReabitoloqRequest request)
    {
        try
        {
            var doctorId = _doctorProvider.GetDoctorId();
            var newReabitoloq = new Reabitoloq
            {
                Name = request.Name,
                DoctorId = doctorId
            };
            _context.Reabitoloqs.Add(newReabitoloq);
            await _context.SaveChangesAsync();
            return newReabitoloq.Id;
        }
        catch (Exception)
        {
            return 0;
        }

    }

    public async Task<bool> UpdateReabitoloqAsync(int id, UpdateReabitoloqRequest request)
    {
        var doctorId = _doctorProvider.GetDoctorId();

        var existingReabitoloq = await _context.Reabitoloqs
         .FirstOrDefaultAsync(s => s.Id == id && s.DoctorId == doctorId);

        if (existingReabitoloq == null) return false;

        existingReabitoloq.Name = request.Name;

        _context.Entry(existingReabitoloq).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await ReabitoloqExists(existingReabitoloq.Id)) return false;

            else throw;

        }
    }

    public async Task<bool> DeleteReabitoloqAsync(int id)
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var Reabitoloq = await _context.Reabitoloqs.FirstOrDefaultAsync(d => d.Id == id && d.DoctorId == doctorId);
        if (Reabitoloq == null) return false;


        _context.Reabitoloqs.Remove(Reabitoloq);
        await _context.SaveChangesAsync();
        return true;
    }

    private async Task<bool> ReabitoloqExists(int id)
    {
        return await _context.Reabitoloqs.AnyAsync(e => e.Id == id);
    }
}