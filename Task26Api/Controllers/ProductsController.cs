using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Task26Api.Dtos;
using Task26Api.Services;

namespace Task26Api.Controllers;

[Route("api/products")]
public class ProductsController : ApiControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult GetAll()
        => Ok(_productService.GetAll());

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
        => FromResult(_productService.GetById(id));

    [Authorize]
    [HttpPost]
    public IActionResult Create(ProductRequestDto dto)
        => FromResult(_productService.Create(dto));

    [Authorize]
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, ProductRequestDto dto)
        => FromResult(_productService.Update(id, dto));

    [Authorize]
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
        => FromResult(_productService.Delete(id));
}
