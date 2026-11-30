using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DTO;
using GUI.admin;

namespace GUI
{
    public partial class admin_transaction : UserControl
    {
        // Khai báo BUS (Sẽ bổ sung code BUS ở phần sau)
        UserBUS userBus = new UserBUS();
        ProductBUS productBus = new ProductBUS();
        TransactionBUS transBus = new TransactionBUS();

        DataTable dtUsers;
        string currentMemberId = "";
        string currentPassword = ""; // Lưu tạm pass thật để đối chiếu
        int currentStatus = 1; // 1: Active, 2: Locked, 3: Banned

        // Quản lý trạng thái giao dịch
        bool isDirty = false; // Đang có thao tác dở dang
        string transactionMode = ""; // "borrow" hoặc "extend"

        // Danh sách sách
        List<string> currentBorrowedBookIDs = new List<string>(); // Mã sách đang mượn
        List<string> pendingBookIDs = new List<string>(); // Mã sách chuẩn bị mượn/gia hạn

        public admin_transaction()
        {
            InitializeComponent();
            SetupUI();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadData();
        }

        // ====================================================================
        // 1. CÀI ĐẶT GIAO DIỆN & LOAD DỮ LIỆU
        // ====================================================================
        private void SetupUI()
        {
            // Các ô chỉ xem
            txt_member_id.ReadOnly = true;
            txt_username.ReadOnly = true; // CCCD
            txt_phone_number.ReadOnly = true;
            txt_create_date.ReadOnly = true;
            txt_status.ReadOnly = true;
            txt_passwrord.ReadOnly = true;
            txt_passwrord.Text = "***";

            // Khóa ô nhập mã sách ban đầu
            txt_product_id.ReadOnly = true;

            // Bắt sự kiện phím Enter cho ô nhập mã sách
            txt_product_id.KeyDown += Txt_product_id_KeyDown;

            txtSearch.Text = "Search...";
            txtSearch.ForeColor = Color.Gray;

            // Thiết lập DataGridView
            dtGridView_user_list.AllowUserToAddRows = false;
            dtGridView_user_list.ReadOnly = true;
            dtGridView_user_list.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtGridView_user_list.RowTemplate.Height = 60;
        }

        private void LoadData()
        {
            dtUsers = userBus.GetAllMembers(); // Gọi hàm lấy Member vừa tạo
            if (dtUsers != null)
            {
                dtGridView_user_list.DataSource = dtUsers;

                // Ẩn các cột không cần thiết cho gọn bảng
                if (dtGridView_user_list.Columns.Contains("Password"))
                    dtGridView_user_list.Columns["Password"].Visible = false;

                if (dtGridView_user_list.Columns.Contains("AvatarPath"))
                    dtGridView_user_list.Columns["AvatarPath"].Visible = false;

                // Thêm cột STT nếu Vinh muốn giống các form trước
            }
        }

        // ====================================================================
        // 2. CHỌN USER TỪ BẢNG (CELL CLICK)
        // ====================================================================
        private void dtGridView_user_list_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Kiểm tra cảnh báo thao tác dở dang
            if (isDirty)
            {
                if (MessageBox.Show("Bạn đang có giao dịch chưa hoàn tất. Bạn có muốn hủy giao dịch hiện tại để chuyển sang tài khoản khác?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                {
                    return; // Hủy việc chọn user mới
                }
                ResetTransactionState();
            }

            DataGridViewRow row = dtGridView_user_list.Rows[e.RowIndex];

            currentMemberId = row.Cells["UserID"].Value?.ToString();
            txt_member_id.Text = currentMemberId;
            lbl_username.Text = row.Cells["FullName"].Value?.ToString(); // Hiển thị tên
            txt_username.Text = row.Cells["CCCD"].Value?.ToString();
            txt_phone_number.Text = row.Cells["Phone"].Value?.ToString();
            txt_create_date.Text = row.Cells["CreatedAt"].Value?.ToString();

            // Xử lý Status
            string st = row.Cells["Status"].Value?.ToString();
            if (st == "active") { currentStatus = 1; txt_status.Text = "Hoạt động"; }
            else if (st == "locked") { currentStatus = 2; txt_status.Text = "Khóa tạm thời"; }
            else { currentStatus = 3; txt_status.Text = "Cấm vĩnh viễn"; }

            // Xử lý Password
            currentPassword = row.Cells["Password"].Value?.ToString();
            txt_passwrord.Text = "***";

            // Load Avatar
            // ... (Code load avatar tương tự admin_document) ...

            LoadBorrowedBooks(currentMemberId);
            UpdateComboBoxOptions();
        }

