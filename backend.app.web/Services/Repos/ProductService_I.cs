using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CRM.data;
using core.data;
namespace csdl.web.Services
{
    public interface ProductService_I
    {
        Task<List<vw_Product>> GetSanPhamTrangChu();
    }
}
