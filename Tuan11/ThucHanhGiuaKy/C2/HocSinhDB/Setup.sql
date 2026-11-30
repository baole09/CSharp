IF DB_ID(N'HocSinhDB') IS NULL CREATE DATABASE HocSinhDB;
GO
USE HocSinhDB;
GO
IF OBJECT_ID(N'dbo.LopHoc',N'U') IS NULL
BEGIN
  CREATE TABLE dbo.LopHoc(MaLop char(10) NOT NULL PRIMARY KEY,TenLop nvarchar(50) NOT NULL);
  CREATE TABLE dbo.HocSinh(
    MaHS char(10) NOT NULL PRIMARY KEY,HoLot nvarchar(100) NOT NULL,
    TenHS nvarchar(50) NOT NULL,GioiTinh bit NOT NULL,NamSinh int NOT NULL,
    MaLop char(10) NOT NULL REFERENCES dbo.LopHoc(MaLop),
    CONSTRAINT CK_HocSinh_NamSinh CHECK(NamSinh BETWEEN 1900 AND 2100)
  );
  INSERT dbo.LopHoc(MaLop,TenLop) VALUES ('10A1',N'Lớp 10A1'),('10A2',N'Lớp 10A2');
  INSERT dbo.HocSinh(MaHS,HoLot,TenHS,GioiTinh,NamSinh,MaLop) VALUES
    ('HS01',N'Nguyễn Văn',N'An',1,2008,'10A1'),
    ('HS02',N'Trần Thị',N'Bình',0,2009,'10A2');
END;
GO
