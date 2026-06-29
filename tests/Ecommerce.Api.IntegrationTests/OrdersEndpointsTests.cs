using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Ecommerce.Api.IntegrationTests;

public class OrdersEndpointsTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public OrdersEndpointsTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetOrders_WithoutToken_ShouldReturnUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/orders");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_CreateOrder_GetById_ShouldWorkEndToEnd()
    {
        var client = _factory.CreateClient();

        var token = await AuthenticateAsync(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var createResponse = await client.PostAsJsonAsync("/api/orders", new
        {
            customerId = Guid.NewGuid(),
            items = new[]
            {
                new { productName = "Keyboard", quantity = 2, unitPrice = 100.0m },
            },
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        using var createdJson = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync());
        var createdOrder = createdJson.RootElement;
        var orderId = createdOrder.GetProperty("id").GetGuid();

        Assert.Equal("Pending", createdOrder.GetProperty("status").GetString());
        Assert.Equal(200m, createdOrder.GetProperty("totalAmount").GetDecimal());

        var getResponse = await client.GetAsync($"/api/orders/{orderId}");
        getResponse.EnsureSuccessStatusCode();

        using var fetchedJson = JsonDocument.Parse(await getResponse.Content.ReadAsStringAsync());
        Assert.Equal(orderId, fetchedJson.RootElement.GetProperty("id").GetGuid());
        Assert.Equal(1, fetchedJson.RootElement.GetProperty("items").GetArrayLength());
    }

    private static async Task<string> AuthenticateAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/auth/login", new
        {
            username = "dev@martech.com",
            password = "Senha@123",
        });
        response.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("accessToken").GetString()!;
    }
}
