namespace VuqarDoctorBackend.Models.Entities;

public class Service : BaseEntity
{
    public string Name { get; set; } = null!;
    public string DoctorId { get; set; } = null!;
    public virtual Doctor Doctor { get; set; } = null!;
    public virtual List<ServiceAppointment>? ServiceAppointments { get; set; }
    public virtual List<ServiceTreatment>? ServiceTreatments { get; set; }
}
