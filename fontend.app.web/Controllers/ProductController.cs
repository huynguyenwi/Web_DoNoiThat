using core.data;
using core.model;
using core.Models;
using core.Services;
using CRM.data;
using csdl.web.Services;
using Microsoft.AspNetCore.Mvc;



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
        [Route("~/Product/ProductDetail/{productId}")]
        public async Task<PartialViewResult> ProductDetail([FromRoute] Guid productId)
        {
            Product_ViewDetail info = new Product_ViewDetail();
            var product = await _ProductService.GetViewByID(productId);
            info.product = (product != null ? product : new vw_Product());

            var arrProductModel = await _ProductService.GetProductModel(productId);
            info.arrProductModel = (arrProductModel != null ? arrProductModel : new List<vw_ProductModels>());

            var arrProductModelImage = await _ProductService.GetProductModelImage(productId);
            info.arrProductModelImage = (arrProductModelImage != null ? arrProductModelImage : new List<vw_ProductModelImages>());

            var arrRelated = await _ProductService.GetProductRelated(info.product.categoryId);
            info.arrRelated = (arrRelated != null ? arrRelated : new List<vw_Products_Home>());
            arrRelated = arrRelated.FindAll(e => e.productId != info.product.productId); // loại bỏ sản phẩm hiện tại khỏi danh sách liên quan
            info.arrRelated = arrRelated.Take(5).ToList();



            return PartialView("ProductDetail", info);
        }

        [HttpGet]
        //[Route("~/Product/ListProducts")]
        [Route("~/ListProducts")]
        public async Task<IActionResult> ListProducts()
        {
            return View("ListProducts");
        }



        [HttpGet]
        public async Task<PartialViewResult> Index()
        {
            Product_Filter Filter = new Product_Filter();

            return PartialView("Index", Filter);

        }


        [HttpGet]
        [Route("~/Product")]
        public async Task<IActionResult> ListProduct(int start = 1, int length = 20, string search = "", Guid? cateid = null, int orderby = 1, string tag = "")
        {
            var filter = new Product_SearchModel()
            {
                offset = start,
                limit = length,
                search = search ?? "",
                cateid = cateid,
                orderby = orderby,
                tagId = tag
            };
            var model = new HomeModel();
            model.arrProductsHome = await _ProductService.GetAllProduct(filter) ?? new List<vw_Products_Home>();
            //var arrData = await _ProductService.GetViewAllItem(filter) ?? new List<vw_PublicationHome>();
            var recordsTotal = await _ProductService.CountViewAll(filter);

            if (recordsTotal > 0)
            {
                int count = (int)recordsTotal;
                int rowStart = ((start - 1) * length) + 1;
                int rowEnd = start * length;
                if (rowEnd > count) rowEnd = count;

                PagingModel paging = new PagingModel(start, length, search, count, rowStart, rowEnd);
                ViewBag.PagingModel = paging;
            }

            ViewBag.orderby = orderby;
            ViewBag.length = length;
            //ViewBag.cateid = cateid;
            ViewBag.cateid = cateid ?? Guid.Empty;
            ViewBag.start = start;
            ViewBag.search = search ?? "";

            return View("Index", model);
        }

    }
}
