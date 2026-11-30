using GUI.admin;
using System;
using System.Drawing; // Cần thư viện này để dùng Color
using System.Windows.Forms;

namespace GUI
{
    public partial class fmenu_admin : UserControl
    {
        public fmenu_admin()
        {
            InitializeComponent();
        }

        // --- HÀM BỔ TRỢ ---

        // Hàm này giúp đổi màu nút đang chọn sang 45, 73, 91
        private void HighlightButton(object sender)
        {
            Color activeColor = Color.FromArgb(45, 73, 91); // Màu bạn chọn
            Color defaultColor = Color.Transparent;        // Màu mặc định (thường là trong suốt)

            // Duyệt qua tất cả control trong Menu này
            foreach (Control c in this.Controls)
            {
                // Nếu là Button thì trả về màu mặc định
                if (c is Button btn)
                {
                    btn.BackColor = defaultColor;
                }
            }

            // Làm sáng riêng cái nút vừa được bấm
            if (sender is Button clickedButton)
            {
                clickedButton.BackColor = activeColor;
            }
        }

        private void LoadUC(UserControl uc)
        {
            home fHome = this.ParentForm as home;
            if (fHome != null)
            {
                fHome.HienThiContent(uc);
            }
        }

        // --- CÁC SỰ KIỆN CLICK (ĐÃ THÊM LỆNH SÁNG NÚT) ---

        private void btn_document_Click(object sender, EventArgs e)
        {
            HighlightButton(sender); // Làm sáng nút
            LoadUC(new admin_document());
        }

        private void btn_admin_transaction_Click(object sender, EventArgs e)
        {
            HighlightButton(sender);
            LoadUC(new admin_transaction());
        }

        private void btn_warehouse_Click(object sender, EventArgs e)
        {
            HighlightButton(sender);
            LoadUC(new admin_warehouse());
        }

        private void btn_budget_Click(object sender, EventArgs e)
        {
            HighlightButton(sender);
            LoadUC(new admin_budget());
        }

        private void btn_thehost_Click(object sender, EventArgs e)
        {
            HighlightButton(sender);
            LoadUC(new admin_thehost());
        }

        private void btn_general_statistics_Click(object sender, EventArgs e)
        {
            HighlightButton(sender);
            LoadUC(new admin_generalstatistics());
        }

        private void btn_regulations_Click(object sender, EventArgs e)
        {
            HighlightButton(sender);
            LoadUC(new admin_regulations());
        }

        private void btn_activity_diary_Click(object sender, EventArgs e)
        {
            HighlightButton(sender);
            LoadUC(new admin_systemdiary());
        }


        // Hàm này giúp bên ngoài ra lệnh cho Menu tự sáng nút dựa theo loại trang
        // Hàm này giúp home.cs điều khiển việc sáng nút từ bên ngoài
        public void SetActiveMenuByUC(UserControl uc)
        {
            // Dựa vào kiểu của UserControl đang hiển thị mà sáng nút tương ứng
            if (uc is admin_document || uc is admin_document_addxedit)
                HighlightButton(btn_document);
            else if (uc is admin_transaction)
                HighlightButton(btn_admin_transaction);
            else if (uc is admin_budget || uc is admin_budget_penalty)
                HighlightButton(btn_budget);
            else if (uc is admin_warehouse)
                HighlightButton(btn_warehouse);
            else if (uc is admin_thehost)
                HighlightButton(btn_thehost);
            else if (uc is admin_generalstatistics)
                HighlightButton(btn_general_statistics);
            else if (uc is admin_regulations)
                HighlightButton(btn_regulations);
            else if (uc is admin_systemdiary)
                HighlightButton(btn_activity_diary);
        }
    }
}