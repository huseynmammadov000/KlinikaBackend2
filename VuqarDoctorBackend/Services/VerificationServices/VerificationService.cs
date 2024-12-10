using Microsoft.EntityFrameworkCore;
using VuqarDoctorBackend.Data;
using VuqarDoctorBackend.DoctorConfiguration;

namespace VuqarDoctorBackend.Services.VerificationServices;

public class VerificationService(CRMDbContext context, DoctorConfig config) : IVerificationService
{
    private static readonly HttpClient client = new();
    private readonly DoctorConfig _config = config;
    private readonly CRMDbContext _context = context;

    public async Task<string> SendVerificationCodeAsync(string phoneNumber, string message)
    {

        var apiUrl = $"{_config.MessageApi}&gsm={phoneNumber}&text={message}";
        var response = await client.GetAsync(apiUrl);

        if (!response.IsSuccessStatusCode) return $"Bad request {response.StatusCode}";
        return "Ok";
    }

    public string GenerateCode(int length)
    {
        int minValue = (int)Math.Pow(10, length - 1);
        int maxValue = (int)Math.Pow(10, length) - 1;

        return new Random().Next(minValue, maxValue + 1).ToString();
    }

    public async Task<bool> ValidateVerificationCode(string phoneNumber, string code)
    {
        var doctor = await _context.Users.FirstOrDefaultAsync(d => d.PhoneNumber == phoneNumber);
        if (doctor!.OTP == code)
            return true;
        return false;

    }
}