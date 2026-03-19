using ModernPosSystem.DTOs;
using ModernPosSystem.Helpers;
using ModernPosSystem.Models;
using ModernPosSystem.Repositories;
using ModernPosSystem.ViewModels;

namespace ModernPosSystem.Services;

public class InventoryService(
    IRepository<Product> productRepository,
    IRepository<InventoryMovement> movementRepository) : IInventoryService
{
    public async Task<InventoryOverviewViewModel> GetOverviewAsync()
    {
        var products = await productRepository.GetAllAsync(x => x.IsActive);
        var movements = await movementRepository.GetAllAsync(x => x.IsActive);
        var productItems = products
            .OrderBy(x => x.ProductName)
            .Select(x => new ProductListItemViewModel
            {
                Id = x.Id,
                ProductCode = x.ProductCode,
                Barcode = x.Barcode,
                ProductName = x.ProductName,
                CategoryName = x.CategoryName,
                SupplierName = x.SupplierName,
                SellingPrice = x.SellingPrice,
                CurrentStock = x.CurrentStock,
                ReorderLevel = x.ReorderLevel,
                IsActive = x.IsActive,
                StockStatus = x.CurrentStock <= 0 ? "Out of Stock" : x.CurrentStock <= x.ReorderLevel ? "Low Stock" : "In Stock",
                ImageUrl = string.IsNullOrWhiteSpace(x.ImageUrl) ? "/images/product-placeholder.svg" : x.ImageUrl
            })
            .ToList();

        return new InventoryOverviewViewModel
        {
            Products = productItems,
            LowStockProducts = productItems.Where(x => x.CurrentStock > 0 && x.CurrentStock <= x.ReorderLevel).ToList(),
            OutOfStockProducts = productItems.Where(x => x.CurrentStock <= 0).ToList(),
            Movements = movements
                .OrderByDescending(x => x.Date)
                .Take(50)
                .Select(x => new InventoryMovementViewModel
                {
                    ProductName = x.ProductName,
                    ProductCode = x.ProductCode,
                    MovementType = x.MovementType.ToString(),
                    Quantity = x.Quantity,
                    BeforeStock = x.BeforeStock,
                    AfterStock = x.AfterStock,
                    ReferenceType = x.ReferenceType,
                    ReferenceNo = x.ReferenceNo,
                    Remarks = x.Remarks,
                    Date = x.Date,
                    UserName = x.UserName
                }).ToList()
        };
    }

    public async Task<StockAdjustmentViewModel> GetAdjustmentFormAsync() =>
        new()
        {
            Products = (await productRepository.GetAllAsync(x => x.IsActive))
                .OrderBy(x => x.ProductName)
                .Select(x => new LookupOptionViewModel { Id = x.Id, Name = $"{x.ProductName} ({x.CurrentStock} {x.Unit})" })
                .ToList()
        };

    public async Task<ServiceResult> SaveAdjustmentAsync(StockAdjustmentViewModel model, ICurrentUserContext currentUser)
    {
        var product = await productRepository.GetByIdAsync(model.ProductId);
        if (product is null)
        {
            return ServiceResult.Failure("Product not found.");
        }

        var beforeStock = product.CurrentStock;
        var delta = model.AdjustmentType == "Increase" ? model.Quantity : -model.Quantity;
        var afterStock = beforeStock + delta;
        if (afterStock < 0)
        {
            return ServiceResult.Failure("Adjustment would make stock negative.");
        }

        product.CurrentStock = afterStock;
        product.UpdatedAt = DateTime.UtcNow;
        product.UpdatedBy = currentUser.UserName;
        await productRepository.UpdateAsync(product);

        await RecordMovementAsync(new InventoryMovement
        {
            ProductId = product.Id,
            ProductCode = product.ProductCode,
            ProductName = product.ProductName,
            MovementType = model.AdjustmentType == "Increase" ? StockMovementType.AdjustmentIn : StockMovementType.AdjustmentOut,
            Quantity = model.Quantity,
            BeforeStock = beforeStock,
            AfterStock = afterStock,
            ReferenceType = "Adjustment",
            ReferenceNo = $"ADJ-{DateTime.UtcNow:yyyyMMddHHmmss}",
            Remarks = model.Remarks,
            UserId = currentUser.UserId,
            UserName = currentUser.FullName,
            CreatedBy = currentUser.UserName
        });

        return ServiceResult.Success("Stock adjustment saved successfully.");
    }

    public async Task RecordMovementAsync(InventoryMovement movement)
    {
        movement.CreatedAt = DateTime.UtcNow;
        movement.Date = DateTime.UtcNow;
        await movementRepository.AddAsync(movement);
    }
}

