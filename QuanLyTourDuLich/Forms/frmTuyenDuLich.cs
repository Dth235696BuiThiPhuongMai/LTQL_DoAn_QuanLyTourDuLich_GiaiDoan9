using Microsoft.EntityFrameworkCore;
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
    public partial class frmTuyenDuLich : Form
    {
        QuanLyTourDbContext _context = new QuanLyTourDbContext();
        bool xuLyThem = false;
        string id;
        private List<string> mien_nam = new List<string>()
                {
                    "Tiền Giang-Bến Tre- An Giang-Cần Thơ",
                    "Vũng Tàu",
                    "Phú Quốc",
                    "Tây Ninh"
                };

        private List<string> mien_bac = new List<string>()
                {
                    "Tràng An-Tam Cốc-Bái Đính-Hoa Lư",
                    "Mộc Châu-Điện Biên-Sapa",
                    "Hà Giang-Cao Bằng",
                    "Ninh Bình-Hạ Long-Sapa",
                    "Vịnh Hạ Long-Hạ Long Park-Bãi Cháy-Yên Tử"
                };

        private List<string> mien_trung = new List<string>()
                {
                    "Quy Nhơn-Phú Yên",
                    "Pleiku-Kontum- Măng Đen",
                    "Hội An-Bà Nà Hills-Núi Thần Tài",
                    "Phan Thiết-Mũi Né",
                    "Quảng Bình-Suối Moọc- Động Thiên Đường"
                };
        public frmTuyenDuLich()
        {
            InitializeComponent();

            this.Load += frmTuyenDuLich_Load;
            dataGridView1.CellClick += dataGridView1_CellClick;
            cmb_ddDi.SelectedIndexChanged += cmb_ddDi_SelectedIndexChanged;
            btnThem.Click += btnThem_Click;
            btnXoa.Click += btnXoa_Click;
            btnSua.Click += btnSua_Click;
            btnLuu.Click += btnLuu_Click;
            btnHuy.Click += btnHuy_Click;
            btnThoat.Click += btnThoat_Click;
        }
        private void frmTuyenDuLich_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            List<TuyenDuLich> ds = _context.TuyenDuLich
                .Where(x => x.TrangThai == true)
                .ToList();

            BindingSource bs = new BindingSource();
            bs.DataSource = ds;

            txtMaTuyen.DataBindings.Clear();
            cmb_ddDi.DataBindings.Clear();
            cmb_ddDen.DataBindings.Clear();

            txtMaTuyen.DataBindings.Add("Text", bs, "ID", false, DataSourceUpdateMode.Never);
            cmb_ddDi.DataBindings.Add("Text", bs, "DiemDi", false, DataSourceUpdateMode.Never);
            cmb_ddDen.DataBindings.Add("Text", bs, "DiemDen", false, DataSourceUpdateMode.Never);

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = bs;

            // load điểm đi
            cmb_ddDi.Items.Clear();
            cmb_ddDi.Items.Add("Hồ Chí Minh");
            cmb_ddDi.Items.Add("Hà Nội");
            cmb_ddDi.Items.Add("Đà Nẵng");
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuy.Enabled = giaTri;

            cmb_ddDi.Enabled = giaTri;
            cmb_ddDen.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void HienThiDuLieu()
        {
            dataGridView1.DataSource = _context.TuyenDuLich .Where(x => x.TrangThai == true) .ToList();
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                dataGridView1.AutoGenerateColumns = false;

                txtMaTuyen.Text = row.Cells["ID"].Value?.ToString();
                cmb_ddDi.Text = row.Cells["dataDDi"].Value?.ToString();
                cmb_ddDen.Text = row.Cells["dataDDen"].Value?.ToString();
                
            }
        }
        private string AutoMaTuyen()
        {
            var list = _context.TuyenDuLich
                .Select(x => x.ID)
                .Where(x => x.StartsWith("TD"))
                .ToList();

            if (!list.Any())
                return "TD0001";

            int max = list
                .Select(x => int.Parse(x.Substring(2)))
                .Max();

            return $"TD{max + 1:0000}";
        }
        private void cmb_ddDi_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmb_ddDen.Items.Clear();
            cmb_ddDen.SelectedIndex = -1;

            if (cmb_ddDi.Text == "Hồ Chí Minh")
                cmb_ddDen.Items.AddRange(mien_nam.ToArray());

            else if (cmb_ddDi.Text == "Hà Nội")
                cmb_ddDen.Items.AddRange(mien_bac.ToArray());

            else if (cmb_ddDi.Text == "Đà Nẵng")
                cmb_ddDen.Items.AddRange(mien_trung.ToArray());
        }
        private void btnThem_Click(object sender, EventArgs e)
        {

            xuLyThem = true;

            txtMaTuyen.Text = AutoMaTuyen();
            cmb_ddDi.SelectedIndex = -1;
            cmb_ddDen.SelectedIndex = -1;

            BatTatChucNang(true);
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            xuLyThem = false;

            id = dataGridView1.CurrentRow.Cells["ID"].Value.ToString();

            BatTatChucNang(true);
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            if (MessageBox.Show("Xác nhận xóa tuyến du lịch?", "Xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string id = dataGridView1.CurrentRow.Cells["ID"].Value.ToString();

                var t = _context.TuyenDuLich.Find(id);

                if (t != null)
                {
                    t.TrangThai = false; 
                    _context.TuyenDuLich.Update(t);
                    _context.SaveChanges();
                }

                frmTuyenDuLich_Load(sender, e);
            }
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmb_ddDi.Text) ||string.IsNullOrWhiteSpace(cmb_ddDen.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (xuLyThem)
            {
                TuyenDuLich t = new TuyenDuLich();

                t.ID = txtMaTuyen.Text;
                t.DiemDi = cmb_ddDi.Text;
                t.DiemDen = cmb_ddDen.Text;
                t.TrangThai = true;

                _context.TuyenDuLich.Add(t);
            }
            else
            {
                TuyenDuLich t = _context.TuyenDuLich.Find(id);

                if (t != null)
                {
                    t.DiemDi = cmb_ddDi.Text;
                    t.DiemDen = cmb_ddDen.Text;
                    

                    _context.TuyenDuLich.Update(t);
                }
            }

            _context.SaveChanges();
            frmTuyenDuLich_Load(sender, e);

        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            frmTuyenDuLich_Load(sender, e);

        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
