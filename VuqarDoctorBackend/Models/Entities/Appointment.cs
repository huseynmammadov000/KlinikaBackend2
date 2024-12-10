using VuqarDoctorBackend.Models.Enums;

namespace VuqarDoctorBackend.Models.Entities;

public class Appointment : BaseEntity
{
    public DateTime Date { get; set; }
    public Appeal? Appeal { get; set; }
    public Payment? Payment { get; set; }
    public bool IsFinished { get; set; }
    public bool IsCancelled { get; set; }
    public bool IsPending { get; set; } = true;
    public double? Price { get; set; }
    public double? DoctorPrice { get; set; }
    public int PatientId { get; set; }
    public virtual Patient Patient { get; set; } = null!;
    public string DoctorId { get; set; } = null!;
    public virtual Doctor Doctor { get; set; } = null!;
    public virtual List<ServiceAppointment>? ServiceAppointments { get; set; }
    public int HospitalId { get; set; }
    public virtual Hospital Hospital { get; set; } = null!;
    public int? ReabitoloqId { get; set; }
    public virtual Reabitoloq? Reabitoloq { get; set; }
}