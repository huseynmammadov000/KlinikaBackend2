using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using VuqarDoctorBackend.Data;
using VuqarDoctorBackend.Models.DTOs.Pagination;
using VuqarDoctorBackend.Models.DTOs.Statistics;
using VuqarDoctorBackend.Models.Enums;
using VuqarDoctorBackend.Providers;

namespace VuqarDoctorBackend.Services.StatisticsService;

public class StatisticsService(CRMDbContext context, IDoctorProvider doctorProvider) : IStatisticsService
{
    private readonly CRMDbContext _context = context;
    private readonly IDoctorProvider _doctorProvider = doctorProvider;


    public async Task<bool> ChangeStatisticsPasswordAsync(ChangeStatisticsPasswordRequest request)
    {
        try
        {
            var doctorId = _doctorProvider.GetDoctorId();
            var doctor = await _context.Users.FirstOrDefaultAsync(d => d.Id == doctorId);
            if (doctor == null) return false;

            if (doctor.StatisticsPassword != request.CurrentPassword) return false;

            doctor.StatisticsPassword = request.NewPassword;
            _context.Entry(doctor).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

	public async Task<bool> IsPassword()
	{
		var doctorId = _doctorProvider.GetDoctorId();
		var doctor = await _context.Users.FirstOrDefaultAsync(d => d.Id == doctorId);
		if (doctor == null) return false;
        if (doctor.StatisticsPassword.IsNullOrEmpty()) return true;
        else return false;
	}

	public async Task<bool> SetStatisticsPasswordAsync(SetStatisticsPasswordRequest request)
    {
        try
        {
            var doctorId = _doctorProvider.GetDoctorId();
            var doctor = await _context.Users.FirstOrDefaultAsync(d => d.Id == doctorId);
            if (doctor == null) return false;

            doctor.StatisticsPassword = request.Password;
            _context.Entry(doctor).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<GeneralStatisticsDto> GetGeneralStatisticsAsync(StatisticsFilterDto filter)
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var appointmentsQuery = _context.Appointments.Where(a => a.DoctorId == doctorId).AsQueryable();
        var treatmentsQuery = _context.Treatments.Where(t => t.DoctorId == doctorId).AsQueryable();
        var patientsQuery = _context.Patients.Where(p => p.DoctorId == doctorId).AsQueryable();

        if (filter.StartDate.HasValue)
        {
            appointmentsQuery = appointmentsQuery.Where(a => a.Date >= filter.StartDate);
            treatmentsQuery = treatmentsQuery.Where(t => t.Date >= filter.StartDate);
            patientsQuery = patientsQuery.Where(p => p.CreatedTime >= filter.StartDate);
        }

        if (filter.EndDate.HasValue)
        {
            appointmentsQuery = appointmentsQuery.Where(a => a.Date <= filter.EndDate);
            treatmentsQuery = treatmentsQuery.Where(t => t.Date <= filter.EndDate);
            patientsQuery = patientsQuery.Where(p => p.CreatedTime <= filter.EndDate);
        }

        var totalAppointments = await appointmentsQuery.CountAsync();
        var totalTreatments = await treatmentsQuery.CountAsync();
        var totalPatients = await patientsQuery.CountAsync();

        return new GeneralStatisticsDto
        {
            TotalAppointments = totalAppointments,
            TotalTreatments = totalTreatments,
            TotalPatients = totalPatients
        };
    }

    public async Task<AppealStatisticsDto> GetPatientsComeFromAsync(StatisticsFilterDto filter)
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var patientsQuery = _context.Patients.Where(p => p.DoctorId == doctorId).AsQueryable();

        if (filter.StartDate.HasValue)
        {
            patientsQuery = patientsQuery.Where(p => p.CreatedTime >= filter.StartDate);
        }

        if (filter.EndDate.HasValue)
        {
            patientsQuery = patientsQuery.Where(p => p.CreatedTime <= filter.EndDate);
        }

        var appealCounts = await patientsQuery
            .Join(_context.Appointments, p => p.Id, a => a.PatientId, (p, a) => new { p, a.Appeal })
            .GroupBy(pa => pa.Appeal)
            .Select(g => new { Appeal = g.Key, Count = g.Count() })
            .ToListAsync();

        return new AppealStatisticsDto
        {
            SocialMedia = appealCounts.FirstOrDefault(a => a.Appeal == Appeal.SocialMedia)?.Count ?? 0,
            DoctorReferral = appealCounts.FirstOrDefault(a => a.Appeal == Appeal.DoctorReferral)?.Count ?? 0,
            ClinicReferral = appealCounts.FirstOrDefault(a => a.Appeal == Appeal.ClinicReferral)?.Count ?? 0,
            Personal = appealCounts.FirstOrDefault(a => a.Appeal == Appeal.Personal)?.Count ?? 0
        };
    }

    public async Task<bool> CheckPassword(string password)
    {
        try
        {
            var doctorId = _doctorProvider.GetDoctorId();
            var doctor = await _context.Users.FirstOrDefaultAsync(d => d.Id == doctorId);
            if (doctor == null) return false;

            if (doctor.StatisticsPassword != password) return false;

            return true;

        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<List<HospitalAppointmentPriceDto>> GetHospitalPricesAsync(StatisticsFilterDto filter)
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var query = _context.Appointments.Where(a => a.DoctorId == doctorId && a.Price > 0).AsQueryable();

        if (filter.StartDate.HasValue)
        {
            query = query.Where(a => a.Date >= filter.StartDate);
        }

        if (filter.EndDate.HasValue)
        {
            query = query.Where(a => a.Date <= filter.EndDate);
        }

        var result = await query
            .GroupBy(a => new { a.HospitalId, a.Hospital.Name })
            .Select(g => new HospitalAppointmentPriceDto
            {
                HospitalName = g.Key.Name,
                TotalPrice = g.Sum(a => a.Price),
                TotalDoctorPrice = g.Sum(a => a.DoctorPrice)
            })
            .ToListAsync();

        return result;
    }

    public async Task<PaginatedListDto<AppointmentPriceDto>> GetStatisticsAppointmentsWithPricesAsync(StatisticsFilterDto filter, PaginationRequest request)
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var query = _context.Appointments.Where(a => a.DoctorId == doctorId && a.Price > 0).AsQueryable();

        if (filter.StartDate.HasValue)
        {
            query = query.Where(a => a.Date >= filter.StartDate);
        }

        if (filter.EndDate.HasValue)
        {
            query = query.Where(a => a.Date <= filter.EndDate);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(a => a.Date)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(a => new AppointmentPriceDto
            {
                PatientName = a.Patient.FullName,
                Price = a.Price,
                DoctorPrice = a.DoctorPrice
            })
            .ToListAsync();
        var paginationMeta = new PaginationMeta(request.Page, request.PageSize, totalCount);

        return new PaginatedListDto<AppointmentPriceDto>(items, paginationMeta);
    }

    public async Task<GetHospitalStatisticsResponse> GetHospitalStatistics(int id)
    {
        var doctorId = _doctorProvider.GetDoctorId();

        var totalAppointments = await _context.Appointments
            .Where(a => a.DoctorId == doctorId && a.HospitalId == id)
            .CountAsync();

        var totalTreatments = await _context.Treatments
            .Where(t => t.DoctorId == doctorId && t.HospitalId == id)
            .CountAsync();

        var totalPatients = await _context.Patients
            .Where(p => p.DoctorId == doctorId && p.HospitalId == id)
            .CountAsync();

        var totalPrice = await _context.Appointments
            .Where(a => a.DoctorId == doctorId && a.HospitalId == id)
            .SumAsync(a => a.Price);

        var appealCounts = await _context.Patients
            .Where(p => p.DoctorId == doctorId && p.HospitalId == id)
            .Join(_context.Appointments, p => p.Id, a => a.PatientId, (p, a) => new { p, a.Appeal })
            .GroupBy(pa => pa.Appeal)
            .Select(g => new { Appeal = g.Key, Count = g.Count() })
            .ToListAsync();

        var hospital = await _context.Hospitals.FirstOrDefaultAsync(h => h.Id == id);
        return new GetHospitalStatisticsResponse
        {
            HospitalName = hospital!.Name,
            TotalAppointments = totalAppointments,
            TotalTreatments = totalTreatments,
            TotalPatients = totalPatients,
            SocialMedia = appealCounts.FirstOrDefault(a => a.Appeal == Appeal.SocialMedia)?.Count ?? 0,
            DoctorReferral = appealCounts.FirstOrDefault(a => a.Appeal == Appeal.DoctorReferral)?.Count ?? 0,
            ClinicReferral = appealCounts.FirstOrDefault(a => a.Appeal == Appeal.ClinicReferral)?.Count ?? 0,
            Personal = appealCounts.FirstOrDefault(a => a.Appeal == Appeal.Personal)?.Count ?? 0,
            TotalPrice = totalPrice
        };
    }

	
}
