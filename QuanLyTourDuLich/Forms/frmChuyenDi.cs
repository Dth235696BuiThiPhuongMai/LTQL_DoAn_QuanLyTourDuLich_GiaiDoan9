using QuanLyTourDuLich.Data;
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
    public partial class frmChuyenDi : Form
    {
        QuanLyTourDbContext _context = new QuanLyTourDbContext();
        bool xuLyThem = false;
        string id;
        public frmChuyenDi()
        {
            InitializeComponent();

            this.Load += frmChuyenDi_Load;
            DSChuyenDi.CellClick += dataGridView1_CellClick;

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLuu.Click += btnLuu_Click;
            btnHuy.Click += btnHuy_Click;
            btnThoat.Click += btnThoat_Click;

            cmbTuyen.SelectedIndexChanged += cmbTuyen_SelectedIndexChanged;
        }
        
        private void frmChuyenDi_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);


            var dsTuyen = _context.TuyenDuLich
            .Where(x => x.TrangThai == true)
            .Select(x => new
            {
            x.ID,
            TenHienThi = x.ID + " - " + x.DiemDi + " → " + x.DiemDen
            })
            .ToList();

            cmbTuyen.DataSource = dsTuyen;
            cmbTuyen.DisplayMember = "TenHienThi";
            cmbTuyen.ValueMember = "ID";


            HienThiDuLieu();
        }

        private void HienThiDuLieu()
        {
            var ds = _context.ChuyenDi
            .Where(x => x.TrangThai == true)
            .OrderBy(x => x.ID) // <- sắp theo mã chuyến
            .Select(x => new
            {
                x.ID,
                IDTuyen = x.TuyenDuLichID,
                TenTuyen = x.TuyenDuLich.ID + " - " + x.TuyenDuLich.DiemDi + " → " + x.TuyenDuLich.DiemDen,
                x.GioKhoiHanh
            })
            .ToList();
            DSChuyenDi.AutoGenerateColumns = false;
            DSChuyenDi.DataSource = ds;
            ID.DataPropertyName = "ID";
            IDTuyen.DataPropertyName = "TenTuyen";
            TGKhoiHanh.DataPropertyName = "GioKhoiHanh";
     
            
        }

        
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;

            cmbTuyen.Enabled = giaTri;
            TgKH.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        
        private string AutoMa()
        {
            var list = _context.ChuyenDi
                .Select(x => x.ID)
                .Where(x => x.StartsWith("CD"))
                .ToList();

            if (!list.Any()) return "CD0001";

            int max = list.Select(x => int.Parse(x.Substring(2))).Max();
            return $"CD{max + 1:0000}";
        }

       
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = DSChuyenDi.Rows[e.RowIndex];

            txtMaChuyenDi.Text = row.Cells["ID"].Value?.ToString();
            cmbTuyen.SelectedValue = _context.ChuyenDi
            .Where(x => x.ID == txtMaChuyenDi.Text)
            .Select(x => x.TuyenDuLichID)
            .FirstOrDefault();
            TgKH.Value = Convert.ToDateTime(row.Cells["TGKhoiHanh"].Value);
        }

        private void cmbTuyen_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTuyen.SelectedValue == null) return;

            string maTuyen = cmbTuyen.SelectedValue.ToString();
            // 👉 có thể dùng để filter sau này
        }

        
        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;

            txtMaChuyenDi.Text = AutoMa();
            cmbTuyen.SelectedIndex = -1;
            TgKH.Value = DateTime.Now;

            BatTatChucNang(true);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (DSChuyenDi.CurrentRow == null) return;

            xuLyThem = false;
            id = DSChuyenDi.CurrentRow.Cells["ID"].Value.ToString();

            BatTatChucNang(true);
        }

        
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (DSChuyenDi.CurrentRow == null) return;

            if (MessageBox.Show("Xác nhận xóa?", "Xóa",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string id = DSChuyenDi.CurrentRow.Cells["ID"].Value.ToString();

                var cd = _context.ChuyenDi.Find(id);

                if (cd != null)
                {
                    cd.TrangThai = false;
                    _context.SaveChanges();
                }

                HienThiDuLieu();
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cmbTuyen.SelectedValue == null)
            {
                MessageBox.Show("Chọn tuyến!");
                return;
            }

            if (xuLyThem)
            {
                ChuyenDi cd = new ChuyenDi();

                cd.ID = txtMaChuyenDi.Text;
                cd.TuyenDuLichID = cmbTuyen.SelectedValue.ToString();
                cd.GioKhoiHanh = TgKH.Value;
                cd.TrangThai = true;

                _context.ChuyenDi.Add(cd);
            }
            else
            {
                var cd = _context.ChuyenDi.Find(id);

                if (cd != null)
                {
                    cd.TuyenDuLichID = cmbTuyen.SelectedValue.ToString();
                    cd.GioKhoiHanh = TgKH.Value;
                }
            }

            _context.SaveChanges();
            HienThiDuLieu();
            BatTatChucNang(false);
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            frmChuyenDi_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
