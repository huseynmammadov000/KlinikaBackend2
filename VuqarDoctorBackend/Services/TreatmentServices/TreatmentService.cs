using AutoMapper;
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

public class TreatmentService(CRMDbContext context, IDoctorProvider doctorProvider,IMapper mapper) : ITreatmentService
{
	private readonly CRMDbContext _context = context;
	private readonly IDoctorProvider _doctorProvider = doctorProvider;
	private readonly IMapper _mapper = mapper;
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

		var treatmentResponses = _mapper.Map<List<GetTreatmentsResponse>>(treatments);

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

		var response = _mapper.Map<GetTreatmentByIdResponse>(treatment);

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



			var treatment = _mapper.Map<Treatment>(request);
			treatment.DoctorId = doctorId;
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

		_mapper.Map(request, treatment);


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
