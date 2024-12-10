namespace VuqarDoctorBackend.Providers;

public class DoctorProvider(IHttpContextAccessor httpContextAccessor) : IDoctorProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public string GetDoctorId()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        return user?.Claims.FirstOrDefault(c => c.Type == "userId")?.Value!;
    }
}