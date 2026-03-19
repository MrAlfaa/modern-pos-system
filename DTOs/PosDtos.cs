using System.ComponentModel.DataAnnotations;
using ModernPosSystem.Models;

namespace ModernPosSystem.DTOs;

public class CheckoutRequestDto
{
    [Required]
    public string CustomerId { get; set; } = string.Empty;

    public bool IsWalkInCustomer { get; set; }

    [Required]
    public PaymentMethod PaymentMethod { get; set; }

    [Range(0, 9999999)]
    public decimal TaxAmount { get; set; }

    [Range(0, 9999999)]
    public decimal AmountReceived { get; set; }

    [Range(0, 9999999)]
    public decimal CardAmount { get; set; }

    public string Notes { get; set; } = string.Empty;

    public List<CheckoutLineItemDto> Items { get; set; } = [];
}

public class CheckoutLineItemDto
{
    [Required]
    public string ProductId { get; set; } = string.Empty;

    [Range(0.01, 99999)]
    public decimal Quantity { get; set; }

    [Range(0, 9999999)]
    public decimal DiscountAmount { get; set; }
}