public class SalesService(IRepository<Sale> saleRepository) : ISalesService
{
    public async Task<string> GetNextInvoiceNumberAsync()
    {
        var prefix = $"INV-{DateTime.UtcNow:yyyyMMdd}";
        var existing = await saleRepository.GetAllAsync(x => x.InvoiceNo.StartsWith(prefix));
        return $"{prefix}-{existing.Count + 1:0000}";
    }

    public Task<string> GetNextGrnNumberAsync() =>
        Task.FromResult($"GRN-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}");

    public async Task<SalesHistoryPageViewModel> GetHistoryAsync(string? invoiceNo, DateTime? fromDate, DateTime? toDate, string? cashierUserId)
    {
        var sales = await saleRepository.GetAllAsync(x => x.IsActive);

        if (!string.IsNullOrWhiteSpace(invoiceNo))
        {
            sales = sales.Where(x => x.InvoiceNo.Contains(invoiceNo, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if (fromDate.HasValue)
        {
            sales = sales.Where(x => x.SaleDate.Date >= fromDate.Value.Date).ToList();
        }

        if (toDate.HasValue)
        {
            sales = sales.Where(x => x.SaleDate.Date <= toDate.Value.Date).ToList();
        }

        if (!string.IsNullOrWhiteSpace(cashierUserId))
        {
            sales = sales.Where(x => x.CashierUserId == cashierUserId).ToList();
        }

        return new SalesHistoryPageViewModel
        {
            InvoiceNo = invoiceNo ?? string.Empty,
            FromDate = fromDate,
            ToDate = toDate,
            CashierUserId = cashierUserId,
            Sales = sales.OrderByDescending(x => x.SaleDate).Select(x => new SalesHistoryItemViewModel
            {
                Id = x.Id,
                InvoiceNo = x.InvoiceNo,
                SaleDate = x.SaleDate,
                CustomerName = x.CustomerName,
                CashierName = x.CashierName,
                PaymentMethod = x.PaymentMethod.ToString(),
                GrandTotal = x.GrandTotal
            }).ToList()
        };
    }

    public async Task<InvoiceViewModel?> GetInvoiceAsync(string id)
    {
        var sale = await saleRepository.GetByIdAsync(id);
        if (sale is null)
        {
            return null;
        }

        return new InvoiceViewModel
        {
            InvoiceNo = sale.InvoiceNo,
            SaleDate = sale.SaleDate,
            CustomerName = sale.CustomerName,
            CashierName = sale.CashierName,
            PaymentMethod = sale.PaymentMethod.ToString(),
            Subtotal = sale.Subtotal,
            DiscountTotal = sale.DiscountTotal,
            TaxAmount = sale.TaxAmount,
            GrandTotal = sale.GrandTotal,
            AmountReceived = sale.AmountReceived,
            BalanceReturn = sale.BalanceReturn,
            Items = sale.Items.Select(x => new InvoiceItemViewModel
            {
                ProductName = x.ProductName,
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                DiscountAmount = x.DiscountAmount,
                LineTotal = x.LineTotal
            }).ToList()
        };
    }

    public async Task<List<Sale>> GetSalesAsync(DateTime? fromDate = null, DateTime? toDate = null)
    {
        var sales = await saleRepository.GetAllAsync(x => x.IsActive);
        if (fromDate.HasValue)
        {
            sales = sales.Where(x => x.SaleDate.Date >= fromDate.Value.Date).ToList();
        }

        if (toDate.HasValue)
        {
            sales = sales.Where(x => x.SaleDate.Date <= toDate.Value.Date).ToList();
        }

        return sales;
    }
}

public class PosService(
    IProductService productService,
    ICustomerService customerService,
    IRepository<Sale> saleRepository,
    IRepository<Product> productRepository,
    IInventoryService inventoryService,
    ISalesService salesService) : IPosService
{
    public async Task<PosPageViewModel> GetPageAsync(ICurrentUserContext currentUser) =>
        new()
        {
            CashierName = currentUser.FullName,
            RoleName = currentUser.RoleName,
            PreviewInvoiceNo = await salesService.GetNextInvoiceNumberAsync(),
            WalkInCustomerId = await customerService.GetWalkInCustomerIdAsync(),
            Customers = await customerService.GetLookupAsync(),
            Products = await productService.SearchForPosAsync()
        };

    public async Task<ServiceResult<string>> CompleteCheckoutAsync(CheckoutRequestDto model, ICurrentUserContext currentUser)
    {
        if (model.Items.Count == 0)
        {
            return ServiceResult<string>.Failure("Please add at least one item.");
        }

        var productIds = model.Items.Select(x => x.ProductId).Distinct().ToList();
        var products = await productRepository.GetByIdsAsync(productIds);
        if (products.Count != productIds.Count)
        {
            return ServiceResult<string>.Failure("One or more products could not be found.");
        }

        decimal subtotal = 0;
        decimal discountTotal = 0;
        var saleItems = new List<SaleItem>();

        foreach (var item in model.Items)
        {
            var product = products.First(x => x.Id == item.ProductId);
            if (product.CurrentStock < item.Quantity)
            {
                return ServiceResult<string>.Failure($"Insufficient stock for {product.ProductName}.");
            }

            var lineTotal = (product.SellingPrice * item.Quantity) - item.DiscountAmount;
            saleItems.Add(new SaleItem
            {
                ProductId = product.Id,
                ProductCode = product.ProductCode,
                ProductName = product.ProductName,
                Barcode = product.Barcode,
                Quantity = item.Quantity,
                UnitPrice = product.SellingPrice,
                DiscountAmount = item.DiscountAmount,
                LineTotal = lineTotal
            });
            subtotal += product.SellingPrice * item.Quantity;
            discountTotal += item.DiscountAmount;
        }

        var grandTotal = subtotal - discountTotal + model.TaxAmount;
        var paidAmount = model.PaymentMethod switch
        {
            PaymentMethod.Cash => model.AmountReceived,
            PaymentMethod.Card => model.CardAmount,
            PaymentMethod.Mixed => model.AmountReceived + model.CardAmount,
            _ => model.AmountReceived
        };

        if (paidAmount < grandTotal)
        {
            return ServiceResult<string>.Failure("Received payment is less than grand total.");
        }

        var customerLookup = (await customerService.GetLookupAsync()).ToDictionary(x => x.Id, x => x.Name);
        var invoiceNo = await salesService.GetNextInvoiceNumberAsync();
        var sale = new Sale
        {
            InvoiceNo = invoiceNo,
            SaleDate = DateTime.UtcNow,
            CustomerId = model.CustomerId,
            CustomerName = customerLookup.TryGetValue(model.CustomerId, out var customerName) ? customerName : "Walk-In Customer",
            IsWalkInCustomer = model.IsWalkInCustomer,
            CashierUserId = currentUser.UserId,
            CashierName = currentUser.FullName,
            PaymentMethod = model.PaymentMethod,
            Subtotal = subtotal,
            DiscountTotal = discountTotal,
            TaxAmount = model.TaxAmount,
            GrandTotal = grandTotal,
            AmountReceived = paidAmount,
            BalanceReturn = paidAmount - grandTotal,
            Notes = model.Notes,
            Items = saleItems,
            CreatedBy = currentUser.UserName
        };

        await saleRepository.AddAsync(sale);

        foreach (var item in saleItems)
        {
            var product = products.First(x => x.Id == item.ProductId);
            var beforeStock = product.CurrentStock;
            product.CurrentStock -= item.Quantity;
            product.UpdatedAt = DateTime.UtcNow;
            product.UpdatedBy = currentUser.UserName;
            await productRepository.UpdateAsync(product);

            await inventoryService.RecordMovementAsync(new InventoryMovement
            {
                ProductId = product.Id,
                ProductCode = product.ProductCode,
                ProductName = product.ProductName,
                MovementType = StockMovementType.Sale,
                Quantity = item.Quantity,
                BeforeStock = beforeStock,
                AfterStock = product.CurrentStock,
                ReferenceType = "Sale",
                ReferenceNo = invoiceNo,
                Remarks = "Stock reduced after POS checkout.",
                UserId = currentUser.UserId,
                UserName = currentUser.FullName,
                CreatedBy = currentUser.UserName
            });
        }

        return ServiceResult<string>.Success(sale.Id, $"Sale completed successfully. Invoice {invoiceNo} created.");
    }
}

public class PurchaseService(
    IRepository<Purchase> purchaseRepository,
    IRepository<Product> productRepository,
    ISupplierService supplierService,
    IProductService productService,
    IInventoryService inventoryService,
    ISalesService salesService) : IPurchaseService
{
    public async Task<PurchasePageViewModel> GetPageAsync()
    {
        var purchases = await purchaseRepository.GetAllAsync(x => x.IsActive);
        return new PurchasePageViewModel
        {
            Form = new PurchaseFormViewModel
            {
                GrnNumber = await salesService.GetNextGrnNumberAsync(),
                Suppliers = await supplierService.GetLookupAsync(),
                Products = await productService.GetLookupAsync(),
                Items = [new PurchaseItemFormViewModel()]
            },
            Purchases = purchases.OrderByDescending(x => x.GrnDate).Select(x => new PurchaseListItemViewModel
            {
                Id = x.Id,
                GrnNumber = x.GrnNumber,
                SupplierName = x.SupplierName,
                GrnDate = x.GrnDate,
                TotalAmount = x.TotalAmount,
                ReceivedByName = x.ReceivedByName
            }).ToList()
        };
    }

    public async Task<ServiceResult> SaveAsync(PurchaseFormViewModel model, ICurrentUserContext currentUser)
    {
        var supplier = (await supplierService.GetLookupAsync()).FirstOrDefault(x => x.Id == model.SupplierId);
        if (supplier is null)
        {
            return ServiceResult.Failure("Please select a supplier.");
        }

        var itemRows = model.Items.Where(x => !string.IsNullOrWhiteSpace(x.ProductId)).ToList();
        if (itemRows.Count == 0)
        {
            return ServiceResult.Failure("Please add at least one GRN item.");
        }

        var productIds = itemRows.Select(x => x.ProductId).Distinct().ToList();
        var products = await productRepository.GetByIdsAsync(productIds);
        var purchaseItems = new List<PurchaseItem>();
        decimal total = 0;

        foreach (var item in itemRows)
        {
            var product = products.FirstOrDefault(x => x.Id == item.ProductId);
            if (product is null)
            {
                return ServiceResult.Failure("One of the selected products could not be found.");
            }

            purchaseItems.Add(new PurchaseItem
            {
                ProductId = product.Id,
                ProductCode = product.ProductCode,
                ProductName = product.ProductName,
                Quantity = item.Quantity,
                CostPrice = item.CostPrice,
                LineTotal = item.Quantity * item.CostPrice
            });
            total += item.Quantity * item.CostPrice;
        }

        var purchase = new Purchase
        {
            GrnNumber = string.IsNullOrWhiteSpace(model.GrnNumber) ? await salesService.GetNextGrnNumberAsync() : model.GrnNumber,
            SupplierId = model.SupplierId,
            SupplierName = supplier.Name,
            GrnDate = model.GrnDate,
            TotalAmount = total,
            Notes = model.Notes,
            ReceivedByUserId = currentUser.UserId,
            ReceivedByName = currentUser.FullName,
            Items = purchaseItems,
            CreatedBy = currentUser.UserName
        };

        await purchaseRepository.AddAsync(purchase);

        foreach (var item in purchaseItems)
        {
            var product = products.First(x => x.Id == item.ProductId);
            var beforeStock = product.CurrentStock;
            product.CurrentStock += item.Quantity;
            product.CostPrice = item.CostPrice;
            product.UpdatedAt = DateTime.UtcNow;
            product.UpdatedBy = currentUser.UserName;
            await productRepository.UpdateAsync(product);

            await inventoryService.RecordMovementAsync(new InventoryMovement
            {
                ProductId = product.Id,
                ProductCode = product.ProductCode,
                ProductName = product.ProductName,
                MovementType = StockMovementType.Purchase,
                Quantity = item.Quantity,
                BeforeStock = beforeStock,
                AfterStock = product.CurrentStock,
                ReferenceType = "GRN",
                ReferenceNo = purchase.GrnNumber,
                Remarks = "Stock increased after goods receipt.",
                UserId = currentUser.UserId,
                UserName = currentUser.FullName,
                CreatedBy = currentUser.UserName
            });
        }

        return ServiceResult.Success("GRN saved successfully.");
    }

    public async Task<PurchaseDetailViewModel?> GetDetailsAsync(string id)
    {
        var purchase = await purchaseRepository.GetByIdAsync(id);
        if (purchase is null)
        {
            return null;
        }

        return new PurchaseDetailViewModel
        {
            GrnNumber = purchase.GrnNumber,
            SupplierName = purchase.SupplierName,
            GrnDate = purchase.GrnDate,
            TotalAmount = purchase.TotalAmount,
            Notes = purchase.Notes,
            Items = purchase.Items.Select(x => new PurchaseDetailItemViewModel
            {
                ProductName = x.ProductName,
                Quantity = x.Quantity,
                CostPrice = x.CostPrice,
                LineTotal = x.LineTotal
            }).ToList()
        };
    }
}
