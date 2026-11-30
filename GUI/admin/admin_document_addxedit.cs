using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using BUS;
using DTO;

namespace GUI
{
    public partial class admin_document_addxedit : UserControl
    {
        ProductBUS bus = new ProductBUS();
        string selectedImagePath = "";
        bool isDirty = false;
        bool isLoading = false;
        ProductDTO currentProduct = null;

        public admin_document_addxedit()
        {
            InitializeComponent();
        }

        public admin_document_addxedit(ProductDTO prod) : this()
        {
            currentProduct = prod;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            SetupUI();
        }

        private void SetupUI()
        {
            isLoading = true;

            Color lockedColor = Color.FromArgb(25, 33, 46);
            txt_synopsis.BackColor = lockedColor;

            // Nạp dữ liệu ComboBox
            cbbox_format.Items.Clear();
            cbbox_format.Items.AddRange(new string[] { "book", "comic", "magazine", "manga", "manhwa", "manhua" });

            cbbox_classification.Items.Clear();
            cbbox_classification.Items.AddRange(new string[] { "fiction", "non-fiction" });

            cbbox_status.Items.Clear();
            cbbox_status.Items.AddRange(new string[] { "ongoing", "finished", "on hiatus", "dropped" });

            cbbox_floor.Items.Clear();
            cbbox_floor.Items.AddRange(new string[] { "0", "1" });

            cbbox_row.Items.Clear();
            for (char c = 'A'; c <= 'Z'; c++) cbbox_row.Items.Add(c.ToString());

            cbbox_column.Items.Clear();
            cbbox_column.Items.AddRange(new string[] { "1", "2", "3", "4", "5" });

            listbox_tag.SelectionMode = SelectionMode.MultiSimple;
            txt_tag.ReadOnly = true;
            listbox_tag.Visible = false;

            if (currentProduct != null)
            {
                cbbox_format.SelectedItem = currentProduct.Format;
                LoadTagsForFormat(currentProduct.Format);

                cbbox_classification.SelectedItem = currentProduct.Classification;
                txt_title.Text = currentProduct.Title;
                txt_alternative_title.Text = currentProduct.AlternativeTitle;
                txt_tag.Text = currentProduct.Tags;

                string[] savedTags = currentProduct.Tags.Split(new string[] { ", " }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < listbox_tag.Items.Count; i++)
                {
                    if (savedTags.Any(t => t.Trim() == listbox_tag.Items[i].ToString().Trim()))
                        listbox_tag.SetSelected(i, true);
                }

                txt_author.Text = currentProduct.Authors;

                if (!string.IsNullOrEmpty(currentProduct.Location) && currentProduct.Location.Contains("_"))
                {
                    cbbox_row.SelectedItem = currentProduct.Location.Substring(0, 1);
                    cbbox_floor.SelectedItem = currentProduct.Location.Substring(1, 1);
                    cbbox_column.SelectedItem = currentProduct.Location.Substring(3, 1);
                }

                cbbox_status.SelectedItem = currentProduct.Status;
                datetimepicker_release_date.Value = currentProduct.ReleaseDate;
                txt_synopsis.Text = currentProduct.Synopsis;

                selectedImagePath = currentProduct.ImagePath;
                if (!string.IsNullOrEmpty(selectedImagePath) && File.Exists(selectedImagePath))
                {
                    picbox_upload.Image = Image.FromFile(selectedImagePath);
                    picbox_upload.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
            else
            {
                ResetControls();
            }

            isLoading = false;
            KiemTraTrangThai();
        }

        private void ResetControls()
        {
            cbbox_format.SelectedIndex = -1;
            cbbox_classification.SelectedIndex = -1;
            cbbox_status.SelectedIndex = -1;
            cbbox_floor.SelectedIndex = -1;
            cbbox_row.SelectedIndex = -1;
            cbbox_column.SelectedIndex = -1;
            txt_title.Clear();
            txt_alternative_title.Clear();
            txt_tag.Clear();
            txt_author.Clear();
            txt_synopsis.Clear();
            picbox_upload.Image = null;
        }

        private void KiemTraTrangThai()
        {
            if (isLoading) return;

            cbbox_classification.Enabled = cbbox_format.SelectedIndex != -1;
            txt_title.Enabled = cbbox_classification.Enabled && cbbox_classification.SelectedIndex != -1;
            txt_alternative_title.Enabled = txt_title.Enabled && !string.IsNullOrWhiteSpace(txt_title.Text);

            bool canTag = txt_alternative_title.Enabled && !string.IsNullOrWhiteSpace(txt_alternative_title.Text);
            txt_tag.Enabled = canTag;
            listbox_tag.Visible = canTag;

            txt_author.Enabled = canTag && !string.IsNullOrWhiteSpace(txt_tag.Text);

            // LOGIC MỚI: Sau Author mở Location
            bool canLocation = txt_author.Enabled && !string.IsNullOrWhiteSpace(txt_author.Text);
            cbbox_floor.Enabled = canLocation;
            cbbox_row.Enabled = cbbox_floor.Enabled && cbbox_floor.SelectedIndex != -1;
            cbbox_column.Enabled = cbbox_row.Enabled && cbbox_row.SelectedIndex != -1;

            // Chọn xong Column mới mở Status
            cbbox_status.Enabled = cbbox_column.Enabled && cbbox_column.SelectedIndex != -1;
            datetimepicker_release_date.Enabled = cbbox_status.Enabled && cbbox_status.SelectedIndex != -1;
            txt_synopsis.Enabled = datetimepicker_release_date.Enabled;
        }

        private void KiemTraSucChua()
        {
            if (isLoading || cbbox_column.SelectedIndex == -1) return;

            string loc = $"{cbbox_row.SelectedItem}{cbbox_floor.SelectedItem}_{cbbox_column.SelectedItem}";

            if (bus.CountProductsByLocation(loc) >= 50)
            {
                string suggest = TimChoTrong();
                if (suggest != null)
                {
                    DialogResult dr = MessageBox.Show($"Vị trí {loc} đã đầy (50 cuốn)!\nHệ thống gợi ý chỗ trống gần nhất: {suggest}. Đồng ý chuyển?", "Kho đầy", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (dr == DialogResult.Yes)
                    {
                        isLoading = true;
                        cbbox_row.SelectedItem = suggest.Substring(0, 1);
                        cbbox_floor.SelectedItem = suggest.Substring(1, 1);
                        cbbox_column.SelectedItem = suggest.Substring(3, 1);
                        isLoading = false;
                        KiemTraTrangThai();
                    }
                    else
                    {
                        isLoading = true; cbbox_column.SelectedIndex = -1; isLoading = false;
                        KiemTraTrangThai();
                    }
                }
            }
        }

        private string TimChoTrong()
        {
            string[] floors = { "0", "1" };
            char[] rows = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
            string[] cols = { "1", "2", "3", "4", "5" };

            foreach (var f in floors)
            {
                foreach (var r in rows)
                {
                    foreach (var c in cols)
                    {
                        string test = $"{r}{f}_{c}";
                        if (bus.CountProductsByLocation(test) < 50) return test;
                    }
                }
            }
            return null;
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            List<string> missing = new List<string>();
            if (cbbox_format.SelectedIndex == -1) missing.Add("- Format");
            if (string.IsNullOrWhiteSpace(txt_title.Text)) missing.Add("- Title");
            if (string.IsNullOrWhiteSpace(txt_author.Text)) missing.Add("- Author");
            if (cbbox_column.SelectedIndex == -1) missing.Add("- Location");
            if (string.IsNullOrWhiteSpace(selectedImagePath)) missing.Add("- Cover Image");

            if (missing.Count > 0)
            {
                MessageBox.Show("Thiếu thông tin:\n" + string.Join("\n", missing), "Thông báo");
                return;
            }

            ProductDTO p = new ProductDTO
            {
                Format = cbbox_format.SelectedItem.ToString(),
                Classification = cbbox_classification.SelectedItem.ToString(),
                Title = txt_title.Text.Trim(),
                AlternativeTitle = txt_alternative_title.Text.Trim(),
                Tags = txt_tag.Text,
                Authors = txt_author.Text.Trim(),
                Status = cbbox_status.SelectedItem.ToString(),
                ReleaseDate = datetimepicker_release_date.Value,
                Synopsis = txt_synopsis.Text.Trim(),
                ImagePath = selectedImagePath,
                Location = $"{cbbox_row.SelectedItem}{cbbox_floor.SelectedItem}_{cbbox_column.SelectedItem}"
            };

            bool success = (currentProduct == null) ? bus.AddProduct(p) : bus.UpdateProduct(p);

            if (success)
            {
                MessageBox.Show("Thành công!");
                ((home)this.ParentForm).HienThiContent(new admin_document());
            }
        }

        private void LoadTagsForFormat(string format)
        {
            listbox_tag.Items.Clear();
            string[] tags = new string[] { };

            switch (format)
            {
                case "book":
                    tags = new string[] {
                "Literature", "Mystery", "Romance", "Thriller", "Sci-Fi",
                "Fantasy", "Historical", "Horror", "Classics", "Poetry",
                "Biography", "Self-Help", "History", "Science&Tech", "Reference",
                "Business", "Finance", "Psychology", "Philosophy", "Religion",
                "Travel", "Cookbook", "Art", "Education", "Health"
            };
                    break;

                case "manga":
                    tags = new string[] {
                "Shounen", "Shoujo", "Seinen", "Josei", "Action",
                "Adventure", "Comedy", "Drama", "Fantasy", "Horror",
                "Mystery", "Psychological", "Romance", "School Life", "Sci-Fi",
                "Slice of Life", "Sports", "Supernatural", "Tragedy", "Mecha",
                "Isekai", "Harem", "Gender Bender", "Martial Arts", "Music"
            };
                    break;

                case "manhwa":
                    tags = new string[] {
                "Action", "Adventure", "Comedy", "Cooking", "Drama",
                "Fantasy", "Historical", "Horror", "Murim", "Mystery",
                "Psychological", "Romance", "Sci-Fi", "Slice of Life", "Sports",
                "Supernatural", "System", "Leveling", "Reincarnation", "Regression",
                "Webtoon", "Medical", "School Life", "Magic", "Zombies"
            };
                    break;

                case "manhua":
                    tags = new string[] {
                "Martial Arts", "Cultivation", "Xianxia", "Wuxia", "Xuanhuan",
                "Action", "Adventure", "Comedy", "Harem", "Historical",
                "Manhua", "Magic", "Romance", "Supernatural", "Fantasy",
                "Urban", "Medical", "Demons", "Gods", "Game"
            };
                    break;

                case "comic":
                    tags = new string[] {
                "Superhero", "Action", "Adventure", "Sci-Fi", "Fantasy",
                "Horror", "Comedy", "Crime", "Detective", "Graphic Novel",
                "War", "Western", "Satire", "Political", "Anthology"
            };
                    break;

                case "magazine":
                    tags = new string[] {
                "Fashion", "Lifestyle", "Technology", "Science", "Business",
                "Economy", "Automotive", "Interior Design", "Travel", "Health",
                "Sports", "Entertainment", "News", "Photography", "Art"
            };
                    break;
            }

            // Sắp xếp Alphabet cho dễ tìm
            Array.Sort(tags);
            listbox_tag.Items.AddRange(tags);
        }

        // --- CÁC SỰ KIỆN THAY ĐỔI (EVENTS) ---
        private void cbbox_format_SelectedIndexChanged(object sender, EventArgs e) { if (!isLoading) { LoadTagsForFormat(cbbox_format.SelectedItem.ToString()); txt_tag.Clear(); KiemTraTrangThai(); } }
        private void cbbox_classification_SelectedIndexChanged(object sender, EventArgs e) { isDirty = true; KiemTraTrangThai(); }
        private void txt_title_TextChanged(object sender, EventArgs e) { isDirty = true; KiemTraTrangThai(); }
        private void txt_alternative_title_TextChanged(object sender, EventArgs e) { isDirty = true; KiemTraTrangThai(); }
        private void txt_author_TextChanged(object sender, EventArgs e) { isDirty = true; KiemTraTrangThai(); }

        private void cbbox_floor_SelectedIndexChanged_1(object sender, EventArgs e) { if (!isLoading) { cbbox_row.SelectedIndex = -1; KiemTraTrangThai(); } }
        private void cbbox_row_SelectedIndexChanged_1(object sender, EventArgs e) { if (!isLoading) { cbbox_column.SelectedIndex = -1; KiemTraTrangThai(); } }
        private void cbbox_column_SelectedIndexChanged_1(object sender, EventArgs e) { if (!isLoading) { KiemTraSucChua(); KiemTraTrangThai(); } }

        private void cbbox_status_SelectedIndexChanged(object sender, EventArgs e) { isDirty = true; KiemTraTrangThai(); }
        private void datetimepicker_release_date_ValueChanged(object sender, EventArgs e) { isDirty = true; KiemTraTrangThai(); }
        private void txt_synopsis_TextChanged_1(object sender, EventArgs e) { isDirty = true; KiemTraTrangThai(); }

        private void listbox_tag_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            List<string> selected = new List<string>();
            foreach (var item in listbox_tag.SelectedItems) selected.Add(item.ToString());
            txt_tag.Text = string.Join(", ", selected);
            KiemTraTrangThai();
        }

        private void btn_upload_Click(object sender, EventArgs e)
        {
            OpenFileDialog op = new OpenFileDialog { Filter = "Images|*.jpg;*.png;*.webp" };
            if (op.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = op.FileName;
                picbox_upload.Image = Image.FromFile(selectedImagePath);
                picbox_upload.SizeMode = PictureBoxSizeMode.Zoom;
                isDirty = true;
            }
        }

        private void picbox_upload_Click(object sender, EventArgs e) => btn_upload_Click(sender, e);
        private void btn_cancel_Click(object sender, EventArgs e)
        {
            if (isDirty && MessageBox.Show("Hủy thay đổi?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.No) return;
            ((home)this.ParentForm).HienThiContent(new admin_document());
        }

        // Các hàm trống để tránh lỗi Designer
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void txt_tag_TextChanged(object sender, EventArgs e) { }
    }
}