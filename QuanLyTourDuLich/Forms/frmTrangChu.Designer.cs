namespace QuanLyTourDuLich.Forms
{
    partial class frmTrangChu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTrangChu));
            menuQuanLy = new MenuStrip();
            mnuQuanLy = new ToolStripMenuItem();
            mnuTuyenDuLich = new ToolStripMenuItem();
            mnuChuyenDi = new ToolStripMenuItem();
            mnuKhachHang = new ToolStripMenuItem();
            mnuDatVe = new ToolStripMenuItem();
            mnuNhanVien = new ToolStripMenuItem();
            mnuBaoCaoThongKe = new ToolStripMenuItem();
            mnuThongKeDoanhThu = new ToolStripMenuItem();
            mnuBaoCaoThongKemnuTroGiup = new ToolStripMenuItem();
            mnuHuongDanSuDung = new ToolStripMenuItem();
            mnuThongTinPhanMem = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            HeThong = new ToolStrip();
            toolStripDropDownButton1 = new ToolStripDropDownButton();
            Login = new ToolStripMenuItem();
            Logout = new ToolStripMenuItem();
            infor = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lbTrangThai = new ToolStripStatusLabel();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            lbLienKet = new ToolStripStatusLabel();
            panelLogin = new Panel();
            pictureBox1 = new PictureBox();
            btnCancel = new Button();
            btnOK = new Button();
            txtPassword = new TextBox();
            txtUser = new TextBox();
            lbPassword = new Label();
            lbUser = new Label();
            helpProvider1 = new HelpProvider();
            menuQuanLy.SuspendLayout();
            HeThong.SuspendLayout();
            statusStrip1.SuspendLayout();
            panelLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // menuQuanLy
            // 
            menuQuanLy.BackColor = Color.Transparent;
            menuQuanLy.Dock = DockStyle.None;
            menuQuanLy.ImageScalingSize = new Size(24, 24);
            menuQuanLy.Items.AddRange(new ToolStripItem[] { mnuQuanLy, mnuBaoCaoThongKe, mnuBaoCaoThongKemnuTroGiup });
            menuQuanLy.Location = new Point(16, 20);
            menuQuanLy.Name = "menuQuanLy";
            menuQuanLy.RenderMode = ToolStripRenderMode.Professional;
            menuQuanLy.Size = new Size(357, 33);
            menuQuanLy.TabIndex = 0;
            menuQuanLy.Text = "menuTrangChu";
            // 
            // mnuQuanLy
            // 
            mnuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { mnuTuyenDuLich, mnuChuyenDi, mnuKhachHang, mnuDatVe, mnuNhanVien });
            mnuQuanLy.Name = "mnuQuanLy";
            mnuQuanLy.Size = new Size(89, 29);
            mnuQuanLy.Text = "Quản lý";
            mnuQuanLy.Click += trangChuToolStripMenuItem_Click;
            // 
            // mnuTuyenDuLich
            // 
            mnuTuyenDuLich.Name = "mnuTuyenDuLich";
            mnuTuyenDuLich.Size = new Size(218, 34);
            mnuTuyenDuLich.Text = "Tuyến du lịch";
            mnuTuyenDuLich.Click += mnuTuyenDuLich_Click;
            // 
            // mnuChuyenDi
            // 
            mnuChuyenDi.Name = "mnuChuyenDi";
            mnuChuyenDi.Size = new Size(218, 34);
            mnuChuyenDi.Text = "Chuyến đi";
            mnuChuyenDi.Click += mnuChuyenDi_Click;
            // 
            // mnuKhachHang
            // 
            mnuKhachHang.Name = "mnuKhachHang";
            mnuKhachHang.Size = new Size(218, 34);
            mnuKhachHang.Text = "Khách hàng";
            mnuKhachHang.Click += mnuKhachHang_Click;
            // 
            // mnuDatVe
            // 
            mnuDatVe.Name = "mnuDatVe";
            mnuDatVe.Size = new Size(218, 34);
            mnuDatVe.Text = "Đặt vé";
            mnuDatVe.Click += mnuDatVe_Click;
            // 
            // mnuNhanVien
            // 
            mnuNhanVien.Name = "mnuNhanVien";
            mnuNhanVien.Size = new Size(218, 34);
            mnuNhanVien.Text = "Nhân viên";
            mnuNhanVien.Click += mnuNhanVien_Click;
            // 
            // mnuBaoCaoThongKe
            // 
            mnuBaoCaoThongKe.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKeDoanhThu });
            mnuBaoCaoThongKe.Name = "mnuBaoCaoThongKe";
            mnuBaoCaoThongKe.Size = new Size(167, 29);
            mnuBaoCaoThongKe.Text = "Báo cáo thống kê";
            // 
            // mnuThongKeDoanhThu
            // 
            mnuThongKeDoanhThu.Name = "mnuThongKeDoanhThu";
            mnuThongKeDoanhThu.Size = new Size(275, 34);
            mnuThongKeDoanhThu.Text = "Thống kê doanh thu";
            mnuThongKeDoanhThu.Click += mnuThongKeDoanhThu_Click;
            // 
            // mnuBaoCaoThongKemnuTroGiup
            // 
            mnuBaoCaoThongKemnuTroGiup.DropDownItems.AddRange(new ToolStripItem[] { mnuHuongDanSuDung, mnuThongTinPhanMem, mnuThoat });
            mnuBaoCaoThongKemnuTroGiup.Name = "mnuBaoCaoThongKemnuTroGiup";
            mnuBaoCaoThongKemnuTroGiup.Size = new Size(93, 29);
            mnuBaoCaoThongKemnuTroGiup.Text = "Trợ giúp";
            // 
            // mnuHuongDanSuDung
            // 
            mnuHuongDanSuDung.Name = "mnuHuongDanSuDung";
            mnuHuongDanSuDung.ShortcutKeys = Keys.Control | Keys.F1;
            mnuHuongDanSuDung.Size = new Size(346, 34);
            mnuHuongDanSuDung.Text = "Hướng dẫn sử dụng";
            mnuHuongDanSuDung.Click += mnuHuongDanSuDung_Click;
            // 
            // mnuThongTinPhanMem
            // 
            mnuThongTinPhanMem.Name = "mnuThongTinPhanMem";
            mnuThongTinPhanMem.Size = new Size(346, 34);
            mnuThongTinPhanMem.Text = "Thông tin phần mềm...";
            mnuThongTinPhanMem.Click += mnuThongTinPhanMem_Click;
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.ShortcutKeys = Keys.Alt | Keys.F4;
            mnuThoat.Size = new Size(346, 34);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // HeThong
            // 
            HeThong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            HeThong.Dock = DockStyle.None;
            HeThong.ImageScalingSize = new Size(24, 24);
            HeThong.Items.AddRange(new ToolStripItem[] { toolStripDropDownButton1 });
            HeThong.Location = new Point(909, 20);
            HeThong.Name = "HeThong";
            HeThong.Size = new Size(60, 33);
            HeThong.TabIndex = 1;
            HeThong.Text = "toolStrip1";
            // 
            // toolStripDropDownButton1
            // 
            toolStripDropDownButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripDropDownButton1.DropDownItems.AddRange(new ToolStripItem[] { Login, Logout, infor, mnuDoiMatKhau });
            toolStripDropDownButton1.Image = (Image)resources.GetObject("toolStripDropDownButton1.Image");
            toolStripDropDownButton1.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            toolStripDropDownButton1.Size = new Size(42, 28);
            toolStripDropDownButton1.Text = "toolStripDropDownButton1";
            // 
            // Login
            // 
            Login.Name = "Login";
            Login.Size = new Size(256, 34);
            Login.Text = "Đăng nhập";
            // 
            // Logout
            // 
            Logout.Name = "Logout";
            Logout.Size = new Size(256, 34);
            Logout.Text = "Đăng xuất";
            Logout.Click += Logout_Click;
            // 
            // infor
            // 
            infor.Name = "infor";
            infor.Size = new Size(256, 34);
            infor.Text = "Thông tin cá nhân";
            // 
            // mnuDoiMatKhau
            // 
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Size = new Size(256, 34);
            mnuDoiMatKhau.Text = "Đổi mật khẩu";
            // 
            // statusStrip1
            // 
            statusStrip1.BackColor = Color.Transparent;
            statusStrip1.BackgroundImageLayout = ImageLayout.None;
            statusStrip1.ImageScalingSize = new Size(24, 24);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lbTrangThai, toolStripStatusLabel1, lbLienKet });
            statusStrip1.Location = new Point(0, 562);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(978, 32);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // lbTrangThai
            // 
            lbTrangThai.ForeColor = SystemColors.ControlLightLight;
            lbTrangThai.Name = "lbTrangThai";
            lbTrangThai.Size = new Size(144, 25);
            lbTrangThai.Text = "Chưa đăng nhập";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(714, 25);
            toolStripStatusLabel1.Spring = true;
            toolStripStatusLabel1.Text = "Bỏ trống";
            // 
            // lbLienKet
            // 
            lbLienKet.IsLink = true;
            lbLienKet.Name = "lbLienKet";
            lbLienKet.Size = new Size(105, 25);
            lbLienKet.Text = "© 2005 pm";
            // 
            // panelLogin
            // 
            panelLogin.Anchor = AnchorStyles.None;
            panelLogin.BackColor = SystemColors.Window;
            panelLogin.Controls.Add(pictureBox1);
            panelLogin.Controls.Add(btnCancel);
            panelLogin.Controls.Add(btnOK);
            panelLogin.Controls.Add(txtPassword);
            panelLogin.Controls.Add(txtUser);
            panelLogin.Controls.Add(lbPassword);
            panelLogin.Controls.Add(lbUser);
            panelLogin.Location = new Point(178, 115);
            panelLogin.Name = "panelLogin";
            panelLogin.Size = new Size(561, 346);
            panelLogin.TabIndex = 3;
            panelLogin.Visible = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImageLayout = ImageLayout.None;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(66, 112);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(110, 112);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // btnCancel
            // 
            btnCancel.FlatStyle = FlatStyle.Popup;
            btnCancel.Location = new Point(361, 242);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(78, 33);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnOK
            // 
            btnOK.FlatStyle = FlatStyle.Popup;
            btnOK.Location = new Point(204, 242);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(78, 33);
            btnOK.TabIndex = 4;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Location = new Point(200, 193);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(239, 31);
            txtPassword.TabIndex = 3;
            // 
            // txtUser
            // 
            txtUser.BorderStyle = BorderStyle.FixedSingle;
            txtUser.Location = new Point(200, 112);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(239, 31);
            txtUser.TabIndex = 2;
            // 
            // lbPassword
            // 
            lbPassword.AutoSize = true;
            lbPassword.Location = new Point(200, 155);
            lbPassword.Name = "lbPassword";
            lbPassword.Size = new Size(96, 25);
            lbPassword.TabIndex = 1;
            lbPassword.Text = "Password: ";
            // 
            // lbUser
            // 
            lbUser.AutoSize = true;
            lbUser.Location = new Point(200, 74);
            lbUser.Name = "lbUser";
            lbUser.Size = new Size(56, 25);
            lbUser.TabIndex = 0;
            lbUser.Text = "User: ";
            // 
            // helpProvider1
            // 
            helpProvider1.HelpNamespace = "https://dth235696buithiphuongmai.github.io/Project-Help-Web/Index.htm";
            // 
            // frmTrangChu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(978, 594);
            Controls.Add(panelLogin);
            Controls.Add(statusStrip1);
            Controls.Add(HeThong);
            Controls.Add(menuQuanLy);
            HelpButton = true;
            helpProvider1.SetHelpNavigator(this, HelpNavigator.Topic);
            Name = "frmTrangChu";
            helpProvider1.SetShowHelp(this, true);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trang Chủ";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            menuQuanLy.ResumeLayout(false);
            menuQuanLy.PerformLayout();
            HeThong.ResumeLayout(false);
            HeThong.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            panelLogin.ResumeLayout(false);
            panelLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuQuanLy;
        private ToolStripMenuItem mnuQuanLy;
        private ToolStripMenuItem mnuTuyenDuLich;
        private ToolStripMenuItem mnuChuyenDi;
        private ToolStripMenuItem mnuKhachHang;
        private ToolStripMenuItem mnuDatVe;
        private ToolStripMenuItem mnuNhanVien;
        private ToolStripMenuItem thốngKêDoanhThuToolStripMenuItem;
        private ToolStrip HeThong;
        private ToolStripDropDownButton toolStripDropDownButton1;
        private ToolStripMenuItem Login;
        private ToolStripMenuItem Logout;
        private ToolStripMenuItem infor;
        private ToolStripMenuItem mnuBaoCaoThongKe;
        private ToolStripMenuItem mnuBaoCaoThongKemnuTroGiup;
        private ToolStripMenuItem mnuHuongDanSuDung;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripMenuItem mnuThongKeDoanhThu;
        private ToolStripMenuItem mnuThongTinPhanMem;
        private ToolStripMenuItem mnuThoat;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lbTrangThai;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel lbLienKet;
        private Panel panelLogin;
        private Button btnCancel;
        private Button btnOK;
        private Label lbPassword;
        private Label lbUser;
        private PictureBox pictureBox1;
        public TextBox txtPassword;
        public TextBox txtUser;
        private HelpProvider helpProvider1;
    }
}