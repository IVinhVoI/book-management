using System;
using System.Drawing; // Cần thư viện này để xử lý màu sắc
using System.Windows.Forms;

namespace GUI
{
    public partial class fmenu_member : UserControl
    {
        public fmenu_member()
        {
            InitializeComponent();
        }

        // --- HÀM BỔ TRỢ ---

        // Hàm làm sáng nút được chọn (màu 45, 73, 91)
        private void HighlightButton(object sender)
        {
            Color activeColor = Color.FromArgb(45, 73, 91);
            Color defaultColor = Color.Transparent; // Hoặc màu nền Menu của bạn

            foreach (Control c in this.Controls)
            {
                if (c is Button btn)
                {
                    btn.BackColor = defaultColor;
                }
            }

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

        // --- CÁC SỰ KIỆN CLICK ---

        private void btn_doclist_Click(object sender, EventArgs e)
        {
            HighlightButton(sender); // Làm sáng nút
            LoadUC(new member_doclist());
        }

        private void btn_ranking_Click(object sender, EventArgs e)
        {
            HighlightButton(sender);
            LoadUC(new member_rankings());
        }

        private void btn_member_transaction_Click(object sender, EventArgs e)
        {
            HighlightButton(sender);
            LoadUC(new member_transaction());
        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
            // Đối với Logout, có thể không cần Highlight vì chúng ta sắp chuyển Form
            DialogResult dr = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                home fHome = this.ParentForm as home;
                if (fHome != null)
                {
                    fHome.HienThiMenu("viewer");
                    fHome.HienThiContent(new viewer_home());
                }
            }
        }
    }
}