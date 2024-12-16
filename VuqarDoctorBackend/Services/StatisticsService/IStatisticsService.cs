using VuqarDoctorBackend.Models.DTOs.Pagination;
using VuqarDoctorBackend.Models.DTOs.Statistics;

namespace VuqarDoctorBackend.Services.StatisticsService;

public interface IStatisticsService
{
    Task<bool> CheckPassword(string password);
    Task<bool> SetStatisticsPasswordAsync(SetStatisticsPasswordRequest request);
    Task<bool> ChangeStatisticsPasswordAsync(ChangeStatisticsPasswordRequest request);
    Task<GeneralStatisticsDto> GetGeneralStatisticsAsync(StatisticsFilterDto filter);
    Task<AppealStatisticsDto> GetPatientsComeFromAsync(StatisticsFilterDto filter);
    Task<List<HospitalAppointmentPriceDto>> GetHospitalPricesAsync(StatisticsFilterDto filter);
    Task<PaginatedListDto<AppointmentPriceDto>> GetStatisticsAppointmentsWithPricesAsync(StatisticsFilterDto filter, PaginationRequest request);
    Task<bool> IsPassword();
    Task<GetHospitalStatisticsResponse> GetHospitalStatistics(int id);

}
