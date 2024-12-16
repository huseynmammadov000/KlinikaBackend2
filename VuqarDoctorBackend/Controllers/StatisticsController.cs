using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VuqarDoctorBackend.Models.DTOs.Pagination;
using VuqarDoctorBackend.Models.DTOs.Statistics;
using VuqarDoctorBackend.Services.StatisticsService;

namespace VuqarDoctorBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
//[Authorize]
public class StatisticsController(IStatisticsService statisticsService) : ControllerBase
{
    private readonly IStatisticsService _statisticsService = statisticsService;

    [HttpPost("check-password")]
    public async Task<IActionResult> CheckPassword([FromBody] string password)
    {
        if (password is null) return BadRequest("failed");

        var result = await _statisticsService.CheckPassword(password);

        if (!result) return BadRequest("incorrect password");

        return Ok();
    }

    [HttpGet("is-password")]
    public async Task<IActionResult> IsPassword()
    {
        var result  =await _statisticsService.IsPassword();
        return Ok(result);
    }


    [HttpPut("set-statistics-password")]
    public async Task<IActionResult> SetStatisticsPassword([FromBody] SetStatisticsPasswordRequest request)
    {
        var result = await _statisticsService.SetStatisticsPasswordAsync(request);

        if (!result) return BadRequest("Failed to set statistics password.");

        return Ok("Statistics password set successfully.");
    }

    [HttpPut("change-statistics-password")]
    public async Task<IActionResult> ChangeStatisticsPassword([FromBody] ChangeStatisticsPasswordRequest request)
    {
        var result = await _statisticsService.ChangeStatisticsPasswordAsync(request);
        if (!result) return BadRequest("Failed to change statistics password.");

        return Ok("Statistics password changed successfully.");
    }

    [HttpGet("get-general-statistics")]
    public async Task<ActionResult<GeneralStatisticsDto>> GetGeneralStatistics([FromQuery] StatisticsFilterDto filter)
    {
        var statistics = await _statisticsService.GetGeneralStatisticsAsync(filter);
        return Ok(statistics);
    }

    [HttpGet("get-patients-come-from")]
    public async Task<ActionResult<AppealStatisticsDto>> GetPatientsComeFrom([FromQuery] StatisticsFilterDto filter)
    {
        var statistics = await _statisticsService.GetPatientsComeFromAsync(filter);

        return Ok(statistics);
    }

    [HttpGet("get-hospital-prices")]
    public async Task<ActionResult<List<HospitalAppointmentPriceDto>>> GetHospitalPrices([FromQuery] StatisticsFilterDto filter)
    {
        var statistics = await _statisticsService.GetHospitalPricesAsync(filter);
        return Ok(statistics);
    }

    [HttpGet("get-statistics-appointments-with-prices")]
    public async Task<ActionResult<PaginatedListDto<AppointmentPriceDto>>> GetStatisticsAppointmentsWithPrices([FromQuery] StatisticsFilterDto filter, [FromQuery] PaginationRequest request)
    {
        var appointments = await _statisticsService.GetStatisticsAppointmentsWithPricesAsync(filter, request);
        return Ok(appointments);
    }

    [HttpGet("get-hospital-statistics")]
    public async Task<ActionResult<GetHospitalStatisticsResponse>> GetHospitalStatistics([FromQuery] int id)
    {
        try
        {
            var statistics = await _statisticsService.GetHospitalStatistics(id);
            return Ok(statistics);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
