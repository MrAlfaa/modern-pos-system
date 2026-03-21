using ModernPosSystem.DTOs;
using ModernPosSystem.Helpers;
using ModernPosSystem.Models;
using ModernPosSystem.ViewModels;

namespace ModernPosSystem.Services;

public interface IAuthService
{
    Task<ServiceResult<SystemUser>> AuthenticateAsync(string username, string password);
    Task SignInAsync(HttpContext context, SystemUser user, bool rememberMe);
    Task SignOutAsync(HttpContext context);
}

public interface IPermissionService
{
    Task<bool> HasAccessAsync(string roleId, string formKey);
    Task<List<SidebarMenuItemViewModel>> GetSidebarMenuAsync(string roleId, string currentPath);
}

public interface IProductService
{
    Task<List<ProductListItemViewModel>> GetListAsync(string? searchTerm = null, string? categoryId = null);
    Task<ProductFormViewModel> GetFormAsync(string? id = null);
    Task<ProductFormViewModel> PrepareFormAsync(ProductFormViewModel model);
    Task<ServiceResult> SaveAsync(ProductFormViewModel model, string userName);
    Task<ServiceResult> DeleteAsync(string id, string userName);
    Task<List<LookupOptionViewModel>> GetLookupAsync();
    Task<List<PosProductCardViewModel>> SearchForPosAsync(string? query = null);
    Task<Product?> GetByIdAsync(string id);
}

public interface ICategoryService
{
    Task<List<CategoryListItemViewModel>> GetListAsync();
    Task<CategoryFormViewModel> GetFormAsync(string? id = null);
    Task<ServiceResult> SaveAsync(CategoryFormViewModel model, string userName);
    Task<ServiceResult> DeleteAsync(string id, string userName);
    Task<List<LookupOptionViewModel>> GetLookupAsync();
}

public interface ICustomerService
{
    Task<List<CustomerListItemViewModel>> GetListAsync(string? searchTerm = null);
    Task<CustomerFormViewModel> GetFormAsync(string? id = null);
    Task<ServiceResult> SaveAsync(CustomerFormViewModel model, string userName);
    Task<ServiceResult> DeleteAsync(string id, string userName);
    Task<List<LookupOptionViewModel>> GetLookupAsync();
    Task<List<PosCustomerOptionViewModel>> GetPosLookupAsync();
    Task<Customer?> GetByIdAsync(string id);
    Task<string> GetWalkInCustomerIdAsync();
    Task<List<SalesHistoryItemViewModel>> GetPurchaseHistoryAsync(string customerId);
}

public interface ISupplierService
{
    Task<List<SupplierListItemViewModel>> GetListAsync(string? searchTerm = null);
    Task<SupplierFormViewModel> GetFormAsync(string? id = null);
    Task<ServiceResult> SaveAsync(SupplierFormViewModel model, string userName);
    Task<ServiceResult> DeleteAsync(string id, string userName);
    Task<List<LookupOptionViewModel>> GetLookupAsync();
}

public interface IUserService
{
    Task<List<LookupOptionViewModel>> GetCashierLookupAsync();
}

public interface IInventoryService
{
    Task<InventoryOverviewViewModel> GetOverviewAsync();
    Task<StockAdjustmentViewModel> GetAdjustmentFormAsync();
    Task<ServiceResult> SaveAdjustmentAsync(StockAdjustmentViewModel model, ICurrentUserContext currentUser);
    Task RecordMovementAsync(InventoryMovement movement);
}

public interface ISalesService
{
    Task<string> GetNextInvoiceNumberAsync();
    Task<SalesHistoryPageViewModel> GetHistoryAsync(string? invoiceNo, DateTime? fromDate, DateTime? toDate, string? cashierUserId);
    Task<InvoiceViewModel?> GetInvoiceAsync(string id);
    Task<List<Sale>> GetSalesAsync(DateTime? fromDate = null, DateTime? toDate = null);
}

public interface IPosService
{
    Task<PosPageViewModel> GetPageAsync(ICurrentUserContext currentUser);
    Task<ServiceResult<string>> CompleteCheckoutAsync(CheckoutRequestDto model, ICurrentUserContext currentUser);
}

public interface ILoyaltyPolicyService
{
    Task<LoyaltyPolicyViewModel> GetPolicyAsync();
}

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardAsync();
}

public interface IDataSeeder
{
    Task SeedAsync();
}

public interface IImageStorageService
{
    Task<ServiceResult<string>> UploadProductImageAsync(IFormFile file, CancellationToken cancellationToken = default);
}
