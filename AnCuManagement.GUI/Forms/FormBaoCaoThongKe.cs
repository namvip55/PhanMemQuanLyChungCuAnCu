using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using AnCuManagement.BLL;
using AnCuManagement.Common;
using AnCuManagement.DTO;

namespace AnCuManagement.GUI.Forms
{
    public partial class FormBaoCaoThongKe : Form
    {
        private readonly BaoCaoThongKeBLL _bll = new();
        private readonly TaiKhoanDTO? _currentUser;
        private DataTable? _dtDoanhThuNam;

        public FormBaoCaoThongKe() : this(null)
        {
        }

        public FormBaoCaoThongKe(TaiKhoanDTO? currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
        }

        private void FormBaoCaoThongKe_Load(object sender, EventArgs e)
        {
            try
            {
                int currentMonth = DateTime.Now.Month;
                int currentYear = DateTime.Now.Year;

                nudThangDT.Value = currentMonth;
                nudNamDT.Value = currentYear;

                nudThangCN.Value = currentMonth;
                nudNamCN.Value = currentYear;

                dgvPhong.CellFormatting -= dgvPhong_CellFormatting;
                dgvPhong.CellFormatting += dgvPhong_CellFormatting;

                LoadDashboard();
                LoadDoanhThu((int)nudThangDT.Value, (int)nudNamDT.Value);
                LoadCongNo((int)nudThangCN.Value, (int)nudNamCN.Value);
                LoadPhongKhach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp báo cáo thống kê: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDashboard()
        {
            try
            {
                // 1. Tỷ lệ lấp đầy phòng (UC8.2)
                var (tongPhong, phongDangThue, tyLe) = _bll.TinhTyLeLapDay();
                cardTyLeLapDay.Value = $"{tyLe}%";
                cardTyLeLapDay.SubText = $"{phongDangThue}/{tongPhong} căn hộ đang thuê";

                // 2. Doanh thu tháng hiện tại
                int thang = DateTime.Now.Month;
                int nam = DateTime.Now.Year;
                DataTable dtDoanhThu = _bll.BaoCaoDoanhThu(thang, nam);
                decimal tongDoanhThu = 0;
                foreach (DataRow row in dtDoanhThu.Rows)
                {
                    object? valObj = row.Table.Columns.Contains("DaThu") && Convert.ToDecimal(row["DaThu"] ?? 0) > 0 ? row["DaThu"] :
                                    (row.Table.Columns.Contains("TongDoanhThu") ? row["TongDoanhThu"] :
                                    (row.Table.Columns.Contains("TongTien") ? row["TongTien"] : null));
                    if (valObj != null && decimal.TryParse(valObj.ToString(), out decimal tien))
                    {
                        tongDoanhThu += tien;
                    }
                }

                // Nếu tháng hiện tại chưa có phát sinh doanh thu (đầu tháng), hiển thị kỳ thu gần nhất
                if (tongDoanhThu == 0)
                {
                    int thangTruoc = thang > 1 ? thang - 1 : 12;
                    int namTruoc = thang > 1 ? nam : nam - 1;
                    DataTable dtDoanhThuTruoc = _bll.BaoCaoDoanhThu(thangTruoc, namTruoc);
                    decimal dtTruoc = 0;
                    foreach (DataRow row in dtDoanhThuTruoc.Rows)
                    {
                        object? valObj = row.Table.Columns.Contains("DaThu") && Convert.ToDecimal(row["DaThu"] ?? 0) > 0 ? row["DaThu"] :
                                        (row.Table.Columns.Contains("TongDoanhThu") ? row["TongDoanhThu"] : null);
                        if (valObj != null && decimal.TryParse(valObj.ToString(), out decimal tien))
                        {
                            dtTruoc += tien;
                        }
                    }

                    if (dtTruoc > 0)
                    {
                        tongDoanhThu = dtTruoc;
                        cardDoanhThu.SubText = $"Tháng {thangTruoc}/{namTruoc} gần nhất";
                    }
                    else
                    {
                        cardDoanhThu.SubText = $"Doanh thu tháng {thang}/{nam}";
                    }
                }
                else
                {
                    cardDoanhThu.SubText = $"Doanh thu tháng {thang}/{nam}";
                }

                cardDoanhThu.Value = FormatHelper.FormatCurrency(tongDoanhThu);

                // 3. Công nợ
                DataTable dtCongNo = _bll.BaoCaoCongNo(null, null);
                decimal tongCongNo = 0;
                foreach (DataRow row in dtCongNo.Rows)
                {
                    if (row.Table.Columns.Contains("ConNo") && row["ConNo"] != null && decimal.TryParse(row["ConNo"].ToString(), out decimal no))
                    {
                        tongCongNo += no;
                    }
                    else if (row.Table.Columns.Contains("TongTien") && row["TongTien"] != null && decimal.TryParse(row["TongTien"].ToString(), out decimal tt))
                    {
                        tongCongNo += tt;
                    }
                }
                cardCongNo.Value = FormatHelper.FormatCurrency(tongCongNo);
                cardCongNo.SubText = $"{dtCongNo.Rows.Count} căn hộ chưa tất toán";

                // 4. Số lượng cư dân (UC8.4)
                DataTable dtKhach = _bll.BaoCaoKhachThue();
                if (dtKhach.Rows.Count > 0 && dtKhach.Columns.Contains("TongKhachThue"))
                {
                    cardKhachThue.Value = $"{dtKhach.Rows[0]["TongKhachThue"]} cư dân";
                }
                else
                {
                    cardKhachThue.Value = $"{dtKhach.Rows.Count} cư dân";
                }
                cardKhachThue.SubText = "Đang lưu trú tại chung cư";

                // 5. Thống kê doanh thu 12 tháng
                _dtDoanhThuNam = _bll.ThongKeDoanhThuTheoThang(nam);
                dgvDoanhThuNam.DataSource = _dtDoanhThuNam;
                FormatCurrencyColumns(dgvDoanhThuNam, "TongDoanhThu", "TongTien", "TienPhong", "TienDien", "TienNuoc", "TienDichVu");
                pnlChart?.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin Dashboard: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pnlChart_Paint(object sender, PaintEventArgs e)
        {
            try
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                int w = pnlChart.ClientSize.Width;
                int h = pnlChart.ClientSize.Height;

                g.Clear(pnlChart.BackColor);

                var titleFont = pnlChart.Font;
                var textBrush = SystemBrushes.ControlText;
                int selectedYear = (int)(nudNamDT?.Value ?? DateTime.Now.Year);
                g.DrawString($"Biểu đồ doanh thu 12 tháng (Năm {selectedYear})", titleFont, textBrush, 15, 10);

                int marginL = 55;
                int marginR = 25;
                int marginT = 45;
                int marginB = 40;

                int plotW = w - marginL - marginR;
                int plotH = h - marginT - marginB;

                if (plotW <= 50 || plotH <= 50) return;

                var axisPen = SystemPens.ControlDark;
                g.DrawLine(axisPen, marginL, marginT + plotH, marginL + plotW, marginT + plotH);
                g.DrawLine(axisPen, marginL, marginT, marginL, marginT + plotH);

                decimal[] revenues = new decimal[12];
                if (_dtDoanhThuNam != null && _dtDoanhThuNam.Rows.Count > 0)
                {
                    foreach (DataRow row in _dtDoanhThuNam.Rows)
                    {
                        if (row["Thang"] != DBNull.Value && int.TryParse(row["Thang"].ToString(), out int thang) && thang >= 1 && thang <= 12)
                        {
                            object? val = row.Table.Columns.Contains("TongDoanhThu") ? row["TongDoanhThu"] :
                                          (row.Table.Columns.Contains("TongTien") ? row["TongTien"] : null);
                            if (val != null && decimal.TryParse(val.ToString(), out decimal d))
                            {
                                revenues[thang - 1] = d;
                            }
                        }
                    }
                }

                decimal maxRev = 0;
                for (int i = 0; i < 12; i++)
                {
                    if (revenues[i] > maxRev) maxRev = revenues[i];
                }
                if (maxRev <= 0) maxRev = 50_000_000m;
                else maxRev = Math.Ceiling(maxRev / 10_000_000m) * 10_000_000m;

                var tickFont = pnlChart.Font;
                var tickBrush = SystemBrushes.ControlText;
                using var gridPen = new Pen(SystemColors.ControlDark, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };

                for (int i = 0; i <= 4; i++)
                {
                    decimal val = maxRev * i / 4;
                    int y = marginT + plotH - (int)(plotH * i / 4.0);
                    if (i > 0)
                    {
                        g.DrawLine(gridPen, marginL, y, marginL + plotW, y);
                    }
                    string label = val >= 1_000_000 ? $"{val / 1_000_000:0.#}M" : $"{val / 1_000:0}k";
                    g.DrawString(label, tickFont, tickBrush, 5, y - 7);
                }

                float barSlotW = (float)plotW / 12f;
                float barWidth = Math.Max(12, barSlotW * 0.6f);

                var barBrush = SystemBrushes.ControlDark;
                var valFont = pnlChart.Font;

                for (int i = 0; i < 12; i++)
                {
                    float barX = marginL + i * barSlotW + (barSlotW - barWidth) / 2f;
                    float barH = (float)((double)revenues[i] / (double)maxRev * plotH);
                    float barY = marginT + plotH - barH;

                    g.FillRectangle(barBrush, barX, barY, barWidth, barH);
                    g.DrawRectangle(SystemPens.ControlText, barX, barY, barWidth, barH);

                    string monthLabel = $"T{i + 1}";
                    var sizeM = g.MeasureString(monthLabel, tickFont);
                    g.DrawString(monthLabel, tickFont, tickBrush, barX + (barWidth - sizeM.Width) / 2f, marginT + plotH + 5);

                    if (revenues[i] > 0)
                    {
                        string valStr = revenues[i] >= 1_000_000 ? $"{revenues[i] / 1_000_000:0.#}M" : $"{revenues[i] / 1_000:0}k";
                        var sizeV = g.MeasureString(valStr, valFont);
                        g.DrawString(valStr, valFont, textBrush, barX + (barWidth - sizeV.Width) / 2f, barY - sizeV.Height - 2);
                    }
                }
            }
            catch
            {
                // Ignore transient GDI drawing exceptions during resize
            }
        }

        private void LoadDoanhThu(int thang, int nam)
        {
            try
            {
                DataTable dt = _bll.BaoCaoDoanhThu(thang, nam);
                dgvDoanhThu.DataSource = dt;
                FormatCurrencyColumns(dgvDoanhThu, "TongDoanhThu", "TongTien", "TongTienPhong", "TongTienDien", "TongTienNuoc", "TongTienDichVu", "DaThu", "ConNo");

                decimal tongTien = 0;
                foreach (DataRow row in dt.Rows)
                {
                    object? valObj = row.Table.Columns.Contains("TongDoanhThu") ? row["TongDoanhThu"] :
                                    (row.Table.Columns.Contains("TongTien") ? row["TongTien"] : null);
                    if (valObj != null && decimal.TryParse(valObj.ToString(), out decimal val))
                    {
                        tongTien += val;
                    }
                }
                lblTongDoanhThu.Text = $"Tổng cộng: {FormatHelper.FormatCurrency(tongTien)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo doanh thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCongNo(int? thang, int? nam)
        {
            try
            {
                DataTable dt = _bll.BaoCaoCongNo(thang, nam);
                dgvCongNo.DataSource = dt;
                FormatCurrencyColumns(dgvCongNo, "TongTien", "DaThanhToan", "ConNo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo công nợ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatCurrencyColumns(DataGridView dgv, params string[] columnNames)
        {
            foreach (string col in columnNames)
            {
                if (dgv.Columns.Contains(col))
                {
                    dgv.Columns[col].DefaultCellStyle.Format = "#,##0 đ";
                    dgv.Columns[col].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        private void LoadPhongKhach()
        {
            try
            {
                dgvPhong.DataSource = _bll.BaoCaoTinhTrangPhong();
                if (dgvPhong.Columns.Contains("TrangThai"))
                {
                    dgvPhong.Columns["TrangThai"].HeaderText = "Trạng thái";
                    dgvPhong.Columns["TrangThai"].MinimumWidth = 120;
                }
                if (dgvPhong.Columns.Contains("SoLuong"))
                {
                    dgvPhong.Columns["SoLuong"].HeaderText = "Số lượng";
                    dgvPhong.Columns["SoLuong"].MinimumWidth = 90;
                }
                if (dgvPhong.Columns.Contains("TyLePhanTram"))
                {
                    dgvPhong.Columns["TyLePhanTram"].HeaderText = "Tỷ lệ (%)";
                    dgvPhong.Columns["TyLePhanTram"].MinimumWidth = 90;
                }

                dgvKhach.DataSource = _bll.BaoCaoKhachThue();
                if (dgvKhach.Columns.Contains("TongKhachThue"))
                {
                    dgvKhach.Columns["TongKhachThue"].HeaderText = "Tổng khách thuê";
                    dgvKhach.Columns["TongKhachThue"].MinimumWidth = 115;
                }
                if (dgvKhach.Columns.Contains("TongChuHo"))
                {
                    dgvKhach.Columns["TongChuHo"].HeaderText = "Tổng chủ hộ";
                    dgvKhach.Columns["TongChuHo"].MinimumWidth = 100;
                }
                if (dgvKhach.Columns.Contains("SoNam"))
                {
                    dgvKhach.Columns["SoNam"].HeaderText = "Số nam";
                    dgvKhach.Columns["SoNam"].MinimumWidth = 75;
                }
                if (dgvKhach.Columns.Contains("SoNu"))
                {
                    dgvKhach.Columns["SoNu"].HeaderText = "Số nữ";
                    dgvKhach.Columns["SoNu"].MinimumWidth = 75;
                }
                if (dgvKhach.Columns.Contains("KhachMoiThangNay"))
                {
                    dgvKhach.Columns["KhachMoiThangNay"].HeaderText = "Khách mới (30 ngày)";
                    dgvKhach.Columns["KhachMoiThangNay"].MinimumWidth = 135;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục phòng và khách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvPhong_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value) return;
            if (dgvPhong.Columns[e.ColumnIndex].Name == "TrangThai")
            {
                e.Value = AppConstants.ToDisplayTrangThaiPhong(e.Value.ToString());
                e.FormattingApplied = true;
            }
        }

        private void btnLamMoiDashboard_Click(object sender, EventArgs e)
        {
            LoadDashboard();
        }

        private void btnXemDT_Click(object sender, EventArgs e)
        {
            LoadDoanhThu((int)nudThangDT.Value, (int)nudNamDT.Value);
        }

        private void btnXuatExcelDT_Click(object sender, EventArgs e)
        {
            ExportGridToExcel(dgvDoanhThu, $"BaoCaoDoanhThu_{nudThangDT.Value}_{nudNamDT.Value}.xlsx", "DoanhThu");
        }

        private void btnXemCN_Click(object sender, EventArgs e)
        {
            LoadCongNo((int)nudThangCN.Value, (int)nudNamCN.Value);
        }

        private void btnXuatExcelCN_Click(object sender, EventArgs e)
        {
            ExportGridToExcel(dgvCongNo, $"BaoCaoCongNo_{nudThangCN.Value}_{nudNamCN.Value}.xlsx", "CongNo");
        }

        private void btnXuatExcelPhong_Click(object sender, EventArgs e)
        {
            ExportGridToExcel(dgvPhong, "BaoCaoTinhTrangPhong.xlsx", "TinhTrangPhong");
        }

        private void btnXuatExcelKhach_Click(object sender, EventArgs e)
        {
            ExportGridToExcel(dgvKhach, "BaoCaoDanhSachCuDan.xlsx", "DanhSachCuDan");
        }

        private void ExportGridToExcel(DataGridView dgv, string defaultFileName, string sheetName)
        {
            try
            {
                if (dgv.DataSource is not DataTable dt || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất Excel!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using SaveFileDialog sfd = new()
                {
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FileName = defaultFileName
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    ExcelExportHelper.ExportDataTableToExcel(dt, sfd.FileName, sheetName);
                    MessageBox.Show($"Xuất báo cáo Excel thành công!\nFile: {sfd.FileName}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất file Excel: " + ex.Message, "Lỗi xuất báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
