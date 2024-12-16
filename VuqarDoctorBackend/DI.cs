using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using VuqarDoctorBackend.Auth;
using VuqarDoctorBackend.Data;
using VuqarDoctorBackend.DoctorConfiguration;
using VuqarDoctorBackend.Models.Entities;
using VuqarDoctorBackend.Providers;
using VuqarDoctorBackend.Services.AppointmentServices;
using VuqarDoctorBackend.Services.CategoryServices;
using VuqarDoctorBackend.Services.DiagnoseServices;
using VuqarDoctorBackend.Services.DoctorFormServices;
using VuqarDoctorBackend.Services.ExpenseServices;
using VuqarDoctorBackend.Services.HospitalServices;
using VuqarDoctorBackend.Services.MedicineServices;
using VuqarDoctorBackend.Services.PatientServices;
using VuqarDoctorBackend.Services.ProfileServices;
using VuqarDoctorBackend.Services.ReabitoloqServices;
using VuqarDoctorBackend.Services.ServiceServices;
using VuqarDoctorBackend.Services.StatisticsService;
using VuqarDoctorBackend.Services.TreatmentFormServices;
using VuqarDoctorBackend.Services.TreatmentServices;
using VuqarDoctorBackend.Services.VerificationServices;

namespace VuqarDoctorBackend;

public static class DI
{

    #region Authorization

    public static IServiceCollection AddAuthenticationAndAuthorization(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddIdentity<Doctor, IdentityRole>(setup => { })
            .AddEntityFrameworkStores<CRMDbContext>()
            .AddDefaultTokenProviders();

        var jwtConfig = new JwtConfig();
        configuration.GetSection("JWT").Bind(jwtConfig);
        services.AddSingleton(jwtConfig);

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, setup =>
        {
            setup.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = true,
                ValidateIssuer = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidAudience = jwtConfig.Audience,
                ValidIssuer = jwtConfig.Issuer,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig.Secret))
            };
        });

        services.AddAuthorization();

        return services;
    }


    #endregion

    #region DBContext

    public static IServiceCollection AddCRMContext(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<CRMDbContext>(op => op.UseSqlServer(configuration.GetConnectionString("Default"))
        .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));

        services.Configure<IdentityOptions>(options =>
        {
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireDigit = false;
            options.Password.RequiredLength = 6;
        });

        return services;
    }

    #endregion

    #region Services

    public static IServiceCollection AddDomainServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IDoctorProvider, DoctorProvider>();
        services.AddScoped<IVerificationService, VerificationService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IDiagnoseService, DiagnoseService>();
        services.AddScoped<IMedicineService, MedicineService>();
        services.AddScoped<IPatientService, PatientService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IServiceService, ServiceService>();
        services.AddScoped<IStatisticsService, StatisticsService>();
        services.AddScoped<ITreatmentService, TreatmentService>();
        services.AddScoped<ITreatmentFormService, TreatmentFormService>();
        services.AddScoped<IHospitalService, HospitalService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IReabitoloqService, ReabitoloqService>();
        services.AddScoped<IExpenseService, ExpenseService>();
        services.AddScoped<IDoctorFormService, DoctorFormService>();
        DoctorConfig doctorConfig = new()
        {
            MessageApi = configuration.GetSection("MessageApi").Value!
        };
        services.AddSingleton(doctorConfig);
        return services;
    }

    #endregion

    #region Cors
    public static IServiceCollection AddCorsHandle(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddDefaultPolicy(builder =>
            {
                builder.WithOrigins("http://localhost:3000", "http://localhost:5173", "http://localhost:5177", "http://localhost:3001", "http://localhost:5176", "http://localhost:5174", "http://localhost:5175")


					   .AllowAnyHeader()
                       .AllowAnyMethod()
                       .AllowCredentials();
            });
        });

        return services;
    }
    #endregion

}
