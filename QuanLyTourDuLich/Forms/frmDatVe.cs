using QuanLyTourDuLich.Data;
using QuanLyTourDuLich.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyTourDuLich.Forms
{
    public partial class frmDatVe : Form
    {
        QuanLyTourDbContext _context = new QuanLyTourDbContext();
        bool xuLyThem = false;
        string id;
        public frmDatVe()
        {
            InitializeComponent();

            this.Load += frmDatVe_Load;
            DSDatVe.CellClick += DSDatVe_CellClick;

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLuu.Click += btnLuu_Click;
            btnHuy.Click += btnHuy_Click;
            btnThoat.Click += btnThoat_Click;

            cboMaCD.SelectedIndexChanged += cboMaCD_SelectedIndexChanged;
        }
        private void frmDatVe_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);


            cboMaCD.DataSource = _context.ChuyenDi
                .Where(x => x.TrangThai)
                .Select(x => new
                {
                    x.ID,
                    TenHienThi = x.ID + " - " + x.TuyenDuLich.DiemDi + " → " + x.TuyenDuLich.DiemDen
                })
                .ToList();
            cboMaCD.DisplayMember = "TenHienThi";
            cboMaCD.ValueMember = "ID";


            cboMaKH.DataSource = _context.KhachHang
            .Select(x => new
            {
                x.ID,
                HienThi = x.ID + " - " + x.HoTen // Gộp mã và tên
            }).ToList();
            cboMaKH.DisplayMember = "HienThi";
            cboMaKH.ValueMember = "ID";


            cboNhanVien.DataSource = _context.NhanVien.ToList();
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "ID";

            HienThiDuLieu();
        }

        private void HienThiDuLieu()
        {
            var ds = _context.DatVe
                .Select(x => new
                {
                    x.ID,
                    MaCD = x.ChuyenDi.ID + " - " + x.ChuyenDi.TuyenDuLich.DiemDi + " → " + x.ChuyenDi.TuyenDuLich.DiemDen,
                    MaKH = x.KhachHang.HoTen,
                    SoLuong = x.SoLuongVe,
                    DonGia = x.DonGia,
                    TongThanhToan = x.TongTien,
                    NgayDat = x.NgayDat,
                    TrangThai = x.TongTien > 0 ? "Đã Thanh Toán" : "Chưa Thanh Toán"
                }).ToList();

            DSDatVe.AutoGenerateColumns = false;
            DSDatVe.DataSource = ds;

            MaVe.DataPropertyName = "ID";
            MaCD.DataPropertyName = "MaCD";
            MaKH.DataPropertyName = "MaKH";
            NgayDat.DataPropertyName = "NgayDat";
            GiaVe.DataPropertyName = "DonGia";
            SoLuong.DataPropertyName = "SoLuong";
            TongThanhToan.DataPropertyName = "TongThanhToan";
            TrangThai.DataPropertyName = "TrangThai";
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;

            cboMaCD.Enabled = giaTri;
            cboMaKH.Enabled = giaTri;
            cboNhanVien.Enabled = giaTri;
            soLuongVe.Enabled = giaTri;
            txtGiaVe.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private string AutoMa()
        {
            var list = _context.DatVe.Select(x => x.ID).Where(x => x.StartsWith("VE")).ToList();
            if (!list.Any()) return "VE0001";

            int max = list.Select(x => int.Parse(x.Substring(2))).Max();
            return $"VE{max + 1:0000}";
        }

        private void DSDatVe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = DSDatVe.Rows[e.RowIndex];
            txtmaVe.Text = row.Cells["MaVe"].Value?.ToString();
            cboMaCD.SelectedValue = _context.DatVe.Where(x => x.ID == txtmaVe.Text).Select(x => x.ChuyenDiID).FirstOrDefault();
            cboMaKH.SelectedValue = _context.DatVe.Where(x => x.ID == txtmaVe.Text).Select(x => x.KhachHangID).FirstOrDefault();
            cboNhanVien.SelectedValue = _context.DatVe.Where(x => x.ID == txtmaVe.Text).Select(x => x.NhanVienID).FirstOrDefault();
            soLuongVe.Value = Convert.ToInt32(row.Cells["SoLuong"].Value);
            txtGiaVe.Text = row.Cells["GiaVe"].Value?.ToString();
        }

        private void cboMaCD_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Giá vé mặc định khi chọn chuyến đi (tuỳ bạn muốn set)
            if (cboMaCD.SelectedValue != null)
            {
                txtGiaVe.Text = "1000000"; // ví dụ 1 triệu
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;

            txtmaVe.Text = AutoMa();
            cboMaCD.SelectedIndex = -1;
            cboMaKH.SelectedIndex = -1;
            cboNhanVien.SelectedIndex = -1;
            soLuongVe.Value = 1;
            txtGiaVe.Text = "";

            BatTatChucNang(true);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (DSDatVe.CurrentRow == null) return;

            xuLyThem = false;
            id = DSDatVe.CurrentRow.Cells["MaVe"].Value.ToString();

            BatTatChucNang(true);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (DSDatVe.CurrentRow == null) return;

            if (MessageBox.Show("Xác nhận xóa?", "Xóa", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string id = DSDatVe.CurrentRow.Cells["MaVe"].Value.ToString();
                var dv = _context.DatVe.Find(id);
                if (dv != null)
                {
                    _context.DatVe.Remove(dv);
                    _context.SaveChanges();
                }
                HienThiDuLieu();
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboMaCD.SelectedValue == null || cboMaKH.SelectedValue == null || string.IsNullOrEmpty(txtGiaVe.Text))
            {
                MessageBox.Show("Chọn đầy đủ thông tin!");
                return;
            }

            decimal donGia;
            if (!decimal.TryParse(txtGiaVe.Text, out donGia))
            {
                MessageBox.Show("Giá vé không hợp lệ!");
                return;
            }

            int soLuong = (int)soLuongVe.Value;
            if (!decimal.TryParse(txtGiaVe.Text, out donGia))
            {
                MessageBox.Show("Giá vé không hợp lệ!");
                return;
            }



            if (xuLyThem)
            {
                DatVe dv = new DatVe
                {
                    ID = txtmaVe.Text,
                    ChuyenDiID = cboMaCD.SelectedValue.ToString(),
                    KhachHangID = cboMaKH.SelectedValue.ToString(),
                    NhanVienID = cboNhanVien.SelectedValue.ToString(),
                    SoLuongVe = soLuong,
                    DonGia = donGia,
                    TongTien = donGia * soLuong,
                    NgayDat = DateTime.Now
                };
                _context.DatVe.Add(dv);
            }
            else
            {
                var dv = _context.DatVe.Find(id);
                if (dv != null)
                {
                    dv.ChuyenDiID = cboMaCD.SelectedValue.ToString();
                    dv.KhachHangID = cboMaKH.SelectedValue.ToString();
                    dv.NhanVienID = cboNhanVien.SelectedValue.ToString();
                    dv.SoLuongVe = soLuong;
                    dv.DonGia = donGia;
                    dv.TongTien = donGia * soLuong;
                }
            }

            _context.SaveChanges();
            HienThiDuLieu();
            BatTatChucNang(false);
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            frmDatVe_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lbMaKhachHang_Click(object sender, EventArgs e)
        {

        }

        private void cboMaCD_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            if (DSDatVe.CurrentRow == null) return;

            string maVeString = DSDatVe.CurrentRow.Cells["MaVe"].Value.ToString();

            int maSo = int.Parse(maVeString.Substring(2));

            frmInHoaDon f = new frmInHoaDon(maSo);
            f.ShowDialog();

        }
    }
}
