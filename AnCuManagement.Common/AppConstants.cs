using System;
using System.Collections.Generic;

namespace AnCuManagement.Common
{
    /// <summary>
    /// Lớp chứa các hằng số và bảng ánh xạ tiếng Việt dùng chung trong toàn hệ thống Quản lý Chung cư An Cư.
    /// </summary>
    public static class AppConstants
    {
        // ===== QUYỀN NGƯỜI DÙNG =====
        /// <summary>Quyền Chủ nhà</summary>
        public const string QUYEN_CHU_NHA = "ChuNha";
        /// <summary>Quyền Quản lý</summary>
        public const string QUYEN_QUAN_LY = "QuanLy";
        /// <summary>Quyền Khách thuê</summary>
        public const string QUYEN_KHACH_THUE = "KhachThue";

        // ===== TRẠNG THÁI PHÒNG =====
        /// <summary>Phòng trống, chưa có người thuê</summary>
        public const string TRANG_THAI_PHONG_TRONG = "Trống";
        public const string TRANG_THAI_PHONG_TRONG_KD = "Trong";

        /// <summary>Phòng đang được thuê</summary>
        public const string TRANG_THAI_PHONG_DANG_THUE = "ĐangThuê";
        public const string TRANG_THAI_PHONG_DANG_THUE_KD = "DangThue";

        /// <summary>Phòng đang sửa chữa, bảo trì</summary>
        public const string TRANG_THAI_PHONG_SUA_CHUA = "SửaChữa";
        public const string TRANG_THAI_PHONG_SUA_CHUA_KD = "SuaChua";

        /// <summary>Phòng đã đặt cọc</summary>
        public const string TRANG_THAI_PHONG_DAT_COC = "ĐặtCọc";
        public const string TRANG_THAI_PHONG_DAT_COC_KD = "DatCoc";

