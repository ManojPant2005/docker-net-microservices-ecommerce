using OrderService.Api.DTOs;
using OrderService.Api.Exceptions;
using System.Net;

namespace OrderService.Api.Clients;

public class ProductClient(HttpClient http, ILogger<ProductClient> logger) : IProductClient
{
	public async Task<ProductResponse?> GetByIdAsync(Guid id, CancellationToken ct)
	{
		try
		{
			var response = await http.GetAsync($"/api/products/{id}", ct);

			if (response.StatusCode == HttpStatusCode.NotFound)
				return null;

			response.EnsureSuccessStatusCode();
			return await response.Content.ReadFromJsonAsync<ProductResponse>(ct);
		}
		catch (HttpRequestException ex)
		{
			logger.LogError(ex, "Product Service call failed for product {ProductId}", id);
			throw new ServiceUnavailableException("Product Service is unavailable.", ex);
		}
		catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
		{
			logger.LogError(ex, "Product Service call timed out for product {ProductId}", id);
			throw new ServiceUnavailableException("Product Service timed out.", ex);
		}
	}
}