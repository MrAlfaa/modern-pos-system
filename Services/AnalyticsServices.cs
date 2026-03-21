using ModernPosSystem.Models;
using ModernPosSystem.Repositories;
using ModernPosSystem.ViewModels;

namespace ModernPosSystem.Services;

public class DashboardService(
    IRepository<Sale> saleRepository,
    IRepository<Product> productRepository,
    IRepository<Customer> customerRepository) : IDashboardService
{
    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        var today = DateTime.UtcNow.Date;
        var sales = await saleRepository.GetAllAsync(x => x.IsActive);
        var products = await productRepository.GetAllAsync(x => x.IsActive);
        var customers = await customerRepository.GetAllAsync(x => x.IsActive);
        var todaySales = sales.Where(x => x.SaleDate.Date == today).ToList();
        var lastSevenDays = Enumerable.Range(0, 7).Select(offset => today.AddDays(-6 + offset)).ToList();

        return new DashboardViewModel
        {
            Cards =
            [
                new() { Title = "Today Sales", Value = todaySales.Sum(x => x.GrandTotal).ToString("C"), Subtitle = "Live store revenue", Icon = "bi bi-currency-dollar", AccentClass = "accent-emerald" },
                new() { Title = "Invoices Today", Value = todaySales.Count.ToString(), Subtitle = "Completed checkouts", Icon = "bi bi-receipt", AccentClass = "accent-blue" },
                new() { Title = "Total Products", Value = products.Count.ToString(), Subtitle = "Active sellable items", Icon = "bi bi-box-seam", AccentClass = "accent-violet" },
                new() { Title = "Low Stock Items", Value = products.Count(x => x.CurrentStock > 0 && x.CurrentStock <= x.ReorderLevel).ToString(), Subtitle = "Need attention soon", Icon = "bi bi-exclamation-triangle", AccentClass = "accent-amber" },
                new() { Title = "Out of Stock", Value = products.Count(x => x.CurrentStock <= 0).ToString(), Subtitle = "Unavailable in POS", Icon = "bi bi-bag-x", AccentClass = "accent-red" },
                new() { Title = "Customers", Value = customers.Count.ToString(), Subtitle = "Active customer profiles", Icon = "bi bi-people", AccentClass = "accent-slate" }
            ],
            DailySalesTrend = lastSevenDays.Select(day => new ChartSeriesViewModel
            {
                Label = day.ToString("dd MMM"),
                Value = sales.Where(x => x.SaleDate.Date == day).Sum(x => x.GrandTotal)
            }).ToList(),
            CategorySalesSummary = sales
                .SelectMany(x => x.Items)
                .GroupBy(x => x.ProductName)
                .OrderByDescending(x => x.Sum(y => y.LineTotal))
                .Take(5)
                .Select(x => new ChartSeriesViewModel { Label = x.Key, Value = x.Sum(y => y.LineTotal) })
                .ToList(),
            TopSellingProducts = sales
                .SelectMany(x => x.Items)
                .GroupBy(x => x.ProductName)
                .OrderByDescending(x => x.Sum(y => y.Quantity))
                .Take(5)
                .Select(x => new TopSellingProductViewModel
                {
                    ProductName = x.Key,
                    QuantitySold = x.Sum(y => y.Quantity),
                    Revenue = x.Sum(y => y.LineTotal)
                }).ToList(),
            LowStockProducts = products
                .Where(x => x.CurrentStock > 0 && x.CurrentStock <= x.ReorderLevel)
                .Take(6)
                .Select(x => new LowStockItemViewModel
                {
                    ProductName = x.ProductName,
                    ProductCode = x.ProductCode,
                    CurrentStock = x.CurrentStock,
                    ReorderLevel = x.ReorderLevel
                }).ToList(),
            RecentSales = sales
                .OrderByDescending(x => x.SaleDate)
                .Take(6)
                .Select(x => new RecentSaleViewModel
                {
                    InvoiceNo = x.InvoiceNo,
                    CustomerName = x.CustomerName,
                    CashierName = x.CashierName,
                    SaleDate = x.SaleDate,
                    GrandTotal = x.GrandTotal
                }).ToList()
        };
    }
}
