using Microsoft.AspNetCore.Mvc;

namespace MyApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static List<string> Products = new()
    {
        "Laptop",
        "Mouse",
        "Keyboard"
    };

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(Products);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        if (id < 0 || id >= Products.Count)
            return NotFound();

        return Ok(Products[id]);
    }

    [HttpPost]
    public IActionResult Add(string product)
    {
        Products.Add(product);
        return Created("", product);
    }
}
