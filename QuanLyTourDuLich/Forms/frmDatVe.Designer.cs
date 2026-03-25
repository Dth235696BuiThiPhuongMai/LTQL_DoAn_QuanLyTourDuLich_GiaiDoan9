namespace QuanLyTourDuLich.Forms
{
    partial class frmDatVe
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            cboMaCD = new ComboBox();
            cboMaKH = new ComboBox();
            txtmaVe = new TextBox();
            lbMaVe = new Label();
            txtGiaVe = new TextBox();
            soLuongVe = new NumericUpDown();
            lbSoLuong = new Label();
            lbGiaVe = new Label();
            grbDatVe = new GroupBox();
            btnInHoaDon = new Button();
            cboNhanVien = new ComboBox();
            label1 = new Label();
            TgKH = new DateTimePicker();
            btnXoa = new Button();
            btnSua = new Button();
            btnLuu = new Button();
            btnHuy = new Button();
            btnThoat = new Button();
            btnThem = new Button();
            lbMaKhachHang = new Label();
            lbNgayDat = new Label();
            lbMaChuyen = new Label();
            TrangThai = new DataGridViewTextBoxColumn();
            grbDanhSachDatVe = new GroupBox();
            DSDatVe = new DataGridView();
            MaVe = new DataGridViewTextBoxColumn();
            MaCD = new DataGridViewTextBoxColumn();
            MaKH = new DataGridViewTextBoxColumn();
            NgayDat = new DataGridViewTextBoxColumn();
            GiaVe = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            TongThanhToan = new DataGridViewTextBoxColumn();
            helpProvider1 = new HelpProvider();
            ((System.ComponentModel.ISupportInitialize)soLuongVe).BeginInit();
            grbDatVe.SuspendLayout();
            grbDanhSachDatVe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DSDatVe).BeginInit();
            SuspendLayout();
            // 
            // cboMaCD
            // 
            cboMaCD.FormattingEnabled = true;
            cboMaCD.Location = new Point(420, 103);
            cboMaCD.Name = "cboMaCD";
            cboMaCD.Size = new Size(140, 33);
            cboMaCD.TabIndex = 23;
            cboMaCD.SelectedIndexChanged += cboMaCD_SelectedIndexChanged_1;
            // 
            // cboMaKH
            // 
            cboMaKH.DropDownWidth = 350;
            cboMaKH.FormattingEnabled = true;
            cboMaKH.Location = new Point(160, 100);
            cboMaKH.Name = "cboMaKH";
            cboMaKH.Size = new Size(121, 33);
            cboMaKH.TabIndex = 22;
            // 
            // txtmaVe
            // 
            txtmaVe.BorderStyle = BorderStyle.None;
            txtmaVe.Location = new Point(85, 50);
            txtmaVe.Name = "txtmaVe";
            txtmaVe.Size = new Size(100, 24);
            txtmaVe.TabIndex = 21;
            // 
            // lbMaVe
            // 
            lbMaVe.Location = new Point(21, 50);
            lbMaVe.Name = "lbMaVe";
            lbMaVe.Size = new Size(82, 31);
            lbMaVe.TabIndex = 20;
            lbMaVe.Text = "Mã vé";
            // 
            // txtGiaVe
            // 
            txtGiaVe.BorderStyle = BorderStyle.None;
            txtGiaVe.Location = new Point(275, 50);
            txtGiaVe.Name = "txtGiaVe";
            txtGiaVe.Size = new Size(147, 24);
            txtGiaVe.TabIndex = 18;
            // 
            // soLuongVe
            // 
            soLuongVe.Location = new Point(780, 53);
            soLuongVe.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            soLuongVe.Name = "soLuongVe";
            soLuongVe.Size = new Size(72, 31);
            soLuongVe.TabIndex = 17;
            // 
            // lbSoLuong
            // 
            lbSoLuong.AutoSize = true;
            lbSoLuong.Location = new Point(689, 54);
            lbSoLuong.Name = "lbSoLuong";
            lbSoLuong.Size = new Size(85, 25);
            lbSoLuong.TabIndex = 16;
            lbSoLuong.Text = "Số lượng";
            // 
            // lbGiaVe
            // 
            lbGiaVe.AutoSize = true;
            lbGiaVe.Location = new Point(209, 50);
            lbGiaVe.Name = "lbGiaVe";
            lbGiaVe.Size = new Size(60, 25);
            lbGiaVe.TabIndex = 14;
            lbGiaVe.Text = "Giá vé";
            // 
            // grbDatVe
            // 
            grbDatVe.Controls.Add(btnInHoaDon);
            grbDatVe.Controls.Add(cboNhanVien);
            grbDatVe.Controls.Add(label1);
            grbDatVe.Controls.Add(cboMaCD);
            grbDatVe.Controls.Add(cboMaKH);
            grbDatVe.Controls.Add(txtmaVe);
            grbDatVe.Controls.Add(lbMaVe);
            grbDatVe.Controls.Add(txtGiaVe);
            grbDatVe.Controls.Add(soLuongVe);
            grbDatVe.Controls.Add(lbSoLuong);
            grbDatVe.Controls.Add(lbGiaVe);
            grbDatVe.Controls.Add(TgKH);
            grbDatVe.Controls.Add(btnXoa);
            grbDatVe.Controls.Add(btnSua);
            grbDatVe.Controls.Add(btnLuu);
            grbDatVe.Controls.Add(btnHuy);
            grbDatVe.Controls.Add(btnThoat);
            grbDatVe.Controls.Add(btnThem);
            grbDatVe.Controls.Add(lbMaKhachHang);
            grbDatVe.Controls.Add(lbNgayDat);
            grbDatVe.Controls.Add(lbMaChuyen);
            grbDatVe.Location = new Point(19, 21);
            grbDatVe.Name = "grbDatVe";
            grbDatVe.Size = new Size(941, 242);
            grbDatVe.TabIndex = 6;
            grbDatVe.TabStop = false;
            grbDatVe.Text = "Quản Lý Đặt Vé";
            // 
            // btnInHoaDon
            // 
            btnInHoaDon.FlatStyle = FlatStyle.Popup;
            btnInHoaDon.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInHoaDon.ForeColor = SystemColors.ActiveCaption;
            btnInHoaDon.Location = new Point(757, 170);
            btnInHoaDon.Name = "btnInHoaDon";
            btnInHoaDon.Size = new Size(126, 41);
            btnInHoaDon.TabIndex = 26;
            btnInHoaDon.Text = "In hóa đơn";
            btnInHoaDon.UseVisualStyleBackColor = true;
            btnInHoaDon.Click += btnInHoaDon_Click;
            // 
            // cboNhanVien
            // 
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(700, 103);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(121, 33);
            cboNhanVien.TabIndex = 25;
            // 
            // label1
            // 
            label1.Location = new Point(566, 106);
            label1.Name = "label1";
            label1.Size = new Size(128, 31);
            label1.TabIndex = 24;
            label1.Text = "Mã nhân viên";
            // 
            // TgKH
            // 
            TgKH.Format = DateTimePickerFormat.Short;
            TgKH.Location = new Point(530, 50);
            TgKH.Name = "TgKH";
            TgKH.Size = new Size(139, 31);
            TgKH.TabIndex = 13;
            // 
            // btnXoa
            // 
            btnXoa.FlatStyle = FlatStyle.Popup;
            btnXoa.Location = new Point(170, 170);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(95, 41);
            btnXoa.TabIndex = 12;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.FlatStyle = FlatStyle.Popup;
            btnSua.Location = new Point(290, 170);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(95, 41);
            btnSua.TabIndex = 11;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnLuu
            // 
            btnLuu.FlatStyle = FlatStyle.Popup;
            btnLuu.Location = new Point(410, 170);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(95, 41);
            btnLuu.TabIndex = 10;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            // 
            // btnHuy
            // 
            btnHuy.FlatStyle = FlatStyle.Popup;
            btnHuy.Location = new Point(530, 170);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(95, 41);
            btnHuy.TabIndex = 9;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.FlatStyle = FlatStyle.Popup;
            btnThoat.Location = new Point(650, 170);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(95, 41);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.FlatStyle = FlatStyle.Popup;
            btnThem.Location = new Point(55, 170);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(95, 41);
            btnThem.TabIndex = 7;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // lbMaKhachHang
            // 
            lbMaKhachHang.Location = new Point(21, 100);
            lbMaKhachHang.Name = "lbMaKhachHang";
            lbMaKhachHang.Size = new Size(133, 31);
            lbMaKhachHang.TabIndex = 6;
            lbMaKhachHang.Text = "Mã khách hàng";
            lbMaKhachHang.Click += lbMaKhachHang_Click;
            // 
            // lbNgayDat
            // 
            lbNgayDat.Location = new Point(428, 50);
            lbNgayDat.Name = "lbNgayDat";
            lbNgayDat.Size = new Size(109, 31);
            lbNgayDat.TabIndex = 5;
            lbNgayDat.Text = "Ngày đặt";
            // 
            // lbMaChuyen
            // 
            lbMaChuyen.Location = new Point(287, 105);
            lbMaChuyen.Name = "lbMaChuyen";
            lbMaChuyen.Size = new Size(128, 31);
            lbMaChuyen.TabIndex = 4;
            lbMaChuyen.Text = "Mã Chuyến Đi";
            // 
            // TrangThai
            // 
            TrangThai.HeaderText = "Trạng thái";
            TrangThai.MinimumWidth = 8;
            TrangThai.Name = "TrangThai";
            TrangThai.ReadOnly = true;
            // 
            // grbDanhSachDatVe
            // 
            grbDanhSachDatVe.Controls.Add(DSDatVe);
            grbDanhSachDatVe.Location = new Point(19, 269);
            grbDanhSachDatVe.Name = "grbDanhSachDatVe";
            grbDanhSachDatVe.Size = new Size(941, 304);
            grbDanhSachDatVe.TabIndex = 7;
            grbDanhSachDatVe.TabStop = false;
            grbDanhSachDatVe.Text = "Danh Sách Vé";
            // 
            // DSDatVe
            // 
            DSDatVe.AllowUserToAddRows = false;
            DSDatVe.AllowUserToDeleteRows = false;
            DSDatVe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DSDatVe.BackgroundColor = Color.White;
            DSDatVe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DSDatVe.Columns.AddRange(new DataGridViewColumn[] { MaVe, MaCD, MaKH, NgayDat, GiaVe, SoLuong, TongThanhToan, TrangThai });
            DSDatVe.Location = new Point(21, 34);
            DSDatVe.Name = "DSDatVe";
            DSDatVe.ReadOnly = true;
            DSDatVe.RowHeadersVisible = false;
            DSDatVe.RowHeadersWidth = 62;
            DSDatVe.Size = new Size(908, 270);
            DSDatVe.TabIndex = 0;
            // 
            // MaVe
            // 
            MaVe.HeaderText = "Mã vé";
            MaVe.MinimumWidth = 8;
            MaVe.Name = "MaVe";
            MaVe.ReadOnly = true;
            // 
            // MaCD
            // 
            MaCD.HeaderText = "Mã chuyến đi";
            MaCD.MinimumWidth = 8;
            MaCD.Name = "MaCD";
            MaCD.ReadOnly = true;
            // 
            // MaKH
            // 
            MaKH.HeaderText = "Mã khách hàng";
            MaKH.MinimumWidth = 8;
            MaKH.Name = "MaKH";
            MaKH.ReadOnly = true;
            // 
            // NgayDat
            // 
            NgayDat.HeaderText = "Ngày đặt";
            NgayDat.MinimumWidth = 8;
            NgayDat.Name = "NgayDat";
            NgayDat.ReadOnly = true;
            // 
            // GiaVe
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.Format = "C2";
            dataGridViewCellStyle1.NullValue = null;
            GiaVe.DefaultCellStyle = dataGridViewCellStyle1;
            GiaVe.HeaderText = "Giá vé";
            GiaVe.MinimumWidth = 8;
            GiaVe.Name = "GiaVe";
            GiaVe.ReadOnly = true;
            // 
            // SoLuong
            // 
            SoLuong.HeaderText = "Số lượng";
            SoLuong.MinimumWidth = 8;
            SoLuong.Name = "SoLuong";
            SoLuong.ReadOnly = true;
            // 
            // TongThanhToan
            // 
            TongThanhToan.HeaderText = "Tổng";
            TongThanhToan.MinimumWidth = 8;
            TongThanhToan.Name = "TongThanhToan";
            TongThanhToan.ReadOnly = true;
            // 
            // helpProvider1
            // 
            helpProvider1.HelpNamespace = "https://dth235696buithiphuongmai.github.io/Project-Help-Web/HelpProviderDatVe.htm";
            // 
            // frmDatVe
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 594);
            Controls.Add(grbDatVe);
            Controls.Add(grbDanhSachDatVe);
            HelpButton = true;
            helpProvider1.SetHelpNavigator(this, HelpNavigator.Topic);
            Name = "frmDatVe";
            helpProvider1.SetShowHelp(this, true);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đặt Vé";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)soLuongVe).EndInit();
            grbDatVe.ResumeLayout(false);
            grbDatVe.PerformLayout();
            grbDanhSachDatVe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DSDatVe).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cboMaCD;
        private ComboBox cboMaKH;
        private TextBox txtmaVe;
        private Label lbMaVe;
        private TextBox txtGiaVe;
        private NumericUpDown soLuongVe;
        private Label lbSoLuong;
        private Label lbGiaVe;
        private GroupBox grbDatVe;
        private DateTimePicker TgKH;
        private Button btnXoa;
        private Button btnSua;
        private Button btnLuu;
        private Button btnHuy;
        private Button btnThoat;
        private Button btnThem;
        private Label lbMaKhachHang;
        private Label lbNgayDat;
        private Label lbMaChuyen;
        private DataGridViewTextBoxColumn TrangThai;
        private GroupBox grbDanhSachDatVe;
        private DataGridView DSDatVe;
        private DataGridViewTextBoxColumn MaVe;
        private DataGridViewTextBoxColumn MaCD;
        private DataGridViewTextBoxColumn MaKH;
        private DataGridViewTextBoxColumn NgayDat;
        private DataGridViewTextBoxColumn GiaVe;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn TongThanhToan;
        private ComboBox cboNhanVien;
        private Label label1;
        private Button btnInHoaDon;
        private HelpProvider helpProvider1;
    }
}