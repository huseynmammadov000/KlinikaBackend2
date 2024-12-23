using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using VuqarDoctorBackend.Data;
using VuqarDoctorBackend.Models.DTOs.Diagnose;
using VuqarDoctorBackend.Models.DTOs.Medicine;
using VuqarDoctorBackend.Models.DTOs.Pagination;
using VuqarDoctorBackend.Models.DTOs.Reabitoloq;
using VuqarDoctorBackend.Models.DTOs.Service;
using VuqarDoctorBackend.Models.DTOs.Treatment;
using VuqarDoctorBackend.Models.DTOs.TreatmentForm;
using VuqarDoctorBackend.Models.Entities;
using VuqarDoctorBackend.Providers;

namespace VuqarDoctorBackend.Services.TreatmentServices;

public class TreatmentService(CRMDbContext context, IDoctorProvider doctorProvider) : ITreatmentService
{
	private readonly CRMDbContext _context = context;
	private readonly IDoctorProvider _doctorProvider = doctorProvider;

	public async Task<PaginatedListDto<GetTreatmentsResponse>> GetTreatmentsAsync(PaginationRequest paginationRequest)
	{
		var doctorId = _doctorProvider.GetDoctorId();
		var query = _context.Treatments
			.Where(t => t.DoctorId == doctorId)
			.Include(t => t.ServiceTreatments)!.ThenInclude(st => st.Service)
			.Include(t => t.DiagnoseTreatments).ThenInclude(dt => dt.Diagnose)
			.Include(t => t.ReabitoloqTreatments).ThenInclude(rt => rt.Reabitoloq)
			.Include(t => t.Patient)
			.AsQueryable();

		var totalItems = await query.CountAsync();
		var treatments = await query
			.Skip((paginationRequest.Page - 1) * paginationRequest.PageSize)
			.Take(paginationRequest.PageSize)
			.ToListAsync();

		var treatmentResponses = treatments.Select(t => new GetTreatmentsResponse
		{
			Id = t.Id,
			PatientName = $"{t.Patient.FullName}",
			Date = t.Date,
			Hour = t.Hour,
			Minute = t.Minute,
			ServiceNames = t.ServiceTreatments!.Select(st => st.Service.Name).ToList(),
			DiagnoseNames = t.DiagnoseTreatments.Select(dt => dt.Diagnose.Name).ToList()
		}).ToList();

		var paginationMeta = new PaginationMeta(paginationRequest.Page, paginationRequest.PageSize, totalItems);

		return new PaginatedListDto<GetTreatmentsResponse>(treatmentResponses, paginationMeta);
	}


