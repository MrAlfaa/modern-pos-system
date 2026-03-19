namespace ModernPosSystem.Models;

public enum PaymentMethod
{
    Cash = 1,
    Card = 2,
    Mixed = 3
}

public enum StockMovementType
{
    Purchase = 1,
    Sale = 2,
    AdjustmentIn = 3,
    AdjustmentOut = 4
}

public enum ForecastPeriod
{
    NextDay = 1,
    NextWeek = 2
}

public enum RiskLevel
{
    Low = 1,
    Medium = 2,
    High = 3
}
