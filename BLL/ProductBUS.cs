using System;
using System.Collections.Generic;
using System.Data;
using DAL;
using DTO;

namespace BUS
{
    public class ProductBUS
    {
        // Khởi tạo đối tượng DAL để gọi các hàm truy vấn Database
        private ProductDAL dal = new ProductDAL();

        // 1. Lấy toàn bộ danh sách tác phẩm
        public DataTable GetAllProducts()
        {
            return dal.GetAllProducts();
        }

        // 2. Thêm mới tác phẩm
        public bool AddProduct(ProductDTO p)
        {
            // Có thể thêm logic kiểm tra dữ liệu tại đây trước khi gửi xuống DAL
            if (string.IsNullOrEmpty(p.ProductID) || string.IsNullOrEmpty(p.Title))
            {
                return false;
            }
            return dal.AddProduct(p);
        }

        // 3. Cập nhật thông tin tác phẩm
        public bool UpdateProduct(ProductDTO p)
        {
            return dal.UpdateProduct(p);
        }

        // 4. Xóa tác phẩm theo ID
        public bool DeleteProduct(string id)
        {
            return dal.DeleteProduct(id);
        }

        // 5. Đếm số lượng tác phẩm tại một vị trí kho cụ thể
        // Phục vụ logic kiểm tra sức chứa 50 cuốn/cột của bạn
        public int CountProductsByLocation(string location)
        {
            if (string.IsNullOrEmpty(location))
            {
                return 0;
            }
            return dal.CountProductsByLocation(location);
        }
        // Thêm vào ProductBUS.cs
        public ProductDTO GetProductByID(string id)
        {
            // Giả sử bạn đã có hàm này ở ProductDAL, nếu chưa có thì phải viết thêm ở DAL nhé
            return dal.GetProductByID(id);
        }

        public bool DecreaseStock(string id)
        {
            // Gọi hàm UpdateStock với giá trị -1
            return dal.UpdateStock(id, -1);
        }

        public bool IncreaseStock(string id)
        {
            // Gọi hàm UpdateStock với giá trị 1
            return dal.UpdateStock(id, 1);
        }
        public int GetStock(string id)
        {
            return dal.GetStock(id);
        }

    }
}