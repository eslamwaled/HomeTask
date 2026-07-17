using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Task28Api.Common;
using Task28Api.Dtos;

namespace Task28Api.Tests;

/// <summary>
/// Integration tests for the v1 products endpoints, exercised end-to-end through an in-memory
/// test server backed by EF Core's InMemory provider.
/// </summary>
public class ProductsEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductsEndpointsTests"/> class.
    /// </summary>
    public ProductsEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    /// <summary>
    /// GET api/v1/products should return 200 OK with a non-empty page of seeded products.
    /// </summary>
    [Fact]
    public async Task GetAll_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/v1/products");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await response.Content.ReadFromJsonAsync<PagedResult<ProductDto>>();
        body.Should().NotBeNull();
        body!.Items.Should().NotBeEmpty();
    }

    /// <summary>
    /// GET api/v1/products/{id} with an id that does not exist should return 404 Not Found.
    /// </summary>
    [Fact]
    public async Task GetById_InvalidId_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/v1/products/99999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    /// <summary>
    /// POST api/v1/products without an Authorization header should return 401 Unauthorized.
    /// </summary>
    [Fact]
    public async Task Post_WithoutAuth_ReturnsUnauthorized()
    {
        var dto = new CreateProductDto
        {
            Name = "Unauthorized Test Product",
            Category = "Testing",
            Price = 9.99m
        };

        var response = await _client.PostAsJsonAsync("/api/v1/products", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
