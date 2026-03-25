using QuanLyTourDuLich.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyTourDuLich.Forms
{
    public partial class frmKhachHang : Form
    {
        QuanLyTourDbContext _context = new QuanLyTourDbContext();
        bool xuLyThem = false;
        string idKH;

        public frmKhachHang()
        {
            InitializeComponent();

            this.Load += frmKhachHang_Load;
            DSChuyenDi.CellClick += DSChuyenDi_CellClick;

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLuu.Click += btnLuu_Click;
            btnHuy.Click += btnHuy_Click;
            btnThoat.Click += btnThoat_Click;
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            HienThiDuLieu();
        }

        private void HienThiDuLieu()
        {
            var ds = _context.KhachHang.ToList();


            DSChuyenDi.AutoGenerateColumns = false;
            DSChuyenDi.DataSource = ds.Select(x => new
            {
                x.ID,
                x.HoTen,
                x.NgaySinh,
                GioiTinh = x.GioiTinh == "N" ? "Nữ" : x.GioiTinh, 
                x.DienThoai,
                x.DiaChi
            }).ToList();

     
            MakH.DataPropertyName = "ID";
            TenKH.DataPropertyName = "HoTen";
            NgaySinh.DataPropertyName = "NgaySinh";
            GioiTinh.DataPropertyName = "GioiTinh";
            SoDienThoai.DataPropertyName = "DienThoai";
            DiaChi.DataPropertyName = "DiaChi";

            DSChuyenDi.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            DSChuyenDi.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;

            txtMaKH.Enabled = false;
            txtDiaChi.Enabled = giaTri;
            txtSoDienThoai.Enabled = giaTri;
            ngSinh.Enabled = giaTri;
            gioiTinhNam.Enabled = giaTri;
            gioiTinhNu.Enabled = giaTri;
            txtHoTen.Enabled = giaTri;
            txtHoTen.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private string AutoMaKH()
        {
            var list = _context.KhachHang
                .Select(x => x.ID)
                .Where(x => x.StartsWith("KH"))
                .ToList();

            if (!list.Any()) return "KH0001";

            int max = list.Select(x => int.Parse(x.Substring(2))).Max();
            return $"KH{max + 1:0000}";
        }

        private void DSChuyenDi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = DSChuyenDi.Rows[e.RowIndex];
            idKH = row.Cells["MakH"].Value.ToString();

            txtMaKH.Text = row.Cells["MakH"].Value.ToString();
            txtHoTen.Text = row.Cells["TenKH"].Value.ToString();
            ngSinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
            txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
            txtSoDienThoai.Text = row.Cells["SoDienThoai"].Value.ToString();

            string gt = row.Cells["GioiTinh"].Value?.ToString();
            gioiTinhNam.Checked = gt == "Nam";
            gioiTinhNu.Checked = gt == "Nữ";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            txtMaKH.Text = AutoMaKH();
            txtHoTen.Text = "";
            txtDiaChi.Text = "";
            txtSoDienThoai.Text = "";
            ngSinh.Value = DateTime.Now;
            gioiTinhNam.Checked = false;
            gioiTinhNu.Checked = false;

            BatTatChucNang(true);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (DSChuyenDi.CurrentRow == null) return;
            xuLyThem = false;
            idKH = DSChuyenDi.CurrentRow.Cells["MakH"].Value.ToString();
            BatTatChucNang(true);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (DSChuyenDi.CurrentRow == null) return;

            if (MessageBox.Show("Xác nhận xóa?", "Xóa", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var kh = _context.KhachHang.Find(DSChuyenDi.CurrentRow.Cells["MakH"].Value.ToString());
                if (kh != null)
                {
                    _context.KhachHang.Remove(kh);
                    _context.SaveChanges();
                }
                HienThiDuLieu();
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Nhập tên khách hàng!");
                return;
            }

            string soDT = txtSoDienThoai.Text.Trim();

            // Kiểm tra số điện thoại đã tồn tại (tránh trùng lặp)
            bool daTonTai = _context.KhachHang
                .Any(x => x.DienThoai == soDT && x.ID != txtMaKH.Text);

            if (daTonTai)
            {
                MessageBox.Show("Số điện thoại này đã tồn tại. Vui lòng nhập số khác!");
                return;
            }

            if (xuLyThem) // Thêm mới
            {
                KhachHang kh = new KhachHang()
                {
                    ID = txtMaKH.Text,
                    HoTen = txtHoTen.Text,
                    DiaChi = txtDiaChi.Text,
                    DienThoai = soDT,
                    NgaySinh = ngSinh.Value,
                    GioiTinh = gioiTinhNam.Checked ? "Nam" : gioiTinhNu.Checked ? "Nữ" : null
                };
                _context.KhachHang.Add(kh);
            }
            else 
            {
                var kh = _context.KhachHang.Find(idKH);
                if (kh != null)
                {
                    kh.HoTen = txtHoTen.Text;
                    kh.DiaChi = txtDiaChi.Text;
                    kh.DienThoai = soDT;
                    kh.NgaySinh = ngSinh.Value;
                    kh.GioiTinh = gioiTinhNam.Checked ? "Nam" : gioiTinhNu.Checked ? "Nữ" : null;
                }
            }

            _context.SaveChanges();
            HienThiDuLieu();
            BatTatChucNang(false);
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            frmKhachHang_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtMaKH_TextChanged(object sender, EventArgs e)
        {

        }
    }
}