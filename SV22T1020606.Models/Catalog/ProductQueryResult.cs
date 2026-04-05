using System;
using System.Collections.Generic;

namespace SV22T1020606.Models.Catalog
{
    /// <summary>
    /// Kết quả tìm kiếm mặt hàng bao gồm danh sách dữ liệu và các thông tin phân trang
    /// </summary>
    public class ProductQueryResult
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public string SearchValue { get; set; } = "";
        public int CategoryID { get; set; } = 0;
        public int SupplierID { get; set; } = 0;
        public decimal MinPrice { get; set; } = 0;
        public decimal MaxPrice { get; set; } = 0;
        public int RowCount { get; set; }
        public List<Product> DataItems { get; set; } = new List<Product>();

        public int PageCount
        {
            get
            {
                if (PageSize <= 0) return 1;
                int n = RowCount / PageSize;
                if (RowCount % PageSize > 0) n++;
                return n;
            }
        }
    }
}