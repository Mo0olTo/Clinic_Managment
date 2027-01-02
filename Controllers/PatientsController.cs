using Clinic_Managment.DTOs.Patients;
using Clinic_Managment.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clinic_Managment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ProblemDetails))]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<PatientDto>>>GetAll(CancellationToken ct)
        {
            return Ok(await _patientService.GetAllAsync(ct));


        }


        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDto>>GetById(int id , CancellationToken ct)
        {
            var patient = await _patientService.GetByIdAsync(id, ct);
            return patient is null ? NotFound(new {message=$"patient with this id : {id}  not found" }) : Ok(new {message="success" ,patient });           
        }



        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public async Task<ActionResult<PatientDto>> Create(CreatePatientDto dto, CancellationToken ct)
        {
            var patient = await _patientService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
        }



        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public async Task<IActionResult>Update(int id, UpdatePatientDto dto, CancellationToken ct)
        {
            return await _patientService.UpdateAsync(id,dto,ct)? Ok(new {success=true, message = $"patient {dto.FullName} has been updated" })
                                                               : NotFound(new { success = false, message = $"patient with id {id} is not found" });

        }



        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult>Delete(int id, CancellationToken ct)
        {
            return await _patientService.DeleteAsync(id, ct) ? Ok(new { success = true, message = "patient has been Deleted" })
                                                            : NotFound(new
                                                            {
                                                                success = false,
                                                                message = $"patient with id {id} is not found."
                                                            });
        }
    }
}
