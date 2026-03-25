using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTourDuLich.Data
{
    public class DoanhThu
    {
        public string ID { get; set; }
        public string ChuyenDiID { get; set; }
        public string TongDoanhThu { get; set; }
        public DateTime NgayThongKe { get; set; }
        public virtual ChuyenDi ChuyenDi { get; set; } = null!;
    }
}
