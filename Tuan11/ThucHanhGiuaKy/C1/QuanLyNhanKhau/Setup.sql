IF DB_ID(N'QLNK') IS NULL CREATE DATABASE QLNK;
GO
USE QLNK;
GO
IF OBJECT_ID(N'dbo.HoKhau',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HoKhau (
      MaHoKhau nvarchar(20) NOT NULL PRIMARY KEY,
      ChuHo nvarchar(20) NULL,
      DiaChi nvarchar(255) NOT NULL
    );
    CREATE TABLE dbo.NhanKhau (
      MaNK nvarchar(20) NOT NULL PRIMARY KEY,
      TenNK nvarchar(100) NOT NULL,
      NgaySinh datetime NOT NULL,
      GioiTinh bit NOT NULL,
      LoaiCuTru bit NOT NULL,
      CMND nvarchar(20) NOT NULL UNIQUE,
      MaHK nvarchar(20) NOT NULL REFERENCES dbo.HoKhau(MaHoKhau)
    );
    INSERT dbo.HoKhau(MaHoKhau,ChuHo,DiaChi) VALUES
      (N'HK01',NULL,N'111 Điện Biên Phủ, TP.HCM'),
      (N'HK02',NULL,N'12 Lê Lợi, TP.HCM');
    INSERT dbo.NhanKhau(MaNK,TenNK,NgaySinh,GioiTinh,LoaiCuTru,CMND,MaHK) VALUES
      (N'NK01',N'Nguyễn Văn A','1970-09-10',1,1,N'012345678',N'HK01'),
      (N'NK02',N'Trần Thị B','1982-05-21',0,1,N'123456789',N'HK02');
    UPDATE dbo.HoKhau SET ChuHo=N'NK01' WHERE MaHoKhau=N'HK01';
    UPDATE dbo.HoKhau SET ChuHo=N'NK02' WHERE MaHoKhau=N'HK02';
    ALTER TABLE dbo.HoKhau ADD CONSTRAINT FK_HoKhau_ChuHo
      FOREIGN KEY(ChuHo) REFERENCES dbo.NhanKhau(MaNK);
END;
GO
