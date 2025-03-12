using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using VuqarDoctorBackend;
using VuqarDoctorBackend.Models.DTOs.Treatment;
using VuqarDoctorBackend.Models.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddSwaggerGen();
builder.Services.AddAuthenticationAndAuthorization(builder.Configuration);
builder.Services.AddDomainServices(builder.Configuration);
builder.Services.AddCRMContext(builder.Configuration);
builder.Services.AddCorsHandle();
builder.Services.AddAutoMapper(builder.Configuration);

builder.Services.AddControllers()
	.AddJsonOptions(options =>
	{
		options.JsonSerializerOptions.Converters.Add(new TreatmentRequestConverter());
	});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "uploads")),
    RequestPath = "/uploads"
});


app.UseCors();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
