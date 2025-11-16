using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Server.DTOs.Products;
using Pharmacy.Server.Models;
using Pharmacy.Server.Services;

namespace Pharmacy.Server.Controllers
{
    // Маршрут: /api/Product
    [Route("api/[controller]")]
    [ApiController]
    // Разрешаем доступ всем (даже неавторизованным гостям)
    [AllowAnonymous]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: /api/Product/catalog
        [HttpGet("catalog")]
        public async Task<IActionResult> GetCatalog(
            [FromQuery] string searchText,
            [FromQuery] int? categoryId,
            [FromQuery] int? substanceId,
            [FromQuery] bool inStockOnly,
            [FromQuery] int? symptomId,
            [FromQuery] string manufacturerName)
        {
            var products = await _productService.GetFilteredProductsAsync(
                searchText, categoryId, substanceId, inStockOnly, symptomId, manufacturerName);

            return Ok(products);
        }

        // GET: /api/Product/details/5
        [HttpGet("details/{productId}")]
        public async Task<IActionResult> GetDetails(int productId)
        {
            var details = await _productService.GetProductDetailsAsync(productId);

            if (details == null)
            {
                return NotFound("Товар не найден.");
            }

            return Ok(details);
        }

        // GET: /api/Product/categories (Справочник для фильтрации)
        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _productService.GetAllCategoriesAsync();
            return Ok(categories);
        }

        // GET: /api/Product/substances (Справочник для фильтрации)
        [HttpGet("substances")]
        public async Task<IActionResult> GetSubstances()
        {
            var substances = await _productService.GetAllSubstancesAsync();
            return Ok(substances);
        }
    }
}