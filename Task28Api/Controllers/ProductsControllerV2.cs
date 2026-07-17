using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Task28Api.Dtos;
using Task28Api.Services;

namespace Task28Api.Controllers;

/// <summary>
/// v2 product catalog endpoints. Introduces a breaking response shape change to the product
/// listing endpoint: results are wrapped in a <see cref="ProductResponseV2"/> envelope containing
/// paging metadata alongside the data, instead of the flat <c>PagedResult&lt;ProductDto&gt;</c>
/// returned by v1.
/// </summary>
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/products")]
public class ProductsControllerV2 : ApiControllerBase
{
    private readonly IProductService _productService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductsControllerV2"/> class.
    /// </summary>
    public ProductsControllerV2(IProductService productService)
    {
        _productService = productService;
    }

    /// <summary>
    /// Retrieves a filtered, sorted, and paged list of products in the v2 envelope shape.
    /// </summary>
    /// <param name="parameters">Paging, filtering, and sorting options.</param>
    /// <returns>The requested page of products, wrapped with paging metadata.</returns>
    /// <response code="200">The page of products was retrieved successfully.</response>
    /// <response code="400">The <c>sortBy</c> value was not recognized.</response>
    [HttpGet]
    [ProducesResponseType(typeof(ProductResponseV2), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll([FromQuery] ProductQueryParameters parameters)
        => FromResult(await _productService.GetPagedV2Async(parameters));
}
