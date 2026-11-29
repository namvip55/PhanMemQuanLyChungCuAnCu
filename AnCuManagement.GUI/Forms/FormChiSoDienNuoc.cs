using System;
using System.Data;
using System.Windows.Forms;
using AnCuManagement.BLL;
using AnCuManagement.Common;
using AnCuManagement.DTO;

namespace AnCuManagement.GUI.Forms
{
    /// <summary>
    /// Giao diện Ghi chốt chỉ số điện nước & Tính toán tiền điện EVN bậc thang (UC5.1, UC5.3, UC5.4)
    /// Do Lê Ngọc Quyền (MSSV: 24810310259) phụ trách thiết kế & lập trình.
    /// </summary>
    public partial class FormChiSoDienNuoc : Form
    {
        private readonly ChiSoDienNuocBLL _chiSoBLL = new();
        private readonly PhongBLL _phongBLL = new();
        private readonly DichVuBLL _dichVuBLL = new();
        private readonly KhachThueBLL _khachThueBLL = new();
        private readonly TaiKhoanDTO? _currentUser;
        private int _selectedMaChiSo = 0;

        public FormChiSoDienNuoc(TaiKhoanDTO? currentUser = null)
        {
            InitializeComponent();
            _currentUser = currentUser;
        }

        private void FormChiSoDienNuoc_Load(object? sender, EventArgs e)
        {
            nudThang.Value = DateTime.Now.Month;
            nudNam.Value = DateTime.Now.Year;
            nudLocThang.Value = DateTime.Now.Month;
            nudLocNam.Value = DateTime.Now.Year;

            if (_currentUser != null)
            {
                txtNguoiGhi.Text = _currentUser.HoTen;
                if (_currentUser.QuyenHan == AppConstants.QUYEN_KHACH_THUE)
                {
                    btnGhiChiSo.Visible = false;
                    btnCapNhat.Visible = false;
                    lblLocPhong.Visible = false;
                    cboLocPhong.Visible = false;
                    btnTatCa.Visible = false;
                    grpGhiChiSo.Enabled = false;
                }
            }

            LoadPhongCombos();
            LoadData();
        }

