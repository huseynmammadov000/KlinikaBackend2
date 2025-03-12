using AutoMapper;
using Microsoft.EntityFrameworkCore;
using VuqarDoctorBackend.Data;
using VuqarDoctorBackend.Models.DTOs.Appointment;
using VuqarDoctorBackend.Models.DTOs.Pagination;
using VuqarDoctorBackend.Models.DTOs.Patient;
using VuqarDoctorBackend.Models.DTOs.Treatment;
using VuqarDoctorBackend.Models.Entities;
using VuqarDoctorBackend.Providers;

namespace VuqarDoctorBackend.Services.PatientServices;

public class PatientService(CRMDbContext context, IDoctorProvider doctorProvider,IMapper mapper) : IPatientService
{
    private readonly CRMDbContext _context = context;
    private readonly IDoctorProvider _doctorProvider = doctorProvider;
    private readonly IMapper _mapper = mapper;
    public async Task<PaginatedListDto<GetAllPatientsResponse>> GetPatientsAsync(PaginationRequest paginationRequest)
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var query = _context.Patients.AsQueryable();

        var totalItems = await query.CountAsync();
        var patients = await query
            .Skip((paginationRequest.Page - 1) * paginationRequest.PageSize)
            .Take(paginationRequest.PageSize)
            .Include(p => p.Hospital)
            .ToListAsync();

		var patientDtos = _mapper.Map<List<GetAllPatientsResponse>>(patients);

		var paginationMeta = new PaginationMeta(paginationRequest.Page, paginationRequest.PageSize, totalItems);

        return new PaginatedListDto<GetAllPatientsResponse>(patientDtos, paginationMeta);
    }

    public async Task<List<GetAllSearchPatientsResponse>> GetSearchPatientsAsync()
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var patients = await _context.Patients.ToListAsync();

        var patientDtos = patients
            .Where(p => p.DoctorId == doctorId)
            .Select(patient => new GetAllSearchPatientsResponse
            {
                Id = patient.Id,
                FullNameWithPhone = $"{patient.FullName} - {patient.PhoneNumber}"
            }).ToList();


        return patientDtos;
    }

    public async Task<GetPatientByIdResponse> GetPatientByIdAsync(int patientId)
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var patient = await _context.Patients
            .Where(p => p.DoctorId == doctorId)
            .Include(p => p.Doctor)
            .Include(p => p.Appointments)
            .Include(p => p.Hospital)
            .Include(p => p.Treatments)!
                .ThenInclude(t => t.ServiceTreatments)!
                    .ThenInclude(st => st.Service)

            .FirstOrDefaultAsync(p => p.Id == patientId && p.DoctorId == doctorId);

        if (patient == null) return null!;

		return _mapper.Map<GetPatientByIdResponse>(patient);

	}

    public async Task<Patient> CreatePatientAsync(CreatePatientDto patientDto)
    {
        var doctorId = _doctorProvider.GetDoctorId();

		var patient = _mapper.Map<Patient>(patientDto);
		patient.DoctorId = doctorId;
		_context.Patients.Add(patient);
        await _context.SaveChangesAsync();
        return patient;
    }

    public async Task<bool> UpdatePatientAsync(int id, UpdatePatientRequest request)
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == id && p.DoctorId == doctorId);

        if (patient == null) return false;

		_mapper.Map(request, patient);

		_context.Entry(patient).State = EntityState.Modified;
        try
        {
            _context.Patients.Update(patient);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await PatientExists(patient.Id)) return false;
            else throw;
        }
    }


    public async Task<bool> DeletePatientAsync(int patientId)
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var patient = await _context.Patients
            .Include(p => p.Treatments)!
            .ThenInclude(t => t.TreatmentFormContents)
            .FirstOrDefaultAsync(p => p.Id == patientId && p.DoctorId == doctorId);

        if (patient == null) return false;

     

        foreach (var treatment in patient.Treatments!)
        {
            _context.TreatmentFormContents.RemoveRange(treatment.TreatmentFormContents!);
        }

        _context.Treatments.RemoveRange(patient.Treatments);

        _context.Patients.Remove(patient);
        await _context.SaveChangesAsync();
        return true;
    }


    private async Task<bool> PatientExists(int id) => await _context.Patients.AnyAsync(e => e.Id == id);
}
