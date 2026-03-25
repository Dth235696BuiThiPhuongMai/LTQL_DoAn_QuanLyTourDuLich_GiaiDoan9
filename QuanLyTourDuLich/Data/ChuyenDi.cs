using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTourDuLich.Data
{
    public class ChuyenDi
    {
        public string ID { get; set; }
        public string TuyenDuLichID { get; set; }
        public DateTime GioKhoiHanh { get; set; }
        public bool TrangThai { get; set; } = true;

        public virtual TuyenDuLich TuyenDuLich { get; set; } = null!;
        public virtual ObservableCollectionListSource<DatVe> DatVe { get; } = new();
    }
}
