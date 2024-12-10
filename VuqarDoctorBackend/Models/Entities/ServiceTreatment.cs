namespace VuqarDoctorBackend.Models.Entities;

public class ServiceTreatment
{
    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;
    public int TreatmentId { get; set; }
    public Treatment Treatment { get; set; } = null!;
}
