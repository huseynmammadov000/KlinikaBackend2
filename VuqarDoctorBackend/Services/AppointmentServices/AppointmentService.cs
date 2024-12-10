using Microsoft.EntityFrameworkCore;
using VuqarDoctorBackend.Data;
using VuqarDoctorBackend.DoctorConfiguration;
using VuqarDoctorBackend.Models.DTOs.Appointment;
using VuqarDoctorBackend.Models.DTOs.Pagination;
using VuqarDoctorBackend.Models.DTOs.Service;
using VuqarDoctorBackend.Models.Entities;
using VuqarDoctorBackend.Providers;

namespace VuqarDoctorBackend.Services.AppointmentServices;

public class AppointmentService(CRMDbContext context, IDoctorProvider doctorProvider, DoctorConfig config) : IAppointmentService
{
    private readonly CRMDbContext _context = context;
    private readonly IDoctorProvider _doctorProvider = doctorProvider;
    private readonly HttpClient _httpClient = new HttpClient();
    private readonly DoctorConfig _config = config;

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

        var appointmentDtos = appointments.Select(a => new GetAllAppointmentsPaginationResponse
        {
            Id = a.Id,
            PatientName = a.Patient.FullName,
            Phone = a.Patient.PhoneNumber,
            ServiceNames = a.ServiceAppointments!.Select(sa => sa.Service.Name).ToList(),
            Date = a.Date.ToString("yyyy-MM-dd"),
            Time = a.Date.ToString("HH:mm"),
            Hospital = a.Hospital.Name,
            Status = a.IsCancelled ? "Cancelled" : a.IsFinished ? "Finished" : "Pending",
            Payment = (int)a.Payment
        }).ToList();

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

        var appointmentDtos = appointments.Select(a => new GetAppointmentsByDateResponse
        {
            Id = a.Id,
            PatientFullName = $"{a.Patient.FullName}",
            PhoneNumber = a.Patient.PhoneNumber,
            Time = a.Date.ToString("HH:mm"),
            Status = a.IsCancelled ? "Cancelled" : a.IsFinished ? "Finished" : "Pending",

        }).ToList();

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

        return new GetAppointmentByIdResponse
        {
            Id = appointment.Id,
            PatientId = appointment.PatientId,
            Services = appointment.ServiceAppointments!.Select(dt => new GetServicesResponse
            {
                Id = dt.ServiceId,
                Name = dt.Service.Name
            }).ToList(),
            ReabitoloqId = appointment.ReabitoloqId,
            HospitalId = appointment.HospitalId,
            HospitalName = appointment.Hospital.Name,
            Price = appointment.Price,
            DoctorPrice = appointment.DoctorPrice,
            Date = DateOnly.FromDateTime(appointment.Date),
            Time = TimeOnly.FromDateTime(appointment.Date),
            Appeal = appointment.Appeal,
            Payment = appointment.Payment,
            Status = appointment.IsCancelled ? "Cancelled" : appointment.IsFinished ? "Finished" : "Pending"
        };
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
            var appointmentDateTime = new DateTime(request.Date.Year, request.Date.Month, request.Date.Day, request.Time.Hour, request.Time.Minute, request.Time.Second);

            var appointment = new Appointment
            {
                PatientId = request.PatientId,
                HospitalId = request.HospitalId,
                Payment = request.Payment,
                Date = appointmentDateTime,
                Appeal = request.Appeal,
                DoctorId = doctorId,
                IsPending = true,
                IsFinished = false,
                IsCancelled = false
            };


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

            // Null kontrolü
            if (request.Date == null || request.Time == null)
                throw new ArgumentException("Date and Time cannot be null");

            appointment.PatientId = request.PatientId;
            appointment.ReabitoloqId = request.ReabitoloqId;
            appointment.HospitalId = request.HospitalId;
            appointment.Price = request.Price ?? 0;
            appointment.DoctorPrice = request.DoctorPrice ?? 0;
            appointment.Date = new DateTime(
                request.Date.Year,
                request.Date.Month,
                request.Date.Day,
                request.Time.Hour,
                request.Time.Minute,
                request.Time.Second
            );
            appointment.Appeal = request.Appeal;
            appointment.Payment = request.Payment;
            appointment.IsCancelled = request.Status == "Cancelled";
            appointment.IsFinished = request.Status == "Finished";
            appointment.IsPending = request.Status == "Pending";

            // Service işlemleri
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
            // Hata loglama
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

        appointment.Price = request.Price;
        appointment.ReabitoloqId = request.ReabitoloqId;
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
