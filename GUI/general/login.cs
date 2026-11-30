using BUS; // Đảm bảo bạn đã Add Reference tới BUS
using System;
using System.Drawing;
using System.Windows.Forms;

namespace GUI
{
    public partial class login : Form
    {
        // Khai báo lớp BUS để dùng chung cho cả Form
        AccountBUS bus = new AccountBUS();

        public login()
        {
            InitializeComponent();
        }

        // --- CÁC HÀM CŨ (GIỮ NGUYÊN ĐỂ KHÔNG LỖI DESIGNER) ---
        private void txtUser_TextChanged(object sender, EventArgs e)
        {
            // Cứ để trống ở đây
        }

        private void txtPass_TextChanged(object sender, EventArgs e)
        {
            // Cứ để trống ở đây
        }

        // --- LOGIC ĐĂNG NHẬP CHÍNH ---
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text;
            string pass = txtPass.Text;

            // Kiểm tra thông tin qua BUS
            if (bus.Authenticate(user, pass))
            {
                // 1. Lấy quyền (role) từ DB (admin hoặc member)
                string role = bus.GetRole(user);

                // 2. Khởi tạo Form Home
                home fHome = new home();

                // 3. Gọi hàm hiển thị đúng Menu theo quyền
                fHome.HienThiMenu(role);

                // 4. Chuyển trang
                this.Hide();
                fHome.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- CHUYỂN SANG TRANG ĐĂNG KÝ ---
        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // 1. Khởi tạo instance của Form register
            register fReg = new register();

            // 2. ĐÁNH DẤU: Báo cho trang Register biết là "đến từ login"
            fReg.FromSource = "login";

            // 3. Ẩn Form login hiện tại và mở Register
            this.Hide();
            fReg.ShowDialog();

            // 4. Đóng form login sau khi xong việc
            this.Close();
        }

        private void btn_back_Click_1(object sender, EventArgs e)
        {
            // Khởi tạo lại trang chủ
            home fHome = new home();
            this.Hide();

            // Khi mở lại home, nó sẽ tự chạy home_Load để hiện Viewer
            fHome.ShowDialog();

            this.Close();
        }

        private void txtUser_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUser.Text))
            {
                txtUser.Text = "Username";
                txtUser.ForeColor = Color.Gray;
            }
        }

        private void txtUser_Enter(object sender, EventArgs e)
        {
            if (txtUser.Text == "Username")
            {
                txtUser.Text = "";
                txtUser.ForeColor = Color.Black;
            }
        }

        private void txtPass_Enter(object sender, EventArgs e)
        {
            if (txtPass.Text == "Password")
            {
                txtPass.Text = "";
                txtPass.ForeColor = Color.Black;
            }
        }

        private void txtPass_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPass.Text))
            {
                txtPass.Text = "Password";
                txtPass.ForeColor = Color.Gray;
            }
        }
    }
}