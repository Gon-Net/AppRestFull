using AppRestFull.Application.DTOs;
using AppRestFull.Application.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace AppRestFull.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
public class PersonController : ControllerBase
{
    private readonly PersonUseCases _useCases;
    private readonly ILogger<PersonController> _logger;

    public PersonController(PersonUseCases useCases, ILogger<PersonController> logger)
    {
        _useCases = useCases;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todas las personas
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PersonDto>>> GetAll()
    {
        try
        {
            _logger.LogInformation("Obteniendo todas las personas");
            var persons = await _useCases.GetAllPersonsAsync();
            return Ok(persons);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener todas las personas");
            return StatusCode(500, new { message = "Error al obtener las personas", error = ex.Message });
        }
    }

    /// <summary>
    /// Obtiene una persona por su ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<PersonDto>> GetById(int id)
    {
        try
        {
            _logger.LogInformation("Obteniendo persona con ID: {Id}", id);
            var person = await _useCases.GetPersonByIdAsync(id);

            if (person == null)
            {
                _logger.LogWarning("Persona con ID {Id} no encontrada", id);
                return NotFound(new { message = $"Persona con ID {id} no encontrada" });
            }

            return Ok(person);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener persona con ID: {Id}", id);
            return StatusCode(500, new { message = "Error al obtener la persona", error = ex.Message });
        }
    }

    /// <summary>
    /// Crea una nueva persona
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<PersonDto>> Create([FromBody] CreatePersonDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Modelo inválido al crear persona");
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Creando nueva persona: {Email}", dto.Email);
            var created = await _useCases.CreatePersonAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear persona");
            return StatusCode(500, new { message = "Error al crear la persona", error = ex.Message });
        }
    }

    /// <summary>
    /// Actualiza una persona existente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<PersonDto>> Update(int id, [FromBody] UpdatePersonDto dto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Modelo inválido al actualizar persona con ID: {Id}", id);
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Actualizando persona con ID: {Id}", id);
            var updated = await _useCases.UpdatePersonAsync(id, dto);

            if (updated == null)
            {
                _logger.LogWarning("Persona con ID {Id} no encontrada para actualizar", id);
                return NotFound(new { message = $"Persona con ID {id} no encontrada" });
            }

            return Ok(updated);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar persona con ID: {Id}", id);
            return StatusCode(500, new { message = "Error al actualizar la persona", error = ex.Message });
        }
    }

    /// <summary>
    /// Elimina una persona
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            _logger.LogInformation("Eliminando persona con ID: {Id}", id);
            var deleted = await _useCases.DeletePersonAsync(id);

            if (!deleted)
            {
                _logger.LogWarning("Persona con ID {Id} no encontrada para eliminar", id);
                return NotFound(new { message = $"Persona con ID {id} no encontrada" });
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar persona con ID: {Id}", id);
            return StatusCode(500, new { message = "Error al eliminar la persona", error = ex.Message });
        }
    }

}
