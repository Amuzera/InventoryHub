using System.Net.Http.Json;
using System.Threading;
using ClientApp.Models;

namespace ClientApp.Services
{
    public sealed class ProductService
    {
        private readonly HttpClient _http;

        private Product[]? _cache;
        private DateTime _cachedAt;
        private static readonly TimeSpan _ttl = TimeSpan.FromMinutes(5);

        public ProductService(HttpClient http) => _http = http;

        public async Task<Product[]> GetProductsAsync(
            bool forceRefresh = false,
            CancellationToken ct = default)
        {
            // Return cached data if valid
            if (!forceRefresh && _cache is not null && DateTime.UtcNow - _cachedAt < _ttl)
                return _cache;

            // Fetch fresh data
            var data = await _http.GetFromJsonAsync<Product[]>("api/productlist", ct)
                       ?? Array.Empty<Product>();

            _cache = data;
            _cachedAt = DateTime.UtcNow;
            return data;
        }
    }
}
