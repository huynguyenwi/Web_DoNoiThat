using csdl.web.Services;
using Microsoft.AspNetCore.Mvc;
using core.data;
using core.Models;
using core.Services;
using CRM.data;

namespace huy.Controllers
{
    [Produces("application/json")]
    [Route("~/Product")]
    public class ProductController : Controller
    {
        private readonly ProductService_I _ProductService;

        public ProductController(ProductService_I ProductService)
        {
            _ProductService = ProductService;
        }

 
        [HttpGet]
        [Route("~/Products")]
        [Route("~/san-pham")]
        public async Task<IActionResult> Index()
        {
            var arrData = await _ProductService.GetSanPhamTrangChu();
            return View("Index", arrData);
        }

        //[HttpGet]
        //[Route("~/Products")]
        //[Route("~/san-pham")]
        //public async Task<IActionResult> Index(string search, Guid cateid, int start = 1, int length = 24, int orderby = 1, string tag = "")
        //{
        //    var filter = new Product_SearchModel() { offset = start, limit = length, search = search ?? "", cateid = cateid, tagId = tag, orderby = orderby };
        //    var arrData = await _ProductService.GetSanPhamTrangChu(filter);
        //    var recordsTotal = await _ProductService.CountSanPhamTrangChu(filter);

        //    if (recordsTotal > 0)
        //    {
        //        int count = (int)recordsTotal;
        //        int rowStart = ((start - 1) * length) + 1;
        //        int rowEnd = start * length;
        //        PagingModel paging = new PagingModel(start, length, search, count, rowStart, rowEnd);
        //        ViewBag.PagingModel = paging;
        //    }
        //    if (cateid == null) cateid = Guid.Empty;
        //    Product_model product_model = new Product_model();
        //    product_model._arrData = arrData;
        //    var arrCate = await _ProductService.GetAllCateAndCountnew();
        //    product_model.arrCate = arrCate.FindAll(x => x.Parentid == Guid.Empty || x.Parentid == null).OrderBy(x => x.Orderstt).ToList();
        //    product_model.arrBestsellproducts = await _ProductService.GetBestSellerItems();
        //    product_model.arrProductTag = await _ProductService.GetAllProductTag();
        //    ViewBag.orderby = orderby;
        //    ViewBag.length = length;
        //    ViewBag.cateid = cateid;
        //    ViewBag.start = start;
        //    ViewBag.search = search;
        //    ViewBag.tag = tag;
        //    return View("Index", product_model);
        //}

    }
}
