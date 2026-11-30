IF DB_ID(N'QuanLySinhVien') IS NULL CREATE DATABASE QuanLySinhVien;
GO
USE QuanLySinhVien;
GO
IF OBJECT_ID(N'dbo.Lop',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Lop(MaLop int IDENTITY(1,1) NOT NULL PRIMARY KEY,TenLop nvarchar(50) NOT NULL);
    CREATE TABLE dbo.SinhVien(
      MaSV int IDENTITY(1,1) NOT NULL PRIMARY KEY,HoTen nvarchar(100) NOT NULL,
      Khoa nvarchar(100) NOT NULL,MaLop int NOT NULL REFERENCES dbo.Lop(MaLop),
      GioiTinh bit NOT NULL,NgaySinh datetime NOT NULL,DiaChi nvarchar(255) NOT NULL
    );
    INSERT dbo.Lop(TenLop) VALUES(N'Công nghệ thông tin 1'),(N'Công nghệ thông tin 2');
    INSERT dbo.SinhVien(HoTen,Khoa,MaLop,GioiTinh,NgaySinh,DiaChi) VALUES
      (N'Nguyễn Minh An',N'Công nghệ thông tin',1,1,'2003-05-10',N'TP.HCM'),
      (N'Trần Ngọc Bình',N'Kinh tế',2,0,'2002-12-05',N'Đồng Nai');
END;
GO
