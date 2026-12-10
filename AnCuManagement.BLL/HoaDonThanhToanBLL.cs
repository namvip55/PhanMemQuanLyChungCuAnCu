using System;
using System.Collections.Generic;
using System.Data;
using AnCuManagement.Common;
using AnCuManagement.DAL;
using AnCuManagement.DTO;

namespace AnCuManagement.BLL
{
    /// <summary>
    /// Tầng xử lý nghiệp vụ Hóa đơn & Thanh toán (UC6)
    /// Do Nguyễn Văn Tiến (MSSV: 24810310274) phụ trách phát triển.
    /// </summary>
    public class HoaDonThanhToanBLL
    {
        private readonly HoaDonThanhToanDAL _hoaDonDAL = new();
        private readonly PhongDAL _phongDAL = new();
        private readonly HopDongDAL _hopDongDAL = new();
        private readonly ChiSoDienNuocDAL _chiSoDAL = new();
        private readonly DichVuDAL _dichVuDAL = new();
        private readonly DichVuBLL _dichVuBLL = new();

        public DataTable GetAllHoaDon(int? thang, int? nam, string? trangThai)
        {
            return _hoaDonDAL.GetAllHoaDon(thang, nam, trangThai);
        }

        /// <summary>
        /// Tự động lập hóa đơn tổng hợp tháng: Gom tiền phòng (GiaThueThucTe), điện bậc thang EVN, nước, dịch vụ cố định
        /// </summary>
        public (bool Success, string Message, int MaHoaDon) LapHoaDonThang(int maPhong, int thang, int nam, List<int>? selectedDichVuIds = null)
        {
            if (maPhong <= 0)
            {
                return (false, "Vui lòng chọn phòng cần lập hóa đơn.", 0);
            }

            // 1. Lấy thông tin phòng và hợp đồng hiệu lực
            DataTable dtPhong = _phongDAL.GetPhongTheoMa(maPhong);
            if (dtPhong.Rows.Count == 0)
            {
                return (false, "Không tìm thấy thông tin phòng.", 0);
            }

            string soPhong = dtPhong.Rows[0]["SoPhong"].ToString() ?? "";
            decimal tienPhong = Convert.ToDecimal(dtPhong.Rows[0]["GiaThue"]);

            // Ưu tiên lấy giá thuê thực tế theo hợp đồng đang còn hiệu lực
            DataTable dtHD = _hopDongDAL.GetHopDongTheoPhong(maPhong);
            foreach (DataRow r in dtHD.Rows)
            {
                if (r["TrangThai"]?.ToString() == AppConstants.TRANG_THAI_HOP_DONG_HIEU_LUC)
                {
                    tienPhong = Convert.ToDecimal(r["GiaThueThucTe"]);
                    break;
                }
            }

            // UC6.1: Kiểm tra xem hóa đơn kỳ này đã lập chưa
            DataTable existingHD = _hoaDonDAL.GetAllHoaDon(thang, nam, null);
            foreach (DataRow r in existingHD.Rows)
            {
                if (Convert.ToInt32(r["MaPhong"]) == maPhong)
                {
                    return (false, $"Lỗi: Hóa đơn tháng {thang:D2}/{nam} của phòng {soPhong} đã được phát hành trước đó!", 0);
                }
            }

            // 2. Lấy chỉ số điện nước và bẫy lỗi chưa chốt số
            DataTable dtChiSo = _chiSoDAL.GetChiSoTheoPhongThang(maPhong, thang, nam);
            if (dtChiSo.Rows.Count == 0)
            {
                return (false, $"Phòng {soPhong} chưa chốt chỉ số điện nước kỳ {thang:D2}/{nam}. Vui lòng chốt số tại mục Chỉ số điện nước trước khi lập hóa đơn.", 0);
            }

            DataRow csRow = dtChiSo.Rows[0];
            int dienCu = Convert.ToInt32(csRow["ChiSoDienCu"]);
            int dienMoi = Convert.ToInt32(csRow["ChiSoDienMoi"]);
            int dienTieuThu = Math.Max(0, dienMoi - dienCu);
            decimal tienDien = _dichVuBLL.TinhTienDien(dienTieuThu);

            int nuocCu = Convert.ToInt32(csRow["ChiSoNuocCu"]);
            int nuocMoi = Convert.ToInt32(csRow["ChiSoNuocMoi"]);
            int nuocTieuThu = Math.Max(0, nuocMoi - nuocCu);
            decimal tienNuoc = _dichVuBLL.TinhTienNuoc(nuocTieuThu);

            // 3. Phí dịch vụ (chỉ tính dịch vụ IsActive, mặc định dịch vụ cố định, không cộng ô tô cho mọi phòng)
            DataTable dtDichVu = _dichVuDAL.GetAllDichVu();
            decimal tienDichVu = 0;
            var listChiTiet = new List<ChiTietHoaDonDTO>();

            // Chi tiết tiền phòng
            listChiTiet.Add(new ChiTietHoaDonDTO
            {
                TenKhoanThu = $"Tiền thuê phòng {soPhong} tháng {thang:D2}/{nam}",
                SoLuong = 1,
                DonGia = tienPhong,
                ThanhTien = tienPhong,
                GhiChu = "Định mức theo hợp đồng"
            });

            // Chi tiết tiền điện
            if (dienTieuThu > 0)
            {
                listChiTiet.Add(new ChiTietHoaDonDTO
                {
                    TenKhoanThu = $"Tiền điện tiêu thụ ({dienTieuThu} kWh)",
                    SoLuong = dienTieuThu,
                    DonGia = dienTieuThu > 0 ? Math.Round(tienDien / dienTieuThu, 0) : 0,
                    ThanhTien = tienDien,
                    GhiChu = "Tính theo bậc thang EVN"
                });
            }

            // Chi tiết tiền nước
            if (nuocTieuThu > 0)
            {
                listChiTiet.Add(new ChiTietHoaDonDTO
                {
                    TenKhoanThu = $"Tiền nước sinh hoạt ({nuocTieuThu} m³)",
                    SoLuong = nuocTieuThu,
                    DonGia = AppConstants.DON_GIA_NUOC,
                    ThanhTien = tienNuoc,
                    GhiChu = "15.000 đ/m³"
                });
            }

            // Dịch vụ
            if (dtDichVu.Rows.Count > 0)
            {
                foreach (DataRow dvRow in dtDichVu.Rows)
                {
                    bool isActive = Convert.ToBoolean(dvRow["IsActive"]);
                    if (!isActive) continue;

                    int maDV = Convert.ToInt32(dvRow["MaDichVu"]);
                    string ten = dvRow["TenDichVu"]?.ToString() ?? "Dịch vụ";
                    decimal dg = Convert.ToDecimal(dvRow["DonGia"]);

                    bool shouldInclude = false;
                    if (selectedDichVuIds != null && selectedDichVuIds.Count > 0)
                    {
                        shouldInclude = selectedDichVuIds.Contains(maDV);
                    }
                    else
                    {
                        // Mặc định: Phí quản lý vệ sinh, thang máy, internet (loại trừ gửi xe ô tô)
                        string tenLower = ten.ToLower();
                        if (!tenLower.Contains("ô tô") && !tenLower.Contains("xe ô tô"))
                        {
                            shouldInclude = true;
                        }
                    }

                    if (shouldInclude)
                    {
                        tienDichVu += dg;
                        listChiTiet.Add(new ChiTietHoaDonDTO
                        {
                            TenKhoanThu = ten,
                            SoLuong = 1,
                            DonGia = dg,
                            ThanhTien = dg,
                            GhiChu = "Phí dịch vụ chung cư"
                        });
                    }
                }
            }

            decimal tongTien = tienPhong + tienDien + tienNuoc + tienDichVu;

            var hd = new HoaDonDTO
            {
                MaPhong = maPhong,
                Thang = thang,
                Nam = nam,
                TienPhong = tienPhong,
                TienDien = tienDien,
                TienNuoc = tienNuoc,
                TienDichVu = tienDichVu,
                TongTien = tongTien,
                TrangThai = AppConstants.TRANG_THAI_HOA_DON_CHUA_TT,
                GhiChu = $"Hóa đơn tiền nhà tháng {thang:D2}/{nam} phòng {soPhong}"
            };

            // 4. Lưu hóa đơn và chi tiết trong 1 SqlTransaction
            int maHD = _hoaDonDAL.LapHoaDonKemChiTiet(hd, listChiTiet);
            return (true, $"Lập hóa đơn thành công! Tổng tiền: {FormatHelper.FormatTienVND(tongTien)}", maHD);
        }

