using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Linq;
using System.Data.Linq.Mapping;
using System.Data.SqlClient;
using System.Linq;
namespace C2.HocSinhDB
{
    internal sealed class LopInfo { public string MaLop { get; set; } public string TenLop { get; set; } }
    internal sealed class HocSinhInfo { public string MaHS { get; set; } public string HoLot { get; set; } public string TenHS { get; set; } public bool GioiTinh { get; set; } public int NamSinh { get; set; } public string TenLop { get; set; } }
    internal interface IHocSinhStore
    { List<LopInfo> LopHoc(); List<HocSinhInfo> HocSinh(string maLop); }
    internal sealed class AdoStore : IHocSinhStore
    {
        private readonly string cs=ConfigurationManager.ConnectionStrings["HocSinhDB"].ConnectionString;
        public List<LopInfo> LopHoc()
        {
            var list=new List<LopInfo>();
            using(var conn=new SqlConnection(cs))using(var cmd=new SqlCommand("SELECT MaLop,TenLop FROM dbo.LopHoc ORDER BY MaLop",conn))
            {conn.Open();using(var reader=cmd.ExecuteReader())while(reader.Read())list.Add(new LopInfo{MaLop=reader.GetString(0).Trim(),TenLop=reader.GetString(1)});}
            return list;
        }
        public List<HocSinhInfo> HocSinh(string maLop)
        {
            var list=new List<HocSinhInfo>();
            using(var conn=new SqlConnection(cs))using(var cmd=new SqlCommand("SELECT h.MaHS,h.HoLot,h.TenHS,h.GioiTinh,h.NamSinh,l.TenLop FROM dbo.HocSinh h JOIN dbo.LopHoc l ON h.MaLop=l.MaLop WHERE h.MaLop=@ma ORDER BY h.MaHS",conn))
            {cmd.Parameters.Add("@ma",SqlDbType.Char,10).Value=maLop;conn.Open();using(var r=cmd.ExecuteReader())while(r.Read())list.Add(new HocSinhInfo{MaHS=r.GetString(0).Trim(),HoLot=r.GetString(1),TenHS=r.GetString(2),GioiTinh=r.GetBoolean(3),NamSinh=r.GetInt32(4),TenLop=r.GetString(5)});}
            return list;
        }
    }
    [Table(Name="dbo.LopHoc")]
    internal sealed class LopEntity
    { [Column(IsPrimaryKey=true,DbType="Char(10) NOT NULL")] public string MaLop { get; set; }
      [Column(DbType="NVarChar(50) NOT NULL")] public string TenLop { get; set; } }
    [Table(Name="dbo.HocSinh")]
    internal sealed class HocSinhEntity
    { [Column(IsPrimaryKey=true,DbType="Char(10) NOT NULL")] public string MaHS { get; set; }
      [Column(DbType="NVarChar(100) NOT NULL")] public string HoLot { get; set; }
      [Column(DbType="NVarChar(50) NOT NULL")] public string TenHS { get; set; }
      [Column(DbType="Bit NOT NULL")] public bool GioiTinh { get; set; }
      [Column(DbType="Int NOT NULL")] public int NamSinh { get; set; }
      [Column(DbType="Char(10) NOT NULL")] public string MaLop { get; set; } }
    internal sealed class LinqStore : IHocSinhStore
    {
        private readonly string cs=ConfigurationManager.ConnectionStrings["HocSinhDB"].ConnectionString;
        public List<LopInfo> LopHoc()
        {
            using(var db=new DataContext(cs))return db.GetTable<LopEntity>().OrderBy(x=>x.MaLop)
                .Select(x=>new LopInfo{MaLop=x.MaLop,TenLop=x.TenLop}).ToList();
        }
        public List<HocSinhInfo> HocSinh(string maLop)
        {
            using(var db=new DataContext(cs))
            {
                var query=from h in db.GetTable<HocSinhEntity>() join l in db.GetTable<LopEntity>() on h.MaLop equals l.MaLop
                          where h.MaLop==maLop orderby h.MaHS
                          select new HocSinhInfo{MaHS=h.MaHS,HoLot=h.HoLot,TenHS=h.TenHS,GioiTinh=h.GioiTinh,NamSinh=h.NamSinh,TenLop=l.TenLop};
                return query.ToList();
            }
        }
    }
}