        // ====================================================================
        // 3. XỬ LÝ TRẠNG THÁI TÀI KHOẢN (BẢO VỆ NÚT BẤM)
        // ====================================================================
        private bool CheckUserStatus()
        {
            if (currentStatus == 3) return false; // Cấm vĩnh viễn -> Bơ luôn, không phản hồi

            if (currentStatus == 2)
            {
                MessageBox.Show("Tài khoản đang bị KHÓA TẠM THỜI. Vui lòng kích hoạt tài khoản trước khi thực hiện thao tác này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true; // Hoạt động bình thường
        }

        // ====================================================================
        // 4. HIỂN THỊ MẬT KHẨU (YÊU CẦU QUYỀN ADMIN)
        // ====================================================================
        private void txt_passwrord_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMemberId) || txt_passwrord.Text != "***") return;

            // Tạo form nhập mật khẩu Admin giả lập nhanh
            string input = Microsoft.VisualBasic.Interaction.InputBox("Vui lòng nhập mật khẩu Admin để xem thông tin này:", "Xác thực bảo mật", "");

            // Giả định pass admin là "admin123" (Sau này check bằng db)
            if (input == "1") // Thay bằng pass thật của admin đang đăng nhập
            {
                txt_passwrord.Text = currentPassword; // Mở khóa
            }
            else if (!string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Mật khẩu Admin không chính xác!", "Lỗi xác thực", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ====================================================================
        // 5. LOGIC CHECK & NẠP SÁCH
        // ====================================================================
        private void LoadBorrowedBooks(string memberId)
        {
            // 1. Dọn dẹp danh sách cũ
            checkedListBox1.Items.Clear();
            currentBorrowedBookIDs.Clear();

            if (string.IsNullOrEmpty(memberId)) return;

            // 2. Gọi BUS để lấy danh sách sách đang mượn từ SQL
            // Giả sử bạn đã đặt tên TransactionBUS là transBus
            TransactionBUS transBus = new TransactionBUS();
            DataTable dt = transBus.GetBorrowedBooks(memberId);

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    string pID = row["ProductID"].ToString();
                    string title = row["Title"].ToString();
                    DateTime dueDate = Convert.ToDateTime(row["DueDate"]);

                    // Định dạng hiển thị: "Mã sách - Tên sách (Hạn: dd/MM/yyyy)"
                    string displayText = $"{pID} - {title} (Hạn: {dueDate:dd/MM/yyyy})";

                    // Nạp vào Checklist và lưu ID vào List để quản lý
                    checkedListBox1.Items.Add(displayText);
                    currentBorrowedBookIDs.Add(pID);
                }
            }
        }

        private void UpdateComboBoxOptions()
        {
            cbbox_borrow_or_extend.Items.Clear();
            if (currentBorrowedBookIDs.Count < 5)
            {
                cbbox_borrow_or_extend.Items.Add("borrow");
            }
            cbbox_borrow_or_extend.Items.Add("extend");
            cbbox_borrow_or_extend.SelectedIndex = -1;
        }

