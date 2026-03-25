using DocumentFormat.OpenXml.InkML;
using Microsoft.Reporting.WinForms;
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

namespace QuanLyTourDuLich.Reports
{
    public partial class frmThongKeDoanhThu : Form
    {
        QuanLyTourDbContext context = new QuanLyTourDbContext();
        QLTourDLDataset.ThongKeDoanhThuDataTable table = new QLTourDLDataset.ThongKeDoanhThuDataTable();

        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net5.0-windows", "Reports");
        public frmThongKeDoanhThu()
        {
            InitializeComponent();
        }

        private void frmThongKeDoanhThu_Load(object sender, EventArgs e)
        {

            var danhSach = context.DatVe.Select(r => new
            {
                TenChuyenDi = r.ChuyenDi.TuyenDuLich.TenTuyen,
                TenKhachHang = r.KhachHang.HoTen,
                TenNhanVien = r.NhanVien.HoVaTen,
                NgayLap = r.NgayDat,
                DonGia = r.TongTien / r.SoLuongVe,
                SoLuong = r.SoLuongVe,
                ThanhTien = r.TongTien
            }).ToList();


            table.Clear();
            int stt = 1;

            foreach (var row in danhSach)
            {
                table.AddThongKeDoanhThuRow(
                    stt++,
                    row.TenChuyenDi,
                    row.TenNhanVien,
                    row.TenKhachHang,
                    row.NgayLap,
                    (decimal)row.DonGia,
                    row.SoLuong,
                    (decimal)row.ThanhTien
                );
            }


            ReportDataSource rds = new ReportDataSource();
            rds.Name = "ThongKeDoanhThu";
            rds.Value = table;

            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(rds);

            reportViewer.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeDoanhThu.rdlc");

            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;

            reportViewer.RefreshReport();
        }

        private void btnLocKQ_Click(object sender, EventArgs e)
        {
            var danhSachLoc = context.DatVe
        .Where(r => r.NgayDat >= dtpTuNgay.Value.Date && r.NgayDat <= dtpDenNgay.Value.Date)
        .Select(r => new
        {
            TenChuyenDi = r.ChuyenDi.TuyenDuLich.TenTuyen,
            TenKhachHang = r.KhachHang.HoTen,
            TenNhanVien = r.NhanVien.HoVaTen,
            NgayLap = r.NgayDat,
            DonGia = r.TongTien / r.SoLuongVe,
            SoLuong = r.SoLuongVe,
            ThanhTien = r.TongTien
        }).ToList();

            table.Clear();
            int stt = 1;
            foreach (var row in danhSachLoc)
            {
                table.AddThongKeDoanhThuRow(
                    stt++,
                    row.TenChuyenDi,
                    row.TenNhanVien,
                    row.TenKhachHang,
                    row.NgayLap,
                    (decimal)row.DonGia,
                    row.SoLuong,
                    (decimal)row.ThanhTien
                );
            }

            ReportDataSource rds = new ReportDataSource("ThongKeDoanhThu", (DataTable)table);
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(rds);


            ReportParameter rp = new ReportParameter("MoTaKetQuaHienThi",
                $"Từ ngày {dtpTuNgay.Value:dd/MM/yyyy} đến ngày {dtpDenNgay.Value:dd/MM/yyyy}");

            reportViewer.RefreshReport();
        }

        private void btnHienThiKetQua_Click(object sender, EventArgs e)
        {
            frmThongKeDoanhThu_Load(sender, e);
        }
    }
}
