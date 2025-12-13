using Microsoft.AspNetCore.Mvc;
using McmApi.Models;
using McmApi.Services;

namespace McmApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ExamenesController : ControllerBase
{
    private readonly ExamenesService _service;

    public ExamenesController(ExamenesService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var examenes = await _service.GetAllAsync();
        return Ok(examenes);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var examen = await _service.GetByIdAsync(id);
        if (examen == null) return NotFound();
        return Ok(examen);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Examen examen)
    {
        try
        {
            var id = await _service.CreateAsync(examen);
            return Ok(new { message = "Examen creado", id });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Examen examen)
    {
        if (id != examen.ExamenesId) return BadRequest();

        var updated = await _service.UpdateAsync(examen);
        if (!updated) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }



}
