namespace Travelers.API.Suscriptions.Domain.Model.ValueObjects;

/// <summary>
/// Monetization strategies supported for plans.
/// </summary>
/// <remarks>
/// Implementado por: Juan Carlos Angulo
/// </remarks>
public enum EMonetizationStrategy
{
    /// <summary>Monthly subscription fee.</summary>
    MonthlySubscription = 1,
    /// <summary>Yearly subscription fee.</summary>
    YearlySubscription = 2,
    /// <summary>Fee per transaction.</summary>
    PerTransactionFee = 3,
    /// <summary>One-time purchase.</summary>
    OneTimePurchase = 4,
    /// <summary>Freemium model.</summary>
    Freemium = 5,
    /// <summary>Trial period.</summary>
    Trial = 6,
    /// <summary>Pay per use model.</summary>
    PayPerUse = 7,
    /// <summary>Enterprise licensing.</summary>
    Enterprise = 8,
    /// <summary>Promotional or special offer.</summary>
    Promotional = 9
}