        private void btn_check_Click(object sender, EventArgs e)
        {
            if (!CheckUserStatus() || string.IsNullOrEmpty(currentMemberId)) return;

            if (currentBorrowedBookIDs.Count >= 5)
                MessageBox.Show("Tài khoản này đã mượn tối đa 5 cuốn sách. Không thể mượn thêm!", "Vượt hạn mức", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show($"Tài khoản đủ điều kiện. Hiện đang mượn {currentBorrowedBookIDs.Count}/5 cuốn.", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ====================================================================
        // 6. LOGIC COMBOBOX VÀ NHẬP ID SÁCH (ENTER)
        // ====================================================================
        private void cbbox_borrow_or_extend_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbox_borrow_or_extend.SelectedIndex == -1) return;
            if (!CheckUserStatus())
            {
                cbbox_borrow_or_extend.SelectedIndex = -1; // Reset
                return;
            }

            transactionMode = cbbox_borrow_or_extend.SelectedItem.ToString();
            txt_product_id.ReadOnly = false;
            txt_product_id.Focus();
            isDirty = true;
            pendingBookIDs.Clear();

            if (transactionMode == "borrow")
            {
                checkedListBox1.Items.Clear(); // Dọn dẹp checklist để chuẩn bị hiển thị sách sắp mượn
            }
            else if (transactionMode == "extend")
            {
                LoadBorrowedBooks(currentMemberId); // Hiển thị lại sách đang mượn để chọn gia hạn
            }
        }

        private void Txt_product_id_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Chặn tiếng "ting" của Windows
                string inputId = txt_product_id.Text.Trim();
                if (string.IsNullOrEmpty(inputId)) return;

                ProductDTO p = productBus.GetProductByID(inputId);
                if (p == null) { MessageBox.Show("Mã sách không tồn tại!"); return; }

                string fakeBookName = inputId + " - Sách Test"; // Xóa dòng này khi có DB

                if (transactionMode == "borrow")
                {
                    // 1. Kiểm tra giới hạn 5 cuốn
                    if (currentBorrowedBookIDs.Count + pendingBookIDs.Count >= 5)
                    {
                        MessageBox.Show("Không thể thêm! Đã đạt giới hạn tối đa 5 cuốn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 2. Kiểm tra trùng lặp (Đang mượn rồi hoặc Đã nhập ở ô dưới rồi)
                    if (currentBorrowedBookIDs.Contains(inputId) || pendingBookIDs.Contains(inputId))
                    {
                        MessageBox.Show("Không được mượn 2 cuốn cùng loại, hoặc sách này đang được mượn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    int stock = productBus.GetStock(inputId); // Lấy số lượng tồn kho thực tế
                    if (stock <= 0)
                    {
                        MessageBox.Show("Sách này đã hết trong kho!");
                        return;
                    }

                    pendingBookIDs.Add(inputId);
                    checkedListBox1.Items.Add(fakeBookName, true); // Đánh dấu tick luôn
                    txt_product_id.Clear();
                }
                else if (transactionMode == "extend")
                {
                    if (!currentBorrowedBookIDs.Contains(inputId))
                    {
                        MessageBox.Show("Sách này chưa được mượn, không thể gia hạn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!pendingBookIDs.Contains(inputId))
                    {
                        pendingBookIDs.Add(inputId);
                        // Đánh dấu tick vào sách tương ứng trong CheckListBox
                        for (int i = 0; i < checkedListBox1.Items.Count; i++)
                        {
                            if (checkedListBox1.Items[i].ToString().Contains(inputId))
                            {
                                checkedListBox1.SetItemChecked(i, true);
                            }
                        }
                    }
                    txt_product_id.Clear();
                }
            }
        }

        // ====================================================================
        // 7. CÁC NÚT THAO TÁC (PAID, CONFIRM, CANCEL, PRINT)
        // ====================================================================

        // TRẢ SÁCH (PAID)
        private void btn_paid_Click(object sender, EventArgs e)
        {
            if (!CheckUserStatus() || checkedListBox1.CheckedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần trả trong danh sách!");
                return;
            }

            TransactionBUS transBus = new TransactionBUS();

            // Duyệt qua các cuốn sách được chọn (Lưu ý: duyệt ngược hoặc copy ra list để tránh lỗi index)
            var selectedItems = checkedListBox1.CheckedItems.Cast<string>().ToList();

            foreach (var item in selectedItems)
            {
                // Tách lấy ProductID từ chuỗi hiển thị "PRD001 - Tên sách..."
                string bookId = item.Split('-')[0].Trim();

                // 1. Hỏi tình trạng
                DialogResult dr = MessageBox.Show($"Sách {bookId} có hư hại không?", "Xác nhận", MessageBoxButtons.YesNoCancel);

                if (dr == DialogResult.Cancel) continue;

                if (dr == DialogResult.Yes) // CÓ HƯ HẠI
                {
                    // Gọi hàm chuyển trang (Viết ở dưới)
                    ChuyenSangTrangPenalty();
                    return; // Dừng xử lý các cuốn sau để đi nộp phạt
                }
                else // KHÔNG HƯ HẠI (Bình thường)
                {
                    // Cập nhật DB: Status = 'returned', Damage = 'Bình thường', Stock + 1
                    if (transBus.ReturnBook(currentMemberId, bookId, "Bình thường"))
                    {
                        // Thông báo nhỏ hoặc log
                    }
                }
            }

            MessageBox.Show("Đã hoàn tất thao tác trả sách!");

            // QUAN TRỌNG NHẤT: Nạp lại dữ liệu để checklist biến mất những cuốn đã trả
            LoadBorrowedBooks(currentMemberId);
        }

        // XÁC NHẬN MƯỢN/GIA HẠN (CONFIRM)
        private void btn_confirm_Click(object sender, EventArgs e)
        {
            if (!CheckUserStatus() || pendingBookIDs.Count == 0) return;

            if (transactionMode == "extend")
            {
                DialogResult dr = MessageBox.Show("Sách gia hạn có còn nguyên vẹn không?\nYES (Nguyên vẹn) - NO (Hư hại)", "Kiểm tra tình trạng", MessageBoxButtons.YesNoCancel);
                if (dr == DialogResult.Cancel) return;
                if (dr == DialogResult.No)
                {
                    MessageBox.Show("Sách không nguyên vẹn. Chuyển sang trang nộp phạt!");
                    ChuyenSangTrangPenalty();
                    return;
                }
                foreach(var id in pendingBookIDs) transBus.ExtendBook(currentMemberId, id);
                MessageBox.Show("Gia hạn thành công (+7 ngày)!", "Thành công");
            }
            else if (transactionMode == "borrow")
            {
                foreach(var id in pendingBookIDs) { transBus.BorrowBook(currentMemberId, id); productBus.DecreaseStock(id); }
                MessageBox.Show("Mượn sách thành công!", "Thành công");
            }

            ResetTransactionState();
            LoadBorrowedBooks(currentMemberId);
            UpdateComboBoxOptions();
        }

        // HỦY BỎ (CANCEL)
        private void btn_cancel_Click(object sender, EventArgs e)
        {
            if (isDirty) ResetTransactionState();
        }

        // IN (PRINT)
        private void btn_print_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMemberId))
            {
                MessageBox.Show("Vui lòng chọn thành viên trước khi in!");
                return;
            }

            home fHome = this.ParentForm as home;
            if (fHome != null)
            {
                // Chuyển sang trang quản lý ngân sách/hóa đơn
                fHome.HienThiContent(new admin_budget());
            }
        }

        // ====================================================================
        // 8. HÀM HỖ TRỢ VÀ TÌM KIẾM
        // ====================================================================
        private void ResetTransactionState()
        {
            isDirty = false;
            transactionMode = "";
            txt_product_id.Clear();
            txt_product_id.ReadOnly = true;
            cbbox_borrow_or_extend.SelectedIndex = -1;
            pendingBookIDs.Clear();
            LoadBorrowedBooks(currentMemberId); // Trả check list về trạng thái ban đầu
        }
        private void ChuyenSangTrangPenalty()
        {
            // Tìm form cha (home) để điều hướng
            home fHome = this.ParentForm as home;
            if (fHome != null)
            {
                // Giả sử tên UserControl của bạn là admin_budget_penalty
                fHome.HienThiContent(new admin_budget_penalty());
            }
            else
            {
                MessageBox.Show("Không tìm thấy Form chính để chuyển trang!");
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dtUsers == null || txtSearch.Text == "Search...") return;
            string key = txtSearch.Text.Trim();
            dtUsers.DefaultView.RowFilter = $"UserID LIKE '%{key}%' OR Username LIKE '%{key}%' OR FullName LIKE '%{key}%'";
        }

        private void txtSearch_Enter_1(object sender, EventArgs e) { if (txtSearch.Text == "Search...") { txtSearch.Text = ""; txtSearch.ForeColor = Color.White; } }
        private void txtSearch_Leave_1(object sender, EventArgs e) { if (string.IsNullOrWhiteSpace(txtSearch.Text)) { txtSearch.Text = "Search..."; txtSearch.ForeColor = Color.Gray; } }

        // Các hàm rỗng giữ giao diện không lỗi
        private void dtGridView_user_list_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txt_product_id_TextChanged(object sender, EventArgs e) { }
        private void picbox_avt_Click(object sender, EventArgs e) { }
        private void txt_member_id_TextChanged(object sender, EventArgs e) { }
        private void lbl_username_Click(object sender, EventArgs e) { }
        private void txt_username_TextChanged(object sender, EventArgs e) { }
        private void txt_phone_number_TextChanged(object sender, EventArgs e) { }
        private void txt_create_date_TextChanged(object sender, EventArgs e) { }
        private void txt_status_TextChanged(object sender, EventArgs e) { }
        private void txt_passwrord_TextChanged(object sender, EventArgs e) { }
        private void btnSearch_Click(object sender, EventArgs e) { }
        private void picbox_transaction_history_Click(object sender, EventArgs e)
        {
            // 1. Tìm Form cha (home) để điều hướng
            home fHome = this.ParentForm as home;

            if (fHome != null)
            {
                // 2. Gọi hàm hiển thị trang lịch sử
                // Đảm bảo admin_transaction_history đã cùng Namespace GUI nhé
                fHome.HienThiContent(new admin_transaction_history());
            }
            else
            {
                MessageBox.Show("Lỗi kết nối với Form chính!");
            }
        }

    }
}