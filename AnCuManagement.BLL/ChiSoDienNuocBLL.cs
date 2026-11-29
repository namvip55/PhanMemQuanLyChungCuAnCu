using System;
using System.Data;
using AnCuManagement.DAL;
using AnCuManagement.DTO;

namespace AnCuManagement.BLL
{
    /// <summary>
    /// Tầng xử lý nghiệp vụ Quản lý Chỉ số điện nước (UC5)
    /// Do Lê Ngọc Quyền (MSSV: 24810310259) phụ trách phát triển.
    /// </summary>
    public class ChiSoDienNuocBLL
    {
        private readonly ChiSoDienNuocDAL _chiSoDAL = new();

        public DataTable GetChiSoDienNuoc(int? maPhong, int? thang, int? nam)
        {
            return _chiSoDAL.GetChiSoDienNuoc(maPhong, thang, nam);
        }

        public (bool Success, string Message, int Id) ThemChiSoDienNuoc(ChiSoDienNuocDTO cs)
        {
            if (cs.MaPhong <= 0)
            {
                return (false, "Vui lòng chọn phòng cần ghi chỉ số.", 0);
            }

            if (cs.Thang < 1 || cs.Thang > 12)
            {
                return (false, "Tháng ghi chỉ số phải từ 1 đến 12.", 0);
            }

            if (cs.Nam < 2000)
            {
                return (false, "Năm ghi chỉ số không hợp lệ.", 0);
            }

            // UC5.1: Kiểm tra ràng buộc kỳ chốt số đã tồn tại chưa
            DataTable existing = _chiSoDAL.GetChiSoTheoPhongThang(cs.MaPhong, cs.Thang, cs.Nam);
            if (existing.Rows.Count > 0)
            {
                return (false, $"Lỗi: Kỳ chốt số tháng {cs.Thang:D2}/{cs.Nam} của phòng này đã tồn tại trong CSDL!", 0);
            }

            // Bẫy lỗi nghiệp vụ: Chỉ số mới >= Chỉ số cũ
            if (cs.ChiSoDienMoi < cs.ChiSoDienCu)
            {
                return (false, "Lỗi: Chỉ số điện mới phải lớn hơn hoặc bằng chỉ số cũ!", 0);
            }

            if (cs.ChiSoNuocMoi < cs.ChiSoNuocCu)
            {
                return (false, "Lỗi: Chỉ số nước mới phải lớn hơn hoặc bằng chỉ số cũ!", 0);
            }

            int id = _chiSoDAL.ThemChiSoDienNuoc(cs);
            return id > 0 ? (true, "Ghi chốt số công tơ điện nước thành công!", id) : (false, "Không thể ghi chỉ số.", 0);
        }

        public (bool Success, string Message) CapNhatChiSoDienNuoc(ChiSoDienNuocDTO cs)
        {
            if (cs.MaChiSo <= 0)
            {
                return (false, "Mã chỉ số không hợp lệ.");
            }

            if (cs.ChiSoDienMoi < cs.ChiSoDienCu)
            {
                return (false, "Chỉ số điện mới phải lớn hơn hoặc bằng chỉ số cũ!");
            }

            if (cs.ChiSoNuocMoi < cs.ChiSoNuocCu)
            {
                return (false, "Chỉ số nước mới phải lớn hơn hoặc bằng chỉ số cũ!");
            }

            int res = _chiSoDAL.CapNhatChiSoDienNuoc(cs);
            return res > 0 ? (true, "Cập nhật chỉ số thành công!") : (false, "Cập nhật thất bại.");
        }

        public DataTable GetChiSoTheoPhongThang(int maPhong, int thang, int nam)
        {
            return _chiSoDAL.GetChiSoTheoPhongThang(maPhong, thang, nam);
        }
    }
}
