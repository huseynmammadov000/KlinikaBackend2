using AutoMapper;
using VuqarDoctorBackend.Models.DTOs.Appointment;
using VuqarDoctorBackend.Models.DTOs.Service;
using VuqarDoctorBackend.Models.Entities;

namespace VuqarDoctorBackend.Mapping
{
	public class AppointmentProfile : Profile
	{
		public AppointmentProfile()
		{
			CreateMap<Appointment, GetAllAppointmentsPaginationResponse>()
				.ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient.FullName))
				.ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Patient.PhoneNumber))
				.ForMember(dest => dest.ServiceNames, opt => opt.MapFrom(src => src.ServiceAppointments.Select(sa => sa.Service.Name).ToList()))
				.ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date.ToString("yyyy-MM-dd")))
				.ForMember(dest => dest.Time, opt => opt.MapFrom(src => src.Date.ToString("HH:mm")))
				.ForMember(dest => dest.Hospital, opt => opt.MapFrom(src => src.Hospital.Name))
				.ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.IsCancelled ? "Cancelled" : src.IsFinished ? "Finished" : "Pending"))
				.ForMember(dest => dest.Payment, opt => opt.MapFrom(src => (int)src.Payment));


			CreateMap<Appointment, GetAppointmentsByDateResponse>()
		   .ForMember(dest => dest.PatientFullName, opt => opt.MapFrom(src => src.Patient.FullName))
		   .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Patient.PhoneNumber))
		   .ForMember(dest => dest.Time, opt => opt.MapFrom(src => src.Date.ToString("HH:mm")))
		   .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.IsCancelled ? "Cancelled" : src.IsFinished ? "Finished" : "Pending"));

			CreateMap<Appointment, GetAppointmentByIdResponse>()
		  .ForMember(dest => dest.Services, opt => opt.MapFrom(src => src.ServiceAppointments.Select(sa => new GetServicesResponse
		  {
			  Id = sa.ServiceId,
			  Name = sa.Service.Name
		  }).ToList()))
		  .ForMember(dest => dest.Date, opt => opt.MapFrom(src => DateOnly.FromDateTime(src.Date)))
		  .ForMember(dest => dest.Time, opt => opt.MapFrom(src => TimeOnly.FromDateTime(src.Date)))
		  .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.IsCancelled ? "Cancelled" : src.IsFinished ? "Finished" : "Pending"));



			CreateMap<CreateAppointmentRequest, Appointment>()
			.ForMember(dest => dest.Date, opt => opt.MapFrom(src =>
				new DateTime(src.Date.Year, src.Date.Month, src.Date.Day, src.Time.Hour, src.Time.Minute, src.Time.Second)))
			.ForMember(dest => dest.IsPending, opt => opt.MapFrom(src => true))
			.ForMember(dest => dest.IsFinished, opt => opt.MapFrom(src => false))
			.ForMember(dest => dest.IsCancelled, opt => opt.MapFrom(src => false));


			CreateMap<UpdateAppointmentRequest, Appointment>()
		   .ForMember(dest => dest.Date, opt => opt.MapFrom(src =>
			   new DateTime(src.Date.Year, src.Date.Month, src.Date.Day, src.Time.Hour, src.Time.Minute, src.Time.Second)))
		   .ForMember(dest => dest.IsCancelled, opt => opt.MapFrom(src => src.Status == "Cancelled"))
		   .ForMember(dest => dest.IsFinished, opt => opt.MapFrom(src => src.Status == "Finished"))
		   .ForMember(dest => dest.IsPending, opt => opt.MapFrom(src => src.Status == "Pending"));


			CreateMap<AddPriceRequest, Appointment>()
		  .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
		  .ForMember(dest => dest.ReabitoloqId, opt => opt.MapFrom(src => src.ReabitoloqId));
		}
	}
}
