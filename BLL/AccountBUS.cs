using DAL;
using DTO;
using System;
using System.Collections.Generic;

namespace BUS
{
    public class AccountBUS
    {
        AccountDAL dal = new AccountDAL();

        public bool Authenticate(string user, string pass)
        {
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
                return false;

            return dal.Login(user, pass);
        }
        public string CreateAccount(UserDTO user, out string msg)
        {
            List<string> errors = new List<string>();

            // 1. Kiểm tra ảnh đại diện (Bắt buộc)
            if (string.IsNullOrEmpty(user.AvatarPath))
            {
                errors.Add("- Bạn vui lòng chọn ảnh đại diện.");
            }

            // 2. Kiểm tra định dạng CCCD
            if (user.CCCD.Length != 12)
            {
                errors.Add("- Số CCCD phải bắt buộc 12 số.");
            }

            // 3. Kiểm tra định dạng SĐT
            if (user.Phone.Length != 10)
            {
                errors.Add("- Số điện thoại phải bắt buộc 10 số.");
            }

            // 4. Nếu định dạng đã đúng hết thì mới check trùng trong DB
            if (errors.Count == 0)
            {
                if (dal.IsDuplicate(user.CCCD, user.Phone))
                {
                    errors.Add("- CCCD hoặc Số điện thoại đã tồn tại.");
                }
            }

            // 5. Nếu có lỗi thì dồn lại trả về giao diện
            if (errors.Count > 0)
            {
                msg = "Thông tin không hợp lệ:\n" + string.Join("\n", errors);
                return null;
            }

            // 6. Mọi thứ OK -> Tiến hành lưu
            user.UserID = new Random().Next(1000000000, 1999999999).ToString();
            if (dal.RegisterUser(user, "demo@123"))
            {
                msg = "Đăng ký thành công!";
                return user.UserID;
            }

            msg = "Lỗi kết nối cơ sở dữ liệu!";
            return null;
        }
        public string GetRole(string username)
        {
            return dal.GetUserRole(username);
        }
    }
}