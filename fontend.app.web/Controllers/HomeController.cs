using core.model;
using core.Services;
using csdl.web.Services;
using fontend.app.web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace fontend.app.web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ProductService_I _ProductService;

        public HomeController(ProductService_I ProductService)
        {
            _ProductService = ProductService;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new HomeModel();
            model.arrProductsHome = await _ProductService.GetProductsHome();
            return View("Index", model);
        }

    }
}
