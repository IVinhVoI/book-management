using System;
using System.Windows.Forms;

namespace GUI
{
    public partial class home : Form
    {
        public home()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Hàm này dùng để nạp Menu tương ứng vào panelMenu bên trái
        /// </summary>
        /// <param name="role">Giá trị "admin" hoặc "member"</param>
        // Trong file home.cs
        public void HienThiMenu(string role)
        {
            panelMenu.Controls.Clear();

            if (role == "admin")
            {
                fmenu_admin menuAdmin = new fmenu_admin();
                menuAdmin.Dock = DockStyle.Fill;
                panelMenu.Controls.Add(menuAdmin);
            }
            else if (role == "member")
            {
                fmenu_member menuMember = new fmenu_member();
                menuMember.Dock = DockStyle.Fill;
                panelMenu.Controls.Add(menuMember);
            }
            else if (role == "viewer") // Thêm cái này để phục vụ Logout
            {
                fmenu_viewer menuViewer = new fmenu_viewer();
                menuViewer.Dock = DockStyle.Fill;
                panelMenu.Controls.Add(menuViewer);
            }
        }

        // Lưu ý: Tôi đã bỏ hàm HienThiMenuAdmin() cũ vì nó đã được 
        // gộp chung vào hàm HienThiMenu(string role) ở trên để dễ quản lý.
        public void HienThiContent(UserControl uc)
        {
            // 1. Dọn dẹp nội dung cũ trong panel bên phải
            panelContent.Controls.Clear();

            // 2. Thiết lập giao diện mới tràn đầy panel
            uc.Dock = DockStyle.Fill;

            // 3. Thêm vào panelContent
            panelContent.Controls.Add(uc);

            // --- ĐOẠN THÊM MỚI: Tự động báo cho Menu đổi màu ---
            foreach (Control c in panelMenu.Controls)
            {
                if (c is fmenu_admin menuAdmin)
                {
                    menuAdmin.SetActiveMenuByUC(uc);
                    break; // Tìm thấy menu admin rồi thì thôi không tìm nữa
                }
            }
        }

        private void home_Load_1(object sender, EventArgs e)
        {
            // Kiểm tra xem panelMenu đã có "ruột" chưa
            // Nếu chưa có (Count == 0) thì mới nạp Viewer làm mặc định
            if (panelMenu.Controls.Count == 0)
            {
                HienThiMenu("viewer");
                HienThiContent(new viewer_home());
            }
        }
    }
}