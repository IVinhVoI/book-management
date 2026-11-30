using System;

namespace DTO
{
    public class UserDTO
    {
        // 1. Mã định danh duy nhất của người dùng
        public string UserID { get; set; }

        // 2. Tên đăng nhập (Thường dùng số CCCD hoặc Mã sinh viên)
        public string Username { get; set; }

        // 3. Mật khẩu (Dùng để Admin xác thực khi bấm vào ô Password)
        public string Password { get; set; }

        // 4. Họ và tên đầy đủ
        public string FullName { get; set; }

        // 5. Số điện thoại liên lạc
        public string Phone { get; set; }

        // 6. Số Căn cước công dân
        public string CCCD { get; set; }

        // 7. Địa chỉ thường trú
        public string Address { get; set; }

        // 8. Đường dẫn lưu trữ ảnh đại diện
        public string AvatarPath { get; set; }

        // 9. Vai trò (Mặc định là member để phân biệt với admin)
        public string Role { get; set; } = "member";

        // 10. Trạng thái tài khoản: 
        // "active" (Hoạt động), "locked" (Khóa tạm thời), "banned" (Cấm vĩnh viễn)
        public string Status { get; set; } = "active";

        // 11. Thời gian tạo tài khoản
        public DateTime CreatedAt { get; set; }
    }
}