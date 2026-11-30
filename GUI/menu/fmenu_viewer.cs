using System;
using System.Drawing;
using System.Windows.Forms;

namespace GUI
{
    public partial class fmenu_viewer : UserControl
    {
        public fmenu_viewer()
        {
            InitializeComponent();
        }

        // --- HÀM BỔ TRỢ ---

        private void HighlightButton(object sender)
        {
            Color activeColor = Color.FromArgb(45, 73, 91);
            Color defaultColor = Color.Transparent; // Hoặc màu nền menu của bạn

            foreach (Control c in this.Controls)
            {
                if (c is Button btn) btn.BackColor = defaultColor;
            }

            ((Button)sender).BackColor = activeColor;
        }

        private void LoadContent(UserControl uc)
        {
            home fHome = this.ParentForm as home;
            if (fHome != null) fHome.HienThiContent(uc);
        }

        // --- SỰ KIỆN CLICK ---

        private void btn_home_Click(object sender, EventArgs e)
        {
            HighlightButton(sender);
            LoadContent(new viewer_home());
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            HighlightButton(sender);
            // Mở form login dưới dạng hội thoại
            login fLogin = new login();
            this.ParentForm.Hide(); // Ẩn trang chủ đi
            fLogin.ShowDialog();
            this.ParentForm.Close(); // Đóng hẳn nếu login xử lý chuyển form
        }

        private void btn_register_Click(object sender, EventArgs e)
        {
            HighlightButton(sender);
            register fReg = new register();
            // Đánh dấu đến từ viewer
            fReg.FromSource = "viewer";

            this.ParentForm.Hide();
            fReg.ShowDialog();
            this.ParentForm.Close();
        }
    }
}