namespace GUI
{
    partial class admin_document_addxedit
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.listbox_tag = new System.Windows.Forms.ListBox();
            this.btn_upload = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.picbox_upload = new System.Windows.Forms.PictureBox();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.txt_synopsis = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_author = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.cbbox_row = new System.Windows.Forms.ComboBox();
            this.cbbox_floor = new System.Windows.Forms.ComboBox();
            this.cbbox_column = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.datetimepicker_release_date = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txt_alternative_title = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cbbox_format = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_title = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbbox_status = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbbox_classification = new System.Windows.Forms.ComboBox();
            this.txt_tag = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picbox_upload)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // listbox_tag
            // 
            this.listbox_tag.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listbox_tag.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(45)))), ((int)(((byte)(62)))));
            this.listbox_tag.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listbox_tag.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listbox_tag.ForeColor = System.Drawing.Color.White;
            this.listbox_tag.FormattingEnabled = true;
            this.listbox_tag.ItemHeight = 17;
            this.listbox_tag.Location = new System.Drawing.Point(519, 7);
            this.listbox_tag.Name = "listbox_tag";
            this.listbox_tag.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.listbox_tag.Size = new System.Drawing.Size(242, 461);
            this.listbox_tag.TabIndex = 25;
            this.listbox_tag.SelectedIndexChanged += new System.EventHandler(this.listbox_tag_SelectedIndexChanged);
            // 
            // btn_upload
            // 
            this.btn_upload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(114)))), ((int)(((byte)(113)))));
            this.btn_upload.FlatAppearance.BorderSize = 0;
            this.btn_upload.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(58)))), ((int)(((byte)(73)))));
            this.btn_upload.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(73)))), ((int)(((byte)(91)))));
            this.btn_upload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_upload.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_upload.ForeColor = System.Drawing.Color.White;
            this.btn_upload.Location = new System.Drawing.Point(17, 313);
            this.btn_upload.Name = "btn_upload";
            this.btn_upload.Size = new System.Drawing.Size(171, 57);
            this.btn_upload.TabIndex = 30;
            this.btn_upload.Text = " Browse for Cover \r\nFile";
            this.btn_upload.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_upload.UseVisualStyleBackColor = false;
            this.btn_upload.Click += new System.EventHandler(this.btn_upload_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(19, 14);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(87, 19);
            this.label10.TabIndex = 29;
            this.label10.Text = "Cover Image";
            // 
            // panel4
            // 
            this.panel4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.panel4.Controls.Add(this.btn_upload);
            this.panel4.Controls.Add(this.label10);
            this.panel4.Controls.Add(this.picbox_upload);
            this.panel4.Location = new System.Drawing.Point(5, 7);
            this.panel4.Margin = new System.Windows.Forms.Padding(5);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(206, 474);
            this.panel4.TabIndex = 29;
            // 
            // picbox_upload
            // 
            this.picbox_upload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.picbox_upload.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.picbox_upload.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picbox_upload.Location = new System.Drawing.Point(16, 42);
            this.picbox_upload.Name = "picbox_upload";
            this.picbox_upload.Size = new System.Drawing.Size(172, 235);
            this.picbox_upload.TabIndex = 0;
            this.picbox_upload.TabStop = false;
            this.picbox_upload.Click += new System.EventHandler(this.picbox_upload_Click);
            // 
            // btn_cancel
            // 
            this.btn_cancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_cancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(65)))), ((int)(((byte)(82)))));
            this.btn_cancel.FlatAppearance.BorderSize = 0;
            this.btn_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cancel.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_cancel.Location = new System.Drawing.Point(205, 52);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(67, 26);
            this.btn_cancel.TabIndex = 14;
            this.btn_cancel.Text = "Cancel";
            this.btn_cancel.UseVisualStyleBackColor = false;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // btn_save
            // 
            this.btn_save.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(114)))), ((int)(((byte)(113)))));
            this.btn_save.FlatAppearance.BorderSize = 0;
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_save.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_save.Location = new System.Drawing.Point(110, 52);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(89, 26);
            this.btn_save.TabIndex = 13;
            this.btn_save.Text = "Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(45)))), ((int)(((byte)(62)))));
            this.panel3.Controls.Add(this.txt_synopsis);
            this.panel3.Controls.Add(this.btn_cancel);
            this.panel3.Controls.Add(this.btn_save);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Location = new System.Drawing.Point(218, 396);
            this.panel3.Margin = new System.Windows.Forms.Padding(5);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(293, 86);
            this.panel3.TabIndex = 28;
            // 
            // txt_synopsis
            // 
            this.txt_synopsis.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_synopsis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.txt_synopsis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_synopsis.ForeColor = System.Drawing.Color.White;
            this.txt_synopsis.Location = new System.Drawing.Point(21, 37);
            this.txt_synopsis.Multiline = true;
            this.txt_synopsis.Name = "txt_synopsis";
            this.txt_synopsis.Size = new System.Drawing.Size(253, 6);
            this.txt_synopsis.TabIndex = 30;
            this.txt_synopsis.TextChanged += new System.EventHandler(this.txt_synopsis_TextChanged_1);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(17, 12);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(118, 19);
            this.label9.TabIndex = 20;
            this.label9.Text = "Synopsis/ Tóm tắt";
            // 
            // txt_author
            // 
            this.txt_author.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_author.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.txt_author.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_author.ForeColor = System.Drawing.Color.White;
            this.txt_author.Location = new System.Drawing.Point(29, 239);
            this.txt_author.Multiline = true;
            this.txt_author.Name = "txt_author";
            this.txt_author.Size = new System.Drawing.Size(221, 20);
            this.txt_author.TabIndex = 27;
            this.txt_author.TextChanged += new System.EventHandler(this.txt_author_TextChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(26, 84);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(336, 19);
            this.label11.TabIndex = 26;
            this.label11.Text = "Title/ Tên manga, book (txtbox,e.g..[New Manga Title])";
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(45)))), ((int)(((byte)(62)))));
            this.panel2.Controls.Add(this.cbbox_row);
            this.panel2.Controls.Add(this.cbbox_floor);
            this.panel2.Controls.Add(this.cbbox_column);
            this.panel2.Controls.Add(this.label12);
            this.panel2.Controls.Add(this.datetimepicker_release_date);
            this.panel2.Controls.Add(this.txt_author);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.txt_alternative_title);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.cbbox_format);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.txt_title);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.cbbox_status);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.cbbox_classification);
            this.panel2.Controls.Add(this.txt_tag);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Location = new System.Drawing.Point(218, 7);
            this.panel2.Margin = new System.Windows.Forms.Padding(5);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(293, 379);
            this.panel2.TabIndex = 27;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // cbbox_row
            // 
            this.cbbox_row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.cbbox_row.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbox_row.ForeColor = System.Drawing.Color.White;
            this.cbbox_row.FormattingEnabled = true;
            this.cbbox_row.Location = new System.Drawing.Point(30, 284);
            this.cbbox_row.Name = "cbbox_row";
            this.cbbox_row.Size = new System.Drawing.Size(40, 21);
            this.cbbox_row.TabIndex = 32;
            this.cbbox_row.SelectedIndexChanged += new System.EventHandler(this.cbbox_row_SelectedIndexChanged_1);
            // 
            // cbbox_floor
            // 
            this.cbbox_floor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.cbbox_floor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbox_floor.ForeColor = System.Drawing.Color.White;
            this.cbbox_floor.FormattingEnabled = true;
            this.cbbox_floor.Location = new System.Drawing.Point(75, 284);
            this.cbbox_floor.Name = "cbbox_floor";
            this.cbbox_floor.Size = new System.Drawing.Size(40, 21);
            this.cbbox_floor.TabIndex = 31;
            this.cbbox_floor.SelectedIndexChanged += new System.EventHandler(this.cbbox_floor_SelectedIndexChanged_1);
            // 
            // cbbox_column
            // 
            this.cbbox_column.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.cbbox_column.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbox_column.ForeColor = System.Drawing.Color.White;
            this.cbbox_column.FormattingEnabled = true;
            this.cbbox_column.Location = new System.Drawing.Point(121, 284);
            this.cbbox_column.Name = "cbbox_column";
            this.cbbox_column.Size = new System.Drawing.Size(40, 21);
            this.cbbox_column.TabIndex = 30;
            this.cbbox_column.SelectedIndexChanged += new System.EventHandler(this.cbbox_column_SelectedIndexChanged_1);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(25, 262);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(160, 19);
            this.label12.TabIndex = 29;
            this.label12.Text = "Locaton/ Vị trí sản phẩm";
            // 
            // datetimepicker_release_date
            // 
            this.datetimepicker_release_date.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.datetimepicker_release_date.CalendarForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.datetimepicker_release_date.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.datetimepicker_release_date.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.datetimepicker_release_date.Location = new System.Drawing.Point(230, 343);
            this.datetimepicker_release_date.Margin = new System.Windows.Forms.Padding(2);
            this.datetimepicker_release_date.Name = "datetimepicker_release_date";
            this.datetimepicker_release_date.Size = new System.Drawing.Size(21, 22);
            this.datetimepicker_release_date.TabIndex = 28;
            this.datetimepicker_release_date.Value = new System.DateTime(2026, 4, 12, 20, 51, 34, 0);
            this.datetimepicker_release_date.ValueChanged += new System.EventHandler(this.datetimepicker_release_date_ValueChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(26, 343);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(195, 19);
            this.label8.TabIndex = 19;
            this.label8.Text = "Release Date/ Ngày phát hành";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(26, 313);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(117, 19);
            this.label7.TabIndex = 17;
            this.label7.Text = "Status/ Trạng thái";
            // 
            // txt_alternative_title
            // 
            this.txt_alternative_title.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_alternative_title.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.txt_alternative_title.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_alternative_title.ForeColor = System.Drawing.Color.White;
            this.txt_alternative_title.Location = new System.Drawing.Point(29, 150);
            this.txt_alternative_title.Multiline = true;
            this.txt_alternative_title.Name = "txt_alternative_title";
            this.txt_alternative_title.Size = new System.Drawing.Size(221, 20);
            this.txt_alternative_title.TabIndex = 15;
            this.txt_alternative_title.TextChanged += new System.EventHandler(this.txt_alternative_title_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(26, 217);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(115, 19);
            this.label6.TabIndex = 16;
            this.label6.Text = "Author(s)/ Tác giả";
            // 
            // cbbox_format
            // 
            this.cbbox_format.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbbox_format.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.cbbox_format.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbox_format.ForeColor = System.Drawing.Color.White;
            this.cbbox_format.FormattingEnabled = true;
            this.cbbox_format.Location = new System.Drawing.Point(159, 31);
            this.cbbox_format.Name = "cbbox_format";
            this.cbbox_format.Size = new System.Drawing.Size(92, 21);
            this.cbbox_format.TabIndex = 4;
            this.cbbox_format.SelectedIndexChanged += new System.EventHandler(this.cbbox_format_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(26, 173);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 19);
            this.label5.TabIndex = 13;
            this.label5.Text = "Tag/ Nhãn";
            // 
            // txt_title
            // 
            this.txt_title.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_title.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.txt_title.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_title.ForeColor = System.Drawing.Color.White;
            this.txt_title.Location = new System.Drawing.Point(29, 106);
            this.txt_title.Multiline = true;
            this.txt_title.Name = "txt_title";
            this.txt_title.Size = new System.Drawing.Size(221, 20);
            this.txt_title.TabIndex = 5;
            this.txt_title.TextChanged += new System.EventHandler(this.txt_title_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(26, 129);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(166, 19);
            this.label4.TabIndex = 12;
            this.label4.Text = "Alternative Title/ Tên khác";
            // 
            // cbbox_status
            // 
            this.cbbox_status.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbbox_status.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.cbbox_status.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbox_status.ForeColor = System.Drawing.Color.White;
            this.cbbox_status.FormattingEnabled = true;
            this.cbbox_status.Location = new System.Drawing.Point(149, 313);
            this.cbbox_status.Name = "cbbox_status";
            this.cbbox_status.Size = new System.Drawing.Size(101, 21);
            this.cbbox_status.TabIndex = 18;
            this.cbbox_status.SelectedIndexChanged += new System.EventHandler(this.cbbox_status_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(26, 57);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(143, 19);
            this.label2.TabIndex = 8;
            this.label2.Text = "Classification/ Thể loại";
            // 
            // cbbox_classification
            // 
            this.cbbox_classification.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbbox_classification.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.cbbox_classification.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbbox_classification.ForeColor = System.Drawing.Color.White;
            this.cbbox_classification.FormattingEnabled = true;
            this.cbbox_classification.Location = new System.Drawing.Point(176, 57);
            this.cbbox_classification.Name = "cbbox_classification";
            this.cbbox_classification.Size = new System.Drawing.Size(75, 21);
            this.cbbox_classification.TabIndex = 9;
            this.cbbox_classification.SelectedIndexChanged += new System.EventHandler(this.cbbox_classification_SelectedIndexChanged);
            // 
            // txt_tag
            // 
            this.txt_tag.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_tag.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.txt_tag.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_tag.ForeColor = System.Drawing.Color.White;
            this.txt_tag.Location = new System.Drawing.Point(29, 194);
            this.txt_tag.Multiline = true;
            this.txt_tag.Name = "txt_tag";
            this.txt_tag.Size = new System.Drawing.Size(221, 20);
            this.txt_tag.TabIndex = 11;
            this.txt_tag.TextChanged += new System.EventHandler(this.txt_tag_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(26, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(130, 19);
            this.label1.TabIndex = 3;
            this.label1.Text = "Format/ Định dạng ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(113, 76);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 13);
            this.label3.TabIndex = 26;
            // 
            // admin_document_addxedit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.listbox_tag);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label3);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "admin_document_addxedit";
            this.Size = new System.Drawing.Size(763, 487);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picbox_upload)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listbox_tag;
        private System.Windows.Forms.Button btn_upload;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.PictureBox picbox_upload;
        private System.Windows.Forms.Button btn_cancel;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt_author;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txt_alternative_title;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbbox_format;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_title;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbbox_status;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbbox_classification;
        private System.Windows.Forms.TextBox txt_tag;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker datetimepicker_release_date;
        private System.Windows.Forms.TextBox txt_synopsis;
        private System.Windows.Forms.ComboBox cbbox_row;
        private System.Windows.Forms.ComboBox cbbox_floor;
        private System.Windows.Forms.ComboBox cbbox_column;
        private System.Windows.Forms.Label label12;
    }
}
