using ModernPosSystem.Models;

namespace ModernPosSystem.ViewModels;

public class PosPageViewModel
{
    public string CashierName { get; set; } = string.Empty;

    public string RoleName { get; set; } = string.Empty;

    public string PreviewInvoiceNo { get; set; } = string.Empty;

    public string WalkInCustomerId { get; set; } = string.Empty;

    public List<PosProductCardViewModel> Products { get; set; } = [];

    public List<LookupOptionViewModel> Customers { get; set; } = [];

    public List<string> PaymentMethods { get; set; } = Enum.GetNames<PaymentMethod>().ToList();
}

public class PosProductCardViewModel
{
    public string Id { get; set; } = string.Empty;

    public string ProductCode { get; set; } = string.Empty;

    public string Barcode { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public decimal SellingPrice { get; set; }

    public decimal CurrentStock { get; set; }

    public decimal ReorderLevel { get; set; }

    public string ImageUrl { get; set; } = string.Empty;
}

public class InvoiceViewModel
{
    public string InvoiceNo { get; set; } = string.Empty;

    public DateTime SaleDate { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string CashierName { get; set; } = string.Empty;

    public string PaymentMethod { get; set; } = string.Empty;

    public decimal Subtotal { get; set; }

    public decimal DiscountTotal { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal GrandTotal { get; set; }

    public decimal AmountReceived { get; set; }

    public decimal BalanceReturn { get; set; }

    public List<InvoiceItemViewModel> Items { get; set; } = [];
}

public class InvoiceItemViewModel
{
    public string ProductName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal LineTotal { get; set; }
}
