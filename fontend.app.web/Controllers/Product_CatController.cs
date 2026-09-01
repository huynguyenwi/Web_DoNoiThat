using csdl.web.Services;
using Microsoft.AspNetCore.Mvc;

namespace huy.Controllers
{
    [Produces("application/json")]
    [Route("~/Publication_Cat")]
    public class Product_CatController : Controller
    {
        private readonly Product_CatService_I _Product_CatService;

        public Product_CatController(Product_CatService_I Product_CatService)
        {
            _Product_CatService = Product_CatService;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
