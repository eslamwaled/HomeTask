using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Task28Api.Common;
using Task28Api.Dtos;
using Task28Api.Services;

namespace Task28Api.Controllers;

/// <summary>
/// v1 product catalog endpoints: paged listing, lookup by id, and authenticated CRUD.
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/products")]
public class ProductsController : ApiControllerBase
{
    private readonly IProductService _productService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductsController"/> class.
    /// </summary>
    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    /// <summary>
    /// Retrieves a filtered, sorted, and paged list of products.
    /// </summary>
    /// <param name="parameters">Paging, filtering, and sorting options.</param>
    /// <returns>The requested page of products.</returns>
    /// <response code="200">The page of products was retrieved successfully.</response>
    /// <response code="400">The <c>sortBy</c> value was not recognized.</response>
    [HttpGet]
    [ResponseCache(Duration = 60, Location = ResponseCacheLocation.Any, VaryByQueryKeys = new[] { "*" })]
    [ProducesResponseType(typeof(PagedResult<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll([FromQuery] ProductQueryParameters parameters)
        => FromResult(await _productService.GetPagedAsync(parameters));

    /// <summary>
    /// Retrieves a single product by identifier.
    /// </summary>
    /// <param name="id">The product identifier.</param>
    /// <returns>The matching product.</returns>
    /// <response code="200">The product was found.</response>
    /// <response code="404">No product exists with the given id.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
        => FromResult(await _productService.GetByIdAsync(id));

    /// <summary>
    /// Creates a new product.
    /// </summary>
    /// <param name="dto">The product details.</param>
    /// <returns>The newly created product.</returns>
    /// <response code="201">The product was created.</response>
    /// <response code="400">The request body failed validation.</response>
    /// <response code="401">No valid access token was supplied.</response>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        var result = await _productService.CreateAsync(dto);
        if (!result.IsSuccess)
            return FromResult(result);

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id, version = "1" }, result.Value);
    }

    /// <summary>
    /// Updates an existing product.
    /// </summary>
    /// <param name="id">The product identifier.</param>
    /// <param name="dto">The updated product details.</param>
    /// <returns>The updated product.</returns>
    /// <response code="200">The product was updated.</response>
    /// <response code="400">The request body failed validation.</response>
    /// <response code="401">No valid access token was supplied.</response>
    /// <response code="404">No product exists with the given id.</response>
    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdateProductDto dto)
        => FromResult(await _productService.UpdateAsync(id, dto));

    /// <summary>
    /// Deletes an existing product.
    /// </summary>
    /// <param name="id">The product identifier.</param>
    /// <response code="200">The product was deleted.</response>
    /// <response code="401">No valid access token was supplied.</response>
    /// <response code="404">No product exists with the given id.</response>
    [HttpDelete("{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
        => FromResult(await _productService.DeleteAsync(id));
}
