using QuanLyTourDuLich.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BC = BCrypt.Net.BCrypt;

namespace QuanLyTourDuLich.Forms
{
    public partial class frmTrangChu : Form
    {
        QuanLyTourDbContext context = new QuanLyTourDbContext();
        frmChuyenDi ChuyenDi = null;
        frmTuyenDuLich TuyenDuLich = null;
        frmKhachHang KhachHang = null;
        frmDatVe DatVe = null;
        frmNhanVien NhanVien = null;
        string hoVaTenNhanVien = " ";

        public frmTrangChu()
        {
            InitializeComponent();
            
        }

        private void trangChuToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo");
                return;
            }

            var user = context.NhanVien.FirstOrDefault(u => u.TenDangNhap == username);

            if (user != null && BC.Verify(password, user.MatKhau))
            {
                hoVaTenNhanVien = user.HoVaTen;
                Session.IsLogin = true;
                Session.Username = username;
              
                Session.Role = user.QuyenHan == true ? "Admin" : "NhanVien";

             
                if (user.QuyenHan == true)
                    QuyenQuanLy();
                else
                    QuyenNhanVien();

                MessageBox.Show("Đăng nhập thành công!", "Thông báo");
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi");
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        public static class Session
        {
            public static string Username = "";
            public static string Role = "";
            public static bool IsLogin = false;
        }
        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnOK_Click(sender, e);
            }


        }
        private void DangNhap()
        {
            panelLogin.Visible = true;
            txtUser.Focus();
        }


        public void ChuaDangNhap()
        {
           
            panelLogin.Visible = true;
            txtUser.Focus();

           
            Login.Visible = true;    
            Logout.Visible = false;  
            mnuDoiMatKhau.Visible = false;

            
            mnuTuyenDuLich.Enabled = false;
            mnuChuyenDi.Enabled = false;
            mnuDatVe.Enabled = false;
            mnuKhachHang.Enabled = false;
            mnuNhanVien.Enabled = false;
            mnuThongKeDoanhThu.Enabled = false;

          
            lbTrangThai.Text = "Chưa đăng nhập";
        }



        public void QuyenQuanLy()
        {
            panelLogin.Visible = false; 

           
            Login.Visible = false;   
            Logout.Visible = true;   
            mnuDoiMatKhau.Visible = true;

          
            mnuTuyenDuLich.Enabled = true;
            mnuChuyenDi.Enabled = true;
            mnuDatVe.Enabled = true;
            mnuKhachHang.Enabled = true;
            mnuNhanVien.Enabled = true;
            mnuThongKeDoanhThu.Enabled = true;

            lbTrangThai.Text = "Quản trị viên: " + hoVaTenNhanVien;
        }
        public void QuyenNhanVien()
        {
            panelLogin.Visible = false;

            
            Login.Visible = false;
            Logout.Visible = true;
            mnuDoiMatKhau.Visible = true;

            
            mnuTuyenDuLich.Enabled = true;
            mnuChuyenDi.Enabled = true;
            mnuDatVe.Enabled = true;
            mnuKhachHang.Enabled = true;

            mnuNhanVien.Enabled = false; 
            mnuThongKeDoanhThu.Enabled = false;

            lbTrangThai.Text = "Nhân viên: " + hoVaTenNhanVien;
        }

        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            DangNhap();
        }
        private void frmMain_Load(object sender, EventArgs e)
        {
            ChuaDangNhap();

        }

        private void Logout_Click(object sender, EventArgs e)
        {
           
            foreach (Form child in MdiChildren)
            {
                child.Close();
            }

            Session.IsLogin = false;
            Session.Username = "";
            Session.Role = "";
            hoVaTenNhanVien = "";

           
            ChuaDangNhap();
        }
        private void lblLienKet_Click(object sender, EventArgs e)
        {
            ProcessStartInfo info = new ProcessStartInfo(); info.FileName = "explorer.exe"; info.Arguments = "https://fit.agu.edu.vn";
            Process.Start(info);
        }

        private void mnuTuyenDuLich_Click(object sender, EventArgs e)
        {
            if (TuyenDuLich == null || TuyenDuLich.IsDisposed)
            {
                TuyenDuLich = new frmTuyenDuLich(); TuyenDuLich.MdiParent = this; TuyenDuLich.Show();
            }
            else
                TuyenDuLich.Activate();
        }

        private void mnuChuyenDi_Click(object sender, EventArgs e)
        {
            if (ChuyenDi == null || ChuyenDi.IsDisposed)
            {
                ChuyenDi = new frmChuyenDi(); ChuyenDi.MdiParent = this; ChuyenDi.Show();
            }
            else
                ChuyenDi.Activate();
        }

        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            if (KhachHang == null || KhachHang.IsDisposed)
            {
                KhachHang = new frmKhachHang(); KhachHang.MdiParent = this; KhachHang.Show();
            }
            else
                KhachHang.Activate();
        }

        private void mnuDatVe_Click(object sender, EventArgs e)
        {
            if (DatVe == null || DatVe.IsDisposed)
            {
                DatVe = new frmDatVe(); DatVe.MdiParent = this; DatVe.Show();
            }
            else
                DatVe.Activate();
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            if (NhanVien == null || NhanVien.IsDisposed)
            {
                NhanVien = new frmNhanVien(); NhanVien.MdiParent = this; NhanVien.Show();
            }
            else
                NhanVien.Activate();
        }

        private void mnuThongKeDoanhThu_Click(object sender, EventArgs e)
        {
            if (TuyenDuLich == null || TuyenDuLich.IsDisposed)
            {
                TuyenDuLich = new frmTuyenDuLich(); TuyenDuLich.MdiParent = this; TuyenDuLich.Show();
            }
            else
                TuyenDuLich.Activate();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void mnuThongTinPhanMem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Phần mềm Quản lý Tour Du Lịch\nPhiên bản 1.0\n© 2026 Bui Thi Phuong Mai", "Thông tin");
        }

        private void mnuHuongDanSuDung_Click(object sender, EventArgs e)
        {
            
            string url = "https://dth235696buithiphuongmai.github.io/Project-Help-Web/Index.htm";
            Process.Start(new ProcessStartInfo("explorer.exe", url));
        }
    
    }
}
    


    

