using configurationpart2.Models;

namespace configurationpart2.ServiceContract
{
    public interface IFinhubService
    {
        Task<Stock> GetStockPriceQuoteAsync(
            string stockSymbol
        );
    }
}
