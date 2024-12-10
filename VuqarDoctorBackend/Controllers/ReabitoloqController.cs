using Microsoft.AspNetCore.Mvc;
using VuqarDoctorBackend.Models.DTOs.Reabitoloq;
using VuqarDoctorBackend.Services.ReabitoloqServices;

namespace VuqarDoctorBackend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReabitoloqController(IReabitoloqService reabitoloqService) : ControllerBase
{
    private readonly IReabitoloqService _reabitoloqService = reabitoloqService;

    [HttpGet("get-reabitoloqs")]
    public async Task<ActionResult<List<GetReabitoloqsResponse>>> GetReabitoloqs()
    {
        var reabitoloqs = await _reabitoloqService.GetReabitoloqsAsync();
        return Ok(reabitoloqs);
    }

    [HttpPost("create-reabitoloq")]
    public async Task<IActionResult> CreateReabitoloq([FromBody] CreateReabitoloqRequest request)
    {
        var result = await _reabitoloqService.CreateReabitoloqAsync(request);
        if (result == 0) return BadRequest();
        return Ok(new { id = result });
    }

    [HttpPut("update-reabitoloq/{id}")]
    public async Task<IActionResult> UpdateReabitoloq(int id, [FromBody] UpdateReabitoloqRequest request)
    {


        var result = await _reabitoloqService.UpdateReabitoloqAsync(id, request);
        if (!result) return NotFound();

        return Ok();
    }

    [HttpDelete("delete-reabitoloq/{id}")]
    public async Task<IActionResult> DeleteReabitoloq(int id)
    {
        var result = await _reabitoloqService.DeleteReabitoloqAsync(id);
        if (!result) return NotFound();


        return Ok("Deleted");
    }
}
