using System;
using System.Data;
using DAL;
using DTO;

namespace BUS
{
    public class TransactionBUS
    {
        TransactionDAL transDal = new TransactionDAL();
        ProductDAL prodDal = new ProductDAL();

        public DataTable GetBorrowedBooks(string userId) => transDal.GetBorrowedBooks(userId);

        public string BorrowBook(string userId, string productId)
        {
            // 1. Check tồn kho
            if (prodDal.GetStock(productId) <= 0) return "Sách đã hết trong kho!";

            // 2. Lưu giao dịch
            if (transDal.AddTransaction(userId, productId))
            {
                prodDal.UpdateStock(productId, -1); // Giảm kho đi 1
                return "Success";
            }
            return "Lỗi hệ thống!";
        }

        public bool ReturnBook(string userId, string productId, string damage)
        {
            if (transDal.ReturnBook(userId, productId, damage))
            {
                prodDal.UpdateStock(productId, 1); // Trả lại kho 1
                return true;
            }
            return false;
        }

        // Kiểm tra quá hạn
        public bool IsOverdue(DateTime dueDate)
        {
            return DateTime.Now > dueDate;
        }
        //Gia hạn
        public bool ExtendBook(string userId, string productId)
        {
            return transDal.ExtendBook(userId, productId);
        }
    }
}