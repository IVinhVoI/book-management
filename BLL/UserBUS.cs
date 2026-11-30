using System.Data;
using DAL;

namespace BUS
{
    public class UserBUS
    {
        UserDAL dal = new UserDAL();

        public DataTable GetAllMembers()
        {
            return dal.GetAllMembers();
        }
    }
}