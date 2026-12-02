using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using AnCuManagement.BLL;
using AnCuManagement.Common;
using AnCuManagement.DTO;

namespace AnCuManagement.GUI.Forms
{
    /// <summary>
    /// Giao diện Quản lý hóa đơn tháng, đối soát công nợ & thu tiền (UC6.1 - UC6.5)
    /// Do Nguyễn Văn Tiến (MSSV: 24810310274) phụ trách thiết kế & lập trình.
    /// </summary>
    public partial class FormHoaDonThanhToan : Form
    {
        private readonly HoaDonThanhToanBLL _bll = new();
        private readonly PhongBLL _phongBLL = new();
        private readonly KhachThueBLL _khachThueBLL = new();
        private readonly TaiKhoanDTO? _currentUser;
        private int _selectedMaHoaDon = 0;
        private string _selectedSoPhong = "";
        private decimal _selectedTongTien = 0;
        private decimal _selectedConNo = 0;

        public FormHoaDonThanhToan(TaiKhoanDTO? currentUser = null)
        {
            InitializeComponent();
            _currentUser = currentUser;
        }

        private void FormHoaDonThanhToan_Load(object? sender, EventArgs e)
        {
            nudThang.Value = DateTime.Now.Month;
            nudNam.Value = DateTime.Now.Year;
            nudLocThang.Value = DateTime.Now.Month;
            nudLocNam.Value = DateTime.Now.Year;
            cboLocTrangThai.SelectedIndex = 0;
            cboHinhThuc.SelectedIndex = 0;

            if (_currentUser != null)
            {
                txtNguoiThu.Text = _currentUser.HoTen;
                if (_currentUser.QuyenHan == AppConstants.QUYEN_KHACH_THUE)
                {
                    grpLapHoaDon.Visible = false;
                    grpThuTien.Visible = false;
                }
            }

            LoadPhongCombo();
            LoadHoaDonList();
        }

        private void LoadPhongCombo()
        {
            try
            {
                DataTable dt = _phongBLL.GetAllPhong();
                cboPhong.DisplayMember = "SoPhong";
                cboPhong.ValueMember = "MaPhong";
                cboPhong.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadHoaDonList(int? thang = null, int? nam = null, string? trangThai = null)
        {
            try
            {
                DataTable dt = _bll.GetAllHoaDon(thang, nam, trangThai);

                // Nếu là khách thuê, chỉ hiển thị đúng hóa đơn của phòng khách đang ở
                if (_currentUser != null && _currentUser.QuyenHan == AppConstants.QUYEN_KHACH_THUE && _currentUser.MaKhachThue.HasValue)
                {
                    int maPhong = _khachThueBLL.LayMaPhongCuaKhach(_currentUser.MaKhachThue.Value);
                    DataView dv = dt.DefaultView;
                    dv.RowFilter = $"MaPhong = {maPhong}";
                    dt = dv.ToTable();
                }

                dgvHoaDon.DataSource = dt;
                FormatHoaDonGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatHoaDonGrid()
        {
            if (dgvHoaDon.Columns.Count == 0) return;

            if (dgvHoaDon.Columns.Contains("MaHoaDon")) dgvHoaDon.Columns["MaHoaDon"].HeaderText = "Mã HĐ";
            if (dgvHoaDon.Columns.Contains("MaPhong")) dgvHoaDon.Columns["MaPhong"].Visible = false;
            if (dgvHoaDon.Columns.Contains("SoPhong")) dgvHoaDon.Columns["SoPhong"].HeaderText = "Phòng";
            if (dgvHoaDon.Columns.Contains("Thang")) dgvHoaDon.Columns["Thang"].HeaderText = "Tháng";
            if (dgvHoaDon.Columns.Contains("Nam")) dgvHoaDon.Columns["Nam"].HeaderText = "Năm";
            if (dgvHoaDon.Columns.Contains("TienPhong"))
            {
                dgvHoaDon.Columns["TienPhong"].HeaderText = "Tiền phòng";
                dgvHoaDon.Columns["TienPhong"].DefaultCellStyle.Format = "#,##0 đ";
            }
            if (dgvHoaDon.Columns.Contains("TienDien"))
            {
                dgvHoaDon.Columns["TienDien"].HeaderText = "Tiền điện (EVN)";
                dgvHoaDon.Columns["TienDien"].DefaultCellStyle.Format = "#,##0 đ";
            }
            if (dgvHoaDon.Columns.Contains("TienNuoc"))
            {
                dgvHoaDon.Columns["TienNuoc"].HeaderText = "Tiền nước";
                dgvHoaDon.Columns["TienNuoc"].DefaultCellStyle.Format = "#,##0 đ";
            }
            if (dgvHoaDon.Columns.Contains("TienDichVu"))
            {
                dgvHoaDon.Columns["TienDichVu"].HeaderText = "Phí DV";
                dgvHoaDon.Columns["TienDichVu"].DefaultCellStyle.Format = "#,##0 đ";
            }
            if (dgvHoaDon.Columns.Contains("TongTien"))
            {
                dgvHoaDon.Columns["TongTien"].HeaderText = "Tổng tiền (VNĐ)";
                dgvHoaDon.Columns["TongTien"].DefaultCellStyle.Format = "#,##0 đ";
                dgvHoaDon.Columns["TongTien"].DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }
            if (dgvHoaDon.Columns.Contains("DaThanhToan"))
            {
                dgvHoaDon.Columns["DaThanhToan"].HeaderText = "Đã thu (VNĐ)";
                dgvHoaDon.Columns["DaThanhToan"].DefaultCellStyle.Format = "#,##0 đ";
            }
            if (dgvHoaDon.Columns.Contains("ConNo"))
            {
                dgvHoaDon.Columns["ConNo"].HeaderText = "Còn nợ (VNĐ)";
                dgvHoaDon.Columns["ConNo"].DefaultCellStyle.Format = "#,##0 đ";
                dgvHoaDon.Columns["ConNo"].DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }
            if (dgvHoaDon.Columns.Contains("TrangThai")) dgvHoaDon.Columns["TrangThai"].HeaderText = "Trạng thái";
            if (dgvHoaDon.Columns.Contains("NgayLap"))
            {
                dgvHoaDon.Columns["NgayLap"].HeaderText = "Ngày lập";
                dgvHoaDon.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvHoaDon.Columns.Contains("GhiChu")) dgvHoaDon.Columns["GhiChu"].HeaderText = "Ghi chú";
        }

        private void dgvHoaDon_RowPrePaint(object? sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvHoaDon.Rows.Count) return;

            var row = dgvHoaDon.Rows[e.RowIndex];
            string status = row.Cells["TrangThai"].Value?.ToString() ?? "";

            if (status == AppConstants.TRANG_THAI_HOA_DON_DA_TT)
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(232, 245, 233); // Xanh lá
            }
            else if (status == AppConstants.TRANG_THAI_HOA_DON_QUA_HAN)
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 238); // Đỏ nhạt
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 225); // Vàng nhạt (Chưa TT)
            }
        }