	public async Task<GetTreatmentByIdResponse> GetTreatmentByIdAsync(int id)
	{
		var doctorId = _doctorProvider.GetDoctorId();
		var treatment = await _context.Treatments
			.Where(t => t.Id == id && t.DoctorId == doctorId)
			.Include(t => t.Hospital)
			.Include(t => t.Category)
			.Include(t => t.ServiceTreatments)!.ThenInclude(st => st.Service)
			.Include(t => t.DiagnoseTreatments).ThenInclude(dt => dt.Diagnose)
			.Include(t => t.ReabitoloqTreatments).ThenInclude(rt => rt.Reabitoloq)
			.Include(t => t.TreatmentFormContents)!.ThenInclude(tfc => tfc.TreatmentForm)
			.Include(t => t.Documents)
			.Include(t => t.Patient)
			.FirstOrDefaultAsync();



		if (treatment == null) return null!;

		var response = new GetTreatmentByIdResponse
		{
			C = treatment.C,
			S = treatment.S,
			KifotukDurus = treatment.KifotukDurus,
			CobbDegree = treatment.CobbDegree,
			Tekar = treatment.Tekar,
			Traksiya = treatment.Traksiya,
			FMS = treatment.FMS,
			UST = treatment.UST,
			IqlaTerapiya = treatment.IqlaTerapiya,
			IsSkolioz = treatment.IsSkolioz,
			Kayro = treatment.Kayro,
			Saga = treatment.Saga,
			Sola = treatment.Sola,
			Reabilitasiya = treatment.Reabilitasiya,
			SkoliozDegree = treatment.SkoliozDegree,
			ColeDogru = treatment.ColeDogru,
			IceDogru = treatment.IceDogru,
			Tens = treatment.Tens,
			ZerbeDalga = treatment.ZerbeDalga,
			Id = treatment.Id,
			PatientId = treatment.PatientId,
			PatientName = $"{treatment.Patient.FullName} - {treatment.Patient.PhoneNumber}",
			HospitalId = treatment.HospitalId,
			HospitalName = treatment.Hospital.Name,
			CategoryId = treatment.CategoryId,
			CategoryName = treatment.Category?.Name,
			Hour = treatment.Hour,
			Minute = treatment.Minute,
			Date = treatment.Date,
			Amount = treatment.Amount,
			RemainingAmount = treatment.RemainingAmount,

			Complaint = treatment.Complaint,
			PainLevel = treatment.PainLevel,
			OldDisease = treatment.OldDisease,
			MedicineIntake = treatment.MedicineIntake,
			HasDiabetes = treatment.HasDiabetes,
			HasAllergy = treatment.HasAllergy,
			HasTrauma = treatment.HasTrauma,
			HasInfection = treatment.HasInfection,
			VitaminD = treatment.VitaminD,
			BloddPressure = treatment.BloddPressure,
			WhenDidItStart = treatment.WhenDidItStart,
			PainFactors = treatment.PainFactors,
			painRelievingFactors = treatment.painRelievingFactors,
			SpreadingAreasPain = treatment.SpreadingAreasPain,
			WhenPainOccurs = treatment.WhenPainOccurs,
			HowLongPainLast = treatment.HowLongPainLast,
			IsAkut = treatment.IsAkut,
			IsXroniki = treatment.IsXroniki,
			IsYanma = treatment.IsYanma,
			IsBatma = treatment.IsBatma,
			IsKut = treatment.IsKut,
			IsZonklayici = treatment.IsZonklayici,

			RightKnee = treatment.RightKnee,
			LeftKnee = treatment.LeftKnee,
			Back = treatment.Back,
			Neck = treatment.Neck,
			Waist = treatment.Waist,
			RightHeel = treatment.RightHeel,
			LeftHeel = treatment.LeftHeel,
			RightHip = treatment.RightHip,
			LeftHip = treatment.LeftHip,
			Coccyx = treatment.Coccyx,
			RightElbow = treatment.RightElbow,
			LeftElbow = treatment.LeftElbow,
			RightShoulder = treatment.RightShoulder,
			LeftShoulder = treatment.LeftShoulder,
			RightWrist = treatment.RightWrist,
			LeftWrist = treatment.LeftWrist,
			Chin = treatment.Chin,
			RightEar = treatment.RightEar,
			LeftEar = treatment.LeftEar,
			Spine = treatment.Spine,




			Services = treatment.ServiceTreatments!.Select(dt => new GetServicesResponse
			{
				Id = dt.ServiceId,
				Name = dt.Service.Name
			}).ToList(),
			Diagnoses = treatment.DiagnoseTreatments.Select(dt => new GetDiagnosesResponse
			{
				Id = dt.DiagnoseId,
				Name = dt.Diagnose.Name
			}).ToList(),
			Reabitoloqs = treatment.ReabitoloqTreatments.Select(rt => new GetReabitoloqsResponse
			{
				Id = rt.ReabitoloqId,
				Name = rt.Reabitoloq.Name
			}).ToList(),
			TreatmentForms = treatment.TreatmentFormContents!.Select(tfc => new TreatmentFormDto
			{
				Id = tfc.TreatmentFormId,
				Name = tfc.TreatmentForm.Name,
				Content = tfc.Content!
			}).ToList(),
			DocumentUrls = treatment.Documents.Select(d => d.Url).ToList()!
		};

		return response;
	}


