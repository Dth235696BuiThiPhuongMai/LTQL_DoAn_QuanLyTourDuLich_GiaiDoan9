namespace QuanLyTourDuLich.Forms
{
    partial class frmChuyenDi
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            TgKH = new DateTimePicker();
            grbChuyenDi = new GroupBox();
            cmbTuyen = new ComboBox();
            btnXoa = new Button();
            btnSua = new Button();
            btnLuu = new Button();
            btnHuy = new Button();
            btnThoat = new Button();
            btnThem = new Button();
            lbMaTuyen = new Label();
            lbTGKH = new Label();
            lbMaChuyen = new Label();
            txtMaChuyenDi = new TextBox();
            grbDanhSachChuyenDi = new GroupBox();
            DSChuyenDi = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            IDTuyen = new DataGridViewTextBoxColumn();
            TGKhoiHanh = new DataGridViewTextBoxColumn();
            helpProvider1 = new HelpProvider();
            grbChuyenDi.SuspendLayout();
            grbDanhSachChuyenDi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DSChuyenDi).BeginInit();
            SuspendLayout();
            // 
            // TgKH
            // 
            TgKH.CustomFormat = "dd/MM/yyyy HH:mm";
            TgKH.Format = DateTimePickerFormat.Custom;
            TgKH.Location = new Point(731, 44);
            TgKH.Name = "TgKH";
            TgKH.Size = new Size(200, 31);
            TgKH.TabIndex = 13;
            // 
            // grbChuyenDi
            // 
            grbChuyenDi.Controls.Add(cmbTuyen);
            grbChuyenDi.Controls.Add(TgKH);
            grbChuyenDi.Controls.Add(btnXoa);
            grbChuyenDi.Controls.Add(btnSua);
            grbChuyenDi.Controls.Add(btnLuu);
            grbChuyenDi.Controls.Add(btnHuy);
            grbChuyenDi.Controls.Add(btnThoat);
            grbChuyenDi.Controls.Add(btnThem);
            grbChuyenDi.Controls.Add(lbMaTuyen);
            grbChuyenDi.Controls.Add(lbTGKH);
            grbChuyenDi.Controls.Add(lbMaChuyen);
            grbChuyenDi.Controls.Add(txtMaChuyenDi);
            grbChuyenDi.Location = new Point(19, 21);
            grbChuyenDi.Name = "grbChuyenDi";
            grbChuyenDi.Size = new Size(941, 155);
            grbChuyenDi.TabIndex = 4;
            grbChuyenDi.TabStop = false;
            grbChuyenDi.Text = "Quản Lý Chuyến Đi";
            // 
            // cmbTuyen
            // 
            cmbTuyen.FormattingEnabled = true;
            cmbTuyen.Location = new Point(371, 41);
            cmbTuyen.Name = "cmbTuyen";
            cmbTuyen.Size = new Size(176, 33);
            cmbTuyen.TabIndex = 14;
            // 
            // btnXoa
            // 
            btnXoa.FlatStyle = FlatStyle.Popup;
            btnXoa.Location = new Point(251, 91);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(95, 41);
            btnXoa.TabIndex = 12;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.FlatStyle = FlatStyle.Popup;
            btnSua.Location = new Point(371, 91);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(95, 41);
            btnSua.TabIndex = 11;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnLuu
            // 
            btnLuu.FlatStyle = FlatStyle.Popup;
            btnLuu.Location = new Point(491, 91);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(95, 41);
            btnLuu.TabIndex = 10;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            // 
            // btnHuy
            // 
            btnHuy.FlatStyle = FlatStyle.Popup;
            btnHuy.Location = new Point(611, 91);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(95, 41);
            btnHuy.TabIndex = 9;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.FlatStyle = FlatStyle.Popup;
            btnThoat.Location = new Point(731, 91);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(95, 41);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.FlatStyle = FlatStyle.Popup;
            btnThem.Location = new Point(136, 91);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(95, 41);
            btnThem.TabIndex = 7;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // lbMaTuyen
            // 
            lbMaTuyen.Location = new Point(272, 43);
            lbMaTuyen.Name = "lbMaTuyen";
            lbMaTuyen.Size = new Size(115, 31);
            lbMaTuyen.TabIndex = 6;
            lbMaTuyen.Text = "Mã Tuyến";
            // 
            // lbTGKH
            // 
            lbTGKH.Location = new Point(553, 44);
            lbTGKH.Name = "lbTGKH";
            lbTGKH.Size = new Size(187, 31);
            lbTGKH.TabIndex = 5;
            lbTGKH.Text = "Thời Gian Khởi Hành";
            // 
            // lbMaChuyen
            // 
            lbMaChuyen.Location = new Point(6, 43);
            lbMaChuyen.Name = "lbMaChuyen";
            lbMaChuyen.Size = new Size(128, 31);
            lbMaChuyen.TabIndex = 4;
            lbMaChuyen.Text = "Mã Chuyến Đi";
            // 
            // txtMaChuyenDi
            // 
            txtMaChuyenDi.BackColor = SystemColors.Window;
            txtMaChuyenDi.BorderStyle = BorderStyle.None;
            txtMaChuyenDi.Location = new Point(137, 43);
            txtMaChuyenDi.Name = "txtMaChuyenDi";
            txtMaChuyenDi.ReadOnly = true;
            txtMaChuyenDi.Size = new Size(118, 24);
            txtMaChuyenDi.TabIndex = 0;
            // 
            // grbDanhSachChuyenDi
            // 
            grbDanhSachChuyenDi.Controls.Add(DSChuyenDi);
            grbDanhSachChuyenDi.Location = new Point(21, 182);
            grbDanhSachChuyenDi.Name = "grbDanhSachChuyenDi";
            grbDanhSachChuyenDi.Size = new Size(939, 391);
            grbDanhSachChuyenDi.TabIndex = 5;
            grbDanhSachChuyenDi.TabStop = false;
            grbDanhSachChuyenDi.Text = "Danh Sách Chuyến Đi";
            // 
            // DSChuyenDi
            // 
            DSChuyenDi.AllowUserToAddRows = false;
            DSChuyenDi.AllowUserToDeleteRows = false;
            DSChuyenDi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DSChuyenDi.BackgroundColor = Color.White;
            DSChuyenDi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DSChuyenDi.Columns.AddRange(new DataGridViewColumn[] { ID, IDTuyen, TGKhoiHanh });
            DSChuyenDi.Location = new Point(21, 34);
            DSChuyenDi.Name = "DSChuyenDi";
            DSChuyenDi.ReadOnly = true;
            DSChuyenDi.RowHeadersVisible = false;
            DSChuyenDi.RowHeadersWidth = 62;
            DSChuyenDi.Size = new Size(908, 346);
            DSChuyenDi.TabIndex = 0;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "Mã chuyến đi";
            ID.MinimumWidth = 8;
            ID.Name = "ID";
            ID.ReadOnly = true;
            // 
            // IDTuyen
            // 
            IDTuyen.DataPropertyName = "TenTuyen";
            IDTuyen.HeaderText = "Mã Tuyến";
            IDTuyen.MinimumWidth = 8;
            IDTuyen.Name = "IDTuyen";
            IDTuyen.ReadOnly = true;
            // 
            // TGKhoiHanh
            // 
            TGKhoiHanh.HeaderText = "Thời gian khởi hành";
            TGKhoiHanh.MinimumWidth = 8;
            TGKhoiHanh.Name = "TGKhoiHanh";
            TGKhoiHanh.ReadOnly = true;
            // 
            // helpProvider1
            // 
            helpProvider1.HelpNamespace = "https://dth235696buithiphuongmai.github.io/Project-Help-Web/HelpProviderChuyenDi.htm";
            // 
            // frmChuyenDi
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 594);
            Controls.Add(grbChuyenDi);
            Controls.Add(grbDanhSachChuyenDi);
            HelpButton = true;
            helpProvider1.SetHelpKeyword(this, "");
            helpProvider1.SetHelpNavigator(this, HelpNavigator.Topic);
            Name = "frmChuyenDi";
            helpProvider1.SetShowHelp(this, true);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chuyến Đi";
            WindowState = FormWindowState.Maximized;
            grbChuyenDi.ResumeLayout(false);
            grbChuyenDi.PerformLayout();
            grbDanhSachChuyenDi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DSChuyenDi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DateTimePicker TgKH;
        private GroupBox grbChuyenDi;
        private Button btnXoa;
        private Button btnSua; 
        private Button btnLuu;
        private Button btnHuy;
        private Button btnThoat;
        private Button btnThem;
        private Label lbMaTuyen;
        private Label lbTGKH;
        private Label lbMaChuyen;
        private TextBox txtMaChuyenDi;
        private GroupBox grbDanhSachChuyenDi;
        private DataGridView DSChuyenDi;
        private ComboBox cmbTuyen;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn IDTuyen;
        private DataGridViewTextBoxColumn TGKhoiHanh;
        private HelpProvider helpProvider1;
    }
}