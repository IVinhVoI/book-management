using System;

namespace DTO
{
    public class ProductDTO
    {
        public string ProductID { get; set; }
        public string Format { get; set; }
        public string Classification { get; set; }
        public string Title { get; set; }
        public string AlternativeTitle { get; set; }
        public string Tags { get; set; }
        public string Authors { get; set; }
        public string Status { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string Synopsis { get; set; }
        public string ImagePath { get; set; }
        public string Location { get; set; }

        // MỚI THÊM: Quản lý số lượng tồn kho
        public int Stock { get; set; }

        // SỬA: Thêm dấu ? để tránh lỗi tham chiếu khi DB trả về giá trị Null
        public DateTime? CreatedAt { get; set; }
    }
}