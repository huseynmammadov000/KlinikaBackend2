using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VuqarDoctorBackend.Data;
using VuqarDoctorBackend.Models.DTOs.DoctorForm;
using VuqarDoctorBackend.Models.DTOs.Pagination;
using VuqarDoctorBackend.Models.Entities;
using VuqarDoctorBackend.Providers;


namespace VuqarDoctorBackend.Services.DoctorFormServices
{
    public class DoctorFormService(CRMDbContext context, IDoctorProvider doctorProvider) : IDoctorFormService
    {
        private readonly CRMDbContext _context = context;


        private static int CalculateAge(string birthDateString)
        {
            DateTime birthDate = DateTime.Parse(birthDateString);
            DateTime today = DateTime.Today;

            int age = today.Year - birthDate.Year;

            if (birthDate > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }

        private void MapFormData(CreateDoctorFormDto source, DoctorForm target)
        {
            //target.VisitDate = source.VisitDate;
            target.Complaint = source.Complaint;
            target.PatientName = source.PatientName;
            //target.PatientAge = source.PatientAge;
            target.PainLevel = source.PainLevel;
            target.OldDisease = source.OldDisease;
            target.MedicineIntake = source.MedicineIntake;
            target.HasDiabetes = source.HasDiabetes;
            target.HasAllergy = source.HasAllergy;
            target.HasTrauma = source.HasTrauma;
            target.HasInfection = source.HasInfection;
            target.VitaminD = source.VitaminD;
            target.BloddPressure = source.BloddPressure;
            target.WhenDidItStart = source.WhenDidItStart;
            target.PainFactors = source.PainFactors;
            target.SpreadingAreasPain = source.SpreadingAreasPain;
            target.WhenPainOccurs = source.WhenPainOccurs;
            target.HowLongPainLast = source.HowLongPainLast;
            target.PatientId = source.PatientId;
            target.IsYanma = source.IsYanma;
            target.IsBatma = source.IsBatma;
            target.IsKut = source.IsKut;
            target.IsZonklayici = source.IsZonklayici;
            target.IsAkut = source.IsAkut;
            target.IsXroniki = source.IsXroniki;
            target.painRelievingFactors = source.painRelievingFactors;

            target.RightKnee = source.RightKnee;
            target.LeftKnee = source.LeftKnee;
            target.Back = source.Back;
            target.Neck = source.Neck;
            target.Waist = source.Waist;
            target.RightHeel = source.RightHeel;
            target.LeftHeel = source.LeftHeel;
            target.RightHip = source.RightHip;
            target.LeftHip = source.LeftHip;
            target.Coccyx = source.Coccyx;
            target.RightElbow = source.RightElbow;
            target.LeftElbow = source.LeftElbow;
            target.RightShoulder = source.RightShoulder;
            target.LeftShoulder = source.LeftShoulder;
            target.RightWrist = source.RightWrist;
            target.LeftWrist = source.LeftWrist;
            target.Chin = source.Chin;
            target.RightEar = source.RightEar;
            target.LeftEar = source.LeftEar;
            target.Spine = source.Spine;

        }

        public async Task<GetDoctorFormDto> CreateForm([FromBody] CreateDoctorFormDto form)
        {

            var existingForm = await _context.DoctorForms
               .Include(f => f.Patient)
               .FirstOrDefaultAsync(f => f.PatientId == form.PatientId);

            var patient = existingForm?.Patient ?? await _context.Patients.FindAsync(form.PatientId);

            if (patient == null)
                throw new Exception("Patient not found.");

            DoctorForm doctorForm = new();
            if (existingForm != null)
            {
                MapFormData(form, existingForm);
                _context.DoctorForms.Update(existingForm);
                doctorForm = existingForm;
            }
            else
            {
                var newForm = new DoctorForm();
                MapFormData(form, newForm);
                _context.DoctorForms.Add(newForm);
                await _context.SaveChangesAsync();

                patient.DoctorFormId = newForm.Id;
                _context.Patients.Update(patient);
                await _context.SaveChangesAsync();
            }

            await _context.SaveChangesAsync();

            return new GetDoctorFormDto
            {
                Id = doctorForm.Id,
                PatientName = doctorForm.PatientName,
                Complaint = doctorForm.Complaint,
                PainLevel = doctorForm.PainLevel,
                OldDisease = doctorForm.OldDisease,
                MedicineIntake = doctorForm.MedicineIntake,
                HasDiabetes = doctorForm.HasDiabetes,
                HasAllergy = doctorForm.HasAllergy,
                HasTrauma = doctorForm.HasTrauma,
                HasInfection = doctorForm.HasInfection,
                VitaminD = doctorForm.VitaminD,
                BloddPressure = doctorForm.BloddPressure,
                WhenDidItStart = doctorForm.WhenDidItStart,
                PainFactors = doctorForm.PainFactors,
                painRelievingFactors = doctorForm.painRelievingFactors,
                SpreadingAreasPain = doctorForm.SpreadingAreasPain,
                WhenPainOccurs = doctorForm.WhenPainOccurs,
                HowLongPainLast = doctorForm.HowLongPainLast,
                PatientId = doctorForm.PatientId,
                IsAkut = doctorForm.IsAkut,
                IsXroniki = doctorForm.IsXroniki,
                IsYanma = doctorForm.IsYanma,
                IsBatma = doctorForm.IsBatma,
                IsKut = doctorForm.IsKut,
                IsZonklayici = doctorForm.IsZonklayici,

                RightKnee = doctorForm.RightKnee,
                LeftKnee = doctorForm.LeftKnee,
                Back = doctorForm.Back,
                Neck = doctorForm.Neck,
                Waist = doctorForm.Waist,
                RightHeel = doctorForm.RightHeel,
                LeftHeel = doctorForm.LeftHeel,
                RightHip = doctorForm.RightHip,
                LeftHip = doctorForm.LeftHip,
                Coccyx = doctorForm.Coccyx,
                RightElbow = doctorForm.RightElbow,
                LeftElbow = doctorForm.LeftElbow,
                RightShoulder = doctorForm.RightShoulder,
                LeftShoulder = doctorForm.LeftShoulder,
                RightWrist = doctorForm.RightWrist,
                LeftWrist = doctorForm.LeftWrist,
                Chin = doctorForm.Chin,
                RightEar = doctorForm.RightEar,
                LeftEar = doctorForm.LeftEar,
                Spine = doctorForm.Spine
            };

        }

        public async Task DeleteForm(int id)
        {
            var form = await _context.DoctorForms.FindAsync(id);

            if (form == null)
                throw new KeyNotFoundException("Form not found.");

            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.DoctorFormId == id);
            if (patient != null)
            {
                patient.DoctorFormId = null;
                _context.Patients.Update(patient);
            }

            try
            {
                _context.DoctorForms.Remove(form);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while deleting the form: {ex.Message}");
            }
        }

