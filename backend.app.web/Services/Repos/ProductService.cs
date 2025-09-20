using core.data;
using CRM.data;
using csdl.web.Services;
using Microsoft.Extensions.Caching.Memory;
using ServiceStack;
using ServiceStack.OrmLite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core;
using System.Linq;
using System.Threading.Tasks;
using static core.data.ResultModel;
namespace core.Services
{
    public class ProductService : HuyService, ProductService_I
    {
        private readonly IMemoryCache _cache;
        public ProductService(
          IMemoryCache cache
        )
        {
            _cache = cache;
        }

        public async Task<List<vw_Product>> GetSanPhamTrangChu()
        {

            //string cacheKey = $"HomeProducts_{page.offset}_{page.limit}_{page.search}_{page.home_type}_{page.orderby}";

            //if (_cache.TryGetValue(cacheKey, out List<vw_Products_Home> cachedData))
            //{
            //    return cachedData; // ✅ Trả về cache
            //}
            using (var db = _connectionData.OpenDbConnection())
            {
                var query = Query_ViewAllItemTrangChu(db);
                var rows = await db.SelectAsync(query);
                var result = rows.GroupBy(r => r.productId).Select(g => g.First()).ToList();

                // ✅ Lưu cache (5 phút)
               // _cache.Set(cacheKey, result, DefaultDurationcache);

                return result;
            }
        }

        private SqlExpression<vw_Product> Query_ViewAllItemTrangChu(IDbConnection db)
        {
            var query = db.From<vw_Product>();
            query = query.Where((vw_Product e) => e.isDeleted == false || e.isDeleted == null);
            return query;
        }





    }
}


