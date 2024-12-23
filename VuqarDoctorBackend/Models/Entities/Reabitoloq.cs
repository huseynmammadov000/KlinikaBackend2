namespace VuqarDoctorBackend.Models.Entities;

public class Reabitoloq : BaseEntity
{
    public string Name { get; set; } = null!;
    public string DoctorId { get; set; } = null!;
    public virtual Doctor Doctor { get; set; } = null!;
    public virtual List<Appointment>? Appointments { get; set; }
	public virtual List<ReabitoloqTreatment> ReabitoloqTreatments { get; set; } = [];

}