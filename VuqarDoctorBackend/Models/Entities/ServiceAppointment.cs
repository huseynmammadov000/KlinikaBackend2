namespace VuqarDoctorBackend.Models.Entities;

public class ServiceAppointment
{
    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;
    public int AppointmentId { get; set; }
    public Appointment Appointment { get; set; } = null!;
}