        private void dgvHoaDon_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvHoaDon.Rows.Count) return;

            DataGridViewRow row = dgvHoaDon.Rows[e.RowIndex];
            _selectedMaHoaDon = Convert.ToInt32(row.Cells["MaHoaDon"].Value);
            _selectedSoPhong = row.Cells["SoPhong"].Value?.ToString() ?? "";
            _selectedTongTien = Convert.ToDecimal(row.Cells["TongTien"].Value ?? 0);
            _selectedConNo = Convert.ToDecimal(row.Cells["ConNo"].Value ?? 0);

            int thang = Convert.ToInt32(row.Cells["Thang"].Value ?? 1);
            int nam = Convert.ToInt32(row.Cells["Nam"].Value ?? 2025);

            lblThongTinHDChon.Text = $"HÓA ĐƠN: HD-{_selectedMaHoaDon:D5} | Phòng {_selectedSoPhong} | Kỳ: {thang:D2}/{nam} | Tổng tiền: {FormatHelper.FormatTienVND(_selectedTongTien)} | Còn nợ: {FormatHelper.FormatTienVND(_selectedConNo)}";
            txtSoTienTra.Text = _selectedConNo > 0 ? _selectedConNo.ToString("N0") : _selectedTongTien.ToString("N0");
            txtGhiChuTT.Text = $"Thanh toán tiền nhà tháng {thang:D2}/{nam} phòng {_selectedSoPhong}";

            // Tải chi tiết và lịch sử thanh toán
            LoadChiTietVaLichSu();
        }

        private void LoadChiTietVaLichSu()
        {
            if (_selectedMaHoaDon <= 0) return;

            try
            {
                DataTable dtChiTiet = _bll.GetChiTietHoaDon(_selectedMaHoaDon);
                dgvChiTiet.DataSource = dtChiTiet;
                if (dgvChiTiet.Columns.Contains("MaChiTietHD")) dgvChiTiet.Columns["MaChiTietHD"].Visible = false;
                if (dgvChiTiet.Columns.Contains("MaHoaDon")) dgvChiTiet.Columns["MaHoaDon"].Visible = false;
                if (dgvChiTiet.Columns.Contains("TenKhoanThu")) dgvChiTiet.Columns["TenKhoanThu"].HeaderText = "Nội dung khoản thu";
                if (dgvChiTiet.Columns.Contains("SoLuong")) dgvChiTiet.Columns["SoLuong"].HeaderText = "Số lượng";
                if (dgvChiTiet.Columns.Contains("DonGia"))
                {
                    dgvChiTiet.Columns["DonGia"].HeaderText = "Đơn giá (VNĐ)";
                    dgvChiTiet.Columns["DonGia"].DefaultCellStyle.Format = "#,##0 đ";
                }
                if (dgvChiTiet.Columns.Contains("ThanhTien"))
                {
                    dgvChiTiet.Columns["ThanhTien"].HeaderText = "Thành tiền (VNĐ)";
                    dgvChiTiet.Columns["ThanhTien"].DefaultCellStyle.Format = "#,##0 đ";
                    dgvChiTiet.Columns["ThanhTien"].DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }

                DataTable dtThanhToan = _bll.GetThanhToanTheoHoaDon(_selectedMaHoaDon);
                dgvLichSuThanhToan.DataSource = dtThanhToan;
                if (dgvLichSuThanhToan.Columns.Contains("MaThanhToan")) dgvLichSuThanhToan.Columns["MaThanhToan"].HeaderText = "Mã phiếu";
                if (dgvLichSuThanhToan.Columns.Contains("MaHoaDon")) dgvLichSuThanhToan.Columns["MaHoaDon"].Visible = false;
                if (dgvLichSuThanhToan.Columns.Contains("NgayThanhToan"))
                {
                    dgvLichSuThanhToan.Columns["NgayThanhToan"].HeaderText = "Thời gian thu";
                    dgvLichSuThanhToan.Columns["NgayThanhToan"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dgvLichSuThanhToan.Columns.Contains("SoTienTra"))
                {
                    dgvLichSuThanhToan.Columns["SoTienTra"].HeaderText = "Số tiền nộp (VNĐ)";
                    dgvLichSuThanhToan.Columns["SoTienTra"].DefaultCellStyle.Format = "#,##0 đ";
                    dgvLichSuThanhToan.Columns["SoTienTra"].DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
                if (dgvLichSuThanhToan.Columns.Contains("HinhThucThanhToan")) dgvLichSuThanhToan.Columns["HinhThucThanhToan"].HeaderText = "Hình thức";
                if (dgvLichSuThanhToan.Columns.Contains("NguoiThu")) dgvLichSuThanhToan.Columns["NguoiThu"].HeaderText = "Người lập phiếu";
                if (dgvLichSuThanhToan.Columns.Contains("GhiChu")) dgvLichSuThanhToan.Columns["GhiChu"].HeaderText = "Ghi chú";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLapHoaDon_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cboPhong.SelectedValue == null || !int.TryParse(cboPhong.SelectedValue.ToString(), out int maPhong))
                {
                    MessageBox.Show("Vui lòng chọn phòng cần lập hóa đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int thang = (int)nudThang.Value;
                int nam = (int)nudNam.Value;

                var (success, message, maHD) = _bll.LapHoaDonThang(maPhong, thang, nam);
                MessageBox.Show(message, "Thông báo (UC6.1)", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (success)
                {
                    LoadHoaDonList();
                    _selectedMaHoaDon = maHD;
                    tabControl1.SelectedTab = tabThanhToan;
                    LoadChiTietVaLichSu();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lập hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXacNhanThanhToan_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_selectedMaHoaDon <= 0)
                {
                    MessageBox.Show("Vui lòng chọn hóa đơn cần xác nhận thanh toán tại Tab 1.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtSoTienTra.Text.Replace(".", "").Replace(",", "").Trim(), out decimal soTien) || soTien <= 0)
                {
                    MessageBox.Show("Vui lòng nhập số tiền thanh toán hợp lệ lớn hơn 0.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var tt = new ThanhToanDTO
                {
                    MaHoaDon = _selectedMaHoaDon,
                    SoTienTra = soTien,
                    HinhThucThanhToan = cboHinhThuc.SelectedItem?.ToString() ?? AppConstants.HINH_THUC_TIEN_MAT,
                    NguoiThu = txtNguoiThu.Text.Trim(),
                    GhiChu = txtGhiChuTT.Text.Trim()
                };

                var (success, message, id) = _bll.XacNhanThanhToan(tt);
                MessageBox.Show(message, "Thông báo (UC6.4)", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (success)
                {
                    LoadHoaDonList();
                    LoadChiTietVaLichSu();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xác nhận thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInPhieuThu_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_selectedMaHoaDon <= 0)
                {
                    MessageBox.Show("Vui lòng chọn hóa đơn cần in phiếu thu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string soTien = txtSoTienTra.Text;
                string hinhThuc = cboHinhThuc.Text;
                string nguoiThu = txtNguoiThu.Text;
                string ghiChu = txtGhiChuTT.Text;

                string phieuThu = $@"BỘ CÔNG THƯƠNG - TRƯỜNG ĐH ĐIỆN LỰC
BAN QUẢN LÝ CHUNG CƯ AN CƯ
Địa chỉ: 235 Hoàng Quốc Việt, Cổ Nhuế, Bắc Từ Liêm, Hà Nội
--------------------------------------------------------------
PHIẾU THU TIỀN NHÀ & DỊCH VỤ
Mã phiếu: PT-{DateTime.Now:yyyyMMdd}-{_selectedMaHoaDon:D4}
Ngày thu: {DateTime.Now:dd/MM/yyyy HH:mm}

Căn hộ thanh toán: {_selectedSoPhong}
Hóa đơn số: HD-{_selectedMaHoaDon:D5}
Số tiền thanh toán: {soTien} VNĐ
Hình thức thanh toán: {hinhThuc}
Nội dung: {ghiChu}

Người nộp tiền                                 Người lập phiếu thu
(Ký và ghi rõ họ tên)                         (Ký và ghi rõ họ tên)
                                               {nguoiThu}";

                using var dlg = new Form();
                dlg.Text = $"Phiếu thu tiền - HD {_selectedMaHoaDon} (UC6.5)";
                dlg.Size = new Size(700, 560);
                dlg.StartPosition = FormStartPosition.CenterParent;

                var pnlTopPrint = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 45,
                    BackColor = System.Drawing.Color.FromArgb(245, 247, 250),
                    Padding = new Padding(5)
                };

                var btnPrint = new Button
                {
                    Text = "🖨 In / Lưu PDF",
                    BackColor = System.Drawing.Color.FromArgb(0, 150, 136),
                    ForeColor = System.Drawing.Color.White,
                    Font = new System.Drawing.Font("Segoe UI", 9.5f, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    Size = new System.Drawing.Size(140, 32),
                    Location = new System.Drawing.Point(10, 6),
                    Cursor = Cursors.Hand
                };

                btnPrint.Click += (s, ev) =>
                {
                    try
                    {
                        using var printDoc = new System.Drawing.Printing.PrintDocument();
                        printDoc.DocumentName = $"PhieuThu_HD{_selectedMaHoaDon:D5}";
                        printDoc.PrintPage += (ps, pev) =>
                        {
                            using var font = new System.Drawing.Font("Courier New", 11.5f);
                            pev.Graphics?.DrawString(phieuThu, font, Brushes.Black, pev.MarginBounds);
                        };

                        using var printDlg = new PrintDialog();
                        printDlg.Document = printDoc;
                        printDlg.UseEXDialog = true;
                        if (printDlg.ShowDialog(dlg) == DialogResult.OK)
                        {
                            printDoc.Print();
                            MessageBox.Show("Lệnh in phiếu thu đã được gửi thành công (hoặc file PDF đã xuất lưu)!", "In phiếu thu (UC6.5)", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception exPrint)
                    {
                        MessageBox.Show("Lỗi in phiếu thu: " + exPrint.Message, "Lỗi in ấn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                pnlTopPrint.Controls.Add(btnPrint);

                var rtb = new RichTextBox
                {
                    Dock = DockStyle.Fill,
                    Text = phieuThu,
                    Font = new Font("Courier New", 11F),
                    ReadOnly = true
                };

                dlg.Controls.Add(rtb);
                dlg.Controls.Add(pnlTopPrint);
                dlg.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị phiếu thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoc_Click(object? sender, EventArgs e)
        {
            try
            {
                string? trangThai = null;
                if (cboLocTrangThai.SelectedIndex == 1) trangThai = AppConstants.TRANG_THAI_HOA_DON_CHUA_TT;
                else if (cboLocTrangThai.SelectedIndex == 2) trangThai = AppConstants.TRANG_THAI_HOA_DON_DA_TT;
                else if (cboLocTrangThai.SelectedIndex == 3) trangThai = AppConstants.TRANG_THAI_HOA_DON_QUA_HAN;

                int thang = (int)nudLocThang.Value;
                int nam = (int)nudLocNam.Value;

                LoadHoaDonList(thang, nam, trangThai);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lọc danh sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTatCa_Click(object? sender, EventArgs e)
        {
            try
            {
                cboLocTrangThai.SelectedIndex = 0;
                LoadHoaDonList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải toàn bộ danh sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
