using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BUS; // Gọi tầng nghiệp vụ
using DTO; // Gọi đối tượng chứa dữ liệu

namespace GUI
{
    public partial class register : Form
    {
        // Khai báo BUS và biến hỗ trợ
        AccountBUS bus = new AccountBUS();
        string selectedImgPath = "";

        // Biến này để ghi nhớ bạn đến từ đâu (Login hay Viewer)
        public string FromSource { get; set; }

        public register()
        {
            InitializeComponent();
        }

        // --- NÚT QUAY LẠI: Xử lý logic "đi đâu về đó" ---
        private void btn_back_Click(object sender, EventArgs e)
        {
            this.Hide();

            if (FromSource == "login")
            {
                // Nếu từ Login qua thì quay lại Login
                login fLogin = new login();
                fLogin.ShowDialog();
            }
            else
            {
                // Nếu từ Viewer qua (hoặc mặc định) thì quay lại Home
                home fHome = new home();
                // Home_Load sẽ tự động nạp lại giao diện Viewer
                fHome.ShowDialog();
            }

            this.Close();
        }

        // --- NÚT XÁC NHẬN: Đăng ký tài khoản ---
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // 1. Đóng gói dữ liệu vào DTO
            UserDTO newUser = new UserDTO
            {
                FullName = txtFullname.Text,
                Phone = txtPhone.Text,
                CCCD = txtCCCD.Text,
                Address = txtAddress.Text,
                AvatarPath = selectedImgPath,
                Role = "member" // Mặc định luôn là member
            };

            string message = "";

            // 2. Gọi BUS xử lý (trong BUS đã có logic gom lỗi CCCD/SĐT và check trùng)
            string newID = bus.CreateAccount(newUser, out message);

            if (newID != null)
            {
                // 3. Thông báo thành công rực rỡ
                string info = $"Đăng ký thành công!\n" +
                              $"--------------------------\n" +
                              $"ID tài khoản: {newID}\n" +
                              $"Tên tài khoản (CCCD): {newUser.CCCD}\n" +
                              $"Mật khẩu: demo@123";

                MessageBox.Show(info, "Thông báo thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Đăng ký xong thì cho về lại màn hình Login để họ đăng nhập thử luôn
                this.Hide();
                login fLogin = new login();
                fLogin.ShowDialog();
                this.Close();
            }
            else
            {
                // Hiện các lỗi dồn lại (ví dụ: thiếu số CCCD, sai SĐT...)
                MessageBox.Show(message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // --- CÁC HÀM CÒN LẠI (GIỮ NGUYÊN ĐỂ KHÔNG LỖI DESIGNER) ---
        private void picboxAvatar_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            if (open.ShowDialog() == DialogResult.OK)
            {
                selectedImgPath = open.FileName;
                picboxAvatar.Image = Image.FromFile(selectedImgPath);
            }
        }

        private void txtFullname_TextChanged(object sender, EventArgs e) { }
        private void txtPhone_TextChanged(object sender, EventArgs e) { }
        private void txtCCCD_TextChanged(object sender, EventArgs e) { }
        private void txtAddress_TextChanged(object sender, EventArgs e) { }
    }
}