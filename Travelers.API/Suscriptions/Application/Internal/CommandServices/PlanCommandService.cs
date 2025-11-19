using Microsoft.EntityFrameworkCore;
using Travelers.API.Suscriptions.Domain.Model.Aggregate;
using Travelers.API.Suscriptions.Domain.Model.ValueObjects;
using Travelers.API.Suscriptions.Interfaces.REST.Resources;
using Travelers.API.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace Travelers.API.Suscriptions.Application.Internal.CommandServices;

/// <summary>
/// Application service for Plan commands (CQRS).
/// </summary>
/// <remarks>
/// Desarrollado por: Juan Carlos Angulo
/// </remarks>
public class PlanCommandService
{
    private readonly AppDbContext _context;

    public PlanCommandService(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Adds a new Plan, applying all business rules.
    /// </summary>
    /// <param name="request">CreatePlanRequest DTO</param>
    /// <returns>PlanResource DTO</returns>
    /// <exception cref="ArgumentException">Si alguna regla de negocio falla</exception>
    public async Task<PlanResource> AddPlanAsync(CreatePlanRequest request)
    {
        if (!Enum.IsDefined(typeof(EMonetizationStrategy), request.MonetizationStrategyId))
            throw new ArgumentException("monetizationStrategyId no es válido.");

        if (request.MaxUsers <= 0)
            throw new ArgumentException("maxUsers debe ser mayor que 0.");

        if (request.IsDefault is < 0 or > 1)
            throw new ArgumentException("isDefault debe ser 0 o 1.");

        var nameExists = await _context.Plans.AnyAsync(p => p.Name == request.Name);
        if (nameExists)
            throw new InvalidOperationException("Ya existe un plan con el mismo name.");

        await using var tx = await _context.Database.BeginTransactionAsync();

        if (request.IsDefault == 1)
        {
            var defaults = await _context.Plans.Where(p => p.IsDefault == 1).ToListAsync();
            foreach (var d in defaults) d.IsDefault = 0;
        }

        var plan = new Plan
        {
            Name = request.Name,
            MaxUsers = request.MaxUsers,
            IsDefault = request.IsDefault,
            MonetizationStrategyId = request.MonetizationStrategyId
        };

        _context.Plans.Add(plan);
        await _context.SaveChangesAsync();
        await tx.CommitAsync();

        return new PlanResource
        {
            Id = plan.Id,
            Name = plan.Name,
            MaxUsers = plan.MaxUsers,
            MonetizationStrategyId = plan.MonetizationStrategyId
        };
    }
}

