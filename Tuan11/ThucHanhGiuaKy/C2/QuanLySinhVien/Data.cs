using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Linq;
using System.Data.Linq.Mapping;
using System.Data.SqlClient;
using System.Linq;
namespace C2.QuanLySinhVien
{
    internal sealed class LopInfo { public int MaLop { get; set; } public string TenLop { get; set; } }
    internal sealed class SinhVienInfo
    { public int MaSV { get; set; } public string HoTen { get; set; } public string Khoa { get; set; } public int MaLop { get; set; }
      public string TenLop { get; set; } public bool GioiTinh { get; set; } public DateTime NgaySinh { get; set; } public string DiaChi { get; set; }
      public string GioiTinhText => GioiTinh?"Nam":"Nữ"; }
    internal interface ISinhVienStore
    { List<LopInfo> GetClasses(); List<SinhVienInfo> GetStudents(); int Add(SinhVienInfo s); bool Update(SinhVienInfo s); bool Delete(int id); }
    internal sealed class AdoStore : ISinhVienStore
    {
        private readonly string cs=ConfigurationManager.ConnectionStrings["QuanLySinhVien"].ConnectionString;
        public List<LopInfo> GetClasses()
        {
            var result=new List<LopInfo>();
            using(var con=new SqlConnection(cs))using(var cmd=new SqlCommand("SELECT MaLop,TenLop FROM dbo.Lop ORDER BY MaLop",con))
            {con.Open();using(var r=cmd.ExecuteReader())while(r.Read())result.Add(new LopInfo{MaLop=r.GetInt32(0),TenLop=r.GetString(1)});}
            return result;
        }
        public List<SinhVienInfo> GetStudents()
        {
            var result=new List<SinhVienInfo>();
            using(var con=new SqlConnection(cs))using(var cmd=new SqlCommand("SELECT s.MaSV,s.HoTen,s.Khoa,s.MaLop,l.TenLop,s.GioiTinh,s.NgaySinh,s.DiaChi FROM dbo.SinhVien s JOIN dbo.Lop l ON s.MaLop=l.MaLop ORDER BY s.MaSV",con))
            {con.Open();using(var r=cmd.ExecuteReader())while(r.Read())result.Add(new SinhVienInfo{MaSV=r.GetInt32(0),HoTen=r.GetString(1),Khoa=r.GetString(2),MaLop=r.GetInt32(3),TenLop=r.GetString(4),GioiTinh=r.GetBoolean(5),NgaySinh=r.GetDateTime(6),DiaChi=r.GetString(7)});}
            return result;
        }
        private static void Values(SqlCommand cmd,SinhVienInfo s)
        {cmd.Parameters.Add("@ho",SqlDbType.NVarChar,100).Value=s.HoTen;cmd.Parameters.Add("@khoa",SqlDbType.NVarChar,100).Value=s.Khoa;
         cmd.Parameters.Add("@lop",SqlDbType.Int).Value=s.MaLop;cmd.Parameters.Add("@nam",SqlDbType.Bit).Value=s.GioiTinh;
         cmd.Parameters.Add("@ngay",SqlDbType.DateTime).Value=s.NgaySinh;cmd.Parameters.Add("@diachi",SqlDbType.NVarChar,255).Value=s.DiaChi;}
        public int Add(SinhVienInfo s)
        {
            using(var con=new SqlConnection(cs))using(var cmd=new SqlCommand("INSERT dbo.SinhVien(HoTen,Khoa,MaLop,GioiTinh,NgaySinh,DiaChi) OUTPUT INSERTED.MaSV VALUES(@ho,@khoa,@lop,@nam,@ngay,@diachi)",con))
            {Values(cmd,s);con.Open();return Convert.ToInt32(cmd.ExecuteScalar());}
        }
        public bool Update(SinhVienInfo s)
        {
            using(var con=new SqlConnection(cs))using(var cmd=new SqlCommand("UPDATE dbo.SinhVien SET HoTen=@ho,Khoa=@khoa,MaLop=@lop,GioiTinh=@nam,NgaySinh=@ngay,DiaChi=@diachi WHERE MaSV=@id",con))
            {Values(cmd,s);cmd.Parameters.Add("@id",SqlDbType.Int).Value=s.MaSV;con.Open();return cmd.ExecuteNonQuery()>0;}
        }
        public bool Delete(int id)
        {
            using(var con=new SqlConnection(cs))using(var cmd=new SqlCommand("DELETE FROM dbo.SinhVien WHERE MaSV=@id",con))
            {cmd.Parameters.Add("@id",SqlDbType.Int).Value=id;con.Open();return cmd.ExecuteNonQuery()>0;}
        }
    }
    [Table(Name="dbo.Lop")]
    internal sealed class LopEntity
    { [Column(IsPrimaryKey=true,IsDbGenerated=true,DbType="Int NOT NULL",AutoSync=AutoSync.OnInsert)] public int MaLop { get; set; }
      [Column(DbType="NVarChar(50) NOT NULL")]public string TenLop { get; set; } }
    [Table(Name="dbo.SinhVien")]
    internal sealed class SinhVienEntity
    { [Column(IsPrimaryKey=true,IsDbGenerated=true,DbType="Int NOT NULL",AutoSync=AutoSync.OnInsert)]public int MaSV { get; set; }
      [Column(DbType="NVarChar(100) NOT NULL")]public string HoTen { get; set; }
      [Column(DbType="NVarChar(100) NOT NULL")]public string Khoa { get; set; }
      [Column(DbType="Int NOT NULL")]public int MaLop { get; set; }
      [Column(DbType="Bit NOT NULL")]public bool GioiTinh { get; set; }
      [Column(DbType="DateTime NOT NULL")]public DateTime NgaySinh { get; set; }
      [Column(DbType="NVarChar(255) NOT NULL")]public string DiaChi { get; set; } }
    internal sealed class LinqStore : ISinhVienStore
    {
        private readonly string cs=ConfigurationManager.ConnectionStrings["QuanLySinhVien"].ConnectionString;
        public List<LopInfo> GetClasses()
        {using(var db=new DataContext(cs))return db.GetTable<LopEntity>().OrderBy(x=>x.MaLop).Select(x=>new LopInfo{MaLop=x.MaLop,TenLop=x.TenLop}).ToList();}
        public List<SinhVienInfo> GetStudents()
        {
            using(var db=new DataContext(cs))
                return (from s in db.GetTable<SinhVienEntity>() join l in db.GetTable<LopEntity>() on s.MaLop equals l.MaLop orderby s.MaSV
                    select new SinhVienInfo{MaSV=s.MaSV,HoTen=s.HoTen,Khoa=s.Khoa,MaLop=s.MaLop,TenLop=l.TenLop,GioiTinh=s.GioiTinh,NgaySinh=s.NgaySinh,DiaChi=s.DiaChi}).ToList();
        }
        public int Add(SinhVienInfo s)
        {
            using(var db=new DataContext(cs))
            {var entity=new SinhVienEntity{HoTen=s.HoTen,Khoa=s.Khoa,MaLop=s.MaLop,GioiTinh=s.GioiTinh,NgaySinh=s.NgaySinh,DiaChi=s.DiaChi};
             db.GetTable<SinhVienEntity>().InsertOnSubmit(entity);db.SubmitChanges();return entity.MaSV;}
        }
        public bool Update(SinhVienInfo s)
        {
            using(var db=new DataContext(cs))
            {var entity=db.GetTable<SinhVienEntity>().FirstOrDefault(x=>x.MaSV==s.MaSV);if(entity==null)return false;
             entity.HoTen=s.HoTen;entity.Khoa=s.Khoa;entity.MaLop=s.MaLop;entity.GioiTinh=s.GioiTinh;entity.NgaySinh=s.NgaySinh;entity.DiaChi=s.DiaChi;
             db.SubmitChanges();return true;}
        }
        public bool Delete(int id)
        {
            using(var db=new DataContext(cs))
            {var table=db.GetTable<SinhVienEntity>();var entity=table.FirstOrDefault(x=>x.MaSV==id);if(entity==null)return false;
             table.DeleteOnSubmit(entity);db.SubmitChanges();return true;}
        }
    }
}
