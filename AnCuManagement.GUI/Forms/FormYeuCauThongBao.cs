using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using AnCuManagement.BLL;
using AnCuManagement.Common;
using AnCuManagement.DTO;

namespace AnCuManagement.GUI.Forms
{
    public partial class FormYeuCauThongBao : Form
    {
        private readonly YeuCauThongBaoBLL _bll = new();
        private readonly PhongBLL _phongBLL = new();
        private readonly KhachThueBLL _khachBLL = new();
        private readonly TaiKhoanDTO? _currentUser;
        private int _selectedMaYeuCau = 0;

        public FormYeuCauThongBao() : this(null)
        {
        }

        public FormYeuCauThongBao(TaiKhoanDTO? currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
        }

        private void FormYeuCauThongBao_Load(object sender, EventArgs e)
        {
            try
            {
                // Bind các ComboBox bằng cặp (Mã DB, Tiếng Việt có dấu)
                cboLoaiYeuCau.DisplayMember = "Value";
                cboLoaiYeuCau.ValueMember = "Key";
                cboLoaiYeuCau.DataSource = AppConstants.GetLoaiYeuCauOptions();

                cboTrangThaiXL.DisplayMember = "Value";
                cboTrangThaiXL.ValueMember = "Key";
                cboTrangThaiXL.DataSource = AppConstants.GetTrangThaiYeuCauOptions();

                cboLoaiTB.DisplayMember = "Value";
                cboLoaiTB.ValueMember = "Key";
                cboLoaiTB.DataSource = AppConstants.GetLoaiThongBaoOptions();

                dgvYeuCau.CellFormatting -= dgvYeuCau_CellFormatting;
                dgvYeuCau.CellFormatting += dgvYeuCau_CellFormatting;
                dgvThongBao.CellFormatting -= dgvThongBao_CellFormatting;
                dgvThongBao.CellFormatting += dgvThongBao_CellFormatting;

                LoadPhongComboBoxes();
                LoadYeuCau();
                LoadThongBao();

                if (cboLoaiYeuCau.Items.Count > 0) cboLoaiYeuCau.SelectedIndex = 0;
                if (cboTrangThaiXL.Items.Count > 0) cboTrangThaiXL.SelectedIndex = 1;
                if (cboLoaiTB.Items.Count > 0) cboLoaiTB.SelectedIndex = 0;
                cboLoaiTB_SelectedIndexChanged(cboLoaiTB, EventArgs.Empty);

                // Phân quyền theo vai trò người dùng (Actor)
                if (_currentUser != null && _currentUser.QuyenHan == AppConstants.QUYEN_KHACH_THUE)
                {
                    grpGuiYeuCau.Visible = true;
                    grpGuiYeuCau.Enabled = true;
                    grpDanhGia.Visible = true;
                    grpDanhGia.Enabled = true;

                    grpXuLy.Visible = false;
                    grpXuLy.Enabled = false;
                    grpDangTB.Visible = false;
                    grpDangTB.Enabled = false;

                    int deltaTB = dgvThongBao.Top - grpDangTB.Top;
                    if (deltaTB > 0)
                    {
                        dgvThongBao.Top = grpDangTB.Top;
                        dgvThongBao.Height += deltaTB;
                    }

                    if (_currentUser.MaKhachThue.HasValue)
                    {
                        int maPhongKhach = _khachBLL.LayMaPhongCuaKhach(_currentUser.MaKhachThue.Value);
                        if (maPhongKhach > 0)
                        {
                            cboPhong.SelectedValue = maPhongKhach;
                            cboPhong.Enabled = false;
                        }
                    }
                }
                else
                {
                    // Ban Quản lý / Chủ chung cư: chỉ tiếp nhận xử lý và đăng thông báo, không gửi yêu cầu hay đánh giá thay khách thuê
                    grpGuiYeuCau.Visible = false;
                    grpGuiYeuCau.Enabled = false;
                    grpDanhGia.Visible = false;
                    grpDanhGia.Enabled = false;

                    grpXuLy.Visible = true;
                    grpXuLy.Enabled = true;
                    grpDangTB.Visible = true;
                    grpDangTB.Enabled = true;

                    int deltaTop = dgvYeuCau.Top - grpGuiYeuCau.Top;
                    if (deltaTop > 0)
                    {
                        dgvYeuCau.Top = grpGuiYeuCau.Top;
                        dgvYeuCau.Height += deltaTop;
                    }
                    grpXuLy.Width = Math.Max(grpXuLy.Width, tabYeuCau.ClientSize.Width - 20);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp dữ liệu: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvYeuCau_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value) return;
            string colName = dgvYeuCau.Columns[e.ColumnIndex].Name;
            if (colName == "LoaiYeuCau")
            {
                e.Value = AppConstants.ToDisplayLoaiYeuCau(e.Value.ToString());
                e.FormattingApplied = true;
            }
            else if (colName == "TrangThai")
            {
                e.Value = AppConstants.ToDisplayTrangThaiYeuCau(e.Value.ToString());
                e.FormattingApplied = true;
            }
        }

        private void dgvThongBao_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value) return;
            if (dgvThongBao.Columns[e.ColumnIndex].Name == "LoaiThongBao")
            {
                e.Value = AppConstants.ToDisplayLoaiThongBao(e.Value.ToString());
                e.FormattingApplied = true;
            }
        }