        public static bool IsDangThue(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            string t = s.Trim();
            return t.Equals(TRANG_THAI_PHONG_DANG_THUE, StringComparison.OrdinalIgnoreCase)
                || t.Equals(TRANG_THAI_PHONG_DANG_THUE_KD, StringComparison.OrdinalIgnoreCase)
                || t.Equals("Đang thuê", StringComparison.OrdinalIgnoreCase)
                || t.IndexOf("DangThue", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static bool IsTrong(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            string t = s.Trim();
            return t.Equals(TRANG_THAI_PHONG_TRONG, StringComparison.OrdinalIgnoreCase)
                || t.Equals(TRANG_THAI_PHONG_TRONG_KD, StringComparison.OrdinalIgnoreCase)
                || t.IndexOf("Trong", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static bool IsSuaChua(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            string t = s.Trim();
            return t.Equals(TRANG_THAI_PHONG_SUA_CHUA, StringComparison.OrdinalIgnoreCase)
                || t.Equals(TRANG_THAI_PHONG_SUA_CHUA_KD, StringComparison.OrdinalIgnoreCase)
                || t.Equals("Sửa chữa", StringComparison.OrdinalIgnoreCase)
                || t.IndexOf("SuaChua", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static bool IsDatCoc(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            string t = s.Trim();
            return t.Equals(TRANG_THAI_PHONG_DAT_COC, StringComparison.OrdinalIgnoreCase)
                || t.Equals(TRANG_THAI_PHONG_DAT_COC_KD, StringComparison.OrdinalIgnoreCase)
                || t.Equals("Đặt cọc", StringComparison.OrdinalIgnoreCase)
                || t.IndexOf("DatCoc", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // ===== TRẠNG THÁI HỢP ĐỒNG =====
        /// <summary>Hợp đồng đang có hiệu lực</summary>
        public const string TRANG_THAI_HD_HIEU_LUC = "HieuLuc";
        public const string TRANG_THAI_HOP_DONG_HIEU_LUC = "HieuLuc";
        /// <summary>Hợp đồng đã hết hạn</summary>
        public const string TRANG_THAI_HD_HET_HAN = "HetHan";
        public const string TRANG_THAI_HOP_DONG_HET_HAN = "HetHan";
        /// <summary>Hợp đồng đã thanh lý</summary>
        public const string TRANG_THAI_HD_DA_THANH_LY = "DaThanhLy";
        public const string TRANG_THAI_HOP_DONG_DA_THANH_LY = "DaThanhLy";

        // ===== TRẠNG THÁI HÓA ĐƠN =====
        /// <summary>Hóa đơn chưa thanh toán</summary>
        public const string TRANG_THAI_HOA_DON_CHUA_TT = "ChuaThanhToan";
        /// <summary>Hóa đơn đã thanh toán</summary>
        public const string TRANG_THAI_HOA_DON_DA_TT = "DaThanhToan";
        /// <summary>Hóa đơn quá hạn thanh toán</summary>
        public const string TRANG_THAI_HOA_DON_QUA_HAN = "QuaHan";

        // ===== TRẠNG THÁI YÊU CẦU =====
        /// <summary>Yêu cầu mới gửi</summary>
        public const string TRANG_THAI_YEU_CAU_MOI = "MoiGui";
        /// <summary>Yêu cầu đang xử lý</summary>
        public const string TRANG_THAI_YEU_CAU_DANG_XU_LY = "DangXuLy";
        /// <summary>Yêu cầu đã hoàn thành</summary>
        public const string TRANG_THAI_YEU_CAU_HOAN_THANH = "HoanThanh";
        /// <summary>Yêu cầu bị từ chối</summary>
        public const string TRANG_THAI_YEU_CAU_TU_CHOI = "TuChoi";

        // ===== LOẠI YÊU CẦU (khớp CK_YeuCau_LoaiYeuCau trong SQL) =====
        /// <summary>Báo hỏng, sửa chữa thiết bị</summary>
        public const string LOAI_YEU_CAU_BAO_HONG = "BaoHong";
        /// <summary>Yêu cầu khác</summary>
        public const string LOAI_YEU_CAU_YEU_CAU_KHAC = "YeuCauKhac";
        /// <summary>Yêu cầu gia hạn hợp đồng</summary>
        public const string LOAI_YEU_CAU_GIA_HAN_HD = "GiaHanHopDong";
        /// <summary>Yêu cầu chấm dứt hợp đồng</summary>
        public const string LOAI_YEU_CAU_CHAM_DUT_HD = "ChamDutHopDong";
        /// <summary>Khiếu nại, phản ánh dịch vụ (legacy alias)</summary>
        public const string LOAI_YEU_CAU_KHIEU_NAI = "YeuCauKhac";
        /// <summary>Yêu cầu dịch vụ (legacy alias)</summary>
        public const string LOAI_YEU_CAU_DICH_VU = "YeuCauKhac";
        /// <summary>Yêu cầu hợp đồng (legacy alias)</summary>
        public const string LOAI_YEU_CAU_HOP_DONG = "GiaHanHopDong";

        // ===== LOẠI THÔNG BÁO =====
        public const string LOAI_THONG_BAO_TOAN_TOA_NHA = "ToanToaNha";
        public const string LOAI_THONG_BAO_THEO_PHONG = "TheoPhong";

        // ===== HÌNH THỨC THANH TOÁN =====
        /// <summary>Thanh toán bằng tiền mặt</summary>
        public const string HINH_THUC_TIEN_MAT = "TienMat";
        /// <summary>Thanh toán bằng chuyển khoản ngân hàng</summary>
        public const string HINH_THUC_CHUYEN_KHOAN = "ChuyenKhoan";
        /// <summary>Thanh toán bằng thẻ ngân hàng</summary>
        public const string HINH_THUC_THE_NGAN_HANG = "TheNganHang";

        // ===== DANH SÁCH LỰA CHỌN COMBOBOX (Key = Mã DB, Value = Tiếng Việt có dấu) =====
        public static List<KeyValuePair<string, string>> GetTrangThaiPhongOptions(bool includeAll = false)
        {
            var list = new List<KeyValuePair<string, string>>();
            if (includeAll) list.Add(new KeyValuePair<string, string>("", "Tất cả trạng thái"));
            list.Add(new KeyValuePair<string, string>(TRANG_THAI_PHONG_TRONG_KD, "Trống"));
            list.Add(new KeyValuePair<string, string>(TRANG_THAI_PHONG_DANG_THUE_KD, "Đang thuê"));
            list.Add(new KeyValuePair<string, string>(TRANG_THAI_PHONG_SUA_CHUA_KD, "Sửa chữa"));
            list.Add(new KeyValuePair<string, string>(TRANG_THAI_PHONG_DAT_COC_KD, "Đặt cọc"));
            return list;
        }

        public static List<KeyValuePair<string, string>> GetTrangThaiHopDongOptions(bool includeAll = false)
        {
            var list = new List<KeyValuePair<string, string>>();
            if (includeAll) list.Add(new KeyValuePair<string, string>("", "Tất cả trạng thái"));
            list.Add(new KeyValuePair<string, string>(TRANG_THAI_HD_HIEU_LUC, "Còn hiệu lực"));
            list.Add(new KeyValuePair<string, string>(TRANG_THAI_HD_HET_HAN, "Hết hạn"));
            list.Add(new KeyValuePair<string, string>(TRANG_THAI_HD_DA_THANH_LY, "Đã thanh lý"));
            return list;
        }

        public static List<KeyValuePair<string, string>> GetTrangThaiHoaDonOptions(bool includeAll = false)
        {
            var list = new List<KeyValuePair<string, string>>();
            if (includeAll) list.Add(new KeyValuePair<string, string>("", "Tất cả trạng thái"));
            list.Add(new KeyValuePair<string, string>(TRANG_THAI_HOA_DON_CHUA_TT, "Chưa thanh toán"));
            list.Add(new KeyValuePair<string, string>(TRANG_THAI_HOA_DON_DA_TT, "Đã thanh toán"));
            list.Add(new KeyValuePair<string, string>(TRANG_THAI_HOA_DON_QUA_HAN, "Quá hạn"));
            return list;
        }

        public static List<KeyValuePair<string, string>> GetHinhThucThanhToanOptions() => new()
        {
            new KeyValuePair<string, string>(HINH_THUC_TIEN_MAT, "Tiền mặt"),
            new KeyValuePair<string, string>(HINH_THUC_CHUYEN_KHOAN, "Chuyển khoản"),
            new KeyValuePair<string, string>(HINH_THUC_THE_NGAN_HANG, "Thẻ ngân hàng")
        };

        public static List<KeyValuePair<string, string>> GetLoaiYeuCauOptions() => new()
        {
            new KeyValuePair<string, string>(LOAI_YEU_CAU_BAO_HONG, "Báo hỏng"),
            new KeyValuePair<string, string>(LOAI_YEU_CAU_YEU_CAU_KHAC, "Yêu cầu khác"),
            new KeyValuePair<string, string>(LOAI_YEU_CAU_GIA_HAN_HD, "Gia hạn hợp đồng"),
            new KeyValuePair<string, string>(LOAI_YEU_CAU_CHAM_DUT_HD, "Chấm dứt hợp đồng")
        };

        public static List<KeyValuePair<string, string>> GetTrangThaiYeuCauOptions() => new()
        {
            new KeyValuePair<string, string>(TRANG_THAI_YEU_CAU_MOI, "Mới gửi"),
            new KeyValuePair<string, string>(TRANG_THAI_YEU_CAU_DANG_XU_LY, "Đang xử lý"),
            new KeyValuePair<string, string>(TRANG_THAI_YEU_CAU_HOAN_THANH, "Hoàn thành"),
            new KeyValuePair<string, string>(TRANG_THAI_YEU_CAU_TU_CHOI, "Từ chối")
        };

        public static List<KeyValuePair<string, string>> GetLoaiThongBaoOptions() => new()
        {
            new KeyValuePair<string, string>(LOAI_THONG_BAO_TOAN_TOA_NHA, "Toàn tòa nhà"),
            new KeyValuePair<string, string>(LOAI_THONG_BAO_THEO_PHONG, "Theo phòng")
        };

        // ===== HÀM CHUYỂN ĐỔI HAI CHIỀU MÃ <-> TIẾNG VIỆT CÓ DẤU =====
        public static string NormalizeTrangThaiPhongCode(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return TRANG_THAI_PHONG_TRONG_KD;
            if (IsTrong(input)) return TRANG_THAI_PHONG_TRONG_KD;
            if (IsDangThue(input)) return TRANG_THAI_PHONG_DANG_THUE_KD;
            if (IsSuaChua(input)) return TRANG_THAI_PHONG_SUA_CHUA_KD;
            if (IsDatCoc(input)) return TRANG_THAI_PHONG_DAT_COC_KD;
            return input.Trim();
        }

        public static string ToDisplayTrangThaiPhong(string? code)
        {
            if (string.IsNullOrWhiteSpace(code)) return "";
            if (IsTrong(code)) return "Trống";
            if (IsDangThue(code)) return "Đang thuê";
            if (IsSuaChua(code)) return "Sửa chữa";
            if (IsDatCoc(code)) return "Đặt cọc";
            return code;
        }

        public static string ToCodeTrangThaiHopDong(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return TRANG_THAI_HD_HIEU_LUC;
            string t = input.Trim();
            if (t.Equals(TRANG_THAI_HD_HIEU_LUC, StringComparison.OrdinalIgnoreCase) || t.Equals("Còn hiệu lực", StringComparison.OrdinalIgnoreCase))
                return TRANG_THAI_HD_HIEU_LUC;
            if (t.Equals(TRANG_THAI_HD_HET_HAN, StringComparison.OrdinalIgnoreCase) || t.Equals("Hết hạn", StringComparison.OrdinalIgnoreCase))
                return TRANG_THAI_HD_HET_HAN;
            if (t.Equals(TRANG_THAI_HD_DA_THANH_LY, StringComparison.OrdinalIgnoreCase) || t.Equals("Đã thanh lý", StringComparison.OrdinalIgnoreCase))
                return TRANG_THAI_HD_DA_THANH_LY;
            return t;
        }

        public static string ToDisplayTrangThaiHopDong(string? code)
        {
            if (string.IsNullOrWhiteSpace(code)) return "";
            return ToCodeTrangThaiHopDong(code) switch
            {
                TRANG_THAI_HD_HIEU_LUC => "Còn hiệu lực",
                TRANG_THAI_HD_HET_HAN => "Hết hạn",
                TRANG_THAI_HD_DA_THANH_LY => "Đã thanh lý",
                _ => code
            };
        }

        public static string ToCodeTrangThaiHoaDon(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return TRANG_THAI_HOA_DON_CHUA_TT;
            string t = input.Trim();
            if (t.Equals(TRANG_THAI_HOA_DON_CHUA_TT, StringComparison.OrdinalIgnoreCase) || t.Equals("Chưa thanh toán", StringComparison.OrdinalIgnoreCase))
                return TRANG_THAI_HOA_DON_CHUA_TT;
            if (t.Equals(TRANG_THAI_HOA_DON_DA_TT, StringComparison.OrdinalIgnoreCase) || t.Equals("Đã thanh toán", StringComparison.OrdinalIgnoreCase))
                return TRANG_THAI_HOA_DON_DA_TT;
            if (t.Equals(TRANG_THAI_HOA_DON_QUA_HAN, StringComparison.OrdinalIgnoreCase) || t.Equals("Quá hạn", StringComparison.OrdinalIgnoreCase))
                return TRANG_THAI_HOA_DON_QUA_HAN;
            return t;
        }

        public static string ToDisplayTrangThaiHoaDon(string? code)
        {
            if (string.IsNullOrWhiteSpace(code)) return "";
            return ToCodeTrangThaiHoaDon(code) switch
            {
                TRANG_THAI_HOA_DON_CHUA_TT => "Chưa thanh toán",
                TRANG_THAI_HOA_DON_DA_TT => "Đã thanh toán",
                TRANG_THAI_HOA_DON_QUA_HAN => "Quá hạn",
                _ => code
            };
        }

        public static string ToCodeHinhThucThanhToan(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return HINH_THUC_TIEN_MAT;
            string t = input.Trim();
            if (t.Equals(HINH_THUC_TIEN_MAT, StringComparison.OrdinalIgnoreCase) || t.Equals("Tiền mặt", StringComparison.OrdinalIgnoreCase))
                return HINH_THUC_TIEN_MAT;
            if (t.Equals(HINH_THUC_CHUYEN_KHOAN, StringComparison.OrdinalIgnoreCase) || t.Equals("Chuyển khoản", StringComparison.OrdinalIgnoreCase))
                return HINH_THUC_CHUYEN_KHOAN;
            if (t.Equals(HINH_THUC_THE_NGAN_HANG, StringComparison.OrdinalIgnoreCase) || t.Equals("Thẻ ngân hàng", StringComparison.OrdinalIgnoreCase))
                return HINH_THUC_THE_NGAN_HANG;
            return t;
        }

        public static string ToDisplayHinhThucThanhToan(string? code)
        {
            if (string.IsNullOrWhiteSpace(code)) return "";
            return ToCodeHinhThucThanhToan(code) switch
            {
                HINH_THUC_TIEN_MAT => "Tiền mặt",
                HINH_THUC_CHUYEN_KHOAN => "Chuyển khoản",
                HINH_THUC_THE_NGAN_HANG => "Thẻ ngân hàng",
                _ => code
            };
        }

        public static string ToCodeLoaiYeuCau(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return LOAI_YEU_CAU_BAO_HONG;
            string t = input.Trim();
            if (t.Equals(LOAI_YEU_CAU_BAO_HONG, StringComparison.OrdinalIgnoreCase) || t.Equals("Báo hỏng", StringComparison.OrdinalIgnoreCase))
                return LOAI_YEU_CAU_BAO_HONG;
            if (t.Equals(LOAI_YEU_CAU_YEU_CAU_KHAC, StringComparison.OrdinalIgnoreCase) || t.Equals("Yêu cầu khác", StringComparison.OrdinalIgnoreCase))
                return LOAI_YEU_CAU_YEU_CAU_KHAC;
            if (t.Equals(LOAI_YEU_CAU_GIA_HAN_HD, StringComparison.OrdinalIgnoreCase) || t.Equals("Gia hạn hợp đồng", StringComparison.OrdinalIgnoreCase))
                return LOAI_YEU_CAU_GIA_HAN_HD;
            if (t.Equals(LOAI_YEU_CAU_CHAM_DUT_HD, StringComparison.OrdinalIgnoreCase) || t.Equals("Chấm dứt hợp đồng", StringComparison.OrdinalIgnoreCase))
                return LOAI_YEU_CAU_CHAM_DUT_HD;
            return t;
        }

        public static string ToDisplayLoaiYeuCau(string? code)
        {
            if (string.IsNullOrWhiteSpace(code)) return "";
            return ToCodeLoaiYeuCau(code) switch
            {
                LOAI_YEU_CAU_BAO_HONG => "Báo hỏng",
                LOAI_YEU_CAU_YEU_CAU_KHAC => "Yêu cầu khác",
                LOAI_YEU_CAU_GIA_HAN_HD => "Gia hạn hợp đồng",
                LOAI_YEU_CAU_CHAM_DUT_HD => "Chấm dứt hợp đồng",
                _ => code
            };
        }

        public static string ToCodeTrangThaiYeuCau(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return TRANG_THAI_YEU_CAU_MOI;
            string t = input.Trim();
            if (t.Equals(TRANG_THAI_YEU_CAU_MOI, StringComparison.OrdinalIgnoreCase) || t.Equals("Mới gửi", StringComparison.OrdinalIgnoreCase))
                return TRANG_THAI_YEU_CAU_MOI;
            if (t.Equals(TRANG_THAI_YEU_CAU_DANG_XU_LY, StringComparison.OrdinalIgnoreCase) || t.Equals("Đang xử lý", StringComparison.OrdinalIgnoreCase))
                return TRANG_THAI_YEU_CAU_DANG_XU_LY;
            if (t.Equals(TRANG_THAI_YEU_CAU_HOAN_THANH, StringComparison.OrdinalIgnoreCase) || t.Equals("Hoàn thành", StringComparison.OrdinalIgnoreCase))
                return TRANG_THAI_YEU_CAU_HOAN_THANH;
            if (t.Equals(TRANG_THAI_YEU_CAU_TU_CHOI, StringComparison.OrdinalIgnoreCase) || t.Equals("Từ chối", StringComparison.OrdinalIgnoreCase))
                return TRANG_THAI_YEU_CAU_TU_CHOI;
            return t;
        }

        public static string ToDisplayTrangThaiYeuCau(string? code)
        {
            if (string.IsNullOrWhiteSpace(code)) return "";
            return ToCodeTrangThaiYeuCau(code) switch
            {
                TRANG_THAI_YEU_CAU_MOI => "Mới gửi",
                TRANG_THAI_YEU_CAU_DANG_XU_LY => "Đang xử lý",
                TRANG_THAI_YEU_CAU_HOAN_THANH => "Hoàn thành",
                TRANG_THAI_YEU_CAU_TU_CHOI => "Từ chối",
                _ => code
            };
        }

        public static string ToCodeLoaiThongBao(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return LOAI_THONG_BAO_TOAN_TOA_NHA;
            string t = input.Trim();
            if (t.Equals(LOAI_THONG_BAO_TOAN_TOA_NHA, StringComparison.OrdinalIgnoreCase) || t.Equals("Toàn tòa nhà", StringComparison.OrdinalIgnoreCase))
                return LOAI_THONG_BAO_TOAN_TOA_NHA;
            if (t.Equals(LOAI_THONG_BAO_THEO_PHONG, StringComparison.OrdinalIgnoreCase) || t.Equals("Theo phòng", StringComparison.OrdinalIgnoreCase))
                return LOAI_THONG_BAO_THEO_PHONG;
            return t;
        }

        public static string ToDisplayLoaiThongBao(string? code)
        {
            if (string.IsNullOrWhiteSpace(code)) return "";
            return ToCodeLoaiThongBao(code) switch
            {
                LOAI_THONG_BAO_TOAN_TOA_NHA => "Toàn tòa nhà",
                LOAI_THONG_BAO_THEO_PHONG => "Theo phòng",
                _ => code
            };
        }

        public static string NormalizeLoaiPhong(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "Phòng Đơn";
            string t = input.Trim();
            if (t.Equals("Phong Don", StringComparison.OrdinalIgnoreCase) || t.Equals("Phòng Đơn", StringComparison.OrdinalIgnoreCase) || t.Equals("Phòng đơn", StringComparison.OrdinalIgnoreCase))
                return "Phòng Đơn";
            if (t.Equals("Phong Doi", StringComparison.OrdinalIgnoreCase) || t.Equals("Phòng Đôi", StringComparison.OrdinalIgnoreCase) || t.Equals("Phòng đôi", StringComparison.OrdinalIgnoreCase))
                return "Phòng Đôi";
            if (t.Equals("Studio", StringComparison.OrdinalIgnoreCase))
                return "Studio";
            if (t.Equals("Phong VIP", StringComparison.OrdinalIgnoreCase) || t.Equals("Phòng VIP", StringComparison.OrdinalIgnoreCase))
                return "Phòng VIP";
            return t;
        }

        public static string NormalizeTinhTrangThietBi(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "Tốt";
            string t = input.Trim();
            if (t.Equals("Tot", StringComparison.OrdinalIgnoreCase) || t.Equals("Tốt", StringComparison.OrdinalIgnoreCase))
                return "Tốt";
            if (t.Equals("Hong", StringComparison.OrdinalIgnoreCase) || t.Equals("Hỏng", StringComparison.OrdinalIgnoreCase))
                return "Hỏng";
            if (t.Equals("BaoTri", StringComparison.OrdinalIgnoreCase) || t.Equals("Bao Tri", StringComparison.OrdinalIgnoreCase) || t.Equals("BảoTrì", StringComparison.OrdinalIgnoreCase) || t.Equals("Bảo trì", StringComparison.OrdinalIgnoreCase))
                return "Bảo trì";
            return t;
        }

        public static string NormalizeGioiTinh(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "Nam";
            string t = input.Trim();
            if (t.Equals("Nu", StringComparison.OrdinalIgnoreCase) || t.Equals("Nữ", StringComparison.OrdinalIgnoreCase))
                return "Nữ";
            if (t.Equals("Nam", StringComparison.OrdinalIgnoreCase))
                return "Nam";
            return t;
        }

        // ===== BIỂU GIÁ ĐIỆN BẬC THANG (EVN) =====
        /// <summary>
        /// Giới hạn trên của từng bậc thang điện (kWh).
        /// Bậc 1: 0-50, Bậc 2: 51-100, Bậc 3: 101-200, Bậc 4: 201-300, Bậc 5: 301-400, Bậc 6: 401+
        /// </summary>
        public static readonly int[] DIEN_BAC_THANG_GIOI_HAN = { 50, 100, 200, 300, 400, int.MaxValue };

        /// <summary>
        /// Đơn giá điện theo từng bậc thang (VND/kWh) - theo biểu giá EVN.
        /// Bậc 1: 1.893đ, Bậc 2: 1.956đ, Bậc 3: 2.271đ, Bậc 4: 2.860đ, Bậc 5: 3.197đ, Bậc 6: 3.302đ
        /// </summary>
        public static readonly decimal[] DIEN_BAC_THANG_DON_GIA = { 1893m, 1956m, 2271m, 2860m, 3197m, 3302m };

        // ===== ĐƠN GIÁ NƯỚC =====
        /// <summary>Đơn giá nước (VND/m³)</summary>
        public const decimal DON_GIA_NUOC = 15000m;

        // ===== BẢO MẬT =====
        /// <summary>Số lần đăng nhập sai tối đa trước khi khóa tài khoản</summary>
        public const int MAX_LOGIN_ATTEMPTS = 5;
    }
}
