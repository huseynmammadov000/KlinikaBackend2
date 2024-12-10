using VuqarDoctorBackend.Models.DTOs.TreatmetnFormContent;

namespace VuqarDoctorBackend.Models.DTOs.Treatment;

public class CreateTreatmentRequest
{
    public bool IsSkolioz { get; set; }
    public int? SkoliozDegree { get; set; }
    public double? CobbDegree { get; set; }
    public bool C { get; set; }
    public bool S { get; set; }
    public bool KifotukDurus { get; set; }
    public bool Saga { get; set; }
    public bool Sola { get; set; }
    public bool IceDogru { get; set; }
    public bool ColeDogru { get; set; }
    public int? Tekar { get; set; }
    public int? Tens { get; set; }
    public int? FMS { get; set; }
    public int? Traksiya { get; set; }
    public int? ZerbeDalga { get; set; }
    public int? IqlaTerapiya { get; set; }
    public int? Kayro { get; set; }
    public int? Reabilitasiya { get; set; }
    public int PatientId { get; set; }
    public List<int> ServicesId { get; set; } = [];
    public int? CategoryId { get; set; }
    public int HospitalId { get; set; }
    public List<int> DiagnoseIds { get; set; } = [];
    public List<int>? MedicineIds { get; set; } = [];
    public List<TreatmentFormContentDto> TreatmentForms { get; set; } = [];
    public List<string>? DocumentUrls { get; set; } = [];

}