        private void LoadPhongComboBoxes()
        {
            try
            {
                DataTable dtPhong = _phongBLL.GetAllPhong();
                cboPhong.DataSource = dtPhong;
                cboPhong.DisplayMember = "SoPhong";
                cboPhong.ValueMember = "MaPhong";

                DataTable dtPhongTB = dtPhong.Copy();
                cboPhongTB.DataSource = dtPhongTB;
                cboPhongTB.DisplayMember = "SoPhong";
                cboPhongTB.ValueMember = "MaPhong";
            }
            catch
            {
                // Xử lý nạp dữ liệu phòng dự phòng
            }
        }

        private void LoadYeuCau()
        {
            try
            {
                DataTable dt;
                if (_currentUser != null && _currentUser.QuyenHan == AppConstants.QUYEN_KHACH_THUE && _currentUser.MaKhachThue.HasValue)
                {
                    int maPhongKhach = _khachBLL.LayMaPhongCuaKhach(_currentUser.MaKhachThue.Value);
                    dt = _bll.GetYeuCauTheoPhong(maPhongKhach);
                }
                else
                {
                    dt = _bll.GetAllYeuCau(null);
                }
                dgvYeuCau.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách yêu cầu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadThongBao()
        {
            try
            {
                DataTable dt;
                if (_currentUser != null && _currentUser.QuyenHan == AppConstants.QUYEN_KHACH_THUE && _currentUser.MaKhachThue.HasValue)
                {
                    int maPhongKhach = _khachBLL.LayMaPhongCuaKhach(_currentUser.MaKhachThue.Value);
                    dt = _bll.GetThongBaoTheoPhong(maPhongKhach > 0 ? maPhongKhach : null);
                }
                else
                {
                    dt = _bll.GetAllThongBao();
                }
                dgvThongBao.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách thông báo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuiYeuCau_Click(object sender, EventArgs e)
        {
            try
            {
                if (_currentUser != null && _currentUser.QuyenHan != AppConstants.QUYEN_KHACH_THUE)
                {
                    MessageBox.Show("Chỉ tài khoản Khách thuê mới có quyền gửi yêu cầu sự cố!", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cboPhong.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn căn hộ báo sự cố!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTieuDe.Text))
                {
                    MessageBox.Show("Vui lòng nhập tiêu đề sự cố!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTieuDe.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtNoiDung.Text))
                {
                    MessageBox.Show("Vui lòng nhập nội dung chi tiết sự cố!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNoiDung.Focus();
                    return;
                }

                int maPhong = Convert.ToInt32(cboPhong.SelectedValue);
                int maKhachThue = 0;
                if (_currentUser?.MaKhachThue != null && _currentUser.MaKhachThue.Value > 0)
                {
                    maKhachThue = _currentUser.MaKhachThue.Value;
                }
                else
                {
                    maKhachThue = _khachBLL.LayMaKhachThueTheoPhong(maPhong);
                }

                if (maKhachThue <= 0)
                {
                    MessageBox.Show("Không xác định được hồ sơ khách thuê của căn hộ này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string loaiYeuCau = cboLoaiYeuCau.SelectedValue?.ToString() ?? AppConstants.LOAI_YEU_CAU_BAO_HONG;

                YeuCauDTO yc = new()
                {
                    MaPhong = maPhong,
                    MaKhachThue = maKhachThue,
                    LoaiYeuCau = loaiYeuCau,
                    TieuDe = txtTieuDe.Text.Trim(),
                    NoiDung = txtNoiDung.Text.Trim(),
                    NgayGui = DateTime.Now,
                    TrangThai = AppConstants.TRANG_THAI_YEU_CAU_MOI
                };

                var result = _bll.ThemYeuCau(yc);
                if (result.Success)
                {
                    MessageBox.Show(result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtTieuDe.Clear();
                    txtNoiDung.Clear();
                    LoadYeuCau();
                }
                else
                {
                    MessageBox.Show(result.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi yêu cầu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvYeuCau_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.RowIndex >= dgvYeuCau.Rows.Count) return;

                var row = dgvYeuCau.Rows[e.RowIndex];
                if (row.Cells["MaYeuCau"]?.Value != null && int.TryParse(row.Cells["MaYeuCau"].Value.ToString(), out int maYC))
                {
                    _selectedMaYeuCau = maYC;

                    string? trangThai = row.Cells["TrangThai"]?.Value?.ToString();
                    if (!string.IsNullOrEmpty(trangThai))
                    {
                        cboTrangThaiXL.SelectedValue = AppConstants.ToCodeTrangThaiYeuCau(trangThai);
                    }

                    txtKetQua.Text = row.Cells["KetQuaXuLy"]?.Value?.ToString() ?? "";

                    if (row.Cells["DanhGiaSao"]?.Value != null && int.TryParse(row.Cells["DanhGiaSao"].Value.ToString(), out int sao) && sao >= 1 && sao <= 5)
                    {
                        nudSao.Value = sao;
                    }
                    else
                    {
                        nudSao.Value = 5;
                    }

                    // Khóa nút đánh giá nếu trạng thái chưa HoanThanh
                    btnDanhGia.Enabled = (trangThai == AppConstants.TRANG_THAI_YEU_CAU_HOAN_THANH);
                }
            }
            catch { }
        }

        private void btnCapNhatXuLy_Click(object sender, EventArgs e)
        {
            if (_selectedMaYeuCau <= 0)
            {
                MessageBox.Show("Vui lòng chọn yêu cầu sự cố cần cập nhật trên danh sách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string trangThai = cboTrangThaiXL.SelectedValue?.ToString() ?? AppConstants.TRANG_THAI_YEU_CAU_DANG_XU_LY;
                string ketQua = txtKetQua.Text.Trim();

                var res = _bll.XuLyYeuCau(_selectedMaYeuCau, trangThai, ketQua);
                if (res.Success)
                {
                    MessageBox.Show(res.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadYeuCau();
                }
                else
                {
                    MessageBox.Show(res.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật xử lý: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDanhGia_Click(object sender, EventArgs e)
        {
            if (_selectedMaYeuCau <= 0)
            {
                MessageBox.Show("Vui lòng chọn yêu cầu sự cố cần đánh giá chất lượng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (dgvYeuCau.CurrentRow != null)
                {
                    string? tt = dgvYeuCau.CurrentRow.Cells["TrangThai"]?.Value?.ToString();
                    if (tt != AppConstants.TRANG_THAI_YEU_CAU_HOAN_THANH)
                    {
                        MessageBox.Show("Chỉ có thể đánh giá chất lượng khi yêu cầu đã được xử lý hoàn thành ('HoanThanh')!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                int soSao = (int)nudSao.Value;
                var res = _bll.DanhGiaYeuCau(_selectedMaYeuCau, soSao);
                if (res.Success)
                {
                    MessageBox.Show(res.Message, "Đánh giá chất lượng", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadYeuCau();
                }
                else
                {
                    MessageBox.Show(res.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi đánh giá: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboLoaiTB_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                bool isTheoPhong = cboLoaiTB.SelectedValue?.ToString() == AppConstants.LOAI_THONG_BAO_THEO_PHONG;
                cboPhongTB.Visible = isTheoPhong;
                lblPhongTB.Visible = isTheoPhong;
            }
            catch { }
        }

        private void btnDangThongBao_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTieuDeTB.Text))
                {
                    MessageBox.Show("Vui lòng nhập tiêu đề thông báo!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTieuDeTB.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtNoiDungTB.Text))
                {
                    MessageBox.Show("Vui lòng nhập nội dung thông báo!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNoiDungTB.Focus();
                    return;
                }

                string loaiTB = cboLoaiTB.SelectedValue?.ToString() ?? AppConstants.LOAI_THONG_BAO_TOAN_TOA_NHA;
                int? maPhong = null;
                if (loaiTB == AppConstants.LOAI_THONG_BAO_THEO_PHONG && cboPhongTB.SelectedValue != null)
                {
                    maPhong = Convert.ToInt32(cboPhongTB.SelectedValue);
                }

                ThongBaoDTO tb = new()
                {
                    TieuDe = txtTieuDeTB.Text.Trim(),
                    NoiDung = txtNoiDungTB.Text.Trim(),
                    NgayDang = DateTime.Now,
                    NguoiDang = _currentUser?.HoTen ?? "Ban Quản lý",
                    LoaiThongBao = loaiTB,
                    MaPhong = maPhong,
                    IsActive = true
                };

                var res = _bll.ThemThongBao(tb);
                if (res.Success)
                {
                    MessageBox.Show(res.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtTieuDeTB.Clear();
                    txtNoiDungTB.Clear();
                    LoadThongBao();
                }
                else
                {
                    MessageBox.Show(res.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng thông báo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
