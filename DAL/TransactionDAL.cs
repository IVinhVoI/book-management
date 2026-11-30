using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class TransactionDAL
    {
        private string connStr = @"Data Source=.;Initial Catalog=vinhvodb;Integrated Security=True";

        // Lấy danh sách sách 1 user đang mượn
        // Trong TransactionDAL.cs
        public DataTable GetBorrowedBooks(string userId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                // JOIN để lấy Title của sách
                string query = @"SELECT t.ProductID, p.Title, t.DueDate 
                        FROM Transactions t 
                        JOIN Products p ON t.ProductID = p.ProductID 
                        WHERE t.UserID = @uid AND t.Status = 'borrowing'";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@uid", userId);
                conn.Open();
                da.Fill(dt);
            }
            return dt;
        }

        // Lưu lượt mượn mới
        public bool AddTransaction(string userId, string productId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "INSERT INTO Transactions (UserID, ProductID, DueDate) VALUES (@uid, @pid, DATEADD(day, 7, GETDATE()))";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.Parameters.AddWithValue("@pid", productId);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Trả sách
        public bool ReturnBook(string userId, string productId, string damage)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "UPDATE Transactions SET ReturnDate = GETDATE(), Status = 'returned', DamageStatus = @dmg " +
                               "WHERE UserID = @uid AND ProductID = @pid AND Status != 'returned'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.Parameters.AddWithValue("@pid", productId);
                cmd.Parameters.AddWithValue("@dmg", damage);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        //Gia hạn
        public bool ExtendBook(string userId, string productId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "UPDATE Transactions SET DueDate = DATEADD(day, 7, DueDate), Status = 'extended' " +
                               "WHERE UserID = @uid AND ProductID = @pid AND Status != 'returned'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.Parameters.AddWithValue("@pid", productId);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}