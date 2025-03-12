using AutoMapper;
using VuqarDoctorBackend.Models.DTOs.Diagnose;
using VuqarDoctorBackend.Models.DTOs.Reabitoloq;
using VuqarDoctorBackend.Models.DTOs.Service;
using VuqarDoctorBackend.Models.DTOs.Treatment;
using VuqarDoctorBackend.Models.DTOs.TreatmentForm;
using VuqarDoctorBackend.Models.Entities;

namespace VuqarDoctorBackend.Mapping
{
	public class TreatmentProfile : Profile
	{
		public TreatmentProfile()
		{
			CreateMap<Treatment, GetTreatmentsResponse>()
	.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
	.ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient.FullName ?? "Unknown"))
	.ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date ?? DateTime.MinValue))
	.ForMember(dest => dest.Hour, opt => opt.MapFrom(src => src.Hour ?? "00"))
	.ForMember(dest => dest.Minute, opt => opt.MapFrom(src => src.Minute ?? "00"))
	.ForMember(dest => dest.ServiceNames, opt => opt.MapFrom(src =>
		src.ServiceTreatments != null && src.ServiceTreatments.Any()
			? src.ServiceTreatments.Select(st => st.Service.Name).ToList()
			: new List<string> { "No Services" }))
	.ForMember(dest => dest.DiagnoseNames, opt => opt.MapFrom(src =>
		src.DiagnoseTreatments != null && src.DiagnoseTreatments.Any()
			? src.DiagnoseTreatments.Select(dt => dt.Diagnose.Name).ToList()
			: new List<string> { "No Diagnoses" }));




			CreateMap<Treatment, GetTreatmentByIdResponse>()
	.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
	.ForMember(dest => dest.PatientId, opt => opt.MapFrom(src => src.PatientId))
	.ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => $"{src.Patient.FullName} - {src.Patient.PhoneNumber}"))
	.ForMember(dest => dest.HospitalId, opt => opt.MapFrom(src => src.HospitalId))
	.ForMember(dest => dest.HospitalName, opt => opt.MapFrom(src => src.Hospital.Name ?? "Unknown"))
	.ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.CategoryId))
	.ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name ?? "N/A"))
	.ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date))
	.ForMember(dest => dest.Hour, opt => opt.MapFrom(src => src.Hour ?? "00"))
	.ForMember(dest => dest.Minute, opt => opt.MapFrom(src => src.Minute ?? "00"))
	.ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Amount))
	.ForMember(dest => dest.RemainingAmount, opt => opt.MapFrom(src => src.RemainingAmount))
	.ForMember(dest => dest.Complaint, opt => opt.MapFrom(src => src.Complaint ?? ""))
	.ForMember(dest => dest.PainLevel, opt => opt.MapFrom(src => src.PainLevel))
	.ForMember(dest => dest.OldDisease, opt => opt.MapFrom(src => src.OldDisease ?? ""))
	.ForMember(dest => dest.MedicineIntake, opt => opt.MapFrom(src => src.MedicineIntake ?? ""))
	.ForMember(dest => dest.HasDiabetes, opt => opt.MapFrom(src => src.HasDiabetes))
	.ForMember(dest => dest.HasAllergy, opt => opt.MapFrom(src => src.HasAllergy))
	.ForMember(dest => dest.HasTrauma, opt => opt.MapFrom(src => src.HasTrauma))
	.ForMember(dest => dest.HasInfection, opt => opt.MapFrom(src => src.HasInfection))
	.ForMember(dest => dest.VitaminD, opt => opt.MapFrom(src => src.VitaminD))
	.ForMember(dest => dest.BloddPressure, opt => opt.MapFrom(src => src.BloddPressure))
	.ForMember(dest => dest.WhenDidItStart, opt => opt.MapFrom(src => src.WhenDidItStart ?? ""))
	.ForMember(dest => dest.PainFactors, opt => opt.MapFrom(src => src.PainFactors ?? ""))
	.ForMember(dest => dest.painRelievingFactors, opt => opt.MapFrom(src => src.painRelievingFactors ?? ""))
	.ForMember(dest => dest.IsAkut, opt => opt.MapFrom(src => src.IsAkut))
	.ForMember(dest => dest.IsXroniki, opt => opt.MapFrom(src => src.IsXroniki))
	.ForMember(dest => dest.IsYanma, opt => opt.MapFrom(src => src.IsYanma))
	.ForMember(dest => dest.IsBatma, opt => opt.MapFrom(src => src.IsBatma))
	.ForMember(dest => dest.IsKut, opt => opt.MapFrom(src => src.IsKut))
	.ForMember(dest => dest.IsZonklayici, opt => opt.MapFrom(src => src.IsZonklayici))
	.ForMember(dest => dest.SpreadingAreasPain, opt => opt.MapFrom(src => src.SpreadingAreasPain ?? ""))
	.ForMember(dest => dest.WhenPainOccurs, opt => opt.MapFrom(src => src.WhenPainOccurs ?? ""))
	.ForMember(dest => dest.HowLongPainLast, opt => opt.MapFrom(src => src.HowLongPainLast ?? ""))
	.ForMember(dest => dest.RightKnee, opt => opt.MapFrom(src => src.RightKnee))
	.ForMember(dest => dest.LeftKnee, opt => opt.MapFrom(src => src.LeftKnee))
	.ForMember(dest => dest.Back, opt => opt.MapFrom(src => src.Back))
	.ForMember(dest => dest.Neck, opt => opt.MapFrom(src => src.Neck))
	.ForMember(dest => dest.Waist, opt => opt.MapFrom(src => src.Waist))
	.ForMember(dest => dest.RightHeel, opt => opt.MapFrom(src => src.RightHeel))
	.ForMember(dest => dest.LeftHeel, opt => opt.MapFrom(src => src.LeftHeel))
	.ForMember(dest => dest.RightHip, opt => opt.MapFrom(src => src.RightHip))
	.ForMember(dest => dest.LeftHip, opt => opt.MapFrom(src => src.LeftHip))
	.ForMember(dest => dest.Coccyx, opt => opt.MapFrom(src => src.Coccyx))
	.ForMember(dest => dest.RightElbow, opt => opt.MapFrom(src => src.RightElbow))
	.ForMember(dest => dest.LeftElbow, opt => opt.MapFrom(src => src.LeftElbow))
	.ForMember(dest => dest.RightShoulder, opt => opt.MapFrom(src => src.RightShoulder))
	.ForMember(dest => dest.LeftShoulder, opt => opt.MapFrom(src => src.LeftShoulder))
	.ForMember(dest => dest.RightWrist, opt => opt.MapFrom(src => src.RightWrist))
	.ForMember(dest => dest.LeftWrist, opt => opt.MapFrom(src => src.LeftWrist))
	.ForMember(dest => dest.Chin, opt => opt.MapFrom(src => src.Chin))
	.ForMember(dest => dest.RightEar, opt => opt.MapFrom(src => src.RightEar))
	.ForMember(dest => dest.LeftEar, opt => opt.MapFrom(src => src.LeftEar))
	.ForMember(dest => dest.Spine, opt => opt.MapFrom(src => src.Spine))
				 .ForMember(dest => dest.Organs, opt => opt.MapFrom(src => src.Organs))
	.ForMember(dest => dest.Services, opt => opt.MapFrom(src => src.ServiceTreatments!.Select(st => new GetServicesResponse
	{
		Id = st.ServiceId,
		Name = st.Service.Name
	}).ToList()))
	.ForMember(dest => dest.Diagnoses, opt => opt.MapFrom(src => src.DiagnoseTreatments.Select(dt => new GetDiagnosesResponse
	{
		Id = dt.DiagnoseId,
		Name = dt.Diagnose.Name
	}).ToList()))
	.ForMember(dest => dest.Reabitoloqs, opt => opt.MapFrom(src => src.ReabitoloqTreatments.Select(rt => new GetReabitoloqsResponse
	{
		Id = rt.ReabitoloqId,
		Name = rt.Reabitoloq.Name
	}).ToList()))
	.ForMember(dest => dest.TreatmentForms, opt => opt.MapFrom(src => src.TreatmentFormContents!.Select(tfc => new TreatmentFormDto
	{
		Id = tfc.TreatmentFormId,
		Name = tfc.TreatmentForm.Name,
		Content = tfc.Content!
	}).ToList()))
	.ForMember(dest => dest.DocumentUrls, opt => opt.MapFrom(src => src.Documents.Select(d => d.Url).ToList()));








			CreateMap<CreateTreatmentRequest, Treatment>()
		   .ForMember(dest => dest.DoctorId, opt => opt.Ignore())
		   .ForMember(dest => dest.ServiceTreatments, opt => opt.Ignore())
		   .ForMember(dest => dest.DiagnoseTreatments, opt => opt.Ignore())
		   .ForMember(dest => dest.ReabitoloqTreatments, opt => opt.Ignore())
		   .ForMember(dest => dest.TreatmentFormContents, opt => opt.Ignore())
		   .ForMember(dest => dest.Documents, opt => opt.Ignore())
		   .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.CategoryId.HasValue ? src.CategoryId : null))
		   .ForMember(dest => dest.ZerbeDalga, opt => opt.MapFrom(src => src.ZerbeDalga))
		   .ForMember(dest => dest.Tens, opt => opt.MapFrom(src => src.Tens))
		   .ForMember(dest => dest.IceDogru, opt => opt.MapFrom(src => src.IceDogru))
		   .ForMember(dest => dest.ColeDogru, opt => opt.MapFrom(src => src.ColeDogru))
		   .ForMember(dest => dest.Saga, opt => opt.MapFrom(src => src.Saga))
		   .ForMember(dest => dest.Sola, opt => opt.MapFrom(src => src.Sola))
		   .ForMember(dest => dest.SkoliozDegree, opt => opt.MapFrom(src => src.SkoliozDegree))
		   .ForMember(dest => dest.Reabilitasiya, opt => opt.MapFrom(src => src.Reabilitasiya))
		   .ForMember(dest => dest.C, opt => opt.MapFrom(src => src.C))
		   .ForMember(dest => dest.S, opt => opt.MapFrom(src => src.S))
		   .ForMember(dest => dest.KifotukDurus, opt => opt.MapFrom(src => src.KifotukDurus))
		   .ForMember(dest => dest.CobbDegree, opt => opt.MapFrom(src => src.CobbDegree))
		   .ForMember(dest => dest.FMS, opt => opt.MapFrom(src => src.FMS))
		   .ForMember(dest => dest.UST, opt => opt.MapFrom(src => src.UST))
		   .ForMember(dest => dest.IqlaTerapiya, opt => opt.MapFrom(src => src.IqlaTerapiya))
		   .ForMember(dest => dest.Traksiya, opt => opt.MapFrom(src => src.Traksiya))
		   .ForMember(dest => dest.IsSkolioz, opt => opt.MapFrom(src => src.IsSkolioz))
		   .ForMember(dest => dest.Kayro, opt => opt.MapFrom(src => src.Kayro))
		   .ForMember(dest => dest.Tekar, opt => opt.MapFrom(src => src.Tekar))
		   .ForMember(dest => dest.PatientId, opt => opt.MapFrom(src => src.PatientId))
		   .ForMember(dest => dest.HospitalId, opt => opt.MapFrom(src => src.HospitalId))
		   .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.PatientName))
		   .ForMember(dest => dest.Complaint, opt => opt.MapFrom(src => src.Complaint))
		   .ForMember(dest => dest.PainLevel, opt => opt.MapFrom(src => src.PainLevel))
		   .ForMember(dest => dest.OldDisease, opt => opt.MapFrom(src => src.OldDisease))
		   .ForMember(dest => dest.MedicineIntake, opt => opt.MapFrom(src => src.MedicineIntake))
		   .ForMember(dest => dest.HasDiabetes, opt => opt.MapFrom(src => src.HasDiabetes))
		   .ForMember(dest => dest.HasAllergy, opt => opt.MapFrom(src => src.HasAllergy))
		   .ForMember(dest => dest.HasTrauma, opt => opt.MapFrom(src => src.HasTrauma))
		   .ForMember(dest => dest.HasInfection, opt => opt.MapFrom(src => src.HasInfection))
		   .ForMember(dest => dest.VitaminD, opt => opt.MapFrom(src => src.VitaminD))
		   .ForMember(dest => dest.BloddPressure, opt => opt.MapFrom(src => src.BloddPressure))
		   .ForMember(dest => dest.WhenDidItStart, opt => opt.MapFrom(src => src.WhenDidItStart))
		   .ForMember(dest => dest.PainFactors, opt => opt.MapFrom(src => src.PainFactors))
		   .ForMember(dest => dest.painRelievingFactors, opt => opt.MapFrom(src => src.painRelievingFactors))
		   .ForMember(dest => dest.SpreadingAreasPain, opt => opt.MapFrom(src => src.SpreadingAreasPain))
		   .ForMember(dest => dest.WhenPainOccurs, opt => opt.MapFrom(src => src.WhenPainOccurs))
		   .ForMember(dest => dest.HowLongPainLast, opt => opt.MapFrom(src => src.HowLongPainLast))
		   .ForMember(dest => dest.IsAkut, opt => opt.MapFrom(src => src.IsAkut))
		   .ForMember(dest => dest.IsXroniki, opt => opt.MapFrom(src => src.IsXroniki))
		   .ForMember(dest => dest.IsYanma, opt => opt.MapFrom(src => src.IsYanma))
		   .ForMember(dest => dest.IsBatma, opt => opt.MapFrom(src => src.IsBatma))
		   .ForMember(dest => dest.IsKut, opt => opt.MapFrom(src => src.IsKut))
		   .ForMember(dest => dest.IsZonklayici, opt => opt.MapFrom(src => src.IsZonklayici))
		   .ForMember(dest => dest.RightKnee, opt => opt.MapFrom(src => src.RightKnee))
		   .ForMember(dest => dest.LeftKnee, opt => opt.MapFrom(src => src.LeftKnee))
		   .ForMember(dest => dest.Back, opt => opt.MapFrom(src => src.Back))
		   .ForMember(dest => dest.Neck, opt => opt.MapFrom(src => src.Neck))
		   .ForMember(dest => dest.Waist, opt => opt.MapFrom(src => src.Waist))
		   .ForMember(dest => dest.RightHeel, opt => opt.MapFrom(src => src.RightHeel))
		   .ForMember(dest => dest.LeftHeel, opt => opt.MapFrom(src => src.LeftHeel))
		   .ForMember(dest => dest.RightHip, opt => opt.MapFrom(src => src.RightHip))
		   .ForMember(dest => dest.LeftHip, opt => opt.MapFrom(src => src.LeftHip))
		   .ForMember(dest => dest.Coccyx, opt => opt.MapFrom(src => src.Coccyx))
		   .ForMember(dest => dest.RightElbow, opt => opt.MapFrom(src => src.RightElbow))
		   .ForMember(dest => dest.LeftElbow, opt => opt.MapFrom(src => src.LeftElbow))
		   .ForMember(dest => dest.RightShoulder, opt => opt.MapFrom(src => src.RightShoulder))
		   .ForMember(dest => dest.LeftShoulder, opt => opt.MapFrom(src => src.LeftShoulder))
		   .ForMember(dest => dest.RightWrist, opt => opt.MapFrom(src => src.RightWrist))
		   .ForMember(dest => dest.LeftWrist, opt => opt.MapFrom(src => src.LeftWrist))
		   .ForMember(dest => dest.Chin, opt => opt.MapFrom(src => src.Chin))
		   .ForMember(dest => dest.RightEar, opt => opt.MapFrom(src => src.RightEar))
		   .ForMember(dest => dest.LeftEar, opt => opt.MapFrom(src => src.LeftEar))
		   .ForMember(dest => dest.Spine, opt => opt.MapFrom(src => src.Spine))
		   .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date))
		   .ForMember(dest => dest.Hour, opt => opt.MapFrom(src => src.Hour))
		   .ForMember(dest => dest.Minute, opt => opt.MapFrom(src => src.Minute))
		   .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Amount))
		   .ForMember(dest => dest.RemainingAmount, opt => opt.MapFrom(src => src.RemainingAmount))
			.ForMember(dest => dest.Organs, opt => opt.MapFrom(src => src.Organs))
			.ForMember(dest => dest.KompresyonPlus, opt => opt.MapFrom(src => src.KompresyonPlus))
	.ForMember(dest => dest.KompresyonMinus, opt => opt.MapFrom(src => src.KompresyonMinus))
	.ForMember(dest => dest.KompresyonL, opt => opt.MapFrom(src => src.KompresyonL))
	.ForMember(dest => dest.KompresyonR, opt => opt.MapFrom(src => src.KompresyonR))

	// Distraksiyon Testleri
	.ForMember(dest => dest.DistraksiyonPlus, opt => opt.MapFrom(src => src.DistraksiyonPlus))
	.ForMember(dest => dest.DistraksiyonMinus, opt => opt.MapFrom(src => src.DistraksiyonMinus))
	.ForMember(dest => dest.DistraksiyonL, opt => opt.MapFrom(src => src.DistraksiyonL))
	.ForMember(dest => dest.DistraksiyonR, opt => opt.MapFrom(src => src.DistraksiyonR))

	// O'Donoghues Testleri
	.ForMember(dest => dest.ODonoghuesPlus, opt => opt.MapFrom(src => src.ODonoghuesPlus))
	.ForMember(dest => dest.ODonoghuesMinus, opt => opt.MapFrom(src => src.ODonoghuesMinus))
	.ForMember(dest => dest.ODonoghuesL, opt => opt.MapFrom(src => src.ODonoghuesL))
	.ForMember(dest => dest.ODonoghuesR, opt => opt.MapFrom(src => src.ODonoghuesR))

	// Omuz Depresyon Testleri
	.ForMember(dest => dest.OmuzDepresyonPlus, opt => opt.MapFrom(src => src.OmuzDepresyonPlus))
	.ForMember(dest => dest.OmuzDepresyonMinus, opt => opt.MapFrom(src => src.OmuzDepresyonMinus))
	.ForMember(dest => dest.OmuzDepresyonL, opt => opt.MapFrom(src => src.OmuzDepresyonL))
	.ForMember(dest => dest.OmuzDepresyonR, opt => opt.MapFrom(src => src.OmuzDepresyonR))

	   .ForMember(dest => dest.SlrPlus, opt => opt.MapFrom(src => src.SlrPlus))
	.ForMember(dest => dest.SlrMinus, opt => opt.MapFrom(src => src.SlrMinus))
	.ForMember(dest => dest.SlrL, opt => opt.MapFrom(src => src.SlrL))
	.ForMember(dest => dest.SlrR, opt => opt.MapFrom(src => src.SlrR))

	// Laseque Testleri
	.ForMember(dest => dest.LasequePlus, opt => opt.MapFrom(src => src.LasequePlus))
	.ForMember(dest => dest.LasequeMinus, opt => opt.MapFrom(src => src.LasequeMinus))
	.ForMember(dest => dest.LasequeL, opt => opt.MapFrom(src => src.LasequeL))
	.ForMember(dest => dest.LasequeR, opt => opt.MapFrom(src => src.LasequeR))

	// Braggrad Testleri
	.ForMember(dest => dest.BraggradPlus, opt => opt.MapFrom(src => src.BraggradPlus))
	.ForMember(dest => dest.BraggradMinus, opt => opt.MapFrom(src => src.BraggradMinus))
	.ForMember(dest => dest.BraggradL, opt => opt.MapFrom(src => src.BraggradL))
	.ForMember(dest => dest.BraggradR, opt => opt.MapFrom(src => src.BraggradR))

	// Fabre Patrick Testleri
	.ForMember(dest => dest.FabrePatrickPlus, opt => opt.MapFrom(src => src.FabrePatrickPlus))
	.ForMember(dest => dest.FabrePatrickMinus, opt => opt.MapFrom(src => src.FabrePatrickMinus))
	.ForMember(dest => dest.FabrePatrickL, opt => opt.MapFrom(src => src.FabrePatrickL))
	.ForMember(dest => dest.FabrePatrickR, opt => opt.MapFrom(src => src.FabrePatrickR))

	// Nachlas Testleri
	.ForMember(dest => dest.NachlasPlus, opt => opt.MapFrom(src => src.NachlasPlus))
	.ForMember(dest => dest.NachlasMinus, opt => opt.MapFrom(src => src.NachlasMinus))
	.ForMember(dest => dest.NachlasL, opt => opt.MapFrom(src => src.NachlasL))
	.ForMember(dest => dest.NachlasR, opt => opt.MapFrom(src => src.NachlasR))

	// Yeomans Testleri
	.ForMember(dest => dest.YeomansPlus, opt => opt.MapFrom(src => src.YeomansPlus))
	.ForMember(dest => dest.YeomansMinus, opt => opt.MapFrom(src => src.YeomansMinus))
	.ForMember(dest => dest.YeomansL, opt => opt.MapFrom(src => src.YeomansL))
	.ForMember(dest => dest.YeomansR, opt => opt.MapFrom(src => src.YeomansR))

	 .ForMember(dest => dest.TopukYurumePlus, opt => opt.MapFrom(src => src.TopukYurumePlus))
	.ForMember(dest => dest.TopukYurumeMinus, opt => opt.MapFrom(src => src.TopukYurumeMinus))
	.ForMember(dest => dest.TopukYurumeL, opt => opt.MapFrom(src => src.TopukYurumeL))
	.ForMember(dest => dest.TopukYurumeR, opt => opt.MapFrom(src => src.TopukYurumeR))

	// Parmak Ucu Yürüyüşü Testleri
	.ForMember(dest => dest.ParmakUcuYurumePlus, opt => opt.MapFrom(src => src.ParmakUcuYurumePlus))
	.ForMember(dest => dest.ParmakUcuYurumeMinus, opt => opt.MapFrom(src => src.ParmakUcuYurumeMinus))
	.ForMember(dest => dest.ParmakUcuYurumeL, opt => opt.MapFrom(src => src.ParmakUcuYurumeL))
	.ForMember(dest => dest.ParmakUcuYurumeR, opt => opt.MapFrom(src => src.ParmakUcuYurumeR))

	// Fleksiyon Testleri
	.ForMember(dest => dest.Fleksiyon50Empty, opt => opt.MapFrom(src => src.Fleksiyon50Empty))
	.ForMember(dest => dest.Fleksiyon50Pull, opt => opt.MapFrom(src => src.Fleksiyon50Pull))
	.ForMember(dest => dest.Fleksiyon50Pain, opt => opt.MapFrom(src => src.Fleksiyon50Pain))

	.ForMember(dest => dest.Ekstansiyon60Empty, opt => opt.MapFrom(src => src.Ekstansiyon60Empty))
	.ForMember(dest => dest.Ekstansiyon60Pull, opt => opt.MapFrom(src => src.Ekstansiyon60Pull))
	.ForMember(dest => dest.Ekstansiyon60Pain, opt => opt.MapFrom(src => src.Ekstansiyon60Pain))

	.ForMember(dest => dest.SolLatfleksiyon45Empty, opt => opt.MapFrom(src => src.SolLatfleksiyon45Empty))
	.ForMember(dest => dest.SolLatfleksiyon45Pull, opt => opt.MapFrom(src => src.SolLatfleksiyon45Pull))
	.ForMember(dest => dest.SolLatfleksiyon45Pain, opt => opt.MapFrom(src => src.SolLatfleksiyon45Pain))

	.ForMember(dest => dest.SagLatFleksiyon45Empty, opt => opt.MapFrom(src => src.SagLatFleksiyon45Empty))
	.ForMember(dest => dest.SagLatFleksiyon45Pull, opt => opt.MapFrom(src => src.SagLatFleksiyon45Pull))
	.ForMember(dest => dest.SagLatFleksiyon45Pain, opt => opt.MapFrom(src => src.SagLatFleksiyon45Pain))

	// Rotasyon Testleri
	.ForMember(dest => dest.Solarotasyon80Empty, opt => opt.MapFrom(src => src.Solarotasyon80Empty))
	.ForMember(dest => dest.Solarotasyon80Pull, opt => opt.MapFrom(src => src.Solarotasyon80Pull))
	.ForMember(dest => dest.Solarotasyon80Pain, opt => opt.MapFrom(src => src.Solarotasyon80Pain))

	.ForMember(dest => dest.SagRotasyon80Empty, opt => opt.MapFrom(src => src.SagRotasyon80Empty))
	.ForMember(dest => dest.SagRotasyon80Pull, opt => opt.MapFrom(src => src.SagRotasyon80Pull))
	.ForMember(dest => dest.SagRotasyon80Pain, opt => opt.MapFrom(src => src.SagRotasyon80Pain))

	.ForMember(dest => dest.Fleksiyon260Empty, opt => opt.MapFrom(src => src.Fleksiyon260Empty))
	.ForMember(dest => dest.Fleksiyon260Pull, opt => opt.MapFrom(src => src.Fleksiyon260Pull))
	.ForMember(dest => dest.Fleksiyon260Pain, opt => opt.MapFrom(src => src.Fleksiyon260Pain))

	.ForMember(dest => dest.Ekstansiyon225Empty, opt => opt.MapFrom(src => src.Ekstansiyon225Empty))
	.ForMember(dest => dest.Ekstansiyon225Pull, opt => opt.MapFrom(src => src.Ekstansiyon225Pull))
	.ForMember(dest => dest.Ekstansiyon225Pain, opt => opt.MapFrom(src => src.Ekstansiyon225Pain))

	.ForMember(dest => dest.SolLatfleksiyon225Empty, opt => opt.MapFrom(src => src.SolLatfleksiyon225Empty))
	.ForMember(dest => dest.SolLatfleksiyon225Pull, opt => opt.MapFrom(src => src.SolLatfleksiyon225Pull))
	.ForMember(dest => dest.SolLatfleksiyon225Pain, opt => opt.MapFrom(src => src.SolLatfleksiyon225Pain))

	.ForMember(dest => dest.SagLatFleksiyon225Empty, opt => opt.MapFrom(src => src.SagLatFleksiyon225Empty))
	.ForMember(dest => dest.SagLatFleksiyon225Pull, opt => opt.MapFrom(src => src.SagLatFleksiyon225Pull))
	.ForMember(dest => dest.SagLatFleksiyon225Pain, opt => opt.MapFrom(src => src.SagLatFleksiyon225Pain))

	// Rotasyon Testleri
	.ForMember(dest => dest.Solarotasyon215Empty, opt => opt.MapFrom(src => src.Solarotasyon215Empty))
	.ForMember(dest => dest.Solarotasyon215Pull, opt => opt.MapFrom(src => src.Solarotasyon215Pull))
	.ForMember(dest => dest.Solarotasyon215Pain, opt => opt.MapFrom(src => src.Solarotasyon215Pain))

	.ForMember(dest => dest.SagRotasyon215Empty, opt => opt.MapFrom(src => src.SagRotasyon215Empty))
	.ForMember(dest => dest.SagRotasyon215Pull, opt => opt.MapFrom(src => src.SagRotasyon215Pull))
	.ForMember(dest => dest.SagRotasyon215Pain, opt => opt.MapFrom(src => src.SagRotasyon215Pain))


	  .ForMember(dest => dest.BicepsN, opt => opt.MapFrom(src => src.BicepsN))
	.ForMember(dest => dest.BicepsHipo, opt => opt.MapFrom(src => src.BicepsHipo))
	.ForMember(dest => dest.BicepsHipr, opt => opt.MapFrom(src => src.BicepsHipr))
	.ForMember(dest => dest.BicepsL, opt => opt.MapFrom(src => src.BicepsL))
	.ForMember(dest => dest.BicepsR, opt => opt.MapFrom(src => src.BicepsR))

	// Triceps Testleri
	.ForMember(dest => dest.TricepsN, opt => opt.MapFrom(src => src.TricepsN))
	.ForMember(dest => dest.TricepsHipo, opt => opt.MapFrom(src => src.TricepsHipo))
	.ForMember(dest => dest.TricepsHipr, opt => opt.MapFrom(src => src.TricepsHipr))
	.ForMember(dest => dest.TricepsL, opt => opt.MapFrom(src => src.TricepsL))
	.ForMember(dest => dest.TricepsR, opt => opt.MapFrom(src => src.TricepsR))

	// Brachioradialis Testleri
	.ForMember(dest => dest.BrachioradialisN, opt => opt.MapFrom(src => src.BrachioradialisN))
	.ForMember(dest => dest.BrachioradialisHipo, opt => opt.MapFrom(src => src.BrachioradialisHipo))
	.ForMember(dest => dest.BrachioradialisHipr, opt => opt.MapFrom(src => src.BrachioradialisHipr))
	.ForMember(dest => dest.BrachioradialisL, opt => opt.MapFrom(src => src.BrachioradialisL))
	.ForMember(dest => dest.BrachioradialisR, opt => opt.MapFrom(src => src.BrachioradialisR))

	// Patella Testleri
	.ForMember(dest => dest.PatellaN, opt => opt.MapFrom(src => src.PatellaN))
	.ForMember(dest => dest.PatellaHipo, opt => opt.MapFrom(src => src.PatellaHipo))
	.ForMember(dest => dest.PatellaHipr, opt => opt.MapFrom(src => src.PatellaHipr))
	.ForMember(dest => dest.PatellaL, opt => opt.MapFrom(src => src.PatellaL))
	.ForMember(dest => dest.PatellaR, opt => opt.MapFrom(src => src.PatellaR))

	// Achilles Testleri
	.ForMember(dest => dest.AchillesN, opt => opt.MapFrom(src => src.AchillesN))
	.ForMember(dest => dest.AchillesHipo, opt => opt.MapFrom(src => src.AchillesHipo))
	.ForMember(dest => dest.AchillesHipr, opt => opt.MapFrom(src => src.AchillesHipr))
	.ForMember(dest => dest.AchillesL, opt => opt.MapFrom(src => src.AchillesL))
	.ForMember(dest => dest.AchillesR, opt => opt.MapFrom(src => src.AchillesR))

	// Adale Testleri 1 - Deltoid
	.ForMember(dest => dest.Deltoid0, opt => opt.MapFrom(src => src.Deltoid0))
	.ForMember(dest => dest.Deltoid1, opt => opt.MapFrom(src => src.Deltoid1))
	.ForMember(dest => dest.Deltoid2, opt => opt.MapFrom(src => src.Deltoid2))
	.ForMember(dest => dest.Deltoid3, opt => opt.MapFrom(src => src.Deltoid3))
	.ForMember(dest => dest.Deltoid4, opt => opt.MapFrom(src => src.Deltoid4))
	.ForMember(dest => dest.Deltoid5, opt => opt.MapFrom(src => src.Deltoid5))

	// Adale Testleri 1 - Biceps
	.ForMember(dest => dest.Biceps0, opt => opt.MapFrom(src => src.Biceps0))
	.ForMember(dest => dest.Biceps1, opt => opt.MapFrom(src => src.Biceps1))
	.ForMember(dest => dest.Biceps2, opt => opt.MapFrom(src => src.Biceps2))
	.ForMember(dest => dest.Biceps3, opt => opt.MapFrom(src => src.Biceps3))
	.ForMember(dest => dest.Biceps4, opt => opt.MapFrom(src => src.Biceps4))
	.ForMember(dest => dest.Biceps5, opt => opt.MapFrom(src => src.Biceps5))

	// Adale Testleri 1 - Triceps
	.ForMember(dest => dest.Triceps0, opt => opt.MapFrom(src => src.Triceps0))
	.ForMember(dest => dest.Triceps1, opt => opt.MapFrom(src => src.Triceps1))
	.ForMember(dest => dest.Triceps2, opt => opt.MapFrom(src => src.Triceps2))
	.ForMember(dest => dest.Triceps3, opt => opt.MapFrom(src => src.Triceps3))
	.ForMember(dest => dest.Triceps4, opt => opt.MapFrom(src => src.Triceps4))
	.ForMember(dest => dest.Triceps5, opt => opt.MapFrom(src => src.Triceps5))

	// Adale Testleri 1 - Bilek Ekstansiyon
	.ForMember(dest => dest.BilekEkst0, opt => opt.MapFrom(src => src.BilekEkst0))
	.ForMember(dest => dest.BilekEkst1, opt => opt.MapFrom(src => src.BilekEkst1))
	.ForMember(dest => dest.BilekEkst2, opt => opt.MapFrom(src => src.BilekEkst2))
	.ForMember(dest => dest.BilekEkst3, opt => opt.MapFrom(src => src.BilekEkst3))
	.ForMember(dest => dest.BilekEkst4, opt => opt.MapFrom(src => src.BilekEkst4))
	.ForMember(dest => dest.BilekEkst5, opt => opt.MapFrom(src => src.BilekEkst5))

	// Adale Testleri 1 - Bilek Fleksiyon
	.ForMember(dest => dest.BilekFlek0, opt => opt.MapFrom(src => src.BilekFlek0))
	.ForMember(dest => dest.BilekFlek1, opt => opt.MapFrom(src => src.BilekFlek1))
	.ForMember(dest => dest.BilekFlek2, opt => opt.MapFrom(src => src.BilekFlek2))
	.ForMember(dest => dest.BilekFlek3, opt => opt.MapFrom(src => src.BilekFlek3))
	.ForMember(dest => dest.BilekFlek4, opt => opt.MapFrom(src => src.BilekFlek4))
	.ForMember(dest => dest.BilekFlek5, opt => opt.MapFrom(src => src.BilekFlek5))

	// Adale Testleri 1 - Parmak Abdüksiyon
	.ForMember(dest => dest.ParmAbd0, opt => opt.MapFrom(src => src.ParmAbd0))
	.ForMember(dest => dest.ParmAbd1, opt => opt.MapFrom(src => src.ParmAbd1))
	.ForMember(dest => dest.ParmAbd2, opt => opt.MapFrom(src => src.ParmAbd2))
	.ForMember(dest => dest.ParmAbd3, opt => opt.MapFrom(src => src.ParmAbd3))
	.ForMember(dest => dest.ParmAbd4, opt => opt.MapFrom(src => src.ParmAbd4))
	.ForMember(dest => dest.ParmAbd5, opt => opt.MapFrom(src => src.ParmAbd5))

	 .ForMember(dest => dest.Quadriceps0, opt => opt.MapFrom(src => src.Quadriceps0))
	.ForMember(dest => dest.Quadriceps1, opt => opt.MapFrom(src => src.Quadriceps1))
	.ForMember(dest => dest.Quadriceps2, opt => opt.MapFrom(src => src.Quadriceps2))
	.ForMember(dest => dest.Quadriceps3, opt => opt.MapFrom(src => src.Quadriceps3))
	.ForMember(dest => dest.Quadriceps4, opt => opt.MapFrom(src => src.Quadriceps4))
	.ForMember(dest => dest.Quadriceps5, opt => opt.MapFrom(src => src.Quadriceps5))

	// Adale Testleri 1 - Hamstrings
	.ForMember(dest => dest.Hamstrings0, opt => opt.MapFrom(src => src.Hamstrings0))
	.ForMember(dest => dest.Hamstrings1, opt => opt.MapFrom(src => src.Hamstrings1))
	.ForMember(dest => dest.Hamstrings2, opt => opt.MapFrom(src => src.Hamstrings2))
	.ForMember(dest => dest.Hamstrings3, opt => opt.MapFrom(src => src.Hamstrings3))
	.ForMember(dest => dest.Hamstrings4, opt => opt.MapFrom(src => src.Hamstrings4))
	.ForMember(dest => dest.Hamstrings5, opt => opt.MapFrom(src => src.Hamstrings5))

	// Adale Testleri 1 - Tibialis Anterior
	.ForMember(dest => dest.TibAnterior0, opt => opt.MapFrom(src => src.TibAnterior0))
	.ForMember(dest => dest.TibAnterior1, opt => opt.MapFrom(src => src.TibAnterior1))
	.ForMember(dest => dest.TibAnterior2, opt => opt.MapFrom(src => src.TibAnterior2))
	.ForMember(dest => dest.TibAnterior3, opt => opt.MapFrom(src => src.TibAnterior3))
	.ForMember(dest => dest.TibAnterior4, opt => opt.MapFrom(src => src.TibAnterior4))
	.ForMember(dest => dest.TibAnterior5, opt => opt.MapFrom(src => src.TibAnterior5))

	// Adale Testleri 1 - Extensor Hallucis
	.ForMember(dest => dest.EHallucis0, opt => opt.MapFrom(src => src.EHallucis0))
	.ForMember(dest => dest.EHallucis1, opt => opt.MapFrom(src => src.EHallucis1))
	.ForMember(dest => dest.EHallucis2, opt => opt.MapFrom(src => src.EHallucis2))
	.ForMember(dest => dest.EHallucis3, opt => opt.MapFrom(src => src.EHallucis3))
	.ForMember(dest => dest.EHallucis4, opt => opt.MapFrom(src => src.EHallucis4))
	.ForMember(dest => dest.EHallucis5, opt => opt.MapFrom(src => src.EHallucis5))

	// Adale Testleri 1 - Gastrocnemius & Soleus
	.ForMember(dest => dest.GastroSoleus0, opt => opt.MapFrom(src => src.GastroSoleus0))
	.ForMember(dest => dest.GastroSoleus1, opt => opt.MapFrom(src => src.GastroSoleus1))
	.ForMember(dest => dest.GastroSoleus2, opt => opt.MapFrom(src => src.GastroSoleus2))
	.ForMember(dest => dest.GastroSoleus3, opt => opt.MapFrom(src => src.GastroSoleus3))
	.ForMember(dest => dest.GastroSoleus4, opt => opt.MapFrom(src => src.GastroSoleus4))
	.ForMember(dest => dest.GastroSoleus5, opt => opt.MapFrom(src => src.GastroSoleus5))

	// Norovasküler Testleri - Adson's Test
	.ForMember(dest => dest.AdsonsPlus, opt => opt.MapFrom(src => src.AdsonsPlus))
	.ForMember(dest => dest.AdsonsMinus, opt => opt.MapFrom(src => src.AdsonsMinus))
	.ForMember(dest => dest.AdsonsL, opt => opt.MapFrom(src => src.AdsonsL))
	.ForMember(dest => dest.AdsonsR, opt => opt.MapFrom(src => src.AdsonsR))

	// Norovasküler Testleri - Wright's Test
	.ForMember(dest => dest.WrightsPlus, opt => opt.MapFrom(src => src.WrightsPlus))
	.ForMember(dest => dest.WrightsMinus, opt => opt.MapFrom(src => src.WrightsMinus))
	.ForMember(dest => dest.WrightsL, opt => opt.MapFrom(src => src.WrightsL))
	.ForMember(dest => dest.WrightsR, opt => opt.MapFrom(src => src.WrightsR))

	// Norovasküler Testleri - Tansiyon
	.ForMember(dest => dest.TansiyonL, opt => opt.MapFrom(src => src.TansiyonL))
	.ForMember(dest => dest.TansiyonR, opt => opt.MapFrom(src => src.TansiyonR))

	// Dermatoms Testleri 1 - C4
	.ForMember(dest => dest.C4N, opt => opt.MapFrom(src => src.C4N))
	.ForMember(dest => dest.C4Hipo, opt => opt.MapFrom(src => src.C4Hipo))
	.ForMember(dest => dest.C4Hipr, opt => opt.MapFrom(src => src.C4Hipr))

	// Dermatoms Testleri 1 - C5
	.ForMember(dest => dest.C5N, opt => opt.MapFrom(src => src.C5N))
	.ForMember(dest => dest.C5Hipo, opt => opt.MapFrom(src => src.C5Hipo))
	.ForMember(dest => dest.C5Hipr, opt => opt.MapFrom(src => src.C5Hipr))

	// Dermatoms Testleri 1 - C6
	.ForMember(dest => dest.C6N, opt => opt.MapFrom(src => src.C6N))
	.ForMember(dest => dest.C6Hipo, opt => opt.MapFrom(src => src.C6Hipo))
	.ForMember(dest => dest.C6Hipr, opt => opt.MapFrom(src => src.C6Hipr))

	// Dermatoms Testleri 1 - C7
	.ForMember(dest => dest.C7N, opt => opt.MapFrom(src => src.C7N))
	.ForMember(dest => dest.C7Hipo, opt => opt.MapFrom(src => src.C7Hipo))
	.ForMember(dest => dest.C7Hipr, opt => opt.MapFrom(src => src.C7Hipr))

	// Dermatoms Testleri 1 - C8
	.ForMember(dest => dest.C8N, opt => opt.MapFrom(src => src.C8N))
	.ForMember(dest => dest.C8Hipo, opt => opt.MapFrom(src => src.C8Hipo))
	.ForMember(dest => dest.C8Hipr, opt => opt.MapFrom(src => src.C8Hipr))

	// Dermatoms Testleri 1 - T1
	.ForMember(dest => dest.T1N, opt => opt.MapFrom(src => src.T1N))
	.ForMember(dest => dest.T1Hipo, opt => opt.MapFrom(src => src.T1Hipo))
	.ForMember(dest => dest.T1Hipr, opt => opt.MapFrom(src => src.T1Hipr))

			.ForMember(dest => dest.L1N, opt => opt.MapFrom(src => src.L1N))
	.ForMember(dest => dest.L1Hipo, opt => opt.MapFrom(src => src.L1Hipo))
	.ForMember(dest => dest.L1Hipr, opt => opt.MapFrom(src => src.L1Hipr))

	// Dermatoms Testleri 1 - L2
	.ForMember(dest => dest.L2N, opt => opt.MapFrom(src => src.L2N))
	.ForMember(dest => dest.L2Hipo, opt => opt.MapFrom(src => src.L2Hipo))
	.ForMember(dest => dest.L2Hipr, opt => opt.MapFrom(src => src.L2Hipr))

	// Dermatoms Testleri 1 - L3
	.ForMember(dest => dest.L3N, opt => opt.MapFrom(src => src.L3N))
	.ForMember(dest => dest.L3Hipo, opt => opt.MapFrom(src => src.L3Hipo))
	.ForMember(dest => dest.L3Hipr, opt => opt.MapFrom(src => src.L3Hipr))

	// Dermatoms Testleri 1 - L4
	.ForMember(dest => dest.L4N, opt => opt.MapFrom(src => src.L4N))
	.ForMember(dest => dest.L4Hipo, opt => opt.MapFrom(src => src.L4Hipo))
	.ForMember(dest => dest.L4Hipr, opt => opt.MapFrom(src => src.L4Hipr))

	// Dermatoms Testleri 1 - L5
	.ForMember(dest => dest.L5N, opt => opt.MapFrom(src => src.L5N))
	.ForMember(dest => dest.L5Hipo, opt => opt.MapFrom(src => src.L5Hipo))
	.ForMember(dest => dest.L5Hipr, opt => opt.MapFrom(src => src.L5Hipr))

	// Dermatoms Testleri 1 - S1
	.ForMember(dest => dest.S1N, opt => opt.MapFrom(src => src.S1N))
	.ForMember(dest => dest.S1Hipo, opt => opt.MapFrom(src => src.S1Hipo))
	.ForMember(dest => dest.S1Hipr, opt => opt.MapFrom(src => src.S1Hipr))

	// Dorsal Varsava Testleri - Adam's Test
	.ForMember(dest => dest.AdamTestPlus, opt => opt.MapFrom(src => src.AdamTestPlus))
	.ForMember(dest => dest.AdamTestMinus, opt => opt.MapFrom(src => src.AdamTestMinus))

	// Dorsal Varsava Testleri - Lateral Flexion Test
	.ForMember(dest => dest.LaterapiFlekPlus, opt => opt.MapFrom(src => src.LaterapiFlekPlus))
	.ForMember(dest => dest.LaterapiFlekMinus, opt => opt.MapFrom(src => src.LaterapiFlekMinus))

	// Dorsal Varsava Testleri - Valsalva Maneuver Test
	.ForMember(dest => dest.VarsavaPlus, opt => opt.MapFrom(src => src.VarsavaPlus))
	.ForMember(dest => dest.VarsavaMinus, opt => opt.MapFrom(src => src.VarsavaMinus))

	 .ForMember(dest => dest.RhombergPlus, opt => opt.MapFrom(src => src.RhombergPlus))
	.ForMember(dest => dest.RhombergMinus, opt => opt.MapFrom(src => src.RhombergMinus))

	// Hoffman Testleri
	.ForMember(dest => dest.HoffmanPlus, opt => opt.MapFrom(src => src.HoffmanPlus))
	.ForMember(dest => dest.HoffmanMinus, opt => opt.MapFrom(src => src.HoffmanMinus))
	.ForMember(dest => dest.HoffmanL, opt => opt.MapFrom(src => src.HoffmanL))
	.ForMember(dest => dest.HoffmanR, opt => opt.MapFrom(src => src.HoffmanR))

	// Babinski Testleri
	.ForMember(dest => dest.BabinskiPlus, opt => opt.MapFrom(src => src.BabinskiPlus))
	.ForMember(dest => dest.BabinskiMinus, opt => opt.MapFrom(src => src.BabinskiMinus))
	.ForMember(dest => dest.BabinskiL, opt => opt.MapFrom(src => src.BabinskiL))
	.ForMember(dest => dest.BabinskiR, opt => opt.MapFrom(src => src.BabinskiR))

	// Klonus Testleri
	.ForMember(dest => dest.KlonusPlus, opt => opt.MapFrom(src => src.KlonusPlus))
	.ForMember(dest => dest.KlonusMinus, opt => opt.MapFrom(src => src.KlonusMinus))
	.ForMember(dest => dest.KlonusL, opt => opt.MapFrom(src => src.KlonusL))
	.ForMember(dest => dest.KlonusR, opt => opt.MapFrom(src => src.KlonusR))

	// Karnial Testleri
	.ForMember(dest => dest.OcculomotorPlus, opt => opt.MapFrom(src => src.OcculomotorPlus))
	.ForMember(dest => dest.OcculomotorMinus, opt => opt.MapFrom(src => src.OcculomotorMinus))
	.ForMember(dest => dest.GozHrkPlus, opt => opt.MapFrom(src => src.GozHrkPlus))
	.ForMember(dest => dest.GozHrkMinus, opt => opt.MapFrom(src => src.GozHrkMinus))

	.ForMember(dest => dest.YutkunmaPlus, opt => opt.MapFrom(src => src.YutkunmaPlus))
	.ForMember(dest => dest.YutkunmaMinus, opt => opt.MapFrom(src => src.YutkunmaMinus))

	.ForMember(dest => dest.ShurgPlus, opt => opt.MapFrom(src => src.ShurgPlus))
	.ForMember(dest => dest.SurgMinus, opt => opt.MapFrom(src => src.SurgMinus))

	.ForMember(dest => dest.KompresyonPlusDiz, opt => opt.MapFrom(src => src.KompresyonPlusDiz))
	.ForMember(dest => dest.KompresyonMinusDiz, opt => opt.MapFrom(src => src.KompresyonMinusDiz))
	.ForMember(dest => dest.KompresyonLDiz, opt => opt.MapFrom(src => src.KompresyonLDiz))
	.ForMember(dest => dest.KompresyonRDiz, opt => opt.MapFrom(src => src.KompresyonRDiz))

	// Distraksiyon Testleri
	.ForMember(dest => dest.DistraksiyonPlusDiz, opt => opt.MapFrom(src => src.DistraksiyonPlusDiz))
	.ForMember(dest => dest.DistraksiyonMinusDiz, opt => opt.MapFrom(src => src.DistraksiyonMinusDiz))
	.ForMember(dest => dest.DistraksiyonLDiz, opt => opt.MapFrom(src => src.DistraksiyonLDiz))
	.ForMember(dest => dest.DistraksiyonRDiz, opt => opt.MapFrom(src => src.DistraksiyonRDiz))

	// Ant Draw Testleri
	.ForMember(dest => dest.AntDrawPlus, opt => opt.MapFrom(src => src.AntDrawPlus))
	.ForMember(dest => dest.AntDrawMinus, opt => opt.MapFrom(src => src.AntDrawMinus))
	.ForMember(dest => dest.AntDrawL, opt => opt.MapFrom(src => src.AntDrawL))
	.ForMember(dest => dest.AntDrawR, opt => opt.MapFrom(src => src.AntDrawR))

	// Post Draw Testleri
	.ForMember(dest => dest.PostDrawPlus, opt => opt.MapFrom(src => src.PostDrawPlus))
	.ForMember(dest => dest.PostDrawMinus, opt => opt.MapFrom(src => src.PostDrawMinus))
	.ForMember(dest => dest.PostDrawL, opt => opt.MapFrom(src => src.PostDrawL))
	.ForMember(dest => dest.PostDrawR, opt => opt.MapFrom(src => src.PostDrawR))

	// Last Stabilite Testleri
	.ForMember(dest => dest.LastStabilitePlus, opt => opt.MapFrom(src => src.LastStabilitePlus))
	.ForMember(dest => dest.LastStabiliteMinus, opt => opt.MapFrom(src => src.LastStabiliteMinus))
	.ForMember(dest => dest.LastStabiliteL, opt => opt.MapFrom(src => src.LastStabiliteL))
	.ForMember(dest => dest.LastStabiliteR, opt => opt.MapFrom(src => src.LastStabiliteR))

	// Med Stabilite Testleri
	.ForMember(dest => dest.MedStabilitePlus, opt => opt.MapFrom(src => src.MedStabilitePlus))
	.ForMember(dest => dest.MedStabiliteMinus, opt => opt.MapFrom(src => src.MedStabiliteMinus))
	.ForMember(dest => dest.MedStabiliteL, opt => opt.MapFrom(src => src.MedStabiliteL))
	.ForMember(dest => dest.MedStabiliteR, opt => opt.MapFrom(src => src.MedStabiliteR))
	 .ForMember(dest => dest.TendonitPlus, opt => opt.MapFrom(src => src.TendonitPlus))
	.ForMember(dest => dest.TendonitMinus, opt => opt.MapFrom(src => src.TendonitMinus))
	.ForMember(dest => dest.TendonitL, opt => opt.MapFrom(src => src.TendonitL))
	.ForMember(dest => dest.TendonitR, opt => opt.MapFrom(src => src.TendonitR))

	// Bursit Testleri
	.ForMember(dest => dest.BursitPlus, opt => opt.MapFrom(src => src.BursitPlus))
	.ForMember(dest => dest.BursitMinus, opt => opt.MapFrom(src => src.BursitMinus))
	.ForMember(dest => dest.BursitL, opt => opt.MapFrom(src => src.BursitL))
	.ForMember(dest => dest.BursitR, opt => opt.MapFrom(src => src.BursitR))

	// SubLukasyon Testleri
	.ForMember(dest => dest.SubLukasyonPlus, opt => opt.MapFrom(src => src.SubLukasyonPlus))
	.ForMember(dest => dest.SubLukasyonMinus, opt => opt.MapFrom(src => src.SubLukasyonMinus))
	.ForMember(dest => dest.SubLukasyonL, opt => opt.MapFrom(src => src.SubLukasyonL))
	.ForMember(dest => dest.SubLukasyonR, opt => opt.MapFrom(src => src.SubLukasyonR))

	// Adhesivkapsulit Testleri
	.ForMember(dest => dest.AdhesivkapsulitPlus, opt => opt.MapFrom(src => src.AdhesivkapsulitPlus))
	.ForMember(dest => dest.AdhesivkapsulitMinus, opt => opt.MapFrom(src => src.AdhesivkapsulitMinus))
	.ForMember(dest => dest.AdhesivkapsulitL, opt => opt.MapFrom(src => src.AdhesivkapsulitL))
	.ForMember(dest => dest.AdhesivkapsulitR, opt => opt.MapFrom(src => src.AdhesivkapsulitR));


			CreateMap<UpdateTreatmentRequest, Treatment>();

		}

	}
}
