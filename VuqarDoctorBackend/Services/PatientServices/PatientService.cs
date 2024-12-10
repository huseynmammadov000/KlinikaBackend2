using Microsoft.EntityFrameworkCore;
using VuqarDoctorBackend.Data;
using VuqarDoctorBackend.Models.DTOs.Appointment;
using VuqarDoctorBackend.Models.DTOs.Pagination;
using VuqarDoctorBackend.Models.DTOs.Patient;
using VuqarDoctorBackend.Models.DTOs.Treatment;
using VuqarDoctorBackend.Models.Entities;
using VuqarDoctorBackend.Providers;

namespace VuqarDoctorBackend.Services.PatientServices;

public class PatientService(CRMDbContext context, IDoctorProvider doctorProvider) : IPatientService
{
    private readonly CRMDbContext _context = context;
    private readonly IDoctorProvider _doctorProvider = doctorProvider;
    public async Task<PaginatedListDto<GetAllPatientsResponse>> GetPatientsAsync(PaginationRequest paginationRequest)
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var query = _context.Patients.AsQueryable();

        // Apply pagination
        var totalItems = await query.CountAsync();
        var patients = await query
            .Skip((paginationRequest.Page - 1) * paginationRequest.PageSize)
            .Take(paginationRequest.PageSize)
            .Include(p => p.Hospital)
            .ToListAsync();

        // Map to GetAllPatientsResponse
        var patientDtos = patients
            .Where(p => p.DoctorId == doctorId)
            .Select(patient => new GetAllPatientsResponse
            {
                Id = patient.Id,
                FullName = patient.FullName,
                Phone = patient.PhoneNumber,
                Gender = patient.Gender.ToString(),
                Age = patient.BirthDate.HasValue ? DateTime.Now.Year - patient.BirthDate.Value.Year : 0,
                Hospital = patient.Hospital.Name
            }).ToList();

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

        var response = new GetPatientByIdResponse
        {
            FullName = patient.FullName,
            PhoneNumber = patient.PhoneNumber,
            BirthDate = patient.BirthDate,
            Gender = patient.Gender.ToString(),
            Insurance = patient.Insurance ?? "Not Provided",
            DoctorReferral = patient.DoctorReferral ?? "N/A",
            HospitalId = patient.HospitalId,
            HospitalName = patient.Hospital?.Name ?? "Unknown",
            DoctorFormId = patient.DoctorFormId ?? 0, // Null kontrolü
            DoctorId = patient.DoctorId ?? "",

            Appointments = patient.Appointments?.Select(a => new AppointmentDto
            {
                Id = a.Id,
                Date = a.Date,
                Status = a.IsCancelled ? "Cancelled" : a.IsFinished ? "Finished" : "Pending"
            }).ToList() ?? new List<AppointmentDto>(),

            Treatments = patient.Treatments?.Select(t => new TreatmentDto
            {
                Id = t.Id,
                Date = t.Date,
                ServicesName = t.ServiceTreatments?.Select(st => st.Service.Name).ToList() ?? new List<string>()
            }).ToList() ?? new List<TreatmentDto>()
        };

        return response;

    }

    public async Task<Patient> CreatePatientAsync(CreatePatientDto patientDto)
    {
        var doctorId = _doctorProvider.GetDoctorId();

        var patient = new Patient
        {
            FullName = patientDto.FullName,
            PhoneNumber = patientDto.Phone,
            HospitalId = patientDto.HospitalId,
            BirthDate = patientDto.Birthday,
            Gender = patientDto.Gender,
            Insurance = patientDto.Insurance,
            DoctorReferral = patientDto.DoctorReferral,
            DoctorId = doctorId
        };
        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();
        return patient;
    }

    public async Task<bool> UpdatePatientAsync(int id, UpdatePatientRequest request)
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == id && p.DoctorId == doctorId);

        if (patient == null) return false;

        // Update patient fields
        patient.FullName = request.FullName;
        patient.PhoneNumber = request.Phone;
        patient.HospitalId = request.HospitalId;
        patient.BirthDate = request.BirthDay;
        if (request.Gender is not null) patient.Gender = request.Gender.Value;
        patient.Insurance = request.Insurance;
        patient.DoctorReferral = request.DoctorReferral;

        _context.Entry(patient).State = EntityState.Modified;
        try
        {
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

        var relatedForms = _context.DoctorForms.Where(df => df.PatientId == patientId);
        _context.DoctorForms.RemoveRange(relatedForms);

        // Remove related TreatmentFormContents
        foreach (var treatment in patient.Treatments!)
        {
            _context.TreatmentFormContents.RemoveRange(treatment.TreatmentFormContents!);
        }

        // Remove related Treatments
        _context.Treatments.RemoveRange(patient.Treatments);

        // Remove the Patient
        _context.Patients.Remove(patient);
        await _context.SaveChangesAsync();
        return true;
    }


    private async Task<bool> PatientExists(int id) => await _context.Patients.AnyAsync(e => e.Id == id);
}
