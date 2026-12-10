using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AnCuManagement.DAL
{
    /// <summary>
    /// Lớp tự động kiểm tra và đồng bộ CSDL tiếng Việt có dấu 100%, chuẩn hóa mã trạng thái và Stored Procedures
    /// </summary>
    public static class DbInitializer
    {
        public static void KiemTraVaKhoiTaoTrietDe()
        {
            try
            {
                using var conn = DbHelper.GetConnection();
                conn.Open();

                // Luôn đảm bảo các Stored Procedure quan trọng đã được cập nhật chuẩn hóa
                CapNhatStoredProcedures(conn);

                // Kiểm tra xem CSDL hiện tại có dữ liệu cũ chưa chuẩn hóa hoặc bị lỗi font mojibake hay không
                bool canKhoiTao = false;
                using (var cmdCheck = new SqlCommand(@"
                    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'KhachThue')
                        SELECT 1;
                    ELSE IF (SELECT COUNT(*) FROM KhachThue) <> 30
                        SELECT 1;
                    ELSE IF EXISTS (SELECT 1 FROM Phong WHERE TrangThai LIKE N'%Ä%' OR TrangThai LIKE N'%Trá»%')
                        SELECT 1;
                    ELSE IF EXISTS (SELECT 1 FROM KhachThue WHERE HoTen LIKE N'%Ä%' OR HoTen LIKE N'%á»%' OR HoTen LIKE N'%áº%')
                        SELECT 1;
                    ELSE IF EXISTS (SELECT 1 FROM KhachThue WHERE GioiTinh = N'Nu')
                        SELECT 1;
                    ELSE IF EXISTS (SELECT 1 FROM Phong WHERE LoaiPhong IN (N'Phong Don', N'Phong Doi', N'Phong VIP'))
                        SELECT 1;
                    ELSE IF EXISTS (SELECT 1 FROM Phong WHERE TrangThai IN (N'Trống', N'ĐangThuê', N'SửaChữa', N'ĐặtCọc'))
                        SELECT 1;
                    ELSE IF EXISTS (SELECT 1 FROM ThietBiPhong WHERE TinhTrang = N'Tot')
                        SELECT 1;
                    ELSE IF EXISTS (SELECT 1 FROM ToaNha WHERE TenToaNha = N'Toa A - Hoa Sen')
                        SELECT 1;
                    ELSE
                        SELECT 0;
                ", conn))
                {
                    object? res = cmdCheck.ExecuteScalar();
                    if (res != null && Convert.ToInt32(res) == 1)
                    {
                        canKhoiTao = true;
                    }
                }

                if (!canKhoiTao) return;

                // Thực hiện đồng bộ lại toàn bộ dữ liệu mẫu tiếng Việt có dấu chuẩn
                ChayScriptKhoiTao(conn);
            }
            catch
            {
                // Bỏ qua lỗi nếu không thể kết nối CSDL lúc khởi động
            }
        }

        private static void CapNhatStoredProcedures(SqlConnection conn)
        {
            string[] spBatches = new string[]
            {
                @"
                CREATE OR ALTER PROCEDURE sp_BaoCaoKhachThue
                AS
                BEGIN
                    SET NOCOUNT ON;
                    SELECT 
                        (SELECT COUNT(*) FROM KhachThue WHERE IsActive = 1) AS TongKhachThue,
                        (SELECT COUNT(*) FROM KhachThue WHERE IsActive = 1 AND LaChuHo = 1) AS TongChuHo,
                        (SELECT COUNT(*) FROM KhachThue WHERE IsActive = 1 AND GioiTinh = N'Nam') AS SoNam,
                        (SELECT COUNT(*) FROM KhachThue WHERE IsActive = 1 AND GioiTinh IN (N'Nữ', N'Nu')) AS SoNu,
                        (SELECT COUNT(*) FROM KhachThue WHERE IsActive = 1 AND DATEDIFF(DAY, NgayDangKy, GETDATE()) <= 30) AS KhachMoiThangNay;
                END;
                ",
                @"
                CREATE OR ALTER PROCEDURE sp_TimKiemPhong
                    @Tang INT = NULL,
                    @TrangThai NVARCHAR(20) = NULL,
                    @GiaMin DECIMAL(18,0) = NULL,
                    @GiaMax DECIMAL(18,0) = NULL
                AS
                BEGIN
                    SET NOCOUNT ON;
                    SELECT p.MaPhong, p.SoPhong, p.Tang, p.DienTich, p.GiaThue, p.TrangThai, p.LoaiPhong, p.MoTa, p.MaToaNha, t.TenToaNha
                    FROM Phong p
                    INNER JOIN ToaNha t ON p.MaToaNha = t.MaToaNha
                    WHERE (@Tang IS NULL OR p.Tang = @Tang)
                      AND (
                          @TrangThai IS NULL
                          OR p.TrangThai = @TrangThai
                          OR (@TrangThai IN ('Trong', N'Trống') AND p.TrangThai IN ('Trong', N'Trống'))
                          OR (@TrangThai IN ('DangThue', N'ĐangThuê', N'Đang thuê') AND p.TrangThai IN ('DangThue', N'ĐangThuê', N'Đang thuê'))
                          OR (@TrangThai IN ('SuaChua', N'SửaChữa', N'Sửa chữa') AND p.TrangThai IN ('SuaChua', N'SửaChữa', N'Sửa chữa'))
                          OR (@TrangThai IN ('DatCoc', N'ĐặtCọc', N'Đặt cọc') AND p.TrangThai IN ('DatCoc', N'ĐặtCọc', N'Đặt cọc'))
                      )
                      AND (@GiaMin IS NULL OR p.GiaThue >= @GiaMin)
                      AND (@GiaMax IS NULL OR p.GiaThue <= @GiaMax)
                    ORDER BY p.Tang, p.SoPhong;
                END;
                ",
                @"
                CREATE OR ALTER PROCEDURE sp_LapHopDong
                    @MaPhong INT,
                    @MaKhachThue INT,
                    @NgayBatDau DATE,
                    @NgayKetThuc DATE,
                    @TienCoc DECIMAL(18,0),
                    @GiaThueThucTe DECIMAL(18,0),
                    @GhiChu NVARCHAR(500) = NULL
                AS
                BEGIN
                    SET NOCOUNT ON;
                    BEGIN TRANSACTION;
                    BEGIN TRY
                        INSERT INTO HopDong (MaPhong, MaKhachThue, NgayBatDau, NgayKetThuc, TienCoc, GiaThueThucTe, TrangThai, GhiChu, NgayLap)
                        VALUES (@MaPhong, @MaKhachThue, @NgayBatDau, @NgayKetThuc, @TienCoc, @GiaThueThucTe, N'HieuLuc', @GhiChu, GETDATE());

                        DECLARE @NewId INT = SCOPE_IDENTITY();

                        UPDATE KhachThue SET MaPhong = @MaPhong, LaChuHo = 1 WHERE MaKhachThue = @MaKhachThue;
                        UPDATE Phong SET TrangThai = 'DangThue' WHERE MaPhong = @MaPhong;

                        COMMIT TRANSACTION;
                        SELECT @NewId;
                    END TRY
                    BEGIN CATCH
                        ROLLBACK TRANSACTION;
                        THROW;
                    END CATCH;
                END;
                ",
                @"
                CREATE OR ALTER PROCEDURE sp_ChamDutHopDong
                    @MaHopDong INT
                AS
                BEGIN
                    SET NOCOUNT OFF;
                    BEGIN TRANSACTION;
                    BEGIN TRY
                        DECLARE @MaPhong INT, @MaKhachThue INT;
                        SELECT @MaPhong = MaPhong, @MaKhachThue = MaKhachThue FROM HopDong WHERE MaHopDong = @MaHopDong;

                        UPDATE HopDong SET TrangThai = N'DaThanhLy' WHERE MaHopDong = @MaHopDong;
                        UPDATE Phong SET TrangThai = 'Trong' WHERE MaPhong = @MaPhong;
                        UPDATE KhachThue SET MaPhong = NULL, LaChuHo = 0 WHERE MaPhong = @MaPhong;

                        COMMIT TRANSACTION;
                    END TRY
                    BEGIN CATCH
                        ROLLBACK TRANSACTION;
                        THROW;
                    END CATCH;
                END;
                "
            };

            foreach (var sql in spBatches)
            {
                try
                {
                    using var cmd = new SqlCommand(sql, conn);
                    cmd.CommandTimeout = 30;
                    cmd.ExecuteNonQuery();
                }
                catch { }
            }
        }

        private static void ChayScriptKhoiTao(SqlConnection conn)
        {
            string[] sqlBatches = new string[]
            {
                // 1. Vô hiệu hóa ràng buộc và triggers
                @"
                ALTER TABLE Phong NOCHECK CONSTRAINT ALL;
                ALTER TABLE HopDong NOCHECK CONSTRAINT ALL;
                ALTER TABLE KhachThue NOCHECK CONSTRAINT ALL;
                ALTER TABLE ChiSoDienNuoc NOCHECK CONSTRAINT ALL;
                ALTER TABLE HoaDon NOCHECK CONSTRAINT ALL;
                ALTER TABLE ChiTietHoaDon NOCHECK CONSTRAINT ALL;
                ALTER TABLE ThanhToan NOCHECK CONSTRAINT ALL;
                ALTER TABLE ThietBiPhong NOCHECK CONSTRAINT ALL;
                ALTER TABLE YeuCau NOCHECK CONSTRAINT ALL;
                ALTER TABLE ThongBao NOCHECK CONSTRAINT ALL;
                ALTER TABLE TaiKhoan NOCHECK CONSTRAINT ALL;
                ALTER TABLE ToaNha NOCHECK CONSTRAINT ALL;
                ALTER TABLE DichVu NOCHECK CONSTRAINT ALL;

                IF EXISTS (SELECT 1 FROM sys.triggers WHERE name = 'trg_CapNhatTrangThaiPhong_SauThemHopDong')
                    DISABLE TRIGGER trg_CapNhatTrangThaiPhong_SauThemHopDong ON HopDong;
                IF EXISTS (SELECT 1 FROM sys.triggers WHERE name = 'trg_CapNhatTrangThaiPhong_SauChamDutHopDong')
                    DISABLE TRIGGER trg_CapNhatTrangThaiPhong_SauChamDutHopDong ON HopDong;
                IF EXISTS (SELECT 1 FROM sys.triggers WHERE name = 'trg_TinhTongTienHoaDon')
                    DISABLE TRIGGER trg_TinhTongTienHoaDon ON ChiTietHoaDon;
                ",

                // 2. Xóa sạch dữ liệu cũ
                @"
                DELETE FROM ThanhToan;
                DELETE FROM ChiTietHoaDon;
                DELETE FROM HoaDon;
                DELETE FROM ChiSoDienNuoc;
                DELETE FROM HopDong;
                DELETE FROM YeuCau;
                DELETE FROM ThongBao;
                DELETE FROM TaiKhoan;
                DELETE FROM ThietBiPhong;
                DELETE FROM KhachThue;
                DELETE FROM Phong;
                DELETE FROM ToaNha;
                DELETE FROM DichVu;
                ",

                // 3. Reset Identity về 0
                @"
                DBCC CHECKIDENT ('ToaNha', RESEED, 0);
                DBCC CHECKIDENT ('DichVu', RESEED, 0);
                DBCC CHECKIDENT ('Phong', RESEED, 0);
                DBCC CHECKIDENT ('ThietBiPhong', RESEED, 0);
                DBCC CHECKIDENT ('KhachThue', RESEED, 0);
                DBCC CHECKIDENT ('HopDong', RESEED, 0);
                DBCC CHECKIDENT ('ChiSoDienNuoc', RESEED, 0);
                DBCC CHECKIDENT ('HoaDon', RESEED, 0);
                DBCC CHECKIDENT ('ChiTietHoaDon', RESEED, 0);
                DBCC CHECKIDENT ('ThanhToan', RESEED, 0);
                DBCC CHECKIDENT ('TaiKhoan', RESEED, 0);
                DBCC CHECKIDENT ('YeuCau', RESEED, 0);
                DBCC CHECKIDENT ('ThongBao', RESEED, 0);
                ",

                // 4. Đảm bảo check constraint CK_Phong_TrangThai
                @"
                IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Phong_TrangThai')
                    ALTER TABLE Phong DROP CONSTRAINT CK_Phong_TrangThai;
                ALTER TABLE Phong ADD CONSTRAINT CK_Phong_TrangThai 
                CHECK (TrangThai IN ('Trong', 'DangThue', 'SuaChua', 'DatCoc', N'Trống', N'ĐangThuê', N'SửaChữa', N'ĐặtCọc'));
                ",

                // 5. Nạp Tòa nhà & Dịch vụ (Tiếng Việt có dấu)
                @"
                INSERT INTO ToaNha (TenToaNha, DiaChi, SoTang, MoTa) VALUES 
                (N'Tòa A - Hoa Sen', N'235 Hoàng Quốc Việt, Cổ Nhuế, Bắc Từ Liêm, Hà Nội', 10, N'Tòa căn hộ cao cấp gồm 5 tầng mẫu với 25 căn hộ tiện nghi'),
                (N'Tòa B - Hướng Dương', N'235 Hoàng Quốc Việt, Cổ Nhuế, Bắc Từ Liêm, Hà Nội', 10, N'Tòa căn hộ dịch vụ cao cấp gồm 5 tầng mẫu với 25 căn hộ studio và 2PN');

                INSERT INTO DichVu (TenDichVu, DonGia, DonViTinh, MoTa, IsActive) VALUES 
                (N'Phí Quản lý & Vệ sinh chung', 150000, N'đồng/tháng', N'Thu dọn rác, vệ sinh hành lang, bảo an 24/7', 1),
                (N'Phí Bảo trì Thang máy', 80000, N'đồng/phòng', N'Vận hành và bảo dưỡng kỹ thuật thang máy định kỳ', 1),
                (N'Gửi xe máy', 100000, N'đồng/xe/tháng', N'Trông giữ xe máy tầng hầm thẻ từ an ninh', 1),
                (N'Gửi xe ô tô', 1200000, N'đồng/xe/tháng', N'Bãi đỗ xe ô tô tầng hầm B1 có camera giám sát', 1),
                (N'Internet Cáp quang tốc độ cao', 220000, N'đồng/tháng', N'Gói cáp quang Viettel 150Mbps riêng từng phòng', 1);
                ",

                // 6. Nạp 50 Phòng (Tòa A & Tòa B)
                @"
                INSERT INTO Phong (SoPhong, Tang, DienTich, GiaThue, TrangThai, LoaiPhong, MoTa, MaToaNha) VALUES
                (N'A101', 1, 45.0, 5500000, 'DangThue', N'Phòng Đơn', N'Căn góc tầng 1, ban công thoáng', 1),
                (N'A102', 1, 55.0, 7000000, 'DangThue', N'Phòng Đôi', N'Căn 2 ngủ 1 khách', 1),
                (N'A103', 1, 35.0, 4500000, 'Trong', N'Studio', N'Đầy đủ nội thất cơ bản', 1),
                (N'A104', 1, 45.0, 5500000, 'DangThue', N'Phòng Đơn', N'View sân vườn nội khu', 1),
                (N'A105', 1, 65.0, 8500000, 'DangThue', N'Phòng VIP', N'Căn VIP 2 phòng ngủ lớn, 2 WC', 1),

                (N'A201', 2, 45.0, 5500000, 'DangThue', N'Phòng Đơn', N'Tầng 2 hướng Nam mát mẻ', 1),
                (N'A202', 2, 55.0, 7000000, 'DangThue', N'Phòng Đôi', N'Căn 2 ngủ thoáng', 1),
                (N'A203', 2, 35.0, 4500000, 'DangThue', N'Studio', N'Studio nhỏ gọn hiện đại', 1),
                (N'A204', 2, 45.0, 5500000, 'Trong', N'Phòng Đơn', N'Phòng mới sửa sạch đẹp', 1),
                (N'A205', 2, 65.0, 8500000, 'DangThue', N'Phòng VIP', N'VIP đầy đủ đồ điện máy', 1),

                (N'A301', 3, 45.0, 5600000, 'DangThue', N'Phòng Đơn', N'Tầng 3 view đường lớn', 1),
                (N'A302', 3, 55.0, 7200000, 'DangThue', N'Phòng Đôi', N'Nội thất gỗ sồi cao cấp', 1),
                (N'A303', 3, 35.0, 4600000, 'DangThue', N'Studio', N'Studio view thoáng', 1),
                (N'A304', 3, 45.0, 5600000, 'SuaChua', N'Phòng Đơn', N'Đang sơn lại tường và lát sàn', 1),
                (N'A305', 3, 65.0, 8800000, 'DangThue', N'Phòng VIP', N'Căn góc 2 mặt thoáng', 1),

                (N'A401', 4, 45.0, 5600000, 'Trong', N'Phòng Đơn', N'Yên tĩnh, thoáng mát', 1),
                (N'A402', 4, 55.0, 7200000, 'Trong', N'Phòng Đôi', N'Ban công rộng trồng cây', 1),
                (N'A403', 4, 35.0, 4600000, 'Trong', N'Studio', N'Khách vừa trả phòng', 1),
                (N'A404', 4, 45.0, 5600000, 'Trong', N'Phòng Đơn', N'Căn hộ tiêu chuẩn', 1),
                (N'A405', 4, 65.0, 8800000, 'DatCoc', N'Phòng VIP', N'Khách đã cọc giữ chỗ dọn vào đầu tháng', 1),

                (N'A501', 5, 45.0, 5800000, 'Trong', N'Phòng Đơn', N'Tầng cao không khí trong lành', 1),
                (N'A502', 5, 55.0, 7500000, 'Trong', N'Phòng Đôi', N'2 ngủ view đẹp', 1),
                (N'A503', 5, 35.0, 4800000, 'Trong', N'Studio', N'Phòng có bếp từ, hút mùi', 1),
                (N'A504', 5, 45.0, 5800000, 'Trong', N'Phòng Đơn', N'Sẵn sàng bàn giao ngay', 1),
                (N'A505', 5, 65.0, 9000000, 'Trong', N'Phòng VIP', N'Penthouse mini có sân vườn nhỏ', 1);

                INSERT INTO Phong (SoPhong, Tang, DienTich, GiaThue, TrangThai, LoaiPhong, MoTa, MaToaNha) VALUES
                (N'B101', 1, 40.0, 5000000, 'DangThue', N'Studio', N'Căn hộ dịch vụ tiện lợi', 2),
                (N'B102', 1, 50.0, 6500000, 'DangThue', N'Phòng Đôi', N'2 phòng ngủ thoáng sáng', 2),
                (N'B103', 1, 40.0, 5000000, 'Trong', N'Studio', N'Phòng trống sẵn đồ', 2),
                (N'B104', 1, 50.0, 6500000, 'DangThue', N'Phòng Đôi', N'Đang cho hộ gia đình thuê', 2),
                (N'B105', 1, 60.0, 8000000, 'DangThue', N'Phòng VIP', N'Trang bị máy rửa bát, lò nướng', 2),

                (N'B201', 2, 40.0, 5200000, 'DangThue', N'Studio', N'Nội thất thông minh', 2),
                (N'B202', 2, 50.0, 6600000, 'DangThue', N'Phòng Đôi', N'View công viên cây xanh', 2),
                (N'B203', 2, 40.0, 5200000, 'DangThue', N'Studio', N'Phòng yên tĩnh', 2),
                (N'B204', 2, 50.0, 6600000, 'SuaChua', N'Phòng Đôi', N'Đang thay thiết bị vệ sinh', 2),
                (N'B205', 2, 60.0, 8200000, 'DangThue', N'Phòng VIP', N'VIP đầy đủ đồ nội thất', 2),

                (N'B301', 3, 40.0, 5200000, 'DangThue', N'Studio', N'Studio hiện đại', 2),
                (N'B302', 3, 50.0, 6700000, 'Trong', N'Phòng Đôi', N'Tầng 3 hướng Đông Nam', 2),
                (N'B303', 3, 40.0, 5200000, 'Trong', N'Studio', N'Sẵn sàng cho thuê', 2),
                (N'B304', 3, 50.0, 6700000, 'Trong', N'Phòng Đôi', N'Phòng đẹp', 2),
                (N'B305', 3, 60.0, 8200000, 'Trong', N'Phòng VIP', N'Căn hộ cao cấp view thoáng', 2),

                (N'B401', 4, 40.0, 5300000, 'Trong', N'Studio', N'Studio tầng 4', 2),
                (N'B402', 4, 50.0, 6800000, 'Trong', N'Phòng Đôi', N'Phòng 2 ngủ', 2),
                (N'B403', 4, 40.0, 5300000, 'Trong', N'Studio', N'Đã trang bị máy giặt riêng', 2),
                (N'B404', 4, 50.0, 6800000, 'Trong', N'Phòng Đôi', N'Khách vừa chuyển công tác', 2),
                (N'B405', 4, 60.0, 8500000, 'Trong', N'Phòng VIP', N'Ban công ngắm pháo hoa', 2),

                (N'B501', 5, 40.0, 5500000, 'Trong', N'Studio', N'Tầng áp mái trần cao', 2),
                (N'B502', 5, 50.0, 7000000, 'Trong', N'Phòng Đôi', N'Căn đôi thiết kế Bắc Âu', 2),
                (N'B503', 5, 40.0, 5500000, 'Trong', N'Studio', N'Phòng trống sạch đẹp', 2),
                (N'B504', 5, 50.0, 7000000, 'Trong', N'Phòng Đôi', N'Sẵn sàng vào ở ngay', 2),
                (N'B505', 5, 60.0, 8800000, 'Trong', N'Phòng VIP', N'Căn hộ cao cấp nhất tòa B', 2);
                ",

                // 7. Thiết bị phòng
                @"
                INSERT INTO ThietBiPhong (MaPhong, TenThietBi, SoLuong, TinhTrang, NgayLapDat, GhiChu) VALUES
                (1, N'Điều hòa Panasonic 12000BTU Inverter', 1, N'Tốt', '2026-01-15', N'Bảo hành đến 2027'),
                (1, N'Bình nóng lạnh Ariston 20L', 1, N'Tốt', '2026-01-15', N'Đã kiểm tra chống giật'),
                (1, N'Tủ lạnh Sharp 180L', 1, N'Tốt', '2026-01-16', N'Nội thất bàn giao'),
                (1, N'Giường ngủ gỗ sồi 1.8x2m', 1, N'Tốt', '2026-01-16', N'Kèm đệm cao su'),
                (2, N'Điều hòa Daikin 9000BTU', 2, N'Tốt', '2026-02-10', N'2 phòng ngủ'),
                (2, N'Máy giặt Electrolux 8kg', 1, N'Tốt', '2026-02-10', N'Cửa ngang cao cấp'),
                (2, N'Bếp từ đôi Sunhouse', 1, N'Tốt', '2026-02-11', N'Lắp âm bàn đá');
                ",

                // 8. 30 Cư dân (18 Nam, 12 Nữ)
                @"
                INSERT INTO KhachThue (HoTen, CCCD, SoDienThoai, Email, NgaySinh, GioiTinh, QueQuan, DiaChiThuongTru, MaPhong, LaChuHo, IsActive, NgayDangKy) VALUES
                (N'Nguyễn Văn An', '001200001234', '0912345678', 'an.nguyen@gmail.com', '1995-03-12', N'Nam', N'Hà Nội', N'Số 12 Phố Huế, Hoàn Kiếm, Hà Nội', 1, 1, 1, '2024-01-01'),
                (N'Trần Thị Bích', '001300002345', '0987654321', 'bich.tran@gmail.com', '1996-07-20', N'Nữ', N'Hải Phòng', N'25 Lạch Tray, Ngô Quyền, Hải Phòng', 1, 0, 1, '2024-01-01'),
                (N'Lê Hoàng Cường', '038200003456', '0903456789', 'cuong.le@yahoo.com', '1992-11-05', N'Nam', N'Thanh Hóa', N'Phường Lam Sơn, TP Thanh Hóa', 2, 1, 1, '2024-01-15'),
                (N'Phạm Thu Dung', '038300004567', '0934567890', 'dung.pham@outlook.com', '1994-04-18', N'Nữ', N'Thanh Hóa', N'Phường Đông Thọ, TP Thanh Hóa', 2, 0, 1, '2024-01-15'),
                (N'Vũ Đình Em', '024200005678', '0978901234', 'em.vu@gmail.com', '1998-09-25', N'Nam', N'Bắc Ninh', N'Phường Tiền An, TP Bắc Ninh', 4, 1, 1, '2024-02-01'),
                (N'Đỗ Thị Giang', '033300006789', '0967890123', 'giang.do@gmail.com', '1997-12-30', N'Nữ', N'Hưng Yên', N'Mỹ Hào, Hưng Yên', 5, 1, 1, '2024-02-10'),
                (N'Đỗ Văn Hùng', '033200044567', '0933445566', 'hung.dv@gmail.com', '1996-03-15', N'Nam', N'Hưng Yên', N'Mỹ Hào, Hưng Yên', 5, 0, 1, '2024-02-15'),
                (N'Hoàng Văn Hải', '022200007890', '0945678901', 'hai.hoang@gmail.com', '1990-08-14', N'Nam', N'Quảng Ninh', N'Bãi Cháy, Hạ Long, Quảng Ninh', 6, 1, 1, '2024-02-15'),
                (N'Hoàng Văn Mạnh', '022200045678', '0944556677', 'manh.hv@gmail.com', '1992-06-20', N'Nam', N'Quảng Ninh', N'Bãi Cháy, Hạ Long, Quảng Ninh', 6, 0, 1, '2024-02-20'),
                (N'Ngô Thị Yến', '035300008901', '0912389012', 'yen.ngo@gmail.com', '1993-02-28', N'Nữ', N'Hà Nam', N'Phủ Lý, Hà Nam', 7, 1, 1, '2024-03-01'),
                (N'Bùi Minh Khang', '030200009012', '0988123456', 'khang.bui@gmail.com', '1999-05-19', N'Nam', N'Hải Dương', N'TP Hải Dương', 8, 1, 1, '2024-03-05'),
                (N'Đinh Thị Lan', '037300010123', '0977234567', 'lan.dinh@gmail.com', '1995-10-10', N'Nữ', N'Ninh Bình', N'TP Ninh Bình', 10, 1, 1, '2024-03-10'),
                (N'Lương Văn Minh', '001200011234', '0966345678', 'minh.luong@gmail.com', '1991-01-17', N'Nam', N'Hà Nội', N'Đống Đa, Hà Nội', 11, 1, 1, '2024-04-01'),
                (N'Lương Thị Hà', '001300046789', '0955667788', 'ha.lt@gmail.com', '1994-09-12', N'Nữ', N'Hà Nội', N'Đống Đa, Hà Nội', 11, 0, 1, '2024-04-05'),
                (N'Đoàn Thị Nga', '027300012345', '0944456789', 'nga.doan@gmail.com', '1996-06-22', N'Nữ', N'Bắc Giang', N'TP Bắc Giang', 12, 1, 1, '2024-04-10'),
                (N'Trịnh Quốc Oai', '034200013456', '0933567890', 'oai.trinh@gmail.com', '1998-03-03', N'Nam', N'Thái Bình', N'Kiến Xương, Thái Bình', 13, 1, 1, '2024-04-15'),
                (N'Trần Văn Kiên', '034200047890', '0966778899', 'kien.tv@gmail.com', '1999-11-28', N'Nam', N'Thái Bình', N'Kiến Xương, Thái Bình', 13, 0, 1, '2024-04-20'),
                (N'Dương Hoài Phúc', '019200014567', '0922678901', 'phuc.duong@gmail.com', '1994-12-12', N'Nam', N'Phú Thọ', N'Việt Trì, Phú Thọ', 15, 1, 1, DATEADD(DAY, -18, GETDATE())),
                (N'Đặng Tiến Đạt', '026200022345', '0923456789', 'dat.dang@gmail.com', '1994-05-15', N'Nam', N'Thái Nguyên', N'TP Thái Nguyên', 26, 1, 1, '2024-01-10'),
                (N'Lê Quỳnh Chi', '020300023456', '0912567890', 'chi.le@gmail.com', '1997-09-18', N'Nữ', N'Lạng Sơn', N'TP Lạng Sơn', 27, 1, 1, '2024-01-20'),
                (N'Lê Minh Tuấn', '020200051234', '0910111213', 'tuan.lm@gmail.com', '1998-04-30', N'Nam', N'Lạng Sơn', N'TP Lạng Sơn', 27, 0, 1, '2024-01-25'),
                (N'Nguyễn Thành Long', '001200024567', '0901678901', 'long.nguyen@gmail.com', '1993-03-30', N'Nam', N'Hà Nội', N'Nam Từ Liêm, Hà Nội', 29, 1, 1, '2024-02-01'),
                (N'Nguyễn Hoàng Anh', '001200052345', '0921222324', 'anh.nh@gmail.com', '1995-10-15', N'Nam', N'Hà Nội', N'Nam Từ Liêm, Hà Nội', 29, 0, 1, '2024-02-05'),
                (N'Phạm Phương Thảo', '036300025678', '0982789012', 'thao.pham@gmail.com', '1995-12-05', N'Nữ', N'Nam Định', N'TP Nam Định', 30, 1, 1, '2024-02-15'),
                (N'Võ Hoàng Sơn', '045200026789', '0973890123', 'son.vo@gmail.com', '1991-08-22', N'Nam', N'Quảng Trị', N'Đông Hà, Quảng Trị', 31, 1, 1, '2024-03-01'),
                (N'Võ Thanh Trúc', '045300053456', '0932333435', 'truc.vt@gmail.com', '1993-01-08', N'Nữ', N'Quảng Trị', N'Đông Hà, Quảng Trị', 31, 0, 1, '2024-03-05'),
                (N'Đỗ Diệu Linh', '001300027890', '0964901234', 'linh.do@gmail.com', '1999-06-16', N'Nữ', N'Hà Nội', N'Tây Hồ, Hà Nội', 32, 1, 1, '2024-03-15'),
                (N'Trương Minh Đức', '048200028901', '0946012345', 'duc.truong@gmail.com', '1996-01-25', N'Nam', N'Đà Nẵng', N'Hải Châu, Đà Nẵng', 33, 1, 1, DATEADD(DAY, -12, GETDATE())),
                (N'Hồ Bích Ngọc', '046300029012', '0935123456', 'ngoc.ho@gmail.com', '1998-10-02', N'Nữ', N'Thừa Thiên Huế', N'TP Huế', 35, 1, 1, DATEADD(DAY, -7, GETDATE())),
                (N'Phan Thanh Tùng', '038200030123', '0926234567', 'tung.phan@gmail.com', '1992-04-12', N'Nam', N'Thanh Hóa', N'Sầm Sơn, Thanh Hóa', 36, 1, 1, DATEADD(DAY, -3, GETDATE()));
                ",

                // 9. 21 Hợp đồng thuê
                @"
                INSERT INTO HopDong (MaPhong, MaKhachThue, NgayBatDau, NgayKetThuc, TienCoc, GiaThueThucTe, TrangThai, GhiChu, NgayLap) VALUES
                (1, 1, '2026-01-01', '2027-01-01', 5500000, 5500000, 'HieuLuc', N'Hợp đồng 1 năm căn A101', '2026-01-01'),
                (2, 3, '2026-01-15', '2027-01-15', 7000000, 7000000, 'HieuLuc', N'Hợp đồng 1 năm căn A102', '2026-01-15'),
                (4, 5, '2026-02-01', '2027-02-01', 5500000, 5500000, 'HieuLuc', N'Căn A104', '2026-02-01'),
                (5, 6, '2026-02-10', '2027-02-10', 8500000, 8500000, 'HieuLuc', N'Căn VIP A105', '2026-02-10'),
                (6, 8, '2026-02-15', '2027-02-15', 5500000, 5500000, 'HieuLuc', N'Căn A201', '2026-02-15'),
                (7, 10, '2026-03-01', '2027-03-01', 7000000, 7000000, 'HieuLuc', N'Căn A202', '2026-03-01'),
                (8, 11, '2026-03-05', '2027-03-05', 4500000, 4500000, 'HieuLuc', N'Căn Studio A203', '2026-03-05'),
                (10, 12, '2026-03-10', '2027-03-10', 8500000, 8500000, 'HieuLuc', N'Căn VIP A205', '2026-03-10'),
                (11, 13, '2026-04-01', '2027-04-01', 5600000, 5600000, 'HieuLuc', N'Căn A301', '2026-04-01'),
                (12, 15, '2026-04-10', '2027-04-10', 7200000, 7200000, 'HieuLuc', N'Căn A302', '2026-04-10'),
                (13, 16, '2026-04-15', '2027-04-15', 4600000, 4600000, 'HieuLuc', N'Căn Studio A303', '2026-04-15'),
                (15, 18, '2026-05-01', '2027-05-01', 8800000, 8800000, 'HieuLuc', N'Căn VIP A305', '2026-05-01'),

                (26, 19, '2026-01-10', '2027-01-10', 5000000, 5000000, 'HieuLuc', N'Căn B101', '2026-01-10'),
                (27, 20, '2026-01-20', '2027-01-20', 6500000, 6500000, 'HieuLuc', N'Căn B102', '2026-01-20'),
                (29, 22, '2026-02-01', '2027-02-01', 6500000, 6500000, 'HieuLuc', N'Căn B104', '2026-02-01'),
                (30, 24, '2026-02-15', '2027-02-15', 8000000, 8000000, 'HieuLuc', N'Căn B105 VIP', '2026-02-15'),
                (31, 25, '2026-03-01', '2027-03-01', 5200000, 5200000, 'HieuLuc', N'Căn B201', '2026-03-01'),
                (32, 27, '2026-03-15', '2027-03-15', 6600000, 6600000, 'HieuLuc', N'Căn B202', '2026-03-15'),
                (33, 28, '2026-04-01', '2027-04-01', 5200000, 5200000, 'HieuLuc', N'Căn B203', '2026-04-01'),
                (35, 29, '2026-04-20', '2027-04-20', 8200000, 8200000, 'HieuLuc', N'Căn B205 VIP', '2026-04-20'),
                (36, 30, '2026-05-01', '2027-05-01', 5200000, 5200000, 'HieuLuc', N'Căn B301', '2026-05-01');
                ",

                // 10. Chỉ số điện nước
                @"
                INSERT INTO ChiSoDienNuoc (MaPhong, Thang, Nam, ChiSoDienCu, ChiSoDienMoi, ChiSoNuocCu, ChiSoNuocMoi, NgayGhi, NguoiGhi) VALUES
                (1, 6, 2026, 120, 245, 15, 23, '2026-06-30', N'Lê Ngọc Quyền'),
                (2, 6, 2026, 210, 380, 25, 38, '2026-06-30', N'Lê Ngọc Quyền'),
                (4, 6, 2026, 150, 275, 18, 26, '2026-06-30', N'Lê Ngọc Quyền'),
                (5, 6, 2026, 300, 510, 30, 48, '2026-06-30', N'Lê Ngọc Quyền'),
                (6, 6, 2026, 100, 215, 12, 19, '2026-06-30', N'Lê Ngọc Quyền'),

                (1, 7, 2026, 245, 378, 23, 32, '2026-07-30', N'Lê Ngọc Quyền'),
                (2, 7, 2026, 380, 560, 38, 52, '2026-07-30', N'Lê Ngọc Quyền'),
                (4, 7, 2026, 275, 410, 26, 35, '2026-07-30', N'Lê Ngọc Quyền'),
                (5, 7, 2026, 510, 735, 48, 67, '2026-07-30', N'Lê Ngọc Quyền'),
                (6, 7, 2026, 215, 335, 19, 27, '2026-07-30', N'Lê Ngọc Quyền'),

                (1, 8, 2026, 378, 498, 32, 40, '2026-08-30', N'Lê Ngọc Quyền'),
                (2, 8, 2026, 560, 725, 52, 65, '2026-08-30', N'Lê Ngọc Quyền'),
                (4, 8, 2026, 410, 530, 35, 43, '2026-08-30', N'Lê Ngọc Quyền'),
                (5, 8, 2026, 735, 940, 67, 85, '2026-08-30', N'Lê Ngọc Quyền'),
                (6, 8, 2026, 335, 445, 27, 34, '2026-08-30', N'Lê Ngọc Quyền'),

                (1, 9, 2026, 498, 610, 40, 48, '2026-09-29', N'Lê Ngọc Quyền'),
                (2, 9, 2026, 725, 880, 65, 77, '2026-09-29', N'Lê Ngọc Quyền'),
                (4, 9, 2026, 530, 642, 43, 50, '2026-09-29', N'Lê Ngọc Quyền'),
                (5, 9, 2026, 940, 1135, 85, 102, '2026-09-29', N'Lê Ngọc Quyền'),
                (6, 9, 2026, 445, 550, 34, 41, '2026-09-29', N'Lê Ngọc Quyền'),

                (1, 10, 2026, 610, 730, 48, 56, '2026-10-30', N'Lê Ngọc Quyền'),
                (2, 10, 2026, 880, 1045, 77, 90, '2026-10-30', N'Lê Ngọc Quyền'),
                (4, 10, 2026, 642, 760, 50, 58, '2026-10-30', N'Lê Ngọc Quyền'),
                (5, 10, 2026, 1135, 1340, 102, 120, '2026-10-30', N'Lê Ngọc Quyền'),
                (6, 10, 2026, 550, 660, 41, 48, '2026-10-30', N'Lê Ngọc Quyền'),

                (1, 11, 2026, 730, 855, 56, 65, '2026-11-20', N'Lê Ngọc Quyền'),
                (2, 11, 2026, 1045, 1215, 90, 104, '2026-11-20', N'Lê Ngọc Quyền'),
                (4, 11, 2026, 760, 880, 58, 66, '2026-11-20', N'Lê Ngọc Quyền'),
                (5, 11, 2026, 1340, 1555, 120, 139, '2026-11-20', N'Lê Ngọc Quyền'),
                (6, 11, 2026, 660, 775, 48, 55, '2026-11-20', N'Lê Ngọc Quyền');
                ",

                // 11. Hóa đơn, Chi tiết hóa đơn & Thanh toán
                @"
                INSERT INTO HoaDon (MaPhong, Thang, Nam, TienPhong, TienDien, TienNuoc, TienDichVu, TongTien, TrangThai, NgayLap, GhiChu) VALUES
                (1, 10, 2026, 5500000, 275000, 120000, 450000, 6345000, 'DaThanhToan', '2026-10-31', N'Hóa đơn tháng 10/2026 phòng A101'),
                (2, 10, 2026, 7000000, 395000, 195000, 450000, 8040000, 'DaThanhToan', '2026-10-31', N'Hóa đơn tháng 10/2026 phòng A102'),
                (4, 10, 2026, 5500000, 268000, 120000, 450000, 6338000, 'DaThanhToan', '2026-10-31', N'Hóa đơn tháng 10/2026 phòng A104'),
                (5, 10, 2026, 8500000, 520000, 270000, 450000, 9740000, 'DaThanhToan', '2026-10-31', N'Hóa đơn tháng 10/2026 phòng A105'),
                (6, 10, 2026, 5500000, 245000, 105000, 450000, 6300000, 'DaThanhToan', '2026-10-31', N'Hóa đơn tháng 10/2026 phòng A201'),

                (1, 11, 2026, 5500000, 249225, 135000, 450000, 6334225, 'DaThanhToan', '2026-11-20', N'Hóa đơn tháng 11/2026 phòng A101'),
                (2, 11, 2026, 7000000, 351420, 210000, 450000, 8011420, 'ChuaThanhToan', '2026-11-20', N'Hóa đơn tháng 11/2026 phòng A102 - Còn nợ'),
                (4, 11, 2026, 5500000, 237870, 120000, 450000, 6307870, 'DaThanhToan', '2026-11-20', N'Hóa đơn tháng 11/2026 phòng A104'),
                (5, 11, 2026, 8500000, 462450, 285000, 450000, 9697450, 'ChuaThanhToan', '2026-11-20', N'Hóa đơn tháng 11/2026 phòng A105 - Còn nợ'),
                (6, 11, 2026, 5500000, 226515, 105000, 450000, 6281515, 'QuaHan', '2026-11-01', N'Hóa đơn tháng 11/2026 phòng A201 - Quá hạn');

                INSERT INTO ChiTietHoaDon (MaHoaDon, TenKhoanThu, SoLuong, DonGia, ThanhTien, GhiChu) VALUES
                (6, N'Tiền thuê phòng A101 tháng 11/2026', 1, 5500000, 5500000, N'Theo hợp đồng'),
                (6, N'Tiền điện (125 kWh)', 125, 1994, 249225, N'EVN 6 bậc thang lũy tiến'),
                (6, N'Tiền nước sạch (9 m³)', 9, 15000, 135000, N'15.000 đ/m³'),
                (6, N'Phí Quản lý & Vệ sinh chung', 1, 150000, 150000, N'Cố định hàng tháng'),
                (6, N'Phí Bảo trì Thang máy', 1, 80000, 80000, N'Cố định hàng tháng'),
                (6, N'Internet Cáp quang tốc độ cao', 1, 220000, 220000, N'Gói tốc độ cao');

                INSERT INTO ThanhToan (MaHoaDon, NgayThanhToan, SoTienTra, HinhThucThanhToan, NguoiThu, GhiChu) VALUES
                (1, '2026-11-02', 6345000, 'ChuyenKhoan', N'Nguyễn Thành Nam', N'Chuyển khoản Vietcombank'),
                (2, '2026-11-02', 8040000, 'ChuyenKhoan', N'Nguyễn Thành Nam', N'Chuyển khoản MBBank'),
                (3, '2026-11-03', 6338000, 'TienMat', N'Phan Công Thành Đạt', N'Nộp tiền mặt tại phòng quản lý'),
                (4, '2026-11-04', 9740000, 'ChuyenKhoan', N'Nguyễn Thành Nam', N'Chuyển khoản Techcombank'),
                (5, '2026-11-05', 6300000, 'TienMat', N'Phan Công Thành Đạt', N'Tiền mặt'),
                (6, '2026-11-21', 6334225, 'ChuyenKhoan', N'Nguyễn Thành Nam', N'Chuyển khoản BIDV phòng A101'),
                (8, '2026-11-21', 6307870, 'ChuyenKhoan', N'Nguyễn Thành Nam', N'Chuyển khoản Vietcombank phòng A104');
                ",

                // 12. Tài khoản, Yêu cầu & Thông báo
                @"
                INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, SaltHash, HoTen, QuyenHan, SoDienThoai, Email, IsActive, MaKhachThue, SoLanDangNhapSai) VALUES
                ('admin', '6htNRE6rHgHe8pMAEYAcmT2cITQGwXDVNcP+J/FocmI=', 'KioqKioqKioqKioqKioqKg==', N'Nguyễn Thành Nam (Chủ nhà)', 'ChuNha', '0901234567', 'admin.ancu@gmail.com', 1, NULL, 0),
                ('quanly01', 'a5VnN9OQKX2DlKEhuB9bbW6YYBMW/5ef1enJIrYO3uE=', 'KysrKysrKysrKysrKysrKw==', N'Phan Công Thành Đạt (Quản lý)', 'QuanLy', '0987654321', 'dat.quanly@gmail.com', 1, NULL, 0),
                ('khachthue01', 'TLIxrShaMakmNl+DMTWRCK7A0OXn2hEUJt9GucXanVw=', 'LCwsLCwsLCwsLCwsLCwsLA==', N'Nguyễn Văn An (Cư dân A101)', 'KhachThue', '0912345678', 'an.nguyen@gmail.com', 1, 1, 0);

                INSERT INTO YeuCau (MaPhong, MaKhachThue, LoaiYeuCau, TieuDe, NoiDung, NgayGui, TrangThai, KetQuaXuLy, DanhGiaSao, NgayXuLy) VALUES
                (1, 1, 'BaoHong', N'Vòi sen nhà tắm bị rò rỉ nước', N'Vòi hoa sen tại phòng tắm master bị rò nước ở chân van, nhờ BQL kiểm tra thay gioăng cao su', '2026-11-10 09:30:00', 'HoanThanh', N'Kỹ thuật viên đã thay gioăng cao su và siết lại van nước lúc 14:00', 5, '2026-11-10 14:30:00'),
                (2, 3, 'BaoHong', N'Điều hòa phòng ngủ nhỏ không mát', N'Điều hòa Daikin bật 16 độ nhưng chỉ có gió thoảng, nghi ngờ hết gas', '2026-11-12 11:20:00', 'HoanThanh', N'Đã nạp bổ sung gas R32 và vệ sinh lưới lọc', 5, '2026-11-13 10:00:00'),
                (5, 6, 'YeuCauKhac', N'Đăng ký thêm thẻ xe máy thứ hai', N'Phòng có thêm thành viên chuyển vào ở cần đăng ký 01 thẻ từ xe máy mới biển số 29E1-88888', '2026-11-18 16:45:00', 'DangXuLy', N'BQL đang in thẻ từ mới, hẹn nhận vào thứ 2 tuần tới', NULL, '2026-11-19 08:30:00'),
                (6, 8, 'BaoHong', N'Đèn chiếu sáng ban công chập chờn', N'Bóng đèn LED ban công bật lên nhấp nháy liên tục rồi tắt hẳn', '2026-11-21 19:15:00', 'MoiGui', NULL, NULL, NULL);

                INSERT INTO ThongBao (TieuDe, NoiDung, NgayDang, NguoiDang, LoaiThongBao, MaPhong, IsActive) VALUES
                (N'Thông báo: Lịch kiểm tra hệ thống PCCC định kỳ Quý 4/2026', N'Ban Quản lý chung cư An Cư xin thông báo tới toàn thể cư dân: Vào hồi 09:00 - 11:30 ngày 25/11/2026, BQL sẽ phối hợp với Cảnh sát PCCC quận Bắc Từ Liêm kiểm tra chuông báo cháy, vòi phun Sprinkler tại các hành lang tầng 1 đến tầng 5. Trong thời gian kiểm tra, chuông báo động có thể vang lên ngắt quãng, kính mong Quý cư dân không hoang mang.', '2026-11-15 08:00:00', N'Ban Quản lý An Cư', 'ToanToaNha', NULL, 1),
                (N'Thông báo: Tạm ngừng cấp nước sinh hoạt để sục rửa bể ngầm', N'Để đảm bảo chất lượng nguồn nước sạch sinh hoạt, BQL sẽ tiến hành sục rửa bể nước ngầm và bể mái tòa A từ 23:00 ngày 28/11/2026 đến 04:00 sáng ngày 29/11/2026. Kính đề nghị cư dân chủ động tích trữ nước sử dụng trong khung giờ trên.', '2026-11-18 10:00:00', N'Ban Quản lý An Cư', 'ToanToaNha', NULL, 1),
                (N'Thông báo riêng: Nhắc lịch nộp phí thuê phòng và dịch vụ tháng 11/2026', N'Hóa đơn tiền nhà và dịch vụ tháng 11/2026 của phòng A102 hiện chưa hoàn tất thanh toán. Đề nghị chủ hộ liên hệ BQL hoặc chuyển khoản qua tài khoản ngân hàng để hoàn tất trước ngày 30/11/2026.', '2026-11-21 14:00:00', N'Kế toán An Cư', 'TheoPhong', 2, 1);
                ",

                // 13. Bật lại ràng buộc và triggers
                @"
                ALTER TABLE Phong CHECK CONSTRAINT ALL;
                ALTER TABLE HopDong CHECK CONSTRAINT ALL;
                ALTER TABLE KhachThue CHECK CONSTRAINT ALL;
                ALTER TABLE ChiSoDienNuoc CHECK CONSTRAINT ALL;
                ALTER TABLE HoaDon CHECK CONSTRAINT ALL;
                ALTER TABLE ChiTietHoaDon CHECK CONSTRAINT ALL;
                ALTER TABLE ThanhToan CHECK CONSTRAINT ALL;
                ALTER TABLE ThietBiPhong CHECK CONSTRAINT ALL;
                ALTER TABLE YeuCau CHECK CONSTRAINT ALL;
                ALTER TABLE ThongBao CHECK CONSTRAINT ALL;
                ALTER TABLE TaiKhoan CHECK CONSTRAINT ALL;
                ALTER TABLE ToaNha CHECK CONSTRAINT ALL;
                ALTER TABLE DichVu CHECK CONSTRAINT ALL;

                IF EXISTS (SELECT 1 FROM sys.triggers WHERE name = 'trg_CapNhatTrangThaiPhong_SauThemHopDong')
                    ENABLE TRIGGER trg_CapNhatTrangThaiPhong_SauThemHopDong ON HopDong;
                IF EXISTS (SELECT 1 FROM sys.triggers WHERE name = 'trg_CapNhatTrangThaiPhong_SauChamDutHopDong')
                    ENABLE TRIGGER trg_CapNhatTrangThaiPhong_SauChamDutHopDong ON HopDong;
                IF EXISTS (SELECT 1 FROM sys.triggers WHERE name = 'trg_TinhTongTienHoaDon')
                    ENABLE TRIGGER trg_TinhTongTienHoaDon ON ChiTietHoaDon;
                "
            };

            foreach (var sql in sqlBatches)
            {
                using var cmd = new SqlCommand(sql, conn);
                cmd.CommandTimeout = 120;
                cmd.ExecuteNonQuery();
            }
        }
    }
}
