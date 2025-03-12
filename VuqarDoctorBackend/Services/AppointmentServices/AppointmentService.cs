using AutoMapper;
using Microsoft.EntityFrameworkCore;
using VuqarDoctorBackend.Data;
using VuqarDoctorBackend.DoctorConfiguration;
using VuqarDoctorBackend.Models.DTOs.Appointment;
using VuqarDoctorBackend.Models.DTOs.Pagination;
using VuqarDoctorBackend.Models.DTOs.Service;
using VuqarDoctorBackend.Models.Entities;
using VuqarDoctorBackend.Providers;

namespace VuqarDoctorBackend.Services.AppointmentServices;

public class AppointmentService(CRMDbContext context, IDoctorProvider doctorProvider, DoctorConfig config,IMapper mapper) : IAppointmentService
{
    private readonly CRMDbContext _context = context;
    private readonly IDoctorProvider _doctorProvider = doctorProvider;
    private readonly HttpClient _httpClient = new HttpClient();
    private readonly DoctorConfig _config = config;
    private readonly IMapper _mapper = mapper;

    public async Task<PaginatedListDto<GetAllAppointmentsPaginationResponse>> GetAllAppointmentsAsync(PaginationRequest request)
    {
		var doctorId = _doctorProvider.GetDoctorId();
		var query = _context.Appointments
			.Where(a => a.DoctorId == doctorId)
			.Include(a => a.Patient)
			.Include(a => a.ServiceAppointments)!.ThenInclude(sa => sa.Service)
			.Include(a => a.Hospital)
			.AsQueryable();

		var totalItems = await query.CountAsync();

		var appointments = await query
			.Skip((request.Page - 1) * request.PageSize)
			.Take(request.PageSize)
			.ToListAsync();

		var appointmentDtos = _mapper.Map<List<GetAllAppointmentsPaginationResponse>>(appointments);

		var paginationMeta = new PaginationMeta(request.Page, request.PageSize, totalItems);

		return new PaginatedListDto<GetAllAppointmentsPaginationResponse>(appointmentDtos, paginationMeta);
	}

    public async Task<List<GetAllAppointmentsCalendarResponse>> GetAllAppointmentsCalendarAsync()
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var appointments = await _context.Appointments
            .Where(a => a.DoctorId == doctorId)
            .Include(a => a.Patient)
            .ToListAsync();

        var appointmentDtos = appointments.Select(a => new GetAllAppointmentsCalendarResponse
        {
            Title = $"{a.Patient.FullName} - {a.Patient.PhoneNumber}",
            Date = a.Date
        }).ToList();

