namespace Travelers.API.Suscriptions.Domain.Model.ValueObjects;

/// <summary>
/// Monetization strategies supported for plans.
/// </summary>
/// <remarks>
/// Implementado por: [Tu Nombre y Apellidos]
/// </remarks>
public enum EMonetizationStrategy
{
    /// <summary>Monthly subscription fee.</summary>
    MonthlySubscription=1,
    /// <summary>Yearly subscription fee.</summary>
    YearlySubscription=2,
    /// <summary>Fee per transaction.</summary>
    PerTransactionFee=3,
    /// <summary>One-time purchase.</summary>
    OneTimePurchase=4
    
}