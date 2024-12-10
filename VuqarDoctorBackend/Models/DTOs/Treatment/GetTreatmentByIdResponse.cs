using VuqarDoctorBackend.Models.DTOs.Diagnose;
using VuqarDoctorBackend.Models.DTOs.Medicine;
using VuqarDoctorBackend.Models.DTOs.Service;
using VuqarDoctorBackend.Models.DTOs.TreatmentForm;

namespace VuqarDoctorBackend.Models.DTOs.Treatment;

public class GetTreatmentByIdResponse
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
    public int Id { get; set; }
    public int PatientId { get; set; }
    public string PatientName { get; set; } = null!;
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public int? HospitalId { get; set; }
    public string? HospitalName { get; set; }
    public List<GetServicesResponse> Services { get; set; } = [];
    public List<GetDiagnosesResponse> Diagnoses { get; set; } = [];
    public List<GetMedicinesResponse> Medicines { get; set; } = [];
    public List<TreatmentFormDto> TreatmentForms { get; set; } = [];
    public List<string>? DocumentUrls { get; set; } = [];
}
