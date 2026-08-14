using configurationpart2.Models;
using configurationpart2.ServiceContract;
using System.Text.Json;

namespace configurationpart2.Services
{
    public class FinhubService : IFinhubService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public FinhubService(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<Stock> GetStockPriceQuoteAsync(
            string stockSymbol)
        {
            if (string.IsNullOrWhiteSpace(stockSymbol))
            {
                throw new ArgumentException(
                    "A stock symbol is required.",
                    nameof(stockSymbol));
            }

            string token = _configuration["Finnhub:Token"]
                ?? throw new InvalidOperationException(
                    "The Finnhub API token is not configured.");

            string endpoint = _configuration["Finnhub:StockQuoteUrl"]
                ?? throw new InvalidOperationException(
                    "The Finnhub stock quote URL is not configured.");

            using HttpClient httpClient = _httpClientFactory.CreateClient();
            string requestUri =
                $"{endpoint}?symbol={Uri.EscapeDataString(stockSymbol)}" +
                $"&token={Uri.EscapeDataString(token)}";

            using HttpResponseMessage response = await httpClient.GetAsync(requestUri);
            response.EnsureSuccessStatusCode();

            await using Stream contentStream = await response.Content.ReadAsStreamAsync();
            Stock? quote =
                await JsonSerializer.DeserializeAsync<Stock>(contentStream);

            if (quote is null)
            {
                throw new JsonException("Finnhub returned an empty response.");
            }

            quote.Symbol = stockSymbol.ToUpperInvariant();
            return quote;
        }
    }
}
