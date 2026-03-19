namespace ModernPosSystem.ViewModels;

public class ForecastingPageViewModel
{
    public List<SummaryCardViewModel> Cards { get; set; } = [];

    public List<ForecastProductRowViewModel> NextDayForecasts { get; set; } = [];

    public List<ForecastProductRowViewModel> NextWeekForecasts { get; set; } = [];

    public List<ForecastProductRowViewModel> LowDemandProducts { get; set; } = [];

    public List<ReorderSuggestionViewModel> ReorderSuggestions { get; set; } = [];
}

public class ForecastProductRowViewModel
{
    public string ProductName { get; set; } = string.Empty;

    public string ProductCode { get; set; } = string.Empty;

    public DateTime ForecastDate { get; set; }

    public decimal PredictedQuantity { get; set; }

    public string ForecastPeriod { get; set; } = string.Empty;

    public string ModelName { get; set; } = string.Empty;

    public string RiskLevel { get; set; } = string.Empty;
}

public class ReorderSuggestionViewModel
{
    public string ProductName { get; set; } = string.Empty;

    public decimal CurrentStock { get; set; }

    public decimal SuggestedQuantity { get; set; }

    public string RiskLevel { get; set; } = string.Empty;
}