        private void LoadPhongCombos()
        {
            try
            {
                DataTable dt = _phongBLL.GetAllPhong();
                cboPhong.DisplayMember = "SoPhong";
                cboPhong.ValueMember = "MaPhong";
                cboPhong.DataSource = dt;

                DataTable dtLoc = dt.Copy();
                DataRow rAll = dtLoc.NewRow();
                rAll["MaPhong"] = DBNull.Value;
                rAll["SoPhong"] = "-- Tất cả phòng --";
                dtLoc.Rows.InsertAt(rAll, 0);

                cboLocPhong.DisplayMember = "SoPhong";
                cboLocPhong.ValueMember = "MaPhong";
                cboLocPhong.DataSource = dtLoc;
                cboLocPhong.SelectedIndex = 0;

                // Nếu là khách thuê, gán sẵn phòng của khách
                if (_currentUser != null && _currentUser.QuyenHan == AppConstants.QUYEN_KHACH_THUE && _currentUser.MaKhachThue.HasValue)
                {
                    int maPhongKhach = _khachThueBLL.LayMaPhongCuaKhach(_currentUser.MaKhachThue.Value);
                    if (maPhongKhach > 0)
                    {
                        cboPhong.SelectedValue = maPhongKhach;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData(int? maPhong = null, int? thang = null, int? nam = null)
        {
            try
            {
                // Nếu là khách thuê, chỉ tải dữ liệu của phòng khách đang ở
                if (_currentUser != null && _currentUser.QuyenHan == AppConstants.QUYEN_KHACH_THUE && _currentUser.MaKhachThue.HasValue)
                {
                    int maPhongKhach = _khachThueBLL.LayMaPhongCuaKhach(_currentUser.MaKhachThue.Value);
                    maPhong = maPhongKhach;
                }

                DataTable dt = _chiSoBLL.GetChiSoDienNuoc(maPhong, thang, nam);
                dgvChiSo.DataSource = dt;
                FormatGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch sử chỉ số: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGrid()
        {
            if (dgvChiSo.Columns.Count == 0) return;

            if (dgvChiSo.Columns.Contains("MaChiSo")) dgvChiSo.Columns["MaChiSo"].HeaderText = "Mã CS";
            if (dgvChiSo.Columns.Contains("MaPhong")) dgvChiSo.Columns["MaPhong"].Visible = false;
            if (dgvChiSo.Columns.Contains("SoPhong")) dgvChiSo.Columns["SoPhong"].HeaderText = "Phòng";
            if (dgvChiSo.Columns.Contains("Thang")) dgvChiSo.Columns["Thang"].HeaderText = "Tháng";
            if (dgvChiSo.Columns.Contains("Nam")) dgvChiSo.Columns["Nam"].HeaderText = "Năm";
            if (dgvChiSo.Columns.Contains("ChiSoDienCu")) dgvChiSo.Columns["ChiSoDienCu"].HeaderText = "Điện cũ";
            if (dgvChiSo.Columns.Contains("ChiSoDienMoi")) dgvChiSo.Columns["ChiSoDienMoi"].HeaderText = "Điện mới";
            if (dgvChiSo.Columns.Contains("DienTieuThu"))
            {
                dgvChiSo.Columns["DienTieuThu"].HeaderText = "Điện dùng (kWh)";
                dgvChiSo.Columns["DienTieuThu"].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            }
            if (dgvChiSo.Columns.Contains("ChiSoNuocCu")) dgvChiSo.Columns["ChiSoNuocCu"].HeaderText = "Nước cũ";
            if (dgvChiSo.Columns.Contains("ChiSoNuocMoi")) dgvChiSo.Columns["ChiSoNuocMoi"].HeaderText = "Nước mới";
            if (dgvChiSo.Columns.Contains("NuocTieuThu"))
            {
                dgvChiSo.Columns["NuocTieuThu"].HeaderText = "Nước dùng (m³)";
                dgvChiSo.Columns["NuocTieuThu"].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            }
            if (dgvChiSo.Columns.Contains("NgayGhi"))
            {
                dgvChiSo.Columns["NgayGhi"].HeaderText = "Ngày chốt số";
                dgvChiSo.Columns["NgayGhi"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgvChiSo.Columns.Contains("NguoiGhi")) dgvChiSo.Columns["NguoiGhi"].HeaderText = "Người ghi";
        }

        private void cboPhong_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadPreviousReading();
        }

        private void nudThangNam_ValueChanged(object? sender, EventArgs e)
        {
            LoadPreviousReading();
        }

        private void LoadPreviousReading()
        {
            if (cboPhong.SelectedValue == null || !int.TryParse(cboPhong.SelectedValue.ToString(), out int maPhong))
                return;

            int thang = (int)nudThang.Value;
            int nam = (int)nudNam.Value;

            // Tính tháng trước
            int thangTruoc = thang == 1 ? 12 : thang - 1;
            int namTruoc = thang == 1 ? nam - 1 : nam;

            DataTable dt = _chiSoBLL.GetChiSoTheoPhongThang(maPhong, thangTruoc, namTruoc);
            if (dt.Rows.Count > 0)
            {
                txtDienCu.Text = dt.Rows[0]["ChiSoDienMoi"].ToString();
                txtNuocCu.Text = dt.Rows[0]["ChiSoNuocMoi"].ToString();
            }
            else
            {
                txtDienCu.Text = "0";
                txtNuocCu.Text = "0";
            }

            Recalculate();
        }

        private void Recalculate()
        {
            int.TryParse(txtDienCu.Text.Trim(), out int dienCu);
            int.TryParse(txtDienMoi.Text.Trim(), out int dienMoi);
            int.TryParse(txtNuocCu.Text.Trim(), out int nuocCu);
            int.TryParse(txtNuocMoi.Text.Trim(), out int nuocMoi);

            int soDien = Math.Max(0, dienMoi - dienCu);
            int soNuoc = Math.Max(0, nuocMoi - nuocCu);

            decimal tienDien = _dichVuBLL.TinhTienDien(soDien);
            decimal tienNuoc = _dichVuBLL.TinhTienNuoc(soNuoc);

            lblDienCalc.Text = $"Điện dùng: {soDien} kWh (~ {FormatHelper.FormatTienVND(tienDien)} theo EVN bậc thang)";
            lblNuocCalc.Text = $"Nước dùng: {soNuoc} m³ (~ {FormatHelper.FormatTienVND(tienNuoc)} định mức)";
        }

        private void txtDienCu_TextChanged(object? sender, EventArgs e) => Recalculate();
        private void txtDienMoi_TextChanged(object? sender, EventArgs e) => Recalculate();
        private void txtNuocCu_TextChanged(object? sender, EventArgs e) => Recalculate();
        private void txtNuocMoi_TextChanged(object? sender, EventArgs e) => Recalculate();

        private void dgvChiSo_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.RowIndex >= dgvChiSo.Rows.Count) return;

                DataGridViewRow row = dgvChiSo.Rows[e.RowIndex];
                _selectedMaChiSo = Convert.ToInt32(row.Cells["MaChiSo"].Value);

                if (row.Cells["MaPhong"].Value != DBNull.Value)
                {
                    cboPhong.SelectedValue = Convert.ToInt32(row.Cells["MaPhong"].Value);
                }
                nudThang.Value = Convert.ToDecimal(row.Cells["Thang"].Value ?? 1);
                nudNam.Value = Convert.ToDecimal(row.Cells["Nam"].Value ?? 2026);

                txtDienCu.Text = row.Cells["ChiSoDienCu"].Value?.ToString() ?? "0";
                txtDienMoi.Text = row.Cells["ChiSoDienMoi"].Value?.ToString() ?? "0";
                txtNuocCu.Text = row.Cells["ChiSoNuocCu"].Value?.ToString() ?? "0";
                txtNuocMoi.Text = row.Cells["ChiSoNuocMoi"].Value?.ToString() ?? "0";
                txtNguoiGhi.Text = row.Cells["NguoiGhi"].Value?.ToString() ?? "";

                Recalculate();
            }
            catch { }
        }

        private void btnGhiChiSo_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cboPhong.SelectedValue == null || !int.TryParse(cboPhong.SelectedValue.ToString(), out int maPhong))
                {
                    MessageBox.Show("Vui lòng chọn phòng cần ghi chỉ số.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtDienCu.Text.Trim(), out int dienCu) || !int.TryParse(txtDienMoi.Text.Trim(), out int dienMoi) ||
                    !int.TryParse(txtNuocCu.Text.Trim(), out int nuocCu) || !int.TryParse(txtNuocMoi.Text.Trim(), out int nuocMoi))
                {
                    MessageBox.Show("Chỉ số điện và nước phải là số nguyên dương hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var cs = new ChiSoDienNuocDTO
                {
                    MaPhong = maPhong,
                    Thang = (int)nudThang.Value,
                    Nam = (int)nudNam.Value,
                    ChiSoDienCu = dienCu,
                    ChiSoDienMoi = dienMoi,
                    ChiSoNuocCu = nuocCu,
                    ChiSoNuocMoi = nuocMoi,
                    NguoiGhi = txtNguoiGhi.Text.Trim()
                };

                var (success, message, id) = _chiSoBLL.ThemChiSoDienNuoc(cs);
                MessageBox.Show(message, "Thông báo (UC5.1)", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (success)
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi ghi chỉ số: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCapNhat_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_selectedMaChiSo <= 0)
                {
                    MessageBox.Show("Vui lòng chọn một dòng chỉ số trên danh sách để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int.TryParse(txtDienCu.Text.Trim(), out int dienCu);
                int.TryParse(txtDienMoi.Text.Trim(), out int dienMoi);
                int.TryParse(txtNuocCu.Text.Trim(), out int nuocCu);
                int.TryParse(txtNuocMoi.Text.Trim(), out int nuocMoi);

                var cs = new ChiSoDienNuocDTO
                {
                    MaChiSo = _selectedMaChiSo,
                    ChiSoDienCu = dienCu,
                    ChiSoDienMoi = dienMoi,
                    ChiSoNuocCu = nuocCu,
                    ChiSoNuocMoi = nuocMoi,
                    NguoiGhi = txtNguoiGhi.Text.Trim()
                };

                var (success, message) = _chiSoBLL.CapNhatChiSoDienNuoc(cs);
                MessageBox.Show(message, "Thông báo (UC5.2)", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (success)
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật chỉ số: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoc_Click(object? sender, EventArgs e)
        {
            try
            {
                int? maPhong = null;
                if (cboLocPhong.SelectedIndex > 0 && int.TryParse(cboLocPhong.SelectedValue?.ToString(), out int mp))
                {
                    maPhong = mp;
                }
                int thang = (int)nudLocThang.Value;
                int nam = (int)nudLocNam.Value;

                LoadData(maPhong, thang, nam);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lọc danh sách chỉ số: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTatCa_Click(object? sender, EventArgs e)
        {
            try
            {
                cboLocPhong.SelectedIndex = 0;
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải toàn bộ danh sách: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            _selectedMaChiSo = 0;
            txtDienMoi.Text = "0";
            txtNuocMoi.Text = "0";
            LoadPreviousReading();
        }
    }
}
