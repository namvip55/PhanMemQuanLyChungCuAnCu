using System;
using System.Data;
using AnCuManagement.Common;
using AnCuManagement.DAL;

namespace AnCuManagement.BLL
{
    /// <summary>
    /// Tầng xử lý nghiệp vụ Báo cáo & Thống kê tài chính, vận hành (UC8)
    /// Do Nguyễn Văn Tiến (MSSV: 24810310274) phụ trách phát triển.
    /// </summary>
    public class BaoCaoThongKeBLL
    {
        private readonly BaoCaoThongKeDAL _dal = new();
        private readonly PhongDAL _phongDAL = new();

        public DataTable BaoCaoDoanhThu(int thang, int nam)
        {
            return _dal.BaoCaoDoanhThu(thang, nam);
        }

        public DataTable BaoCaoTinhTrangPhong()
        {
            return _dal.BaoCaoTinhTrangPhong();
        }

        public DataTable BaoCaoCongNo(int? thang, int? nam)
        {
            return _dal.BaoCaoCongNo(thang, nam);
        }

        public DataTable BaoCaoKhachThue()
        {
            return _dal.BaoCaoKhachThue();
        }

        public DataTable ThongKeDoanhThuTheoThang(int nam)
        {
            return _dal.ThongKeDoanhThuTheoThang(nam);
        }

        /// <summary>
        /// Tính tỷ lệ lấp đầy phòng (Occupancy Rate)
        /// </summary>
        public (int TongPhong, int PhongDangThue, decimal TyLePhanTram) TinhTyLeLapDay()
        {
            DataTable dt = _phongDAL.GetAllPhong();
            int tongPhong = dt.Rows.Count;
            if (tongPhong == 0) return (0, 0, 0);

            int phongDangThue = 0;
            foreach (DataRow row in dt.Rows)
            {
                string status = row["TrangThai"]?.ToString() ?? "";
                if (AppConstants.IsDangThue(status))
                {
                    phongDangThue++;
                }
            }

            decimal tyLe = Math.Round((decimal)phongDangThue * 100m / tongPhong, 1);
            return (tongPhong, phongDangThue, tyLe);
        }
    }
}
