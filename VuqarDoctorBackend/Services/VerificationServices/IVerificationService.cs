namespace VuqarDoctorBackend.Services.VerificationServices;

public interface IVerificationService
{
    Task<string> SendVerificationCodeAsync(string phoneNumber, string code);
    string GenerateCode(int length);
    Task<bool> ValidateVerificationCode(string phoneNumber, string code);
}