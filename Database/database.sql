CREATE DATABASE QL_NhaSachTriTue;
GO
USE QL_NhaSachTriTue;
GO

USE master;
GO

ALTER DATABASE QL_NhaSachTriTue SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO

DROP DATABASE QL_NhaSachTriTue;
GO

-- Tạo bảng Tài khoản có cột VaiTro để phân quyền
CREATE TABLE TaiKhoan (
    TenDangNhap VARCHAR(50) PRIMARY KEY,
    MatKhau     VARCHAR(100) NOT NULL,
    HoTen       NVARCHAR(100) NOT NULL,
    VaiTro      NVARCHAR(20) NOT NULL,
    MaNV        VARCHAR(20) NULL,
    Email       NVARCHAR(100) NULL,
    SoDienThoai VARCHAR(15) NULL,
    DiaChi      NVARCHAR(255) NULL,
    TrangThai   BIT NOT NULL
);

CREATE TABLE TheLoai (
    MaTL  VARCHAR(20) PRIMARY KEY,
    TenTL NVARCHAR(100) NOT NULL
);

CREATE TABLE Sach (
    MaSach      VARCHAR(20) PRIMARY KEY,
    TenSach     NVARCHAR(200) NOT NULL,
    MaTL        VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES TheLoai(MaTL),
    TacGia      NVARCHAR(100) NOT NULL,
    NhaXuatBan  NVARCHAR(100) NULL,
    NamXuatBan  INT NULL,
    MoTa        NVARCHAR(1000) NULL,
    GiaBan      DECIMAL(18,0) NOT NULL,
    SoLuongTon  INT NOT NULL,
    HinhAnh     NVARCHAR(260) NULL,
    DangBan     BIT NOT NULL
);

CREATE TABLE DonHang (
    MaDH         INT IDENTITY(1,1) PRIMARY KEY,
    NgayDat      DATETIME NOT NULL,
    TenNguoiNhan NVARCHAR(100) NOT NULL,
    SoDienThoai  VARCHAR(15) NOT NULL,
    DiaChiGiao   NVARCHAR(255) NULL,
    TongTien     DECIMAL(18,0) NOT NULL,
    TrangThai    NVARCHAR(30) NOT NULL,
    TenDangNhap  VARCHAR(50) NULL FOREIGN KEY REFERENCES TaiKhoan(TenDangNhap)
);

CREATE TABLE ChiTietDonHang (
    MaDH    INT NOT NULL FOREIGN KEY REFERENCES DonHang(MaDH),
    MaSach  VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES Sach(MaSach),   -- đổi INT -> VARCHAR(10) để khớp khóa chính của Sach
    SoLuong INT NOT NULL,
    DonGia  DECIMAL(18,0) NOT NULL,
    PRIMARY KEY (MaDH, MaSach)
);
GO

-- 2. TẠO RULE (RÀNG BUỘC KIỂM TRA) VÀ GÁN VÀO CỘT
CREATE RULE R_VaiTro AS @VT IN (N'Quản lý', N'Nhân viên', N'Khách hàng');
GO
CREATE RULE R_KhongAm AS @SO >= 0;
GO
CREATE RULE R_SoLuongMua AS @SL > 0;
GO

EXEC sp_bindrule 'R_VaiTro',     'TaiKhoan.VaiTro';
EXEC sp_bindrule 'R_KhongAm',    'Sach.GiaBan';
EXEC sp_bindrule 'R_KhongAm',    'Sach.SoLuongTon';
EXEC sp_bindrule 'R_SoLuongMua', 'ChiTietDonHang.SoLuong';
GO

-- 3. TẠO DEFAULT (GIÁ TRỊ MẶC ĐỊNH) VÀ GÁN VÀO CỘT
CREATE DEFAULT DF_MacDinh1    AS 1;
GO
CREATE DEFAULT DF_MacDinh0    AS 0;
GO
CREATE DEFAULT DF_TacGia      AS N'Đang cập nhật';
GO
CREATE DEFAULT DF_NgayDat     AS GETDATE();
GO
CREATE DEFAULT DF_TrangThaiDH AS N'Hoàn thành';
GO

