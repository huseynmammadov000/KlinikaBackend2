namespace VuqarDoctorBackend.Models.DTOs.DoctorForm
{
    public class GetDoctorFormDto
    {
        public int Id { get; set; }
        public DateTime VisitDate { get; set; }
        public string PatientName { get; set; } = null!;
        public int PatientAge { get; set; }

        public string? Complaint { get; set; } = null!;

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

        public int PatientId { get; set; }
        public string DoctorId { get; set; } = null!;

        public string Phone { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public int Age { get; set; }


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

        public string HospitalName { get; set; } = string.Empty;

    }
}
