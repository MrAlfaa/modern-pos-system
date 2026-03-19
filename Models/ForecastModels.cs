namespace ModernPosSystem.Models;

[BsonCollection("Forecasts")]
public class ProductForecast : BaseEntity
{
    public string ProductId { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public string ProductCode { get; set; } = string.Empty;

    public DateTime ForecastDate { get; set; } = DateTime.UtcNow.Date;

    public decimal PredictedQuantity { get; set; }

    public ForecastPeriod ForecastPeriod { get; set; }

    public string ModelName { get; set; } = string.Empty;

    public decimal ReorderSuggestedQty { get; set; }

    public RiskLevel RiskLevel { get; set; }
}

public class ForecastSummary
{
    public decimal TotalPredictedNextDaySales { get; set; }

    public decimal TotalPredictedNextWeekSales { get; set; }

    public int LowDemandProducts { get; set; }

    public int ReorderSuggestions { get; set; }
}

public class ReorderSuggestion
{
    public string ProductId { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public decimal CurrentStock { get; set; }

    public decimal SuggestedQuantity { get; set; }

    public RiskLevel RiskLevel { get; set; }
}
