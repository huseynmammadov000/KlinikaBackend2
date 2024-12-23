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
    public int? UST { get; set; } = 0;
    public int? Traksiya { get; set; } = 0;
    public int? ZerbeDalga { get; set; } = 0;
    public int? IqlaTerapiya { get; set; } = 0;
    public int? Kayro { get; set; } = 0;
    public int? Reabilitasiya { get; set; } = 0;
    public int PatientId { get; set; }
    public virtual Patient Patient { get; set; } = null!;
    public DateTime? Date { get; set; }
	public string? Hour { get; set; }
	public string? Minute { get; set; }
	public int? CategoryId { get; set; }
    public virtual Category? Category { get; set; }
    public string DoctorId { get; set; } = null!;
    public virtual Doctor Doctor { get; set; } = null!;
    public int HospitalId { get; set; }
    public virtual Hospital Hospital { get; set; } = null!;
    public virtual List<Document> Documents { get; set; } = [];
    public virtual List<ServiceTreatment>? ServiceTreatments { get; set; }
    //public virtual List<MedicineTreatment>? MedicineTreatments { get; set; } = [];
    public virtual List<DiagnoseTreatment> DiagnoseTreatments { get; set; } = [];
    public virtual List<TreatmentFormContent>? TreatmentFormContents { get; set; } = [];
	public virtual List<ReabitoloqTreatment>? ReabitoloqTreatments { get; set; } = [];


	public string PatientName { get; set; } = null!;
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
