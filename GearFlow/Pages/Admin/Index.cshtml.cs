// Сводные показатели магазина для главной страницы админки.
using GearFlow.Constants;
using GearFlow.Interfaces;
using GearFlow.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GearFlow.Pages.Admin;

[Authorize(Roles = RoleNames.Admin)]
public class IndexModel : PageModel
{
    private readonly IAdminProductService products;
    private readonly IOrderService orders;

    public IndexModel(IAdminProductService products, IOrderService orders)
    {
        this.products = products;
        this.orders = orders;
    }

    public int ProductCount { get; private set; }
    public int ActiveProductCount { get; private set; }
    public int ArchivedProductCount { get; private set; }
    public int ActiveStockUnits { get; private set; }
    public int ActiveProductsOutOfStock { get; private set; }

    public int CategoryCount { get; private set; }
    public int ActiveCategoryCount { get; private set; }

    public int OrderCount { get; private set; }
    public int NewOrderCount { get; private set; }
    public int ProcessingOrderCount { get; private set; }
    public int CompletedOrderCount { get; private set; }
    public int CancelledOrderCount { get; private set; }

    public async Task OnGetAsync()
    {
        var productList = await products.GetAllAsync();
        ProductCount = productList.Count;
        ActiveProductCount = productList.Count(product => product.IsActive);
        ArchivedProductCount = ProductCount - ActiveProductCount;
        ActiveStockUnits = productList
            .Where(product => product.IsActive)
            .Sum(product => product.StockQuantity);
        ActiveProductsOutOfStock = productList.Count(product =>
            product.IsActive && product.StockQuantity == 0);

        var categoryList = await products.GetCategoriesWithCountsAsync();
        CategoryCount = categoryList.Count;
        ActiveCategoryCount = categoryList.Count(category => category.IsActive);

        var orderList = await orders.GetAllOrdersAsync();
        OrderCount = orderList.Count;
        NewOrderCount = orderList.Count(order => order.Status == OrderStatus.New);
        ProcessingOrderCount = orderList.Count(order => order.Status == OrderStatus.Processing);
        CompletedOrderCount = orderList.Count(order => order.Status == OrderStatus.Completed);
        CancelledOrderCount = orderList.Count(order => order.Status == OrderStatus.Cancelled);
    }
}
