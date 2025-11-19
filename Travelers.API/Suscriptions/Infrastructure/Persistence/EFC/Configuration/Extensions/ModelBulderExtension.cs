using Microsoft.EntityFrameworkCore;
using Travelers.API.Suscriptions.Domain.Model.Aggregate;

namespace Travelers.API.Suscriptions.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>
/// Model configuration for Subscriptions bounded context.
/// </summary>
/// <remarks>
/// Desarrollado por: Juan Carlos Angulo
/// </remarks>
public static class ModelBulderExtension
{
    /// <summary>
    /// Apply Plans entity configuration and constraints.
    /// </summary>
    /// <param name="builder">ModelBuilder</param>
    public static void ApplyPlansConfigurations(this ModelBuilder builder)
    {
        builder.Entity<Plan>().ToTable(t =>
        {
            t.HasCheckConstraint("ck_plans_max_users_positive", "max_users > 0");
            t.HasCheckConstraint("ck_plans_is_default_zero_or_one", "is_default in (0,1)");
            t.HasCheckConstraint("ck_plans_monetization_valid", "monetization_strategy_id in (1,2,3,4,5,6,7,8,9)");
        });
        var plan = builder.Entity<Plan>();
        plan.HasKey(p => p.Id);
        plan.Property(p=>p.Name).IsRequired().HasMaxLength(120);
        plan.HasIndex(p=>p.Name).IsUnique();
        plan.Property(p=>p.MaxUsers).IsRequired();
        plan.Property(p=>p.IsDefault).IsRequired();
        plan.Property(p=>p.MonetizationStrategyId).IsRequired();

    }
}