// GET-фильтры каталога и загрузка результатов поиска.
using GearFlow.Interfaces;
using GearFlow.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GearFlow.Pages.Catalog;
public class IndexModel : PageModel
{
    private readonly IProductService productService;

    public IndexModel(IProductService productService)
    {
        this.productService = productService;
    }

    public IReadOnlyList<Product> Records { get; private set; } = Array.Empty<Product>();
    public IReadOnlyList<Category> Categories { get; private set; } = Array.Empty<Category>();
    public string? Search { get; private set; }
    public int? CategoryId { get; private set; }
    public bool OnlyInStock { get; private set; }
    public string SortBy { get; private set; } = "name";

    public async Task OnGetAsync(string? searchText, int? categoryId, bool onlyInStock, string? sortBy)
    {
        Search = searchText;
        CategoryId = categoryId;
        OnlyInStock = onlyInStock;
        SortBy = sortBy is "price_asc" or "price_desc" ? sortBy : "name";

        Categories = await productService.GetCategoriesAsync();
        Records = await productService.GetCatalogAsync(Search, CategoryId, OnlyInStock, SortBy);
    }
}
