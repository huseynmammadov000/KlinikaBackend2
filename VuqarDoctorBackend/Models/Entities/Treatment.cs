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

	public Dictionary<string, bool> Organs { get; set; } = new Dictionary<string, bool>();

	// Kompresyon Testleri
	public bool KompresyonPlus { get; set; }
	public bool KompresyonMinus { get; set; }
	public bool KompresyonL { get; set; }
	public bool KompresyonR { get; set; }

	// Distraksiyon Testleri
	public bool DistraksiyonPlus { get; set; }
	public bool DistraksiyonMinus { get; set; }
	public bool DistraksiyonL { get; set; }
	public bool DistraksiyonR { get; set; }

	// O'Donoghues Testleri
	public bool ODonoghuesPlus { get; set; }
	public bool ODonoghuesMinus { get; set; }
	public bool ODonoghuesL { get; set; }
	public bool ODonoghuesR { get; set; }

	// Omuz Depresyon Testleri
	public bool OmuzDepresyonPlus { get; set; }
	public bool OmuzDepresyonMinus { get; set; }
	public bool OmuzDepresyonL { get; set; }
	public bool OmuzDepresyonR { get; set; }

	// SLR Testleri
	public bool SlrPlus { get; set; }
	public bool SlrMinus { get; set; }
	public bool SlrL { get; set; }
	public bool SlrR { get; set; }

	// Laseque Testleri
	public bool LasequePlus { get; set; }
	public bool LasequeMinus { get; set; }
	public bool LasequeL { get; set; }
	public bool LasequeR { get; set; }

	// Braggrad Testleri
	public bool BraggradPlus { get; set; }
	public bool BraggradMinus { get; set; }
	public bool BraggradL { get; set; }
	public bool BraggradR { get; set; }

	// Fabre Patrick Testleri
	public bool FabrePatrickPlus { get; set; }
	public bool FabrePatrickMinus { get; set; }
	public bool FabrePatrickL { get; set; }
	public bool FabrePatrickR { get; set; }

	// Nachlas Testleri
	public bool NachlasPlus { get; set; }
	public bool NachlasMinus { get; set; }
	public bool NachlasL { get; set; }
	public bool NachlasR { get; set; }

	// Yeomans Testleri
	public bool YeomansPlus { get; set; }
	public bool YeomansMinus { get; set; }
	public bool YeomansL { get; set; }
	public bool YeomansR { get; set; }

	// Topuk Yürüyüşü Testleri
	public bool TopukYurumePlus { get; set; }
	public bool TopukYurumeMinus { get; set; }
	public bool TopukYurumeL { get; set; }
	public bool TopukYurumeR { get; set; }

	// Parmak Ucu Yürüyüşü Testleri
	public bool ParmakUcuYurumePlus { get; set; }
	public bool ParmakUcuYurumeMinus { get; set; }
	public bool ParmakUcuYurumeL { get; set; }
	public bool ParmakUcuYurumeR { get; set; }

	// Flexion Testleri
	public bool Fleksiyon50Empty { get; set; }
	public bool Fleksiyon50Pull { get; set; }
	public bool Fleksiyon50Pain { get; set; }

	public bool Ekstansiyon60Empty { get; set; }
	public bool Ekstansiyon60Pull { get; set; }
	public bool Ekstansiyon60Pain { get; set; }

	public bool SolLatfleksiyon45Empty { get; set; }
	public bool SolLatfleksiyon45Pull { get; set; }
	public bool SolLatfleksiyon45Pain { get; set; }

	public bool SagLatFleksiyon45Empty { get; set; }
	public bool SagLatFleksiyon45Pull { get; set; }
	public bool SagLatFleksiyon45Pain { get; set; }

	// Rotasyon Testleri
	public bool Solarotasyon80Empty { get; set; }
	public bool Solarotasyon80Pull { get; set; }
	public bool Solarotasyon80Pain { get; set; }

	public bool SagRotasyon80Empty { get; set; }
	public bool SagRotasyon80Pull { get; set; }
	public bool SagRotasyon80Pain { get; set; }



	public bool Fleksiyon260Empty { get; set; }
	public bool Fleksiyon260Pull { get; set; }
	public bool Fleksiyon260Pain { get; set; }

	public bool Ekstansiyon225Empty { get; set; }
	public bool Ekstansiyon225Pull { get; set; }
	public bool Ekstansiyon225Pain { get; set; }

	public bool SolLatfleksiyon225Empty { get; set; }
	public bool SolLatfleksiyon225Pull { get; set; }
	public bool SolLatfleksiyon225Pain { get; set; }

	public bool SagLatFleksiyon225Empty { get; set; }
	public bool SagLatFleksiyon225Pull { get; set; }
	public bool SagLatFleksiyon225Pain { get; set; }

	// Rotasyon Testleri
	public bool Solarotasyon215Empty { get; set; }
	public bool Solarotasyon215Pull { get; set; }
	public bool Solarotasyon215Pain { get; set; }

	public bool SagRotasyon215Empty { get; set; }
	public bool SagRotasyon215Pull { get; set; }
	public bool SagRotasyon215Pain { get; set; }

	public bool BicepsN {  get; set; }
	public bool BicepsHipo {  get; set; }
	public bool BicepsHipr {  get; set; }
	public bool BicepsL {  get; set; }
	public bool BicepsR {  get; set; }


	public bool TricepsN {  get; set; }
	public bool TricepsHipo {  get; set; }
	public bool TricepsHipr {  get; set; }
	public bool TricepsL {  get; set; }
	public bool TricepsR {  get; set; }


	public bool BrachioradialisN {  get; set; }
	public bool BrachioradialisHipo {  get; set; }
	public bool BrachioradialisHipr {  get; set; }
	public bool BrachioradialisL {  get; set; }
	public bool BrachioradialisR {  get; set; }

	public bool PatellaN {  get; set; }
	public bool PatellaHipo {  get; set; }
	public bool PatellaHipr {  get; set; }
	public bool PatellaL {  get; set; }
	public bool PatellaR {  get; set; }


	public bool AchillesN {  get; set; }
	public bool AchillesHipo {  get; set; }
	public bool AchillesHipr {  get; set; }
	public bool AchillesL {  get; set; }
	public bool AchillesR {  get; set; }



	// Adale Testleri 1
	public bool Deltoid0 { get; set; }
	public bool Deltoid1 { get; set; }
	public bool Deltoid2 { get; set; }
	public bool Deltoid3 { get; set; }
	public bool Deltoid4 { get; set; }
	public bool Deltoid5 { get; set; }
	public bool Biceps0 { get; set; }
	public bool Biceps1 { get; set; }
	public bool Biceps2 { get; set; }
	public bool Biceps3 { get; set; }
	public bool Biceps4 { get; set; }
	public bool Biceps5 { get; set; }

	public bool Triceps0 { get; set; }
	public bool Triceps1 { get; set; }
	public bool Triceps2 { get; set; }
	public bool Triceps3 { get; set; }
	public bool Triceps4 { get; set; }
	public bool Triceps5 { get; set; }

	public bool BilekEkst0 { get; set; }
	public bool BilekEkst1 { get; set; }
	public bool BilekEkst2 { get; set; }
	public bool BilekEkst3 { get; set; }
	public bool BilekEkst4 { get; set; }
	public bool BilekEkst5 { get; set; }

	public bool BilekFlek0 { get; set; }
	public bool BilekFlek1 { get; set; }
	public bool BilekFlek2 { get; set; }
	public bool BilekFlek3 { get; set; }
	public bool BilekFlek4 { get; set; }
	public bool BilekFlek5 { get; set; }

	public bool ParmAbd0 { get; set; }
	public bool ParmAbd1 { get; set; }
	public bool ParmAbd2 { get; set; }
	public bool ParmAbd3 { get; set; }
	public bool ParmAbd4 { get; set; }
	public bool ParmAbd5 { get; set; }



	// Adale Testleri 2
	public bool Quadriceps0 { get; set; }
	public bool Quadriceps1 { get; set; }
	public bool Quadriceps2 { get; set; }
	public bool Quadriceps3 { get; set; }
	public bool Quadriceps4 { get; set; }
	public bool Quadriceps5 { get; set; }

	public bool Hamstrings0 { get; set; }
	public bool Hamstrings1 { get; set; }
	public bool Hamstrings2 { get; set; }
	public bool Hamstrings3 { get; set; }
	public bool Hamstrings4 { get; set; }
	public bool Hamstrings5 { get; set; }

	public bool TibAnterior0 { get; set; }
	public bool TibAnterior1 { get; set; }
	public bool TibAnterior2 { get; set; }
	public bool TibAnterior3 { get; set; }
	public bool TibAnterior4 { get; set; }
	public bool TibAnterior5 { get; set; }


	public bool EHallucis0 { get; set; }
	public bool EHallucis1 { get; set; }
	public bool EHallucis2 { get; set; }
	public bool EHallucis3 { get; set; }
	public bool EHallucis4 { get; set; }
	public bool EHallucis5 { get; set; }

	public bool GastroSoleus0 { get; set; }
	public bool GastroSoleus1 { get; set; }
	public bool GastroSoleus2 { get; set; }
	public bool GastroSoleus3 { get; set; }
	public bool GastroSoleus4 { get; set; }
	public bool GastroSoleus5 { get; set; }

	// Norovasküler Testleri
	public bool AdsonsPlus { get; set; }
	public bool AdsonsMinus { get; set; }
	public bool AdsonsL { get; set; }
	public bool AdsonsR { get; set; }

	public bool WrightsPlus { get; set; }
	public bool WrightsMinus { get; set; }
	public bool WrightsL { get; set; }
	public bool WrightsR { get; set; }


	public bool TansiyonL { get; set; }
	public bool TansiyonR { get; set; }

	// Dermatoms Testleri 1
	public bool C4N { get; set; }
	public bool C4Hipo { get; set; }
	public bool C4Hipr { get; set; }

	public bool C5N { get; set; }
	public bool C5Hipo { get; set; }
	public bool C5Hipr { get; set; }

	public bool C6N { get; set; }
	public bool C6Hipo { get; set; }
	public bool C6Hipr { get; set; }

	public bool C7N { get; set; }
	public bool C7Hipo { get; set; }
	public bool C7Hipr { get; set; }

	public bool C8N { get; set; }
	public bool C8Hipo { get; set; }
	public bool C8Hipr { get; set; }

	public bool T1N { get; set; }
	public bool T1Hipo { get; set; }
	public bool T1Hipr { get; set; }

	// Dermatoms Testleri 2
	public bool L1N { get; set; }
	public bool L1Hipo { get; set; }
	public bool L1Hipr { get; set; }

	public bool L2N { get; set; }
	public bool L2Hipo { get; set; }
	public bool L2Hipr { get; set; }

	public bool L3N { get; set; }
	public bool L3Hipo { get; set; }
	public bool L3Hipr { get; set; }

	public bool L4N { get; set; }
	public bool L4Hipo { get; set; }
	public bool L4Hipr { get; set; }

	public bool L5N { get; set; }
	public bool L5Hipo { get; set; }
	public bool L5Hipr { get; set; }

	public bool S1N { get; set; }
	public bool S1Hipo { get; set; }
	public bool S1Hipr { get; set; }

	// Dorsal Varsava Testleri
	public bool AdamTestPlus { get; set; }
	public bool AdamTestMinus { get; set; }

	public bool LaterapiFlekPlus {get ; set; }
	public bool LaterapiFlekMinus {get ; set; }

	public bool VarsavaPlus {get ; set; }
	public bool VarsavaMinus {get ; set; }

	// Patolojik Testler
	public bool RhombergPlus { get; set; }
	public bool RhombergMinus { get; set; }
	public bool HoffmanPlus { get; set; }
	public bool HoffmanMinus { get; set; }
	public bool HoffmanL { get; set; }
	public bool HoffmanR { get; set; }

	public bool BabinskiPlus { get; set; }
	public bool BabinskiMinus { get; set; }
	public bool BabinskiL { get; set; }
	public bool BabinskiR { get; set; }

	public bool KlonusPlus { get; set; }
	public bool KlonusMinus { get; set; }
	public bool KlonusL { get; set; }
	public bool KlonusR { get; set; }

	// Karnial Testler
	public bool OcculomotorPlus { get; set; }
	public bool OcculomotorMinus { get; set; }
	public bool GozHrkPlus { get; set; }
	public bool GozHrkMinus { get; set; }

	public bool YutkunmaPlus { get; set; }
	public bool YutkunmaMinus { get; set; }

	public bool ShurgPlus { get; set; }
	public bool SurgMinus { get; set; }

	// Diz Testleri
	public bool KompresyonPlusDiz { get; set; }
	public bool KompresyonMinusDiz { get; set; }
	public bool KompresyonLDiz { get; set; }
	public bool KompresyonRDiz { get; set; }


	public bool DistraksiyonPlusDiz { get; set; }
	public bool DistraksiyonMinusDiz { get; set; }
	public bool DistraksiyonLDiz { get; set; }
	public bool DistraksiyonRDiz { get; set; }

	public bool AntDrawPlus { get; set; }
	public bool AntDrawMinus { get; set; }

	public bool AntDrawL { get; set; }
	public bool AntDrawR { get; set; }


	public bool PostDrawPlus { get; set; }
	public bool PostDrawMinus { get; set; }
	public bool PostDrawL { get; set; }
	public bool PostDrawR { get; set; }

	public bool LastStabilitePlus { get; set; }
	public bool LastStabiliteMinus { get; set; }
	public bool LastStabiliteL { get; set; }
	public bool LastStabiliteR { get; set; }

	public bool MedStabilitePlus { get; set; }
	public bool MedStabiliteMinus { get; set; }
	public bool MedStabiliteL { get; set; }
	public bool MedStabiliteR { get; set; }

	// Omuz Testleri
	public bool TendonitPlus { get; set; }
	public bool TendonitMinus { get; set; }
	public bool TendonitL { get; set; }
	public bool TendonitR { get; set; }
	public bool BursitPlus { get; set; }
	public bool BursitMinus { get; set; }
	public bool BursitL { get; set; }
	public bool BursitR { get; set; }

	public bool SubLukasyonPlus { get; set; }
	public bool SubLukasyonMinus { get; set; }
	public bool SubLukasyonL { get; set; }
	public bool SubLukasyonR { get; set; }

	public bool AdhesivkapsulitPlus { get; set; }
	public bool AdhesivkapsulitMinus { get; set; }
	public bool AdhesivkapsulitL { get; set; }
	public bool AdhesivkapsulitR { get; set; }

}
