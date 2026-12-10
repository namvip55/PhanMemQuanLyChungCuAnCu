using System;
using System.Windows.Forms;
using AnCuManagement.Common;
using AnCuManagement.DTO;

namespace AnCuManagement.GUI.Forms
{
    /// <summary>
    /// Giao diện chính điều hướng & phân quyền 3 tác nhân (UC1)
    /// Do Nguyễn Thành Nam (MSSV: 24810310230) phụ trách thiết kế & lập trình.
    /// </summary>
    public partial class FormMain : Form
    {
        private readonly TaiKhoanDTO _currentUser;
        private Form? _activeForm = null;

        public FormMain(TaiKhoanDTO currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
        }

        private void FormMain_Load(object? sender, EventArgs e)
        {
            // Cập nhật thông tin thanh trạng thái
            lblNguoiDung.Text = $"Người dùng: {_currentUser.HoTen} ({_currentUser.TenDangNhap})";
            lblVaiTro.Text = $"Vai trò: {GetRoleDisplayName(_currentUser.QuyenHan)}";
            UpdateClock();

            // Phân quyền hiển thị Menu theo 3 vai trò
            PhanQuyenMenu();

            // Chuẩn hóa giao diện đơn sắc (không màu sắc, phân tách rõ menu & trạng thái)
            UiPolishHelper.StyleMainShell(menuStrip1, statusStrip1);

            // Mở màn hình mặc định theo vai trò
            if (_currentUser.QuyenHan == AppConstants.QUYEN_CHU_NHA)
            {
                OpenChildForm(new FormBaoCaoThongKe(_currentUser));
            }
            else if (_currentUser.QuyenHan == AppConstants.QUYEN_KHACH_THUE)
            {
                OpenChildForm(new FormHoaDonThanhToan(_currentUser));
            }
            else
            {
                OpenChildForm(new FormPhong(_currentUser));
            }
        }

        private string GetRoleDisplayName(string quyenHan)
        {
            return quyenHan switch
            {
                AppConstants.QUYEN_CHU_NHA => "Chủ chung cư",
                AppConstants.QUYEN_QUAN_LY => "Quản lý tòa nhà",
                AppConstants.QUYEN_KHACH_THUE => "Cư dân / Khách thuê",
                _ => quyenHan
            };
        }

        /// <summary>
        /// Phân quyền hiển thị ma trận 3 tác nhân:
        /// 1. Chủ chung cư: Xem toàn bộ báo cáo, kiểm soát vĩ mô
        /// 2. Quản lý: Quản lý tác vụ vận hành (phòng, khách, hợp đồng, điện nước, hóa đơn, sự cố)
        /// 3. Khách thuê: Tra cứu hợp đồng, điện nước, hóa đơn, gửi yêu cầu báo hỏng, nhận thông báo
        /// </summary>
        private void PhanQuyenMenu()
        {
            if (_currentUser.QuyenHan == AppConstants.QUYEN_KHACH_THUE)
            {
                // Khách thuê không truy cập danh mục phòng, danh sách cư dân, báo cáo tài chính
                mnuQuanLyPhong.Visible = false;
                mnuQuanLyKhach.Visible = false;
                mnuBaoCaoThongKe.Visible = false;
            }
            else if (_currentUser.QuyenHan == AppConstants.QUYEN_QUAN_LY)
            {
                // Quản lý có toàn quyền vận hành
                mnuQuanLyPhong.Visible = true;
                mnuQuanLyKhach.Visible = true;
                mnuBaoCaoThongKe.Visible = true;
            }
            else // ChuNha
            {
                // Chủ nhà có toàn quyền
                mnuQuanLyPhong.Visible = true;
                mnuQuanLyKhach.Visible = true;
                mnuBaoCaoThongKe.Visible = true;
            }
        }

        /// <summary>
        /// Mở form con nhúng trực tiếp vào Panel pnlContent
        /// </summary>
        public void OpenChildForm(Form childForm)
        {
            if (_activeForm != null)
            {
                _activeForm.Close();
                _activeForm.Dispose();
            }

            _activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            UiPolishHelper.ApplyToChildForm(childForm);
            UiPolishHelper.HighlightActiveMenu(menuStrip1, GetMenuItemForForm(childForm));
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private ToolStripMenuItem? GetMenuItemForForm(Form childForm)
        {
            return childForm switch
            {
                FormPhong or FormThietBiPhong => mnuQuanLyPhong,
                FormKhachThue => mnuQuanLyKhach,
                FormHopDong => mnuHopDong,
                FormChiSoDienNuoc or FormDichVu => mnuDienNuocDichVu,
                FormHoaDonThanhToan => mnuHoaDonThanhToan,
                FormYeuCauThongBao => mnuYeuCauThongBao,
                FormBaoCaoThongKe => mnuBaoCaoThongKe,
                _ => null
            };
        }

        private void timerClock_Tick(object? sender, EventArgs e)
        {
            UpdateClock();
        }

        private void UpdateClock()
        {
            lblThoiGian.Text = "Thời gian: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        // ==========================================
        // SỰ KIỆN MENU ĐIỀU HƯỚNG
        // ==========================================

        private void mnuDanhSachPhong_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new FormPhong(_currentUser));
        }

        private void mnuThietBiPhong_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new FormThietBiPhong(_currentUser));
        }

        private void mnuKhachThue_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new FormKhachThue(_currentUser));
        }

        private void mnuDanhSachHopDong_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new FormHopDong(_currentUser));
        }

        private void mnuChiSoDienNuoc_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new FormChiSoDienNuoc(_currentUser));
        }

        private void mnuDichVu_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new FormDichVu(_currentUser));
        }

        private void mnuHoaDon_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new FormHoaDonThanhToan(_currentUser));
        }

        private void mnuYeuCau_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new FormYeuCauThongBao(_currentUser));
        }

        private void mnuBaoCao_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new FormBaoCaoThongKe(_currentUser));
        }

        private void mnuDoiMatKhau_Click(object? sender, EventArgs e)
        {
            using (var dlg = new FormChangePassword(_currentUser))
            {
                dlg.ShowDialog(this);
            }
        }

        private void mnuDangXuat_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất khỏi hệ thống?", "Xác nhận", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
