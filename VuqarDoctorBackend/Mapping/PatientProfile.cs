using AutoMapper;
using VuqarDoctorBackend.Models.DTOs.Appointment;
using VuqarDoctorBackend.Models.DTOs.Patient;
using VuqarDoctorBackend.Models.DTOs.Treatment;
using VuqarDoctorBackend.Models.Entities;

namespace VuqarDoctorBackend.Mapping
{
	public class PatientProfile : Profile
	{
		public PatientProfile()
		{
			CreateMap<Patient, GetAllPatientsResponse>()
		   .ForMember(dest => dest.Hospital, opt => opt.MapFrom(src => src.Hospital.Name))
		   .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.PhoneNumber))
		   .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
		   .ForMember(dest => dest.Age, opt => opt.MapFrom(src => src.BirthDate.HasValue
			   ? DateTime.Now.Year - src.BirthDate.Value.Year
			   : 0));




			CreateMap<Patient, GetPatientByIdResponse>()
		   .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
		   .ForMember(dest => dest.HospitalName, opt => opt.MapFrom(src => src.Hospital != null ? src.Hospital.Name : "Unknown"))
		   .ForMember(dest => dest.Insurance, opt => opt.MapFrom(src => src.Insurance ?? "Not Provided"))
		   .ForMember(dest => dest.DoctorReferral, opt => opt.MapFrom(src => src.DoctorReferral ?? "N/A"))
		   .ForMember(dest => dest.DoctorId, opt => opt.MapFrom(src => src.DoctorId ?? ""))
		   .ForMember(dest => dest.Appointments, opt => opt.MapFrom(src => src.Appointments))
		   .ForMember(dest => dest.Treatments, opt => opt.MapFrom(src => src.Treatments));

			CreateMap<Appointment, AppointmentDto>()
				.ForMember(dest => dest.Status, opt => opt.MapFrom(src =>
					src.IsCancelled ? "Cancelled" : src.IsFinished ? "Finished" : "Pending"));

			CreateMap<Treatment, TreatmentDto>()
				.ForMember(dest => dest.ServicesName, opt => opt.MapFrom(src =>
					src.ServiceTreatments.Select(st => st.Service.Name).ToList()));




			CreateMap<CreatePatientDto, Patient>()
		.ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
		.ForMember(dest => dest.Insurance, opt => opt.MapFrom(src => src.Insurance ?? "Not Provided"))
		.ForMember(dest => dest.DoctorReferral, opt => opt.MapFrom(src => src.DoctorReferral ?? "N/A"))
		.ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
		.ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
		.ForMember(dest => dest.HospitalId, opt => opt.MapFrom(src => src.HospitalId))
		.ForMember(dest => dest.BirthDate, opt => opt.MapFrom(src => src.Birthday));


			CreateMap<UpdatePatientRequest, Patient>()
				.ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
				.ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
				.ForMember(dest => dest.HospitalId, opt => opt.MapFrom(src => src.HospitalId))
				.ForMember(dest => dest.BirthDate, opt => opt.MapFrom(src => src.BirthDay))
				.ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
				.ForMember(dest => dest.Insurance, opt => opt.MapFrom(src => src.Insurance ?? "Not Provided"))
				.ForMember(dest => dest.DoctorReferral, opt => opt.MapFrom(src => src.DoctorReferral ?? "N/A"));


		}
	}
}
