namespace VuqarDoctorBackend.Models.DTOs.Auth;

public class VerifyOtpRequest
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string VerificationCode { get; set; } = string.Empty;
}
