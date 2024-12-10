using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VuqarDoctorBackend.Models.DTOs.DoctorForm;
using VuqarDoctorBackend.Models.DTOs.Pagination;
using VuqarDoctorBackend.Models.Entities;
using VuqarDoctorBackend.Services.DoctorFormServices;

namespace VuqarDoctorBackend.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class DoctorFormController : ControllerBase
    {
        private readonly IDoctorFormService _doctorFormService;

        public DoctorFormController(IDoctorFormService doctorFormService)
        {
            _doctorFormService = doctorFormService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllForms([FromQuery] PaginationRequest paginationRequest)
        {
            try
            {
                var (forms, paginationMeta) = await _doctorFormService.GetAllForms(paginationRequest);

                return Ok(new
                {
                    Items = forms,
                    Meta = paginationMeta
                });
            }
            catch (Exception ex)
            {

                return StatusCode(500, new { Message = ex.Message });
            }
        }



        // 3. Create a New Form
        [HttpPost]
        public async Task<IActionResult> CreateForm([FromBody] CreateDoctorFormDto form)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var createdForm = await _doctorFormService.CreateForm(form);

                return CreatedAtAction(nameof(GetFormById), new { id = createdForm.Id }, createdForm);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFormById(int id)
        {
            try
            {
                var form = await _doctorFormService.GetFormById(id);

                if (form == null)
                    return NotFound(new { Message = "Form not found." });

                return Ok(form);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }




        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateForm(int id, [FromBody] DoctorForm updatedForm)
        {
            try
            {
                // Servisi çağırarak formu güncelle
                await _doctorFormService.UpdateFormAsync(id, updatedForm);

                // Başarılı olursa 204 (No Content) döndür
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        // 5. Delete a Form
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteForm(int id)
        {
            try
            {
                await _doctorFormService.DeleteForm(id);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

    }
}


