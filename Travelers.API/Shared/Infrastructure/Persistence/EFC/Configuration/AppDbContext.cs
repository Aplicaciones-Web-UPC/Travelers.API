/*
using Travelers.API.IAM.Domain.Model.Aggregates;
using Travelers.API.IAM.Infrastructure.Persistence.EFC.Configuration.Extensions;
using Travelers.API.Profiles.Infrastructure.Persistence.EFC.Configuration.Extensions;
using Travelers.API.Publishing.Infrastructure.Persistence.EFC.Configuration.Extensions;
*/
using Travelers.API.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;
using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;
using Travelers.API.Suscriptions.Domain.Model.Aggregate;
using Travelers.API.Suscriptions.Domain.Model.Entities;
using Travelers.API.Suscriptions.Infrastructure.Persistence.EFC.Configuration.Extensions;

namespace Travelers.API.Shared.Infrastructure.Persistence.EFC.Configuration;

/// <summary>
/// Application database context for Travelers API.
/// </summary>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
   /// <summary>
   /// Plans aggregate set.
   /// </summary>
   public DbSet<Plan> Plans => Set<Plan>();
   
   /// <summary>
   /// Configures the DbContext options.
   /// </summary>
   /// <param name="builder">DbContext options builder</param>
   protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        builder.AddCreatedUpdatedInterceptor();
        base.OnConfiguring(builder);
    }

   /// <summary>
   /// Creates the database model using Fluent API.
   /// </summary>
   /// <param name="builder">Model builder</param>
   protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        /*
        // Publishing Context
        builder.ApplyPublishingConfiguration();
        // Profiles Context
        builder.ApplyProfilesConfiguration();
        
        // IAM Context
        builder.ApplyIamConfiguration();
        */
        // General Naming Convention for the database objects
        builder.ApplyPlansConfigurations();
        builder.UseSnakeCaseNamingConvention();
    }
    
    /// <summary>
    /// Persists changes asynchronously updating audit timestamps.
    /// </summary>
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}