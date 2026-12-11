using GearFlow.Interfaces;
using GearFlow.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GearFlow.Pages.Catalog;

public class IndexModel : PageModel
{
    private readonly IProductService products;
    public IndexModel(IProductService products) { this.products = products; }

    public IReadOnlyList<Product> Products { get; private set; } = Array.Empty<Product>();
    public IReadOnlyList<Category> Categories { get; private set; } = Array.Empty<Category>();
    public string? SearchText { get; private set; }
    public int? CategoryId { get; private set; }
    public bool OnlyInStock { get; private set; }
    public string SortBy { get; private set; } = "name";

    public async Task OnGetAsync(string? searchText, int? categoryId, bool onlyInStock, string? sortBy)
    {
        SearchText = searchText;
        CategoryId = categoryId;
        OnlyInStock = onlyInStock;
        SortBy = sortBy is "price_asc" or "price_desc" ? sortBy : "name";
        Categories = await products.GetCategoriesAsync();
        Products = await products.GetCatalogAsync(searchText, categoryId, onlyInStock, SortBy);
    }
}
