using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema; // Thêm dòng này
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTourDuLich.Data
{
    public class DatVe
    {
        public string ID { get; set; }

        public string ChuyenDiID { get; set; }
        public string KhachHangID { get; set; }
        public string NhanVienID { get; set; }
        public int SoLuongVe { get; set; }

        [Column(TypeName = "decimal(18,2)")] 
        public decimal TongTien { get; set; }

        [Column(TypeName = "decimal(18,2)")] 
        public decimal DonGia { get; set; }

        public DateTime NgayDat { get; set; }

        public virtual ChuyenDi ChuyenDi { get; set; } = null!;
        public virtual KhachHang KhachHang { get; set; } = null!;
        public virtual NhanVien NhanVien { get; set; } = null!;
    }
}