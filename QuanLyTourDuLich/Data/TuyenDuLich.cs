using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTourDuLich.Data
{
    public class TuyenDuLich
    {
        public string ID { get; set; }

        [NotMapped]
        public string TenTuyen => DiemDi + " - " + DiemDen;
        public string DiemDi { get; set; }
        public string DiemDen { get; set; }
        public bool TrangThai { get; set; } = true;
        public virtual ObservableCollectionListSource<ChuyenDi> ChuyenDi { get; } = new();
    }
}