        public async Task<(List<GetDoctorFormDto>, PaginationMeta)> GetAllForms([FromQuery] PaginationRequest paginationRequest)
        {
            var totalItems = await _context.DoctorForms.CountAsync();

            var forms = await _context.DoctorForms
                .Skip((paginationRequest.Page - 1) * paginationRequest.PageSize)
                .Take(paginationRequest.PageSize)
                .Select(form => new GetDoctorFormDto
                {
                    Id = form.Id,
                    PatientName = form.PatientName,
                    Complaint = form.Complaint,
                    PainLevel = form.PainLevel,
                    OldDisease = form.OldDisease,
                    MedicineIntake = form.MedicineIntake,
                    HasDiabetes = form.HasDiabetes,
                    HasAllergy = form.HasAllergy,
                    HasTrauma = form.HasTrauma,
                    HasInfection = form.HasInfection,
                    VitaminD = form.VitaminD,
                    BloddPressure = form.BloddPressure,
                    WhenDidItStart = form.WhenDidItStart,
                    PainFactors = form.PainFactors,
                    painRelievingFactors = form.painRelievingFactors,
                    IsAkut = form.IsAkut,
                    IsXroniki = form.IsXroniki,
                    IsYanma = form.IsYanma,
                    IsBatma = form.IsBatma,
                    IsKut = form.IsKut,
                    IsZonklayici = form.IsZonklayici,
                    SpreadingAreasPain = form.SpreadingAreasPain,
                    WhenPainOccurs = form.WhenPainOccurs,
                    HowLongPainLast = form.HowLongPainLast,
                    PatientId = form.PatientId,
                    DoctorId = form.DoctorId,

                    RightKnee = form.RightKnee,
                    LeftKnee = form.LeftKnee,
                    Back = form.Back,
                    Neck = form.Neck,
                    Waist = form.Waist,
                    RightHeel = form.RightHeel,
                    LeftHeel = form.LeftHeel,
                    RightHip = form.RightHip,
                    LeftHip = form.LeftHip,
                    Coccyx = form.Coccyx,
                    RightElbow = form.RightElbow,
                    LeftElbow = form.LeftElbow,
                    RightShoulder = form.RightShoulder,
                    LeftShoulder = form.LeftShoulder,
                    RightWrist = form.RightWrist,
                    LeftWrist = form.LeftWrist,
                    Chin = form.Chin,
                    RightEar = form.RightEar,
                    LeftEar = form.LeftEar,
                    Spine = form.Spine,

                    Phone = form.Patient.PhoneNumber,
                    Gender = form.Patient.Gender.ToString(),
                    HospitalName = form.Patient.Hospital.Name
                })
                .ToListAsync();

            // Pagination meta oluştur
            var paginationMeta = new PaginationMeta(
                paginationRequest.Page,
                paginationRequest.PageSize,
                totalItems
            );

            return (forms, paginationMeta);
        }