	public async Task<bool> CreateTreatmentAsync(CreateTreatmentRequest request)
	{
		try
		{
			var doctorId = _doctorProvider.GetDoctorId();
			var patient = await _context.Patients
				.FirstOrDefaultAsync(p => p.Id == request.PatientId && p.DoctorId == doctorId);

			if (patient == null) return false;



			var treatment = new Treatment
			{
				ZerbeDalga = request.ZerbeDalga,
				Tens = request.Tens,
				IceDogru = request.IceDogru,
				ColeDogru = request.ColeDogru,
				Saga = request.Saga,
				Sola = request.Sola,
				SkoliozDegree = request.SkoliozDegree,
				Reabilitasiya = request.Reabilitasiya,
				C = request.C,
				S = request.S,
				KifotukDurus = request.KifotukDurus,
				CobbDegree = request.CobbDegree,
				FMS = request.FMS,
				UST = request.UST,
				IqlaTerapiya = request.IqlaTerapiya,
				Traksiya = request.Traksiya,
				IsSkolioz = request.IsSkolioz,
				Kayro = request.Kayro,
				Tekar = request.Tekar,
				PatientId = request.PatientId,
				HospitalId = request.HospitalId,


				PatientName = request.PatientName,
				Complaint = request.Complaint,
				PainLevel = request.PainLevel,
				OldDisease = request.OldDisease,
				MedicineIntake = request.MedicineIntake,
				HasDiabetes = request.HasDiabetes,
				HasAllergy = request.HasAllergy,
				HasTrauma = request.HasTrauma,
				HasInfection = request.HasInfection,
				VitaminD = request.VitaminD,
				BloddPressure = request.BloddPressure,
				WhenDidItStart = request.WhenDidItStart,
				PainFactors = request.PainFactors,
				painRelievingFactors = request.painRelievingFactors,
				SpreadingAreasPain = request.SpreadingAreasPain,
				WhenPainOccurs = request.WhenPainOccurs,
				HowLongPainLast = request.HowLongPainLast,
				IsAkut = request.IsAkut,
				IsXroniki = request.IsXroniki,
				IsYanma = request.IsYanma,
				IsBatma = request.IsBatma,
				IsKut = request.IsKut,
				IsZonklayici = request.IsZonklayici,

				RightKnee = request.RightKnee,
				LeftKnee = request.LeftKnee,
				Back = request.Back,
				Neck = request.Neck,
				Waist = request.Waist,
				RightHeel = request.RightHeel,
				LeftHeel = request.LeftHeel,
				RightHip = request.RightHip,
				LeftHip = request.LeftHip,
				Coccyx = request.Coccyx,
				RightElbow = request.RightElbow,
				LeftElbow = request.LeftElbow,
				RightShoulder = request.RightShoulder,
				LeftShoulder = request.LeftShoulder,
				RightWrist = request.RightWrist,
				LeftWrist = request.LeftWrist,
				Chin = request.Chin,
				RightEar = request.RightEar,
				LeftEar = request.LeftEar,
				Spine = request.Spine,
				//CategoryId = request.CategoryId , // Null olmasını destekle


				DoctorId = doctorId,
				Date = request.Date,
				Hour = request.Hour,
				Minute = request.Minute,
				Amount = request.Amount,
				RemainingAmount = request.RemainingAmount,
			};

			if (request.CategoryId != null && request.ServicesId.Any())
			{
				treatment.CategoryId = request.CategoryId;
			}
			else
			{
				treatment.CategoryId = null;
			}
			// Services
			if (request.ServicesId != null && request.ServicesId.Any())
			{
				var services = await _context.Services
					.Where(s => request.ServicesId.Contains(s.Id))
					.ToListAsync();

				foreach (var service in services)
				{
					var serviceTreatment = new ServiceTreatment
					{
						ServiceId = service.Id,
						Treatment = treatment
					};
					_context.ServiceTreatments.Add(serviceTreatment);
					treatment.ServiceTreatments!.Add(serviceTreatment);
				}
			}

			// Diagnoses
			if (request.DiagnoseIds != null && request.DiagnoseIds.Any())
			{
				var diagnoses = await _context.Diagnoses
					.Where(d => request.DiagnoseIds.Contains(d.Id))
					.ToListAsync();

				foreach (var diagnose in diagnoses)
				{
					var diagnoseTreatment = new DiagnoseTreatment
					{
						DiagnoseId = diagnose.Id,
						Treatment = treatment
					};
					_context.DiagnoseTreatments.Add(diagnoseTreatment);
					treatment.DiagnoseTreatments.Add(diagnoseTreatment);
				}
			}

			// Medicines
			if (request.ReabitoloqIds != null && request.ReabitoloqIds.Any())
			{
				var reabitoloqs = await _context.Reabitoloqs
					.Where(r => request.ReabitoloqIds.Contains(r.Id))
					.ToListAsync();

				foreach (var reabitoloq in reabitoloqs)
				{
					var reabitoloqTreatment = new ReabitoloqTreatment
					{
						ReabitoloqId = reabitoloq.Id,
						Treatment = treatment
					};
					_context.ReabitoloqTreatments.Add(reabitoloqTreatment);
					treatment.ReabitoloqTreatments.Add(reabitoloqTreatment);
				}
			}

			// Treatment Forms
			if (request.TreatmentForms != null && request.TreatmentForms.Any())
			{
				foreach (var formDto in request.TreatmentForms)
				{
					var treatmentFormContent = new TreatmentFormContent
					{
						Content = formDto.Content,
						DoctorId = doctorId,
						TreatmentFormId = formDto.TreatmentFormId,
						Treatment = treatment
					};

					_context.TreatmentFormContents.Add(treatmentFormContent);
					treatment.TreatmentFormContents!.Add(treatmentFormContent);
				}
			}

			// Documents
			if (request.DocumentUrls != null && request.DocumentUrls.Any())
			{
				foreach (var documentUrl in request.DocumentUrls)
				{
					var document = new Document
					{
						Url = documentUrl,
						DoctorId = doctorId,
						Treatment = treatment
					};

					_context.Documents.Add(document);
					treatment.Documents.Add(document);
				}
			}

			_context.Treatments.Add(treatment);
			await _context.SaveChangesAsync();
			return true;
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Error in CreateTreatmentAsync: {ex.Message}");
			throw;
		}
	}


