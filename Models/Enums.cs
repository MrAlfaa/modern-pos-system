namespace ModernPosSystem.Models;

public enum PaymentMethod
{
    Cash = 1,
    Card = 2,
    Split = 3,
    FundTransfer = 4
}

public enum StockMovementType
{
    Purchase = 1,
    Sale = 2,
    AdjustmentIn = 3,
    AdjustmentOut = 4
}
