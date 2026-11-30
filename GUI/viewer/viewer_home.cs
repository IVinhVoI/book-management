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
    public partial class viewer_home : UserControl
    {
        ProductBUS bus = new ProductBUS();
        DataTable dtProducts;

        public viewer_home()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            picbox_product_avt.SizeMode = PictureBoxSizeMode.Zoom;

            // GIỮ NGUYÊN GIAO DIỆN CỦA BẠN
            txt_alternative_title.ReadOnly = true;
            txt_format.ReadOnly = true;
            txt_classification.ReadOnly = true;
            txt_author.ReadOnly = true;
            txt_genre.ReadOnly = true;
            txt_status.ReadOnly = true;
            txt_location.ReadOnly = true;
            richtxt_synopsis.ReadOnly = true;

            txt_search.Text = "Search...";
            txt_search.ForeColor = Color.Gray;

            dtGridView_product_list.ReadOnly = true;
            dtGridView_product_list.AllowUserToAddRows = false;
            dtGridView_product_list.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtGridView_product_list.RowTemplate.Height = 80;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadData();
        }

        private void LoadData()
        {
            dtProducts = bus.GetAllProducts();
            if (dtProducts != null)
            {
                dtGridView_product_list.DataSource = dtProducts;

                // Ẩn các cột không cần thiết cho user
                if (dtGridView_product_list.Columns.Contains("ProductID"))
                    dtGridView_product_list.Columns["ProductID"].Visible = false;

                if (dtGridView_product_list.Columns.Contains("ImagePath"))
                    dtGridView_product_list.Columns["ImagePath"].Visible = false;

                if (dtGridView_product_list.Columns.Contains("CreatedAt"))
                    dtGridView_product_list.Columns["CreatedAt"].Visible = false;

                if (dtGridView_product_list.Columns.Contains("Synopsis"))
                    dtGridView_product_list.Columns["Synopsis"].Visible = false;

                // Thêm cột STT
                if (!dtGridView_product_list.Columns.Contains("STT"))
                    dtGridView_product_list.Columns.Insert(0, new DataGridViewTextBoxColumn { Name = "STT", HeaderText = "STT", Width = 40 });

                // Thêm cột Ảnh bìa
                if (!dtGridView_product_list.Columns.Contains("Thumbnail"))
                    dtGridView_product_list.Columns.Insert(1, new DataGridViewImageColumn { Name = "Thumbnail", HeaderText = "Bìa", ImageLayout = DataGridViewImageCellLayout.Zoom, Width = 60 });
            }
        }

        private void dtGridView_product_list_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtGridView_product_list.Rows[e.RowIndex];

                lbl_title.Text = row.Cells["Title"].Value?.ToString();
                txt_alternative_title.Text = row.Cells["AlternativeTitle"].Value?.ToString();
                txt_format.Text = row.Cells["Format"].Value?.ToString();
                txt_classification.Text = row.Cells["Classification"].Value?.ToString();
                txt_author.Text = row.Cells["Authors"].Value?.ToString();
                txt_genre.Text = row.Cells["Tags"].Value?.ToString();
                txt_status.Text = row.Cells["Status"].Value?.ToString();

                // ĐÃ SỬA: Bốc đúng cột "Location" (Vd: A0_1) thay vì "ReleaseDate"
                txt_location.Text = row.Cells["Location"].Value?.ToString();

                richtxt_synopsis.Text = row.Cells["Synopsis"].Value?.ToString();

                // --- CHỈ THÊM ĐÚNG PHẦN HIỂN THỊ ẢNH ---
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

        private void dtGridView_product_list_CellFormatting_1(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (dtGridView_product_list.Columns[e.ColumnIndex].Name == "STT")
                    e.Value = (e.RowIndex + 1).ToString();

                if (dtGridView_product_list.Columns[e.ColumnIndex].Name == "Thumbnail")
                {
                    string path = dtGridView_product_list.Rows[e.RowIndex].Cells["ImagePath"].Value?.ToString();
                    if (!string.IsNullOrEmpty(path) && File.Exists(path))
                    {
                        e.Value = Image.FromFile(path);
                    }
                }
            }
        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            if (dtProducts == null || txt_search.Text == "Search...") return;
            string key = txt_search.Text.Trim();
            dtProducts.DefaultView.RowFilter = $"Title LIKE '%{key}%' OR AlternativeTitle LIKE '%{key}%'";
        }

        private void txt_search_Enter(object sender, EventArgs e)
        {
            if (txt_search.Text == "Search...") { txt_search.Text = ""; txt_search.ForeColor = Color.Black; }
        }

        private void txt_search_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_search.Text)) { txt_search.Text = "Search..."; txt_search.ForeColor = Color.Gray; }
        }

        // --- GIỮ NGUYÊN CÁC HÀM TRỐNG CỦA BẠN ---
        private void txt_alternative_title_TextChanged(object sender, EventArgs e) { }
        private void txt_format_TextChanged(object sender, EventArgs e) { }
        private void txt_classification_TextChanged(object sender, EventArgs e) { }
        private void txt_author_TextChanged(object sender, EventArgs e) { }
        private void txt_genre_TextChanged(object sender, EventArgs e) { }
        private void txt_status_TextChanged(object sender, EventArgs e) { }
        private void lbl_title_Click(object sender, EventArgs e) { }
        private void lbl_title_TextChanged(object sender, EventArgs e) { }
        private void richtxt_synopsis_TextChanged(object sender, EventArgs e) { }
        private void dtGridView_product_list_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void btn_search_Click(object sender, EventArgs e) { }
        private void picbox_product_avt_Click(object sender, EventArgs e) { }
        private void txt_location_TextChanged(object sender, EventArgs e) { }
    }
}