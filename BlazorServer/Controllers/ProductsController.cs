using System.ComponentModel.DataAnnotations;
using BlazorServer.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace BlazorServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> Get()
    {
        return await _db.Products.AsNoTracking().ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Product>> Post([FromBody] Product product)
    {
        var validation = ValidateProduct(product, requireId: false);
        if (validation is not null)
        {
            return BadRequest(validation);
        }

        product.Id = 0;
        product.Name = product.Name.Trim();
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return Ok(product);
    }

    [HttpPut]
    public async Task<IActionResult> Put([FromBody] Product product)
    {
        if (product.Id <= 0)
        {
            return BadRequest(new { message = "Некорректный идентификатор товара" });
        }

        var validation = ValidateProduct(product, requireId: true);
        if (validation is not null)
        {
            return BadRequest(validation);
        }

        var existing = await _db.Products.FindAsync(product.Id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.Name = product.Name.Trim();
        existing.Description = product.Description;
        existing.Price = product.Price;
        existing.Quantity = product.Quantity;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete]
    public async Task<IActionResult> Delete([FromQuery] int id)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Некорректный идентификатор товара" });
        }

        var product = await _db.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static Dictionary<string, string[]>? ValidateProduct(Product product, bool requireId)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(product);
        Validator.TryValidateObject(product, context, results, validateAllProperties: true);

        if (requireId && product.Id <= 0)
        {
            results.Add(new ValidationResult("Некорректный идентификатор товара", [nameof(Product.Id)]));
        }

        if (results.Count == 0)
        {
            return null;
        }

        return results
            .GroupBy(r => r.MemberNames.FirstOrDefault() ?? string.Empty)
            .ToDictionary(
                g => g.Key,
                g => g.Select(r => r.ErrorMessage ?? "Ошибка проверки").ToArray());
    }
}