	public async Task<bool> UpdateTreatmentAsync(int id, UpdateTreatmentRequest request)
	{
		var doctorId = _doctorProvider.GetDoctorId();
		var treatment = await _context.Treatments
			.Where(t => t.Id == id && t.DoctorId == doctorId)
			.Include(t => t.ServiceTreatments)
			.Include(t => t.DiagnoseTreatments)
			.Include(t => t.ReabitoloqTreatments)
			.Include(t => t.TreatmentFormContents)
			.Include(t => t.Documents)
			.FirstOrDefaultAsync();

		if (treatment == null) return false;

		treatment.ZerbeDalga = request.ZerbeDalga;
		treatment.Tens = request.Tens;
		treatment.C = request.C;
		treatment.S = request.S;
		treatment.KifotukDurus = request.KifotukDurus;
		treatment.SkoliozDegree = request.SkoliozDegree;
		treatment.Reabilitasiya = request.Reabilitasiya;
		treatment.Saga = request.Saga;
		treatment.Sola = request.Sola;
		treatment.IceDogru = request.IceDogru;
		treatment.ColeDogru = request.ColeDogru;
		treatment.CobbDegree = request.CobbDegree;
		treatment.FMS = request.FMS;
		treatment.UST = request.UST;
        treatment.IqlaTerapiya = request.IqlaTerapiya;
		treatment.Traksiya = request.Traksiya;
		treatment.IsSkolioz = request.IsSkolioz;
		treatment.Kayro = request.Kayro;
		treatment.Tekar = request.Tekar;
		treatment.PatientId = request.PatientId;
		treatment.HospitalId = request.HospitalId;
		treatment.Date = request.Date;
		treatment.Hour = request.Hour;
		treatment.Minute = request.Minute;
		treatment.PatientName = request.PatientName;
		treatment.Amount = request.Amount;
		treatment.RemainingAmount = request.RemainingAmount;

		treatment.Complaint = request.Complaint;
		treatment.PainLevel = request.PainLevel;
		treatment.OldDisease = request.OldDisease;
		treatment.MedicineIntake = request.MedicineIntake;
		treatment.HasDiabetes = request.HasDiabetes;
		treatment.HasAllergy = request.HasAllergy;
		treatment.HasTrauma = request.HasTrauma;
		treatment.HasInfection = request.HasInfection;
		treatment.VitaminD = request.VitaminD;
		treatment.BloddPressure = request.BloddPressure;
		treatment.WhenDidItStart = request.WhenDidItStart;
		treatment.PainFactors = request.PainFactors;
		treatment.painRelievingFactors = request.painRelievingFactors;
		treatment.SpreadingAreasPain = request.SpreadingAreasPain;
		treatment.WhenPainOccurs = request.WhenPainOccurs;
		treatment.HowLongPainLast = request.HowLongPainLast;
		treatment.IsAkut = request.IsAkut;
		treatment.IsXroniki = request.IsXroniki;
		treatment.IsYanma = request.IsYanma;
		treatment.IsBatma = request.IsBatma;
		treatment.IsKut = request.IsKut;
		treatment.IsZonklayici = request.IsZonklayici;
		treatment.RightKnee = request.RightKnee;
		treatment.LeftKnee = request.LeftKnee;
		treatment.Back = request.Back;
		treatment.Neck = request.Neck;
		treatment.Waist = request.Waist;
		treatment.RightHeel = request.RightHeel;
		treatment.LeftHeel = request.LeftHeel;
		treatment.RightHip = request.RightHip;
		treatment.LeftHip = request.LeftHip;
		treatment.Coccyx = request.Coccyx;
		treatment.RightElbow = request.RightElbow;
		treatment.LeftElbow = request.LeftElbow;
		treatment.RightShoulder = request.RightShoulder;
		treatment.LeftShoulder = request.LeftShoulder;
		treatment.RightWrist = request.RightWrist;
		treatment.LeftWrist = request.LeftWrist;
		treatment.Chin = request.Chin;
		treatment.RightEar = request.RightEar;
		treatment.LeftEar = request.LeftEar;
		treatment.Spine = request.Spine;

		var existingServiceIds = treatment.ServiceTreatments!.Select(st => st.ServiceId).ToList();
		var newServiceIds = request.ServiceIds.Except(existingServiceIds).ToList();
		var removedServiceIds = existingServiceIds.Except(request.ServiceIds).ToList();
		if (request.CategoryId != 0)
		{
			var isValidCategory = await _context.Categories.AnyAsync(c => c.Id == request.CategoryId);
			if (!isValidCategory)
			{
				throw new InvalidOperationException("The specified category does not exist.");
			}

			treatment.CategoryId = request.CategoryId;
		}
		else
		{
			treatment.CategoryId = null; // Null yap
		}

		// Remove services
		foreach (var serviceId in removedServiceIds)
		{
			var serviceTreatment = treatment.ServiceTreatments!.FirstOrDefault(st => st.ServiceId == serviceId);
			if (serviceTreatment != null)
			{
				_context.ServiceTreatments.Remove(serviceTreatment);
			}
		}
		// Add new services
		foreach (var serviceId in newServiceIds)
		{
			var serviceTreatment = new ServiceTreatment
			{
				ServiceId = serviceId,
				TreatmentId = treatment.Id
			};
			_context.ServiceTreatments.Add(serviceTreatment);
			treatment.ServiceTreatments!.Add(serviceTreatment);
		}

		// Update DiagnoseTreatments
		var existingDiagnoseIds = treatment.DiagnoseTreatments.Select(dt => dt.DiagnoseId).ToList();
		var newDiagnoseIds = request.DiagnoseIds.Except(existingDiagnoseIds).ToList();
		var removedDiagnoseIds = existingDiagnoseIds.Except(request.DiagnoseIds).ToList();

		foreach (var diagnoseId in removedDiagnoseIds)
		{
			var diagnoseTreatment = treatment.DiagnoseTreatments.FirstOrDefault(dt => dt.DiagnoseId == diagnoseId);
			if (diagnoseTreatment != null)
			{
				_context.DiagnoseTreatments.Remove(diagnoseTreatment);
			}
		}

		foreach (var diagnoseId in newDiagnoseIds)
		{
			var diagnoseTreatment = new DiagnoseTreatment
			{
				DiagnoseId = diagnoseId,
				TreatmentId = treatment.Id
			};
			_context.DiagnoseTreatments.Add(diagnoseTreatment);
		}

		// Update MedicineTreatments
		var existingReabitoloqIds = treatment.ReabitoloqTreatments.Select(rt => rt.ReabitoloqId).ToList();
		var newReabitoloqIds = request.ReabitoloqIds.Except(existingReabitoloqIds).ToList();
		var removedReabitloqIds = existingReabitoloqIds.Except(request.ReabitoloqIds).ToList();

		foreach (var reabitoloqId in removedReabitloqIds)
		{
			var reabitoloqTreatment = treatment.ReabitoloqTreatments.FirstOrDefault(rt => rt.ReabitoloqId == reabitoloqId);
			if (reabitoloqTreatment != null)
			{
				_context.ReabitoloqTreatments.Remove(reabitoloqTreatment);
			}
		}

		foreach (var reabitoloqId in newReabitoloqIds)
		{
			var reabitoloqTreatment = new ReabitoloqTreatment
			{
				ReabitoloqId = reabitoloqId,
				TreatmentId = treatment.Id
			};
			_context.ReabitoloqTreatments.Add(reabitoloqTreatment);
		}

		// Update TreatmentFormContents
		var existingFormContents = treatment.TreatmentFormContents!.ToList();
		var requestFormContents = request.TreatmentForms.ToList();

		foreach (var existingFormContent in existingFormContents)
		{
			var matchingFormContent = requestFormContents.FirstOrDefault(rfc => rfc.TreatmentFormId == existingFormContent.TreatmentFormId);

			if (matchingFormContent == null)
			{
				_context.TreatmentFormContents.Remove(existingFormContent);
			}
			else
			{
				existingFormContent.Content = matchingFormContent.Content;
				_context.TreatmentFormContents.Update(existingFormContent);
				requestFormContents.Remove(matchingFormContent);
			}
		}

		foreach (var newFormContent in requestFormContents)
		{
			var treatmentFormContent = new TreatmentFormContent
			{
				Content = newFormContent.Content,
				DoctorId = doctorId,
				TreatmentFormId = newFormContent.TreatmentFormId,
				TreatmentId = treatment.Id
			};
			_context.TreatmentFormContents.Add(treatmentFormContent);
		}

		// Update Documents
		var existingDocumentUrls = treatment.Documents.Select(d => d.Url).ToList();
		var newDocumentUrls = request.DocumentUrls!.Except(existingDocumentUrls).ToList();
		var removedDocumentUrls = existingDocumentUrls.Except(request.DocumentUrls ?? new List<string>()).ToList();

		foreach (var documentUrl in removedDocumentUrls)
		{
			var document = treatment.Documents.FirstOrDefault(d => d.Url == documentUrl);
			if (document != null)
			{
				var uri = new Uri(document.Url!);
				var fileName = Path.GetFileName(uri.LocalPath);
				var filePath = Path.Combine(Directory.GetCurrentDirectory(), "uploads", fileName);

				if (System.IO.File.Exists(filePath))
				{
					System.IO.File.Delete(filePath);
				}

				_context.Documents.Remove(document);
			}
		}

		foreach (var documentUrl in newDocumentUrls)
		{
			var document = new Document
			{
				Url = documentUrl,
				DoctorId = doctorId,
				TreatmentId = treatment.Id
			};
			_context.Documents.Add(document);
			treatment.Documents.Add(document);
		}

		_context.Entry(treatment).State = EntityState.Modified;

		await _context.SaveChangesAsync();
		return true;
	}


	public async Task<bool> DeleteTreatmentAsync(int id)
	{
		var doctorId = _doctorProvider.GetDoctorId();
		var treatment = await _context.Treatments
			.Where(t => t.Id == id && t.DoctorId == doctorId)
			.Include(t => t.Documents)
			.Include(t => t.TreatmentFormContents)
			.FirstOrDefaultAsync();

		if (treatment == null) return false;

		foreach (var document in treatment.Documents)
		{
			var fileUrl = document.Url;
			var uri = new Uri(fileUrl!);
			var fileName = Path.GetFileName(uri.LocalPath);
			var filePath = Path.Combine(Directory.GetCurrentDirectory(), "uploads", fileName);

			if (System.IO.File.Exists(filePath))
			{
				System.IO.File.Delete(filePath);
			}
		}

		_context.Documents.RemoveRange(treatment.Documents);

		_context.TreatmentFormContents.RemoveRange(treatment.TreatmentFormContents!);

		_context.Treatments.Remove(treatment);
		await _context.SaveChangesAsync();
		return true;
	}

}
