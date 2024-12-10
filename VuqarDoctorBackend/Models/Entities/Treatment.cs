namespace VuqarDoctorBackend.Models.Entities;

public class Treatment : BaseEntity
{
    public bool IsSkolioz { get; set; } = false;
    public int? SkoliozDegree { get; set; }
    public double? CobbDegree { get; set; }
    public bool C { get; set; } = false;
    public bool S { get; set; } = false;
    public bool KifotukDurus { get; set; } = false;
    public bool Saga { get; set; } = false;
    public bool Sola { get; set; } = false;
    public bool IceDogru { get; set; } = false;
    public bool ColeDogru { get; set; } = false;

    public int? Tekar { get; set; } = 0;
    public int? Tens { get; set; } = 0;
    public int? FMS { get; set; } = 0;
    public int? Traksiya { get; set; } = 0;
    public int? ZerbeDalga { get; set; } = 0;
    public int? IqlaTerapiya { get; set; } = 0;
    public int? Kayro { get; set; } = 0;
    public int? Reabilitasiya { get; set; } = 0;
    public int PatientId { get; set; }
    public virtual Patient Patient { get; set; } = null!;
    public DateTime? Date { get; set; }
    public int? CategoryId { get; set; }
    public virtual Category? Category { get; set; }
    public string DoctorId { get; set; } = null!;
    public virtual Doctor Doctor { get; set; } = null!;
    public int HospitalId { get; set; }
    public virtual Hospital Hospital { get; set; } = null!;
    public virtual List<Document> Documents { get; set; } = [];
    public virtual List<ServiceTreatment>? ServiceTreatments { get; set; }
    public virtual List<MedicineTreatment>? MedicineTreatments { get; set; } = [];
    public virtual List<DiagnoseTreatment> DiagnoseTreatments { get; set; } = [];
    public virtual List<TreatmentFormContent>? TreatmentFormContents { get; set; } = [];
}
