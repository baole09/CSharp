-- Chạy trong Microsoft Access (ACE/Jet SQL). File CreateDb.ps1 chạy các câu này và tạo .accdb tự động.
CREATE TABLE Lop (MaLop TEXT(10) CONSTRAINT PK_Lop PRIMARY KEY, TenLop TEXT(50) NOT NULL);
CREATE TABLE SinhVien (MaSV TEXT(10) CONSTRAINT PK_SinhVien PRIMARY KEY, HoTen TEXT(100) NOT NULL, Khoa TEXT(50) NOT NULL, MaLop TEXT(10) NOT NULL, Diem DOUBLE, DiaChi TEXT(255), GioiTinh YESNO, NgaySinh DATETIME);
ALTER TABLE SinhVien ADD CONSTRAINT FK_SinhVien_Lop FOREIGN KEY (MaLop) REFERENCES Lop (MaLop);
INSERT INTO Lop (MaLop,TenLop) VALUES ('10A1','Lớp 10A1');
INSERT INTO Lop (MaLop,TenLop) VALUES ('10A2','Lớp 10A2');
INSERT INTO SinhVien (MaSV,HoTen,Khoa,MaLop,Diem,DiaChi,GioiTinh,NgaySinh) VALUES ('SV01','Nguyễn Văn A','CNTT','10A1',8.5,'TP.HCM',True,#05/10/2003#);
INSERT INTO SinhVien (MaSV,HoTen,Khoa,MaLop,Diem,DiaChi,GioiTinh,NgaySinh) VALUES ('SV02','Trần Thị B','Kinh tế','10A2',7.0,'Đồng Nai',False,#03/21/2004#);
