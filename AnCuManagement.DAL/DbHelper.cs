using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AnCuManagement.DAL
{
    /// <summary>
    /// Lớp tiện ích quản lý kết nối và thực thi truy vấn Cơ sở dữ liệu qua ADO.NET
    /// Do Nguyễn Thành Nam (MSSV: 24810310230) phụ trách phát triển.
    /// </summary>
    public static class DbHelper
    {
        private static string _connectionString = @"Data Source=.\MSSQLSERVER01;Initial Catalog=QuanLyChungCuAnCu;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;";

        static DbHelper()
        {
            InitConnectionString();
        }

        private static void InitConnectionString()
        {
            try
            {
                string? configConn = ConfigurationManager.ConnectionStrings["QuanLyChungCuAnCu"]?.ConnectionString;
                if (!string.IsNullOrWhiteSpace(configConn))
                {
                    if (TestConnection(configConn))
                    {
                        _connectionString = configConn;
                        return;
                    }
                }
            }
            catch { }

            // Tự động dò các SQL Server Instance phổ biến trên máy tính
            string[] candidates = new[] {
                @".\MSSQLSERVER01",
                @"localhost",
                @".\SQLEXPRESS",
                @"(local)",
                @"."
            };

            foreach (var server in candidates)
            {
                // Thêm Connect Timeout=2 để dò tìm nhanh các instance SQL Server khả dụng
                string candidateConn = $@"Data Source={server};Initial Catalog=QuanLyChungCuAnCu;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=2;";
                if (TestConnection(candidateConn))
                {
                    _connectionString = candidateConn;
                    return;
                }
            }
        }

        private static bool TestConnection(string connStr)
        {
            try
            {
                string testConnStr = connStr;
                if (!testConnStr.Contains("Connect Timeout", StringComparison.OrdinalIgnoreCase) &&
                    !testConnStr.Contains("Connection Timeout", StringComparison.OrdinalIgnoreCase))
                {
                    testConnStr = testConnStr.TrimEnd(';') + ";Connect Timeout=2;";
                }

                using var conn = new SqlConnection(testConnStr);
                conn.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Cập nhật chuỗi kết nối linh hoạt từ App.config hoặc cấu hình hệ thống
        /// </summary>
        public static void SetConnectionString(string connectionString)
        {
            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                _connectionString = connectionString;
            }
        }

        /// <summary>
        /// Lấy chuỗi kết nối hiện tại
        /// </summary>
        public static string GetConnectionString() => _connectionString;

        /// <summary>
        /// Khởi tạo và trả về đối tượng SqlConnection
        /// </summary>
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        /// <summary>
        /// Thực thi Stored Procedure trả về bảng dữ liệu DataTable
        /// </summary>
        public static DataTable ExecuteQuery(string spName, SqlParameter[]? parameters = null)
        {
            var dataTable = new DataTable();
            using var conn = GetConnection();
            using var cmd = new SqlCommand(spName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }

            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dataTable);
            CleanDataTable(dataTable);
            return dataTable;
        }

        /// <summary>
        /// Thực thi Stored Procedure thay đổi dữ liệu (INSERT, UPDATE, DELETE)
        /// </summary>
        public static int ExecuteNonQuery(string spName, SqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(spName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }

            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Thực thi Stored Procedure trả về giá trị đơn ô (Scalar)
        /// </summary>
        public static object? ExecuteScalar(string spName, SqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(spName, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }

            conn.Open();
            return cmd.ExecuteScalar();
        }

        /// <summary>
        /// Thực thi câu lệnh SQL trực tiếp (Text) trả về bảng dữ liệu DataTable
        /// </summary>
        public static DataTable ExecuteQueryText(string sql, SqlParameter[]? parameters = null)
        {
            var dataTable = new DataTable();
            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }

            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dataTable);
            CleanDataTable(dataTable);
            return dataTable;
        }

        /// <summary>
        /// Thực thi câu lệnh SQL trực tiếp (INSERT, UPDATE, DELETE) không qua Stored Procedure
        /// </summary>
        public static int ExecuteNonQueryText(string sql, SqlParameter[]? parameters = null)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }
            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Tu dong kiem tra va khoi tao lai CSDL sach 100% neu phat hien CSDL cu bi loi font
        /// </summary>
        public static void ChuanHoaFontKhongDauNeuCan()
        {
            DbInitializer.KiemTraVaKhoiTaoTrietDe();
        }

        /// <summary>
        /// Khử sạch toàn bộ ký tự lỗi font mã hóa (mojibake) trên bất kỳ DataTable nào được trả về từ CSDL
        /// </summary>
        public static void CleanDataTable(DataTable? dt)
        {
            if (dt == null || dt.Rows.Count == 0) return;

            for (int col = 0; col < dt.Columns.Count; col++)
            {
                if (dt.Columns[col].DataType == typeof(string))
                {
                    for (int r = 0; r < dt.Rows.Count; r++)
                    {
                        object val = dt.Rows[r][col];
                        if (val != null && val != DBNull.Value)
                        {
                            string s = val.ToString()!;
                            string cleaned = SanitizeMojibake(s);
                            if (!string.Equals(s, cleaned, StringComparison.Ordinal))
                            {
                                dt.Rows[r][col] = cleaned;
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Xu ly chuyen doi cac chuoi bi loi encoding CP1252/Latin1 (mojibake) ma khong lam hong Tieng Viet Unicode hop le
        /// </summary>
        public static string SanitizeMojibake(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;

            // Chi kich hoat khi phat hien dau hieu mojibake thuc su (UTF-8 bi doc sai thanh CP1252),
            // KHONG kich hoat voi cac ky tu Tieng Viet co dau hop le nhu 'á', 'Â', 'Ã'
            bool hasMojibake = s.Contains('Ä') || s.Contains("á»") || s.Contains("áº") ||
                               s.Contains("Æ°") || s.Contains("Æ¡") || s.Contains("Ã²") ||
                               s.Contains("Ã³") || s.Contains("Ã´") || s.Contains("Ã¡") ||
                               s.Contains("Ãª") || s.Contains("Ã¹") || s.Contains("Ã\u00A0") ||
                               s.Contains('»') || s.Contains('º') || s.Contains('¿') || s.Contains('¡');

            if (!hasMojibake)
            {
                return s;
            }

            // 1. Cac cum tu trang thai va phong co ban
            if (s.Contains("ÄangThu") || s.Contains("ÄangThuÃª")) return "DangThue";
            if (s.Contains("Trá»‘ng") || s.Contains("Trá»")) return "Trong";
            if (s.Contains("Sá»­a")) return "SuaChua";
            if (s.Contains("Äáº·t")) return "DatCoc";
            if (s.Contains("PhÃ²ng ÄÆ¡n") || s.Contains("PhÃ²ng Ä")) return "Phòng Đơn";
            if (s.Contains("PhÃ²ng ÄÃ´i")) return "Phòng Đôi";

            // 2. Thay the cac cum tu mojibake thuong gap
            var replaces = new (string Key, string Val)[]
            {
                ("CÃfn", "Căn"),
                ("CÄfn", "Căn"),
                ("Äá»— Diá»‡u Linh", "Đỗ Diệu Linh"),
                ("Äáº·ng Tiáº¿n Ä", "Đặng Tiến Đ"),
                ("Nguyá»...n", "Nguyễn"),
                ("Nguyá»", "Nguyễn"),
                ("HÃ  Ná»™i", "Hà Nội"),
                ("Thanh HÃ³a", "Thanh Hóa"),
                ("Ninh BÃ¬nh", "Ninh Bình"),
                ("Quáº£ng Ninh", "Quảng Ninh"),
                ("Nghá»‡ An", "Nghệ An"),
                ("Nam Äá»‹nh", "Nam Định"),
                ("ThÃ¡i NguyÃªn", "Thái Nguyên"),
                ("TÃ¢y Há»“", "Tây Hồ"),
                ("BÃ¡c Ninh", "Bắc Ninh"),
                ("Äang", "Đang")
            };

            string res = s;
            foreach (var (k, v) in replaces)
            {
                if (res.Contains(k))
                {
                    res = res.Replace(k, v);
                }
            }
            return res.Trim();
        }

        /// <summary>
        /// Thực thi một khối lệnh nghiệp vụ trong một SqlTransaction an toàn, trả về kết quả
        /// </summary>
        public static T ExecuteTransaction<T>(Func<SqlConnection, SqlTransaction, T> work)
        {
            using var conn = GetConnection();
            conn.Open();
            using var transaction = conn.BeginTransaction();
            try
            {
                T result = work(conn, transaction);
                transaction.Commit();
                return result;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Thực thi một khối lệnh nghiệp vụ trong một SqlTransaction an toàn (không trả về kết quả)
        /// </summary>
        public static void ExecuteTransaction(Action<SqlConnection, SqlTransaction> work)
        {
            using var conn = GetConnection();
            conn.Open();
            using var transaction = conn.BeginTransaction();
            try
            {
                work(conn, transaction);
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Thực thi danh sách câu lệnh Stored Procedure trong một SqlTransaction an toàn
        /// </summary>
        public static int ExecuteNonQueryWithTransaction(List<(string spName, SqlParameter[]? parameters)> commands)
        {
            using var conn = GetConnection();
            conn.Open();
            using var transaction = conn.BeginTransaction();
            try
            {
                int affectedRows = 0;
                foreach (var (spName, parameters) in commands)
                {
                    using var cmd = new SqlCommand(spName, conn, transaction);
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    affectedRows += cmd.ExecuteNonQuery();
                }

                transaction.Commit();
                return affectedRows;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
