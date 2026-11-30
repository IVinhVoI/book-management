using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class ProductDAL
    {
        private string connectionString = @"Data Source=.;Initial Catalog=vinhvodb;Integrated Security=True";

        public DataTable GetAllProducts()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Products";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                conn.Open();
                da.Fill(dt);
            }
            return dt;
        }

        public bool AddProduct(ProductDTO p)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Products (ProductID, Format, Classification, Title, AlternativeTitle, Tags, Authors, Status, ReleaseDate, Synopsis, ImagePath, Location) " +
                               "VALUES (@id, @format, @class, @title, @alt, @tags, @auth, @status, @date, @syn, @img, @loc)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", p.ProductID);
                cmd.Parameters.AddWithValue("@format", p.Format);
                cmd.Parameters.AddWithValue("@class", p.Classification);
                cmd.Parameters.AddWithValue("@title", p.Title);
                cmd.Parameters.AddWithValue("@alt", (object)p.AlternativeTitle ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@tags", (object)p.Tags ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@auth", (object)p.Authors ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@status", p.Status);
                cmd.Parameters.AddWithValue("@date", p.ReleaseDate);
                cmd.Parameters.AddWithValue("@syn", (object)p.Synopsis ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@img", (object)p.ImagePath ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@loc", (object)p.Location ?? DBNull.Value);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateProduct(ProductDTO p)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Products SET Format=@format, Classification=@class, Title=@title, AlternativeTitle=@alt, " +
                               "Tags=@tags, Authors=@auth, Status=@status, ReleaseDate=@date, Synopsis=@syn, " +
                               "ImagePath=@img, Location=@loc WHERE ProductID=@id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", p.ProductID);
                cmd.Parameters.AddWithValue("@format", p.Format);
                cmd.Parameters.AddWithValue("@class", p.Classification);
                cmd.Parameters.AddWithValue("@title", p.Title);
                cmd.Parameters.AddWithValue("@alt", (object)p.AlternativeTitle ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@tags", (object)p.Tags ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@auth", (object)p.Authors ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@status", p.Status);
                cmd.Parameters.AddWithValue("@date", p.ReleaseDate);
                cmd.Parameters.AddWithValue("@syn", (object)p.Synopsis ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@img", (object)p.ImagePath ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@loc", (object)p.Location ?? DBNull.Value);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteProduct(string id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Products WHERE ProductID = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public int CountProductsByLocation(string location)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Products WHERE Location = @loc";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@loc", location);

                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }
        public bool UpdateStock(string productId, int amount) // amount có thể là 1 hoặc -1
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Products SET Stock = Stock + @amt WHERE ProductID = @pid";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@amt", amount);
                cmd.Parameters.AddWithValue("@pid", productId);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public int GetStock(string productId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Stock FROM Products WHERE ProductID = @pid";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@pid", productId);
                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != null ? (int)result : 0;
            }
        }
        public ProductDTO GetProductByID(string id)
        {
            ProductDTO p = null;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Products WHERE ProductID = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        p = new ProductDTO
                        {
                            ProductID = dr["ProductID"].ToString(),
                            Format = dr["Format"].ToString(),
                            Classification = dr["Classification"].ToString(),
                            Title = dr["Title"].ToString(),
                            AlternativeTitle = dr["AlternativeTitle"]?.ToString(),
                            Tags = dr["Tags"]?.ToString(),
                            Authors = dr["Authors"]?.ToString(),
                            Status = dr["Status"].ToString(),
                            ReleaseDate = Convert.ToDateTime(dr["ReleaseDate"]),
                            Synopsis = dr["Synopsis"]?.ToString(),
                            ImagePath = dr["ImagePath"]?.ToString(),
                            Location = dr["Location"]?.ToString(),
                            Stock = Convert.ToInt32(dr["Stock"])
                        };
                    }
                }
            }
            return p;
        }

    }
}