        public async Task<GetDoctorFormDto?> GetFormById(int id)
        {

            var form = await _context.DoctorForms
                .Include(f => f.Patient)
                .ThenInclude(p => p.Hospital)
                .FirstOrDefaultAsync(f => f.Id == id);


            if (form == null)
                return null;

            return new GetDoctorFormDto
            {
                Id = form.Id,
                PatientName = form.PatientName,
                Complaint = form.Complaint,
                PainLevel = form.PainLevel,
                OldDisease = form.OldDisease,
                MedicineIntake = form.MedicineIntake,
                HasDiabetes = form.HasDiabetes,
                HasAllergy = form.HasAllergy,
                HasTrauma = form.HasTrauma,
                HasInfection = form.HasInfection,
                VitaminD = form.VitaminD,
                BloddPressure = form.BloddPressure,
                WhenDidItStart = form.WhenDidItStart,
                PainFactors = form.PainFactors,
                painRelievingFactors = form.painRelievingFactors,
                IsAkut = form.IsAkut,
                IsXroniki = form.IsXroniki,
                IsYanma = form.IsYanma,
                IsBatma = form.IsBatma,
                IsKut = form.IsKut,
                IsZonklayici = form.IsZonklayici,
                SpreadingAreasPain = form.SpreadingAreasPain,
                WhenPainOccurs = form.WhenPainOccurs,
                HowLongPainLast = form.HowLongPainLast,
                PatientId = form.PatientId,
                DoctorId = form.DoctorId,

                RightKnee = form.RightKnee,
                LeftKnee = form.LeftKnee,
                Back = form.Back,
                Neck = form.Neck,
                Waist = form.Waist,
                RightHeel = form.RightHeel,
                LeftHeel = form.LeftHeel,
                RightHip = form.RightHip,
                LeftHip = form.LeftHip,
                Coccyx = form.Coccyx,
                RightElbow = form.RightElbow,
                LeftElbow = form.LeftElbow,
                RightShoulder = form.RightShoulder,
                LeftShoulder = form.LeftShoulder,
                RightWrist = form.RightWrist,
                LeftWrist = form.LeftWrist,
                Chin = form.Chin,
                RightEar = form.RightEar,
                LeftEar = form.LeftEar,
                Spine = form.Spine,

                Phone = form.Patient.PhoneNumber,
                Gender = form.Patient.Gender.ToString(),
                HospitalName = form.Patient.Hospital.Name
            };
        }

        public async Task UpdateFormAsync(int id, [FromBody] DoctorForm updatedForm)
        {
            if (id != updatedForm.Id)
                throw new ArgumentException("ID mismatch.");

            var form = await _context.DoctorForms.FindAsync(id);

            if (form == null)
                throw new KeyNotFoundException("Form not found.");

            form.PatientName = updatedForm.PatientName;
            form.PainLevel = updatedForm.PainLevel;
            form.HasDiabetes = updatedForm.HasDiabetes;
            form.HasAllergy = updatedForm.HasAllergy;
            form.HasTrauma = updatedForm.HasTrauma;
            form.HasInfection = updatedForm.HasInfection;
            form.VitaminD = updatedForm.VitaminD;
            form.IsYanma = updatedForm.IsYanma;
            form.IsBatma = updatedForm.IsBatma;
            form.IsKut = updatedForm.IsKut;
            form.IsZonklayici = updatedForm.IsZonklayici;
            form.IsAkut = updatedForm.IsAkut;
            form.IsXroniki = updatedForm.IsXroniki;
            form.PainFactors = updatedForm.PainFactors;

            form.RightKnee = updatedForm.RightKnee;
            form.LeftKnee = updatedForm.LeftKnee;
            form.Back = updatedForm.Back;
            form.Neck = updatedForm.Neck;
            form.Waist = updatedForm.Waist;
            form.RightHeel = updatedForm.RightHeel;
            form.LeftHeel = updatedForm.LeftHeel;
            form.RightHip = updatedForm.RightHip;
            form.LeftHip = updatedForm.LeftHip;
            form.Coccyx = updatedForm.Coccyx;
            form.RightElbow = updatedForm.RightElbow;
            form.LeftElbow = updatedForm.LeftElbow;
            form.RightShoulder = updatedForm.RightShoulder;
            form.LeftShoulder = updatedForm.LeftShoulder;
            form.RightWrist = updatedForm.RightWrist;
            form.LeftWrist = updatedForm.LeftWrist;
            form.Chin = updatedForm.Chin;
            form.RightEar = updatedForm.RightEar;
            form.LeftEar = updatedForm.LeftEar;
            form.Spine = updatedForm.Spine;

            try
            {
                _context.DoctorForms.Update(form);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while updating the form: {ex.Message}");
            }
        }


    }
}