EXEC sp_bindefault 'DF_MacDinh1',    'TaiKhoan.TrangThai';
EXEC sp_bindefault 'DF_TacGia',      'Sach.TacGia';
EXEC sp_bindefault 'DF_MacDinh0',    'Sach.SoLuongTon';
EXEC sp_bindefault 'DF_MacDinh1',    'Sach.DangBan';
EXEC sp_bindefault 'DF_NgayDat',     'DonHang.NgayDat';
EXEC sp_bindefault 'DF_MacDinh0',    'DonHang.TongTien';
EXEC sp_bindefault 'DF_TrangThaiDH', 'DonHang.TrangThai';
GO

-- 4. THÊM DỮ LIỆU MẪU (MẬT KHẨU ĐỀU LÀ '123' ĐÃ BĂM SHA-256)
INSERT INTO TaiKhoan (TenDangNhap, MatKhau, HoTen, VaiTro, MaNV, Email, SoDienThoai, DiaChi, TrangThai) VALUES
('admin',    'a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3', N'Phạm Hồng Hải',  N'Quản lý',    'NV001', 'admin@nhasachtritue.vn', NULL,         NULL,     1),
('nhanvien', 'a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3', N'Nguyễn Văn A',   N'Nhân viên',  'NV002', 'nv@nhasachtritue.vn',    NULL,         NULL,     1),
('khach1',   'a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3', N'Trần Thị Khách', N'Khách hàng', NULL,    'khach1@gmail.com',       '0987654321', N'Hà Nội', 1);

-- Thể loại: MaTL là VARCHAR nên phải tự nhập mã
INSERT INTO TheLoai (MaTL, TenTL) VALUES
('TL01', N'Kỹ năng sống'),
('TL02', N'Văn học'),
('TL03', N'Kinh tế'),
('TL04', N'Thiếu nhi'),
('TL05', N'Khoa học – Lịch sử');

-- Sách: MaSach là VARCHAR nên phải tự nhập mã; MaTL phải trùng mã ở bảng TheLoai
INSERT INTO Sach (MaSach, TenSach, MaTL, TacGia, NhaXuatBan, NamXuatBan, MoTa, GiaBan, SoLuongTon, HinhAnh, DangBan) VALUES
('S001', N'Đắc Nhân Tâm',                 'TL01', N'Dale Carnegie',     N'NXB Tổng hợp TP.HCM', 2018, N'Cuốn sách kinh điển về nghệ thuật giao tiếp và ứng xử.', 86000, 40, N'dac-nhan-tam.jpg', 1),
('S002', N'Nhà Giả Kim',                  'TL02', N'Paulo Coelho',      N'NXB Hội Nhà Văn',      2020, N'Hành trình đi tìm kho báu và ý nghĩa cuộc sống của cậu bé chăn cừu Santiago.', 79000, 35, N'nha-gia-kim.jpg', 1),
('S003', N'Sapiens: Lược Sử Loài Người',  'TL05', N'Yuval Noah Harari', N'NXB Tri Thức',         2019, N'Câu chuyện về sự phát triển của loài người từ thời nguyên thủy đến nay.', 189000, 18, N'sapiens.jpg', 1),
('S004', N'Cha Giàu Cha Nghèo',           'TL03', N'Robert Kiyosaki',   N'NXB Trẻ',              2017, N'Bài học về tư duy tài chính và đầu tư cá nhân.', 98000, 25, N'cha-giau-cha-ngheo.jpg', 1),
('S005', N'Dế Mèn Phiêu Lưu Ký',          'TL04', N'Tô Hoài',           N'NXB Kim Đồng',         2021, N'Cuộc phiêu lưu của chú Dế Mèn – tác phẩm thiếu nhi nổi tiếng.', 55000, 50, N'de-men.jpg', 1);
GO

IF OBJECT_ID('KhachHangThanThiet') IS NULL
CREATE TABLE KhachHangThanThiet (
    SoDienThoai VARCHAR(15)   NOT NULL PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL
);
GO
