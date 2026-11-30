using DTO;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class AccountDAL
    {
        string connectionString = @"Server=.; Database=vinhvodb; Integrated Security=True";

        public bool Login(string user, string pass)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Users WHERE Username = @user AND Password = @pass";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user", user);
                cmd.Parameters.AddWithValue("@pass", pass);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        public bool IsDuplicate(string cccd, string phone)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Users WHERE CCCD = @cccd OR Phone = @phone";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@cccd", cccd);
                cmd.Parameters.AddWithValue("@phone", phone);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public bool RegisterUser(UserDTO user, string password)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Thêm CreatedAt vào danh sách cột và dùng GETDATE() trong VALUES
                string query = "INSERT INTO Users (UserID, Username, Password, FullName, Phone, CCCD, Address, AvatarPath, Role, CreatedAt) " +
                               "VALUES (@id, @user, @pass, @name, @phone, @cccd, @addr, @img, @role, GETDATE())";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", user.UserID);
                cmd.Parameters.AddWithValue("@user", user.CCCD); // Username là CCCD
                cmd.Parameters.AddWithValue("@pass", password);
                cmd.Parameters.AddWithValue("@name", user.FullName);
                cmd.Parameters.AddWithValue("@phone", user.Phone);
                cmd.Parameters.AddWithValue("@cccd", user.CCCD);
                cmd.Parameters.AddWithValue("@addr", user.Address);
                cmd.Parameters.AddWithValue("@img", user.AvatarPath);
                cmd.Parameters.AddWithValue("@role", user.Role);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public string GetUserRole(string username)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Kiểm tra cả bảng AdminAccount và bảng Users
                // Cách đơn giản nhất cho đồ án của bạn:
                if (username == "ad") return "admin";

                string query = "SELECT Role FROM Users WHERE Username = @user";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user", username);
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != null ? result.ToString() : "member";
            }
        }
    }
}