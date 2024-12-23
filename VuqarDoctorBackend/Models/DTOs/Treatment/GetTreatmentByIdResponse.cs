using VuqarDoctorBackend.Models.DTOs.Diagnose;
using VuqarDoctorBackend.Models.DTOs.Medicine;
using VuqarDoctorBackend.Models.DTOs.Reabitoloq;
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
    public int? UST { get; set; }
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
    //public List<GetMedicinesResponse> Medicines { get; set; } = [];
	public List<GetReabitoloqsResponse> Reabitoloqs { get; set; } = [];
    public List<TreatmentFormDto> TreatmentForms { get; set; } = [];
    public List<string>? DocumentUrls { get; set; } = [];


	public DateTime? Date { get; set; }
	public string? Hour { get; set; }
	public string? Minute { get; set; }
	public float Amount { get; set; } = 0;
	public float RemainingAmount { get; set; } = 0;

	public string Complaint { get; set; } = null!;

	public int PainLevel { get; set; }

	public string? OldDisease { get; set; }

	public string? MedicineIntake { get; set; }


	public bool HasDiabetes { get; set; } = false;
	public bool HasAllergy { get; set; } = false;
	public bool HasTrauma { get; set; } = false;
	public bool HasInfection { get; set; } = false;
	public bool VitaminD { get; set; } = false;
	public bool BloddPressure { get; set; } = false;


	public string? WhenDidItStart { get; set; }
	public string? PainFactors { get; set; }

	public string? painRelievingFactors { get; set; }


	public bool IsAkut { get; set; } = false;
	public bool IsXroniki { get; set; } = false;

	public bool IsYanma { get; set; } = false;
	public bool IsBatma { get; set; } = false;
	public bool IsKut { get; set; } = false;
	public bool IsZonklayici { get; set; } = false;


	public string? SpreadingAreasPain { get; set; }
	public string? WhenPainOccurs { get; set; }

	public string? HowLongPainLast { get; set; }



	public bool RightKnee { get; set; } = false;
	public bool LeftKnee { get; set; } = false;
	public bool Back { get; set; } = false;
	public bool Neck { get; set; } = false;
	public bool Waist { get; set; } = false;
	public bool RightHeel { get; set; } = false;
	public bool LeftHeel { get; set; } = false;
	public bool RightHip { get; set; } = false;
	public bool LeftHip { get; set; } = false;
	public bool Coccyx { get; set; } = false;
	public bool RightElbow { get; set; } = false;
	public bool LeftElbow { get; set; } = false;
	public bool RightShoulder { get; set; } = false;
	public bool LeftShoulder { get; set; } = false;
	public bool RightWrist { get; set; } = false;
	public bool LeftWrist { get; set; } = false;
	public bool Chin { get; set; } = false;
	public bool RightEar { get; set; } = false;
	public bool LeftEar { get; set; } = false;
	public bool Spine { get; set; } = false;

}
