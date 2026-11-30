using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class UserDAL
    {
        private string connStr = @"Data Source=.;Initial Catalog=vinhvodb;Integrated Security=True";

        public DataTable GetAllMembers()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                // Lọc chỉ lấy member và không lấy admin
                string query = "SELECT * FROM Users WHERE Role = 'member'";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                conn.Open();
                da.Fill(dt);
            }
            return dt;
        }
    }
}