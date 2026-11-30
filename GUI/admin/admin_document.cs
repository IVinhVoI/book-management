using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class admin_document : UserControl
    {
        ProductBUS bus = new ProductBUS();
        DataTable dtProducts;

        public admin_document()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            // Thiết lập chế độ hiển thị cho PictureBox
            picbox_product_avt.SizeMode = PictureBoxSizeMode.Zoom;

            // Chế độ ReadOnly cho các ô hiển thị chi tiết bên cánh phải
            txt_product_id.ReadOnly = true;
            txt_alternative_title.ReadOnly = true;
            txt_format.ReadOnly = true;
            txt_author.ReadOnly = true;
            txt_genre.ReadOnly = true;
            txt_status.ReadOnly = true;
            txt_location.ReadOnly = true;
            richtxt_synopsis.ReadOnly = true;

            // Giao diện ô tìm kiếm
            txt_search.Text = "Search...";
            txt_search.ForeColor = Color.Gray;

            // Cấu hình DataGridView
            dtGridView_product_list.AllowUserToAddRows = false;
            dtGridView_product_list.ReadOnly = true;
            dtGridView_product_list.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtGridView_product_list.RowTemplate.Height = 60;
        }

        private void LoadData()
        {
            dtProducts = bus.GetAllProducts();
            if (dtProducts != null)
            {
                // Reset nguồn dữ liệu để cập nhật mới nhất
                dtGridView_product_list.DataSource = null;
                dtGridView_product_list.DataSource = dtProducts;

                // Tự động tạo cột STT nếu chưa có
                if (!dtGridView_product_list.Columns.Contains("STT"))
                {
                    dtGridView_product_list.Columns.Insert(0, new DataGridViewTextBoxColumn { Name = "STT", HeaderText = "STT", Width = 40 });
                }

                // Tự động tạo cột ảnh thu nhỏ Thumbnail nếu chưa có
                if (!dtGridView_product_list.Columns.Contains("Thumbnail"))
                {
                    dtGridView_product_list.Columns.Insert(1, new DataGridViewImageColumn { Name = "Thumbnail", HeaderText = "Cover", ImageLayout = DataGridViewImageCellLayout.Zoom, Width = 60 });
                }

                // Ẩn cột đường dẫn ảnh và các cột dữ liệu thô không cần hiện trên bảng
                if (dtGridView_product_list.Columns.Contains("ImagePath"))
                    dtGridView_product_list.Columns["ImagePath"].Visible = false;

                if (dtGridView_product_list.Columns.Contains("Synopsis"))
                    dtGridView_product_list.Columns["Synopsis"].Visible = false;

                if (dtGridView_product_list.Columns.Contains("Classification"))
                    dtGridView_product_list.Columns["Classification"].Visible = false;
            }
        }

        private void admin_document_Load_1(object sender, EventArgs e)
        {
            LoadData();
        }

        // Đổ dữ liệu từ bảng lên các ô nhập liệu bên phải khi nhấn vào dòng
        private void dtGridView_product_list_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtGridView_product_list.Rows[e.RowIndex];

                txt_product_id.Text = row.Cells["ProductID"].Value?.ToString();
                lbl_title.Text = row.Cells["Title"].Value?.ToString();
                txt_alternative_title.Text = row.Cells["AlternativeTitle"].Value?.ToString();
                txt_format.Text = row.Cells["Format"].Value?.ToString();
                txt_author.Text = row.Cells["Authors"].Value?.ToString();
                txt_genre.Text = row.Cells["Tags"].Value?.ToString();
                txt_status.Text = row.Cells["Status"].Value?.ToString();

                // Hiển thị vị trí kho (Location) thay vì ngày tháng
                txt_location.Text = row.Cells["Location"].Value?.ToString();

                richtxt_synopsis.Text = row.Cells["Synopsis"].Value?.ToString();

                // Hiển thị ảnh bìa
                string path = row.Cells["ImagePath"].Value?.ToString();
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    picbox_product_avt.Image = Image.FromFile(path);
                }
                else
                {
                    picbox_product_avt.Image = null;
                }
            }
        }

        // Định dạng hiển thị cho cột STT và Thumbnail
        private void dtGridView_product_list_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dtGridView_product_list.Columns[e.ColumnIndex].Name == "STT")
            {
                e.Value = (e.RowIndex + 1).ToString();
            }

            if (dtGridView_product_list.Columns[e.ColumnIndex].Name == "Thumbnail")
            {
                string path = dtGridView_product_list.Rows[e.RowIndex].Cells["ImagePath"].Value?.ToString();
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    // Tránh nạp lại ảnh liên tục gây giật lag
                    try { e.Value = Image.FromFile(path); } catch { e.Value = null; }
                }
            }
        }

        // Chuyển sang trang Add (Thêm mới)
        private void btn_add_Click(object sender, EventArgs e)
        {
            home fHome = this.ParentForm as home;
            if (fHome != null) fHome.HienThiContent(new admin_document_addxedit());
        }

        // Chuyển sang trang Edit (Chỉnh sửa) với dữ liệu được chọn
        private void btn_edit_Click(object sender, EventArgs e)
        {
            if (dtGridView_product_list.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một tác phẩm để chỉnh sửa!", "Thông báo");
                return;
            }

            DataGridViewRow row = dtGridView_product_list.SelectedRows[0];

            // Đóng gói toàn bộ dữ liệu (bao gồm Location và Classification ẩn)
            ProductDTO editProd = new ProductDTO
            {
                ProductID = row.Cells["ProductID"].Value?.ToString(),
                Title = row.Cells["Title"].Value?.ToString(),
                AlternativeTitle = row.Cells["AlternativeTitle"].Value?.ToString(),
                Format = row.Cells["Format"].Value?.ToString(),
                Classification = row.Cells["Classification"].Value?.ToString(),
                Authors = row.Cells["Authors"].Value?.ToString(),
                Tags = row.Cells["Tags"].Value?.ToString(),
                Status = row.Cells["Status"].Value?.ToString(),
                ReleaseDate = row.Cells["ReleaseDate"].Value != DBNull.Value ? Convert.ToDateTime(row.Cells["ReleaseDate"].Value) : DateTime.Now,
                Synopsis = row.Cells["Synopsis"].Value?.ToString(),
                ImagePath = row.Cells["ImagePath"].Value?.ToString(),
                Location = row.Cells["Location"].Value?.ToString()
            };

            home fHome = this.ParentForm as home;
            if (fHome != null)
            {
                fHome.HienThiContent(new admin_document_addxedit(editProd));
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_product_id.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Thông báo");
                return;
            }

            DialogResult dr = MessageBox.Show($"Xác nhận xóa tác phẩm: {lbl_title.Text}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                if (bus.DeleteProduct(txt_product_id.Text))
                {
                    MessageBox.Show("Đã xóa tác phẩm thành công!");
                    LoadData();
                }
            }
        }

        // Xử lý tìm kiếm nhanh
        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            if (dtProducts == null || txt_search.Text == "Search...") return;
            string key = txt_search.Text.Trim().Replace("'", "''");
            dtProducts.DefaultView.RowFilter = string.Format("ProductID LIKE '%{0}%' OR Title LIKE '%{0}%' OR AlternativeTitle LIKE '%{0}%'", key);
        }

        private void txt_search_Enter_1(object sender, EventArgs e)
        {
            if (txt_search.Text == "Search...") { txt_search.Text = ""; txt_search.ForeColor = Color.White; }
        }

        private void txt_search_Leave_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_search.Text)) { txt_search.Text = "Search..."; txt_search.ForeColor = Color.Gray; }
        }

        // Các hàm sự kiện trống để tránh lỗi Designer
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void lbl_title_TextChanged(object sender, EventArgs e) { }
        private void txt_location_TextChanged(object sender, EventArgs e) { }
        private void panelHome_Paint(object sender, PaintEventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }
        private void btn_export_to_excel_Click(object sender, EventArgs e) { }
        private void dtGridView_product_list_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void picbox_product_avt_Click(object sender, EventArgs e) { }
        private void txt_product_id_TextChanged(object sender, EventArgs e) { }
        private void txt_alternative_title_TextChanged(object sender, EventArgs e) { }
        private void txt_format_TextChanged(object sender, EventArgs e) { }
        private void txt_author_TextChanged(object sender, EventArgs e) { }
        private void txt_genre_TextChanged(object sender, EventArgs e) { }
        private void txt_status_TextChanged(object sender, EventArgs e) { }
        private void richtxt_synopsis_TextChanged(object sender, EventArgs e) { }
        private void btn_search_Click(object sender, EventArgs e) { }
        private void txt_search_MouseEnter(object sender, EventArgs e) { }
    }
}