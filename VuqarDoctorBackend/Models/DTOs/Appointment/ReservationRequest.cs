namespace VuqarDoctorBackend.Models.DTOs.Appointment;

public class ReservationRequest
{
    public string FullName { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public DateOnly ReservationDate { get; set; }
    public TimeOnly ReservationTime { get; set; }
}