        return appointmentDtos;
    }

    public async Task<List<GetAppointmentsByDateResponse>> GetAppointmentsByDateAsync(DateTime date)
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var appointments = await _context.Appointments
            .Where(a => a.DoctorId == doctorId && a.Date.Date == date.Date)
            .Include(a => a.Patient)
            .ToListAsync();

        var appointmentDtos = _mapper.Map<List<GetAppointmentsByDateResponse>>(appointments);

        return appointmentDtos;
    }

    public async Task<List<DateTime>> GetAllAppointmentDatesAsync()
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var dates = await _context.Appointments
            .Where(a => a.DoctorId == doctorId)
            .Select(a => a.Date.Date)
            .Distinct()
            .ToListAsync();

        return dates;
    }

    public async Task<GetAppointmentByIdResponse> GetAppointmentByIdAsync(int id)
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var appointment = await _context.Appointments
            .Where(a => a.Id == id && a.DoctorId == doctorId)
            .Include(a => a.Patient)
            .Include(a => a.ServiceAppointments)!.ThenInclude(sa => sa.Service)
            .Include(a => a.Hospital)
            .FirstOrDefaultAsync();

        if (appointment == null) return null!;

		return _mapper.Map<GetAppointmentByIdResponse>(appointment);
	}

    public async Task<bool> AppointmentAddPriceAsync(AddPriceRequest request)
    {
        try
        {
            var doctorId = _doctorProvider.GetDoctorId();

            var appointment = await _context.Appointments.FirstOrDefaultAsync(a => a.Id == 1 && a.DoctorId == doctorId);

            if (appointment is null) return false;

            appointment.Price = request.Price;
            appointment.ReabitoloqId = request.ReabitoloqId;

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<bool> CreateAppointmentAsync(CreateAppointmentRequest request)
    {
        try
        {
            var doctorId = _doctorProvider.GetDoctorId();

			var appointment = _mapper.Map<Appointment>(request);
			appointment.DoctorId = doctorId;


			var services = await _context.Services.Where(s => request.ServicesId.Contains(s.Id)).ToListAsync();
            foreach (var service in services)
            {
                var serviceAppointment = new ServiceAppointment
                {
                    ServiceId = service.Id,
                    Appointment = appointment
                };
                _context.ServiceAppointments.Add(serviceAppointment);
                appointment.ServiceAppointments!.Add(serviceAppointment);
            }

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            var phoneNumber = _context.Patients.FirstOrDefault(p => p.Id == request.PatientId)!.PhoneNumber;
            var message = $"Hörmətli pasiyent randevu {request.Date} tarixinə {request.Time} saatına qeydə alındı";
            var apiUrl = $"{_config.MessageApi}&gsm={phoneNumber}&text={message}";
            await _httpClient.GetAsync(apiUrl);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<bool> UpdateAppointmentAsync(int id, UpdateAppointmentRequest request)
    {
        try
        {
            var doctorId = _doctorProvider.GetDoctorId();
            var appointment = await _context.Appointments
                .Include(a => a.ServiceAppointments)
                .FirstOrDefaultAsync(a => a.Id == id && a.DoctorId == doctorId);

            if (appointment == null) return false;

			_mapper.Map(request, appointment);

			var existingServiceIds = appointment.ServiceAppointments?.Select(st => st.ServiceId).ToList() ?? new List<int>();
            var newServiceIds = request.ServiceIds?.Except(existingServiceIds).ToList() ?? new List<int>();
            var removedServiceIds = existingServiceIds.Except(request.ServiceIds ?? new List<int>()).ToList();

            foreach (var serviceId in removedServiceIds)
            {
                var serviceAppointment = appointment.ServiceAppointments?.FirstOrDefault(st => st.ServiceId == serviceId);
                if (serviceAppointment != null)
                {
                    _context.ServiceAppointments.Remove(serviceAppointment);
                }
            }

            foreach (var serviceId in newServiceIds)
            {
                var serviceAppointment = new ServiceAppointment
                {
                    ServiceId = serviceId,
                    AppointmentId = appointment.Id
                };
                _context.ServiceAppointments.Add(serviceAppointment);
                appointment.ServiceAppointments?.Add(serviceAppointment);
            }

            _context.Entry(appointment).State = EntityState.Modified;

            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error updating appointment: {ex.Message}");
            throw;
        }

    }

    public async Task<bool> DeleteAppointmentAsync(int id)
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var appointment = await _context.Appointments
            .Where(a => a.Id == id && a.DoctorId == doctorId)
            .FirstOrDefaultAsync();

        if (appointment == null) return false;

        _context.Appointments.Remove(appointment);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MarkAppointmentAsFinishedAsync(int id, AddPriceRequest request)
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var appointment = await _context.Appointments
            .Where(a => a.Id == id && a.DoctorId == doctorId)
            .FirstOrDefaultAsync();

        if (appointment == null) return false;

		_mapper.Map(request, appointment);
		appointment.IsFinished = true;
        appointment.IsPending = false;
        _context.Entry(appointment).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CancelAppointmentAsync(int id)
    {
        var doctorId = _doctorProvider.GetDoctorId();
        var appointment = await _context.Appointments
            .Where(a => a.Id == id && a.DoctorId == doctorId)
            .FirstOrDefaultAsync();

        if (appointment == null) return false;

        appointment.Price = 0;
        appointment.IsCancelled = true;
        appointment.IsPending = false;
        _context.Entry(appointment).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SetAppointmentDurationAsync(TimeOnly time)
    {
        var doctorId = _doctorProvider.GetDoctorId();

        var doctor = await _context.Users.FirstOrDefaultAsync(d => d.Id == doctorId);

        if (doctor is null) return false;

        doctor!.AppointmentDuration = time;

        _context.Entry(doctor).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<TimeOnly?> GetAppointmentDurationAsync()
    {
        var doctorId = _doctorProvider.GetDoctorId();

        var doctor = await _context.Users.FirstOrDefaultAsync(d => d.Id == doctorId);

        if (doctor is null) return TimeOnly.MinValue;

        return doctor!.AppointmentDuration;
    }
}
