using System;
using System.Data;
using AnCuManagement.Common;
using AnCuManagement.DAL;
using AnCuManagement.DTO;

namespace AnCuManagement.BLL
{
    /// <summary>
    /// Tầng xử lý nghiệp vụ Tiếp nhận báo hỏng sự cố & Quản lý thông báo (UC7)
    /// Do Nguyễn Văn Tiến (MSSV: 24810310274) phụ trách phát triển.
    /// </summary>
    public class YeuCauThongBaoBLL
    {
        private readonly YeuCauThongBaoDAL _dal = new();

        public DataTable GetAllYeuCau(string? trangThai)
        {
            return _dal.GetAllYeuCau(trangThai);
        }

        public (bool Success, string Message, int Id) ThemYeuCau(YeuCauDTO yc)
        {
            if (yc.MaPhong <= 0)
            {
                return (false, "Vui lòng chọn phòng phát sinh sự cố hoặc yêu cầu.", 0);
            }

            if (yc.MaKhachThue <= 0)
            {
                return (false, "Không xác định được khách thuê gửi yêu cầu.", 0);
            }

            if (string.IsNullOrWhiteSpace(yc.TieuDe))
            {
                return (false, "Tiêu đề yêu cầu không được để trống.", 0);
            }

            if (string.IsNullOrWhiteSpace(yc.NoiDung))
            {
                return (false, "Nội dung phản ánh sự cố không được để trống.", 0);
            }

            yc.LoaiYeuCau = AppConstants.ToCodeLoaiYeuCau(yc.LoaiYeuCau);

            int id = _dal.ThemYeuCau(yc);
            return id > 0 ? (true, "Gửi yêu cầu báo hỏng thành công!", id) : (false, "Không thể gửi yêu cầu.", 0);
        }

        public (bool Success, string Message) XuLyYeuCau(int maYeuCau, string trangThai, string? ketQua)
        {
            if (maYeuCau <= 0)
            {
                return (false, "Mã yêu cầu không hợp lệ.");
            }

            trangThai = AppConstants.ToCodeTrangThaiYeuCau(trangThai);

            if (trangThai != AppConstants.TRANG_THAI_YEU_CAU_MOI &&
                trangThai != AppConstants.TRANG_THAI_YEU_CAU_DANG_XU_LY &&
                trangThai != AppConstants.TRANG_THAI_YEU_CAU_HOAN_THANH &&
                trangThai != AppConstants.TRANG_THAI_YEU_CAU_TU_CHOI)
            {
                return (false, $"Trạng thái yêu cầu '{trangThai}' không hợp lệ.");
            }

            int res = _dal.CapNhatTrangThaiYeuCau(maYeuCau, trangThai, ketQua);
            return res > 0 ? (true, "Cập nhật tiến độ xử lý thành công!") : (false, "Cập nhật thất bại.");
        }

        public (bool Success, string Message) DanhGiaYeuCau(int maYeuCau, int soSao)
        {
            if (maYeuCau <= 0)
            {
                return (false, "Mã yêu cầu không hợp lệ.");
            }

            if (soSao < 1 || soSao > 5)
            {
                return (false, "Mức đánh giá hài lòng phải từ 1 đến 5 sao.");
            }

            int res = _dal.DanhGiaYeuCau(maYeuCau, soSao);
            return res > 0 ? (true, "Cảm ơn bạn đã gửi đánh giá chất lượng phục vụ!") : (false, "Không thể lưu đánh giá.");
        }

        public DataTable GetYeuCauTheoPhong(int maPhong)
        {
            return _dal.GetYeuCauTheoPhong(maPhong);
        }

        public DataTable GetAllThongBao()
        {
            return _dal.GetAllThongBao();
        }

        public (bool Success, string Message, int Id) ThemThongBao(ThongBaoDTO tb)
        {
            if (string.IsNullOrWhiteSpace(tb.TieuDe))
            {
                return (false, "Tiêu đề thông báo không được để trống.", 0);
            }

            if (string.IsNullOrWhiteSpace(tb.NoiDung))
            {
                return (false, "Nội dung thông báo không được để trống.", 0);
            }

            tb.LoaiThongBao = AppConstants.ToCodeLoaiThongBao(tb.LoaiThongBao);

            int id = _dal.ThemThongBao(tb);
            return id > 0 ? (true, "Đăng thông báo thành công!", id) : (false, "Không thể đăng thông báo.", 0);
        }

        public DataTable GetThongBaoTheoPhong(int? maPhong)
        {
            return _dal.GetThongBaoTheoPhong(maPhong);
        }
    }
}
