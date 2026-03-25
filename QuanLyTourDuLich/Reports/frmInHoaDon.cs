using Microsoft.Reporting.WinForms;
using QuanLyTourDuLich.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace QuanLyTourDuLich.Reports
{
    public partial class frmInHoaDon : Form
    {
        QuanLyTourDbContext context = new QuanLyTourDbContext();
        QLTourDLDataset.HoaDonDataTable table = new QLTourDLDataset.HoaDonDataTable();

     
        string reportsFolder = Path.Combine(Application.StartupPath, "Reports");

        int id;

        public frmInHoaDon(int maHoaDon = 0)
        {
            InitializeComponent();
            id = maHoaDon;
        }

        private void frmInHoaDon_Load(object sender, EventArgs e)
        {
          
            string maVeTimKiem = "VE" + id.ToString("D4");

        
            var ve = context.DatVe
                .Include(r => r.KhachHang)  
                .Include(r => r.NhanVien)    
                .Include(r => r.ChuyenDi)
                    .ThenInclude(c => c.TuyenDuLich) 
                .SingleOrDefault(r => r.ID == maVeTimKiem);

            if (ve != null)
            {
                decimal tongTien = (decimal)ve.TongTien;
                decimal donGia = ve.SoLuongVe > 0 ? (decimal)(ve.TongTien / ve.SoLuongVe) : 0;

                // BƯỚC 4: Đổ dữ liệu vào DataTable của DataSet
                table.Clear();
                table.AddHoaDonRow(
                    id,                        
                    ve.ID,                           
                    ve.ChuyenDi.TuyenDuLich.TenTuyen,
                    ve.NhanVien?.HoVaTen ?? "",      
                    ve.KhachHang.HoTen,              
                    donGia,
                    ve.SoLuongVe,
                    tongTien
                );

                ReportDataSource rds = new ReportDataSource("DataSetHoaDon", (DataTable)table);
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(rds);

               
                string path = Path.Combine(reportsFolder, "rptInHoaDon.rdlc");
                if (File.Exists(path))
                {
                    reportViewer1.LocalReport.ReportPath = path;
                }

               
                string tienByChu = "Bằng chữ: " + ChuyenSoSangChu(tongTien);
                List<ReportParameter> param = new List<ReportParameter>
                {
                    new ReportParameter("Ten_NhanVien", ve.NhanVien?.HoVaTen ?? "Admin"),
                    new ReportParameter("DiaChi_NhanVien", ve.NhanVien?.DiaChi ?? "An Giang"),
                    new ReportParameter("MaSoThue_Cty", tienByChu),
                    new ReportParameter("TenKhachHang", ve.KhachHang.HoTen),
                    new ReportParameter("DiaChi_KhachHang", ve.KhachHang.DiaChi ?? "Không có địa chỉ"),
                    new ReportParameter("MaSoThue_KhachHang", ve.KhachHang.DienThoai)
                };

                reportViewer1.LocalReport.SetParameters(param);
                reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer1.ZoomMode = ZoomMode.Percent;
                reportViewer1.ZoomPercent = 100;
                reportViewer1.RefreshReport();
            }
            else
            {
                MessageBox.Show("Không tìm thấy dữ liệu vé: " + maVeTimKiem);
            }
        }

        public static string ChuyenSoSangChu(decimal total)
        {
            try
            {
                if (total == 0) return "Không đồng";
              
                return total.ToString("N0") + " đồng";
            }
            catch { return ""; }
        }
    }
}