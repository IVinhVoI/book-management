namespace GUI
{
    partial class admin_document_add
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
            this.btn_Upload = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.picbox_upload = new System.Windows.Forms.PictureBox();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.richtxt_synopsis = new System.Windows.Forms.RichTextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_author = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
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
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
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
            this.listbox_tag.ItemHeight = 28;
            this.listbox_tag.Location = new System.Drawing.Point(896, 11);
            this.listbox_tag.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.listbox_tag.Name = "listbox_tag";
            this.listbox_tag.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.listbox_tag.Size = new System.Drawing.Size(240, 730);
            this.listbox_tag.TabIndex = 25;
            // 
            // btn_Upload
            // 
            this.btn_Upload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(114)))), ((int)(((byte)(113)))));
            this.btn_Upload.FlatAppearance.BorderSize = 0;
            this.btn_Upload.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(58)))), ((int)(((byte)(73)))));
            this.btn_Upload.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(73)))), ((int)(((byte)(91)))));
            this.btn_Upload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Upload.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Upload.ForeColor = System.Drawing.Color.White;
            this.btn_Upload.Location = new System.Drawing.Point(24, 463);
            this.btn_Upload.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_Upload.Name = "btn_Upload";
            this.btn_Upload.Size = new System.Drawing.Size(256, 88);
            this.btn_Upload.TabIndex = 30;
            this.btn_Upload.Text = " Browse for Cover \r\nFile";
            this.btn_Upload.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_Upload.UseVisualStyleBackColor = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(29, 21);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(122, 28);
            this.label10.TabIndex = 29;
            this.label10.Text = "Cover Image";
            // 
            // panel4
            // 
            this.panel4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.panel4.Controls.Add(this.btn_Upload);
            this.panel4.Controls.Add(this.label10);
            this.panel4.Controls.Add(this.picbox_upload);
            this.panel4.Location = new System.Drawing.Point(8, 11);
            this.panel4.Margin = new System.Windows.Forms.Padding(8);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(309, 730);
            this.panel4.TabIndex = 29;
            // 
            // picbox_upload
            // 
            this.picbox_upload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.picbox_upload.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.picbox_upload.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picbox_upload.Location = new System.Drawing.Point(24, 65);
            this.picbox_upload.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.picbox_upload.Name = "picbox_upload";
            this.picbox_upload.Size = new System.Drawing.Size(257, 360);
            this.picbox_upload.TabIndex = 0;
            this.picbox_upload.TabStop = false;
            // 
            // btn_cancel
            // 
            this.btn_cancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_cancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(65)))), ((int)(((byte)(82)))));
            this.btn_cancel.FlatAppearance.BorderSize = 0;
            this.btn_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cancel.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_cancel.Location = new System.Drawing.Point(424, 141);
            this.btn_cancel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(101, 40);
            this.btn_cancel.TabIndex = 14;
            this.btn_cancel.Text = "Cancel";
            this.btn_cancel.UseVisualStyleBackColor = false;
            // 
            // btn_save
            // 
            this.btn_save.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(114)))), ((int)(((byte)(113)))));
            this.btn_save.FlatAppearance.BorderSize = 0;
            this.btn_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_save.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btn_save.Location = new System.Drawing.Point(282, 141);
            this.btn_save.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(134, 40);
            this.btn_save.TabIndex = 13;
            this.btn_save.Text = "Save/ Thêm mới";
            this.btn_save.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(45)))), ((int)(((byte)(62)))));
            this.panel3.Controls.Add(this.btn_cancel);
            this.panel3.Controls.Add(this.richtxt_synopsis);
            this.panel3.Controls.Add(this.btn_save);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Location = new System.Drawing.Point(327, 547);
            this.panel3.Margin = new System.Windows.Forms.Padding(8);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(557, 194);
            this.panel3.TabIndex = 28;
            // 
            // richtxt_synopsis
            // 
            this.richtxt_synopsis.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.richtxt_synopsis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.richtxt_synopsis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.richtxt_synopsis.ForeColor = System.Drawing.Color.White;
            this.richtxt_synopsis.Location = new System.Drawing.Point(30, 51);
            this.richtxt_synopsis.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.richtxt_synopsis.Name = "richtxt_synopsis";
            this.richtxt_synopsis.Size = new System.Drawing.Size(495, 69);
            this.richtxt_synopsis.TabIndex = 2;
            this.richtxt_synopsis.Text = "";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(26, 18);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(167, 28);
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
            this.txt_author.Location = new System.Drawing.Point(53, 376);
            this.txt_author.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_author.Multiline = true;
            this.txt_author.Name = "txt_author";
            this.txt_author.Size = new System.Drawing.Size(447, 30);
            this.txt_author.TabIndex = 27;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(48, 139);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(481, 28);
            this.label11.TabIndex = 26;
            this.label11.Text = "Title/ Tên manga, book (txtbox,e.g..[New Manga Title])";
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(45)))), ((int)(((byte)(62)))));
            this.panel2.Controls.Add(this.dateTimePicker1);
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
            this.panel2.Location = new System.Drawing.Point(327, 11);
            this.panel2.Margin = new System.Windows.Forms.Padding(8);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(557, 523);
            this.panel2.TabIndex = 27;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(48, 463);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(275, 28);
            this.label8.TabIndex = 19;
            this.label8.Text = "Release Date/ Ngày phát hành";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(48, 421);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(164, 28);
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
            this.txt_alternative_title.Location = new System.Drawing.Point(53, 240);
            this.txt_alternative_title.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_alternative_title.Multiline = true;
            this.txt_alternative_title.Name = "txt_alternative_title";
            this.txt_alternative_title.Size = new System.Drawing.Size(447, 30);
            this.txt_alternative_title.TabIndex = 15;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(48, 343);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(165, 28);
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
            this.cbbox_format.Location = new System.Drawing.Point(247, 56);
            this.cbbox_format.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbbox_format.Name = "cbbox_format";
            this.cbbox_format.Size = new System.Drawing.Size(253, 28);
            this.cbbox_format.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(48, 275);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 28);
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
            this.txt_title.Location = new System.Drawing.Point(53, 172);
            this.txt_title.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_title.Multiline = true;
            this.txt_title.Name = "txt_title";
            this.txt_title.Size = new System.Drawing.Size(447, 30);
            this.txt_title.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(48, 207);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(236, 28);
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
            this.cbbox_status.Location = new System.Drawing.Point(233, 421);
            this.cbbox_status.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbbox_status.Name = "cbbox_status";
            this.cbbox_status.Size = new System.Drawing.Size(267, 28);
            this.cbbox_status.TabIndex = 18;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(48, 97);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(206, 28);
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
            this.cbbox_classification.Location = new System.Drawing.Point(273, 97);
            this.cbbox_classification.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbbox_classification.Name = "cbbox_classification";
            this.cbbox_classification.Size = new System.Drawing.Size(227, 28);
            this.cbbox_classification.TabIndex = 9;
            // 
            // txt_tag
            // 
            this.txt_tag.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_tag.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(33)))), ((int)(((byte)(46)))));
            this.txt_tag.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_tag.ForeColor = System.Drawing.Color.White;
            this.txt_tag.Location = new System.Drawing.Point(53, 308);
            this.txt_tag.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_tag.Multiline = true;
            this.txt_tag.Name = "txt_tag";
            this.txt_tag.Size = new System.Drawing.Size(447, 30);
            this.txt_tag.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(48, 56);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(184, 28);
            this.label1.TabIndex = 3;
            this.label1.Text = "Format/ Định dạng ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(170, 117);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 20);
            this.label3.TabIndex = 26;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dateTimePicker1.CalendarForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dateTimePicker1.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(330, 467);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(170, 29);
            this.dateTimePicker1.TabIndex = 28;
            this.dateTimePicker1.Value = new System.DateTime(2026, 4, 12, 20, 51, 34, 0);
            // 
            // admin_document_add
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.listbox_tag);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label3);
            this.Name = "admin_document_add";
            this.Size = new System.Drawing.Size(1145, 749);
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
        private System.Windows.Forms.Button btn_Upload;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.PictureBox picbox_upload;
        private System.Windows.Forms.Button btn_cancel;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.RichTextBox richtxt_synopsis;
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
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
    }
}
