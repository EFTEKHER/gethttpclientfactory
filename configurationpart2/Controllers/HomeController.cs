using configurationpart2.Models;
using configurationpart2.ServiceContract;
using Microsoft.AspNetCore.Mvc;

namespace configurationpart2.Controllers
{
    public class HomeController : Controller
    {
        private readonly IFinhubService _finhubService;

        public HomeController(IFinhubService finhubService)
        {
            _finhubService = finhubService;
        }
        [Route("/")]
        public async Task<IActionResult> Index()
        {
            Stock stock = await _finhubService.GetStockPriceQuoteAsync("AAPL");

            return View(stock);
        }
    }
}
