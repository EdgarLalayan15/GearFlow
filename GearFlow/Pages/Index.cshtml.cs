// Загрузка данных для главной страницы.
using GearFlow.Interfaces;
using GearFlow.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GearFlow.Pages;
public class IndexModel : PageModel
{
    private readonly IProductService products;
    public IndexModel(IProductService products) { this.products = products; }
    public IReadOnlyList<Product> Featured { get; private set; } = Array.Empty<Product>();

    public async Task OnGetAsync()
    {
        var all = await products.GetCatalogAsync(null, null, false, "name");
        Featured = all.Take(8).ToList();
    }
}
