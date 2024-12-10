namespace VuqarDoctorBackend.Models.Entities;

public class Hospital : BaseEntity
{
    public string Name { get; set; } = null!;
    public string DoctorId { get; set; } = null!;
    public virtual Doctor Doctor { get; set; } = null!;
    public virtual List<Patient>? Patients { get; set; }
    public virtual List<Appointment>? Appointments { get; set; }
    public virtual List<Treatment>? Treatments { get; set; }
}
