using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace QuanLyTourDuLich.Data
{
    public class QuanLyTourDbContext : DbContext
    {
        public DbSet<TuyenDuLich> TuyenDuLich { get; set; }
        public DbSet<ChuyenDi> ChuyenDi { get; set; }
        public DbSet<NhanVien> NhanVien { get; set; }
        public DbSet<KhachHang> KhachHang { get; set; }
        public DbSet<DatVe> DatVe { get; set; }
        public DbSet<DoanhThu> DoanhThu { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConfigurationManager.ConnectionStrings["QuanLyTourDuLichConnection"].ConnectionString);
        }
    }
}
