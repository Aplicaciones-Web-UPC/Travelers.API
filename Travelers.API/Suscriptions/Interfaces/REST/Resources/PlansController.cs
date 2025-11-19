using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;
using Travelers.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Travelers.API.Suscriptions.Domain.Model.Aggregate;
using Travelers.API.Suscriptions.Domain.Model.ValueObjects;
using Travelers.API.Suscriptions.Application.Internal.CommandServices;

namespace Travelers.API.Suscriptions.Interfaces.REST.Resources;

/// <summary>
/// Plans REST controller. Permite agregar, consultar, modificar y eliminar planes.
/// </summary>
/// <remarks>
/// Desarrollado por: Juan Carlos Angulo
/// </remarks>
[ApiController]
[Produces("application/json")]
[Route("api/v1/plans")]
[SwaggerTag("Plans management endpoints")]
public class PlansController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly PlanCommandService _service;

    public PlansController(AppDbContext context, PlanCommandService service)
    {
        _context = context;
        _service = service;
    }

    /// <summary>
    /// Obtiene todos los planes.
    /// </summary>
    [HttpGet]
    [SwaggerOperation(Summary = "Get all plans", Description = "Recupera la lista completa de planes (sin isDefault en el response).")]
    [SwaggerResponse(StatusCodes.Status200OK, "OK", typeof(IEnumerable<PlanResource>))]
    [ProducesResponseType(typeof(IEnumerable<PlanResource>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PlanResource>>> GetAllAsync()
    {
        var plans = await _context.Plans.AsNoTracking()
            .Select(p => new PlanResource
            {
                Id = p.Id,
                Name = p.Name,
                MaxUsers = p.MaxUsers,
                MonetizationStrategyId = p.MonetizationStrategyId
            })
            .ToListAsync();

        return Ok(plans);
    }

    /// <summary>
    /// Obtiene un plan por id.
    /// </summary>
    [HttpGet("{id:int}")]
    [SwaggerOperation(Summary = "Get plan by id", Description = "Recupera un plan por su id.")]
    [SwaggerResponse(StatusCodes.Status200OK, "OK", typeof(PlanResource))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Not Found")]
    [ProducesResponseType(typeof(PlanResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PlanResource>> GetByIdAsync(int id)
    {
        var p = await _context.Plans.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NotFound();

        return Ok(new PlanResource
        {
            Id = p.Id,
            Name = p.Name,
            MaxUsers = p.MaxUsers,
            MonetizationStrategyId = p.MonetizationStrategyId
        });
    }

    /// <summary>
    /// Agrega un nuevo plan.
    /// </summary>
    /// <param name="request">Datos del plan</param>
    /// <returns>201 Created con el recurso del plan o error</returns>
    [HttpPost]
    [SwaggerOperation(Summary = "Create a new plan", Description = "Crea un nuevo plan aplicando reglas de negocio: no duplicados por name, maxUsers>0, isDefault único y monetizationStrategyId válido.")]
    [SwaggerResponse(StatusCodes.Status201Created, "Created", typeof(PlanResource))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Bad Request")]
    [SwaggerResponse(StatusCodes.Status409Conflict, "Conflict")]
    [ProducesResponseType(typeof(PlanResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddPlan([FromBody] CreatePlanRequest request)
    {
        try
        {
            var resource = await _service.AddPlanAsync(request);
            return Created($"/api/v1/plans/{resource.Id}", resource);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Actualiza un plan existente.
    /// </summary>
    [HttpPut("{id:int}")]
    [SwaggerOperation(Summary = "Update a plan", Description = "Actualiza los datos de un plan existente aplicando validaciones de negocio.")]
    [SwaggerResponse(StatusCodes.Status200OK, "OK", typeof(PlanResource))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Not Found")]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Bad Request")]
    [SwaggerResponse(StatusCodes.Status409Conflict, "Conflict")]
    [ProducesResponseType(typeof(PlanResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdatePlanRequest request)
    {
        if (!Enum.IsDefined(typeof(EMonetizationStrategy), request.MonetizationStrategyId))
            return BadRequest(new { error = "monetizationStrategyId no es válido." });

        if (request.MaxUsers <= 0) return BadRequest(new { error = "maxUsers debe ser mayor que 0." });
        if (request.IsDefault is < 0 or > 1) return BadRequest(new { error = "isDefault debe ser 0 o 1." });

        var plan = await _context.Plans.FirstOrDefaultAsync(p => p.Id == id);
        if (plan is null) return NotFound();

        var nameExists = await _context.Plans.AnyAsync(p => p.Id != id && p.Name == request.Name);
        if (nameExists) return Conflict(new { error = "Ya existe un plan con el mismo name." });

        await using var tx = await _context.Database.BeginTransactionAsync();

        if (request.IsDefault == 1)
        {
            var defaults = await _context.Plans.Where(p => p.IsDefault == 1 && p.Id != id).ToListAsync();
            foreach (var d in defaults) d.IsDefault = 0;
        }

        plan.Name = request.Name;
        plan.MaxUsers = request.MaxUsers;
        plan.IsDefault = request.IsDefault;
        plan.MonetizationStrategyId = request.MonetizationStrategyId;

        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        var resource = new PlanResource
        {
            Id = plan.Id,
            Name = plan.Name,
            MaxUsers = plan.MaxUsers,
            MonetizationStrategyId = plan.MonetizationStrategyId
        };

        return Ok(resource);
    }

    /// <summary>
    /// Elimina un plan existente.
    /// </summary>
    [HttpDelete("{id:int}")]
    [SwaggerOperation(Summary = "Delete a plan", Description = "Elimina un plan por id.")]
    [SwaggerResponse(StatusCodes.Status204NoContent, "No Content")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Not Found")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var plan = await _context.Plans.FirstOrDefaultAsync(p => p.Id == id);
        if (plan is null) return NotFound();

        _context.Plans.Remove(plan);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
