using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VuqarDoctorBackend.Models.DTOs.Hospital;
using VuqarDoctorBackend.Services.HospitalServices;

namespace VuqarDoctorBackend.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class HospitalController(IHospitalService hospitalService) : ControllerBase
{
    private readonly IHospitalService _hospitalService = hospitalService;

    [HttpGet("get-hospitals")]
    public async Task<ActionResult<List<GetHospitalResponse>>> GetHospitals()
    {
        var hospitals = await _hospitalService.GetHospitalsAsync();
        return Ok(hospitals);
    }

    [HttpPost("create-hospital")]
    public async Task<IActionResult> CreateHospital([FromBody] CreateHospitalRequest request)
    {
        var result = await _hospitalService.CreateHospitalAsync(request);
        if (result == 0) return BadRequest();
        return Ok(new { id = result });
    }

    [HttpPut("update-hospital/{id}")]
    public async Task<IActionResult> UpdateHospital(int id, [FromBody] UpdateHospitalRequest request)
    {

        var result = await _hospitalService.UpdateHospitalAsync(id, request);
        if (!result) return NotFound();

        return Ok(result);
    }

    [HttpDelete("delete-hospital/{id}")]
    public async Task<IActionResult> DeleteHospital(int id)
    {
        var result = await _hospitalService.DeleteHospitalAsync(id);

        if (!result) return NotFound();

        return Ok("Deleted");
    }

}