        public (bool Success, string Message, int Id) XacNhanThanhToan(ThanhToanDTO tt)
        {
            if (tt.MaHoaDon <= 0)
            {
                return (false, "Hóa đơn thanh toán không hợp lệ.", 0);
            }

            if (tt.SoTienTra <= 0)
            {
                return (false, "Số tiền thanh toán phải lớn hơn 0.", 0);
            }

            // Kiểm tra trạng thái hóa đơn và công nợ còn lại
            DataTable dtAll = _hoaDonDAL.GetAllHoaDon(null, null, null);
            decimal conNo = 0;
            bool found = false;
            foreach (DataRow r in dtAll.Rows)
            {
                if (Convert.ToInt32(r["MaHoaDon"]) == tt.MaHoaDon)
                {
                    found = true;
                    string ttHD = r["TrangThai"]?.ToString() ?? "";
                    if (ttHD == AppConstants.TRANG_THAI_HOA_DON_DA_TT)
                    {
                        return (false, "Lỗi: Hóa đơn này đã được thanh toán đầy đủ, không thể thu thêm!", 0);
                    }
                    conNo = Convert.ToDecimal(r["ConNo"]);
                    break;
                }
            }

            if (!found)
            {
                return (false, "Không tìm thấy hóa đơn cần thanh toán.", 0);
            }

            if (tt.SoTienTra > conNo)
            {
                return (false, $"Cảnh báo: Số tiền thanh toán ({FormatHelper.FormatTienVND(tt.SoTienTra)}) vượt quá số dư nợ còn lại ({FormatHelper.FormatTienVND(conNo)})!", 0);
            }

            int id = _hoaDonDAL.ThemThanhToan(tt);
            return id > 0 ? (true, "Ghi nhận thanh toán thành công!", id) : (false, "Lỗi khi lưu thanh toán.", 0);
        }

        public DataTable GetChiTietHoaDon(int maHoaDon)
        {
            return _hoaDonDAL.GetChiTietHoaDon(maHoaDon);
        }

        public DataTable GetThanhToanTheoHoaDon(int maHoaDon)
        {
            return _hoaDonDAL.GetThanhToanTheoHoaDon(maHoaDon);
        }

        public DataTable GetHoaDonTheoPhong(int maPhong)
        {
            return _hoaDonDAL.GetHoaDonTheoPhong(maPhong);
        }

        public DataTable KiemTraCongNo(int? thang, int? nam)
        {
            return _hoaDonDAL.GetAllHoaDon(thang, nam, AppConstants.TRANG_THAI_HOA_DON_CHUA_TT);
        }
    }
}
