namespace AnCuManagement.GUI.Forms
{
    partial class FormHoaDonThanhToan
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabHoaDon;
        private System.Windows.Forms.GroupBox grpLapHoaDon;
        private System.Windows.Forms.Label lblPhong;
        private System.Windows.Forms.ComboBox cboPhong;
        private System.Windows.Forms.Label lblThangNam;
        private System.Windows.Forms.NumericUpDown nudThang;
        private System.Windows.Forms.NumericUpDown nudNam;
        private System.Windows.Forms.Button btnLapHoaDon;
        private System.Windows.Forms.GroupBox grpLoc;
        private System.Windows.Forms.Label lblLocTrangThai;
        private System.Windows.Forms.ComboBox cboLocTrangThai;
        private System.Windows.Forms.Label lblLocThang;
        private System.Windows.Forms.NumericUpDown nudLocThang;
        private System.Windows.Forms.NumericUpDown nudLocNam;
        private System.Windows.Forms.Button btnLoc;
        private System.Windows.Forms.Button btnTatCa;
        private System.Windows.Forms.DataGridView dgvHoaDon;
        private System.Windows.Forms.TabPage tabThanhToan;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.GroupBox grpThuTien;
        private System.Windows.Forms.Label lblSoTienTra;
        private System.Windows.Forms.TextBox txtSoTienTra;
        private System.Windows.Forms.Label lblHinhThuc;
        private System.Windows.Forms.ComboBox cboHinhThuc;
        private System.Windows.Forms.Label lblNguoiThu;
        private System.Windows.Forms.TextBox txtNguoiThu;
        private System.Windows.Forms.Label lblGhiChuTT;
        private System.Windows.Forms.TextBox txtGhiChuTT;
        private System.Windows.Forms.Button btnXacNhanThanhToan;
        private System.Windows.Forms.Button btnInPhieuThu;
        private System.Windows.Forms.GroupBox grpLichSu;
        private System.Windows.Forms.DataGridView dgvLichSuThanhToan;
        private System.Windows.Forms.Label lblThongTinHDChon;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabHoaDon = new System.Windows.Forms.TabPage();
            this.dgvHoaDon = new System.Windows.Forms.DataGridView();
            this.grpLoc = new System.Windows.Forms.GroupBox();
            this.btnTatCa = new System.Windows.Forms.Button();
            this.btnLoc = new System.Windows.Forms.Button();
            this.nudLocNam = new System.Windows.Forms.NumericUpDown();
            this.nudLocThang = new System.Windows.Forms.NumericUpDown();
            this.lblLocThang = new System.Windows.Forms.Label();
            this.cboLocTrangThai = new System.Windows.Forms.ComboBox();
            this.lblLocTrangThai = new System.Windows.Forms.Label();
            this.grpLapHoaDon = new System.Windows.Forms.GroupBox();
            this.btnLapHoaDon = new System.Windows.Forms.Button();
            this.nudNam = new System.Windows.Forms.NumericUpDown();
            this.nudThang = new System.Windows.Forms.NumericUpDown();
            this.lblThangNam = new System.Windows.Forms.Label();
            this.cboPhong = new System.Windows.Forms.ComboBox();
            this.lblPhong = new System.Windows.Forms.Label();
            this.tabThanhToan = new System.Windows.Forms.TabPage();
            this.grpLichSu = new System.Windows.Forms.GroupBox();
            this.dgvLichSuThanhToan = new System.Windows.Forms.DataGridView();
            this.grpThuTien = new System.Windows.Forms.GroupBox();
            this.btnInPhieuThu = new System.Windows.Forms.Button();
            this.btnXacNhanThanhToan = new System.Windows.Forms.Button();
            this.txtGhiChuTT = new System.Windows.Forms.TextBox();
            this.lblGhiChuTT = new System.Windows.Forms.Label();
            this.txtNguoiThu = new System.Windows.Forms.TextBox();
            this.lblNguoiThu = new System.Windows.Forms.Label();
            this.cboHinhThuc = new System.Windows.Forms.ComboBox();
            this.lblHinhThuc = new System.Windows.Forms.Label();
            this.txtSoTienTra = new System.Windows.Forms.TextBox();
            this.lblSoTienTra = new System.Windows.Forms.Label();
            this.lblThongTinHDChon = new System.Windows.Forms.Label();
            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.pnlTop.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabHoaDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).BeginInit();
            this.grpLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLocNam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLocThang)).BeginInit();
            this.grpLapHoaDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudThang)).BeginInit();
            this.tabThanhToan.SuspendLayout();
            this.grpLichSu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSuThanhToan)).BeginInit();
            this.grpThuTien.SuspendLayout();
            this.grpChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1200, 50);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(15, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(606, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "UC6: QUẢN LÝ HÓA ĐƠN THÁNG, ĐỐI SOÁT CÔNG NỢ & THANH TOÁN";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabHoaDon);
            this.tabControl1.Controls.Add(this.tabThanhToan);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.tabControl1.Location = new System.Drawing.Point(0, 50);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1200, 560);
            this.tabControl1.TabIndex = 1;
            // 
            // tabHoaDon
            // 
            this.tabHoaDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabHoaDon.Controls.Add(this.dgvHoaDon);
            this.tabHoaDon.Controls.Add(this.grpLoc);
            this.tabHoaDon.Controls.Add(this.grpLapHoaDon);
            this.tabHoaDon.Location = new System.Drawing.Point(4, 26);
            this.tabHoaDon.Name = "tabHoaDon";
            this.tabHoaDon.Padding = new System.Windows.Forms.Padding(10);
            this.tabHoaDon.Size = new System.Drawing.Size(1192, 530);
            this.tabHoaDon.TabIndex = 0;
            this.tabHoaDon.Text = "1. Hóa đơn tổng hợp tháng (UC6.1, UC6.3, UC6.4)";
            // 
            // dgvHoaDon
            // 
            this.dgvHoaDon.AllowUserToAddRows = false;
            this.dgvHoaDon.AllowUserToDeleteRows = false;
            this.dgvHoaDon.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvHoaDon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHoaDon.BackgroundColor = System.Drawing.Color.White;
            this.dgvHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHoaDon.Location = new System.Drawing.Point(10, 160);
            this.dgvHoaDon.MultiSelect = false;
            this.dgvHoaDon.Name = "dgvHoaDon";
            this.dgvHoaDon.ReadOnly = true;
            this.dgvHoaDon.RowHeadersVisible = false;
            this.dgvHoaDon.RowHeadersWidth = 51;
            this.dgvHoaDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHoaDon.Size = new System.Drawing.Size(1172, 360);
            this.dgvHoaDon.TabIndex = 2;
            this.dgvHoaDon.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHoaDon_CellClick);
            this.dgvHoaDon.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.dgvHoaDon_RowPrePaint);
            // 
            // grpLoc
            // 
            this.grpLoc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLoc.Controls.Add(this.btnTatCa);
            this.grpLoc.Controls.Add(this.btnLoc);
            this.grpLoc.Controls.Add(this.nudLocNam);
            this.grpLoc.Controls.Add(this.nudLocThang);
            this.grpLoc.Controls.Add(this.lblLocThang);
            this.grpLoc.Controls.Add(this.cboLocTrangThai);
            this.grpLoc.Controls.Add(this.lblLocTrangThai);
            this.grpLoc.Location = new System.Drawing.Point(10, 85);
            this.grpLoc.Name = "grpLoc";
            this.grpLoc.Size = new System.Drawing.Size(1172, 65);
            this.grpLoc.TabIndex = 1;
            this.grpLoc.TabStop = false;
            this.grpLoc.Text = "Tra cứu & Lọc công nợ hóa đơn (UC6.3)";
            // 
            // btnTatCa
            // 
            this.btnTatCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.btnTatCa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTatCa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTatCa.Location = new System.Drawing.Point(680, 24);
            this.btnTatCa.Name = "btnTatCa";
            this.btnTatCa.Size = new System.Drawing.Size(120, 28);
            this.btnTatCa.TabIndex = 6;
            this.btnTatCa.Text = "Tất cả";
            this.btnTatCa.UseVisualStyleBackColor = false;
            this.btnTatCa.Click += new System.EventHandler(this.btnTatCa_Click);
            // 
            // btnLoc
            // 
            this.btnLoc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnLoc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnLoc.ForeColor = System.Drawing.Color.White;
            this.btnLoc.Location = new System.Drawing.Point(540, 24);
            this.btnLoc.Name = "btnLoc";
            this.btnLoc.Size = new System.Drawing.Size(120, 28);
            this.btnLoc.TabIndex = 5;
            this.btnLoc.Text = "Lọc công nợ";
            this.btnLoc.UseVisualStyleBackColor = false;
            this.btnLoc.Click += new System.EventHandler(this.btnLoc_Click);
            // 
            // nudLocNam
            // 
            this.nudLocNam.Location = new System.Drawing.Point(440, 26);
            this.nudLocNam.Maximum = new decimal(new int[] {
            2035,
            0,
            0,
            0});
            this.nudLocNam.Minimum = new decimal(new int[] {
            2020,
            0,
            0,
            0});
            this.nudLocNam.Name = "nudLocNam";
            this.nudLocNam.Size = new System.Drawing.Size(75, 25);
            this.nudLocNam.TabIndex = 4;
            this.nudLocNam.Value = new decimal(new int[] {
            2025,
            0,
            0,
            0});
            // 
            // nudLocThang
            // 
            this.nudLocThang.Location = new System.Drawing.Point(375, 26);
            this.nudLocThang.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudLocThang.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudLocThang.Name = "nudLocThang";
            this.nudLocThang.Size = new System.Drawing.Size(55, 25);
            this.nudLocThang.TabIndex = 3;
            this.nudLocThang.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblLocThang
            // 
            this.lblLocThang.AutoSize = true;
            this.lblLocThang.Location = new System.Drawing.Point(290, 29);
            this.lblLocThang.Name = "lblLocThang";
            this.lblLocThang.Size = new System.Drawing.Size(84, 19);
            this.lblLocThang.TabIndex = 2;
            this.lblLocThang.Text = "Kỳ (Th/Năm):";
            // 
            // cboLocTrangThai
            // 
            this.cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.FormattingEnabled = true;
            this.cboLocTrangThai.Items.AddRange(new object[] {
            "-- Tất cả --",
            "ChuaThanhToan (Còn nợ)",
            "DaThanhToan",
            "QuaHan"});
            this.cboLocTrangThai.Location = new System.Drawing.Point(95, 26);
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.Size = new System.Drawing.Size(180, 25);
            this.cboLocTrangThai.TabIndex = 1;
            // 
            // lblLocTrangThai
            // 
            this.lblLocTrangThai.AutoSize = true;
            this.lblLocTrangThai.Location = new System.Drawing.Point(15, 29);
            this.lblLocTrangThai.Name = "lblLocTrangThai";
            this.lblLocTrangThai.Size = new System.Drawing.Size(73, 19);
            this.lblLocTrangThai.TabIndex = 0;
            this.lblLocTrangThai.Text = "Trạng thái:";
            // 
            // grpLapHoaDon
            // 
            this.grpLapHoaDon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLapHoaDon.Controls.Add(this.btnLapHoaDon);
            this.grpLapHoaDon.Controls.Add(this.nudNam);
            this.grpLapHoaDon.Controls.Add(this.nudThang);
            this.grpLapHoaDon.Controls.Add(this.lblThangNam);
            this.grpLapHoaDon.Controls.Add(this.cboPhong);
            this.grpLapHoaDon.Controls.Add(this.lblPhong);
            this.grpLapHoaDon.Location = new System.Drawing.Point(10, 10);
            this.grpLapHoaDon.Name = "grpLapHoaDon";
            this.grpLapHoaDon.Size = new System.Drawing.Size(1172, 70);
            this.grpLapHoaDon.TabIndex = 0;
            this.grpLapHoaDon.TabStop = false;
            this.grpLapHoaDon.Text = "Tự động lập hóa đơn tổng hợp tháng (UC6.1 - Tiền phòng + Điện bậc thang EVN + Nướ" +
    "c + Dịch vụ)";
            // 
            // btnLapHoaDon
            // 
            this.btnLapHoaDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnLapHoaDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLapHoaDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLapHoaDon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnLapHoaDon.ForeColor = System.Drawing.Color.White;
            this.btnLapHoaDon.Location = new System.Drawing.Point(540, 24);
            this.btnLapHoaDon.Name = "btnLapHoaDon";
            this.btnLapHoaDon.Size = new System.Drawing.Size(220, 32);
            this.btnLapHoaDon.TabIndex = 5;
            this.btnLapHoaDon.Text = "⚡ Tự động lập hóa đơn";
            this.btnLapHoaDon.UseVisualStyleBackColor = false;
            this.btnLapHoaDon.Click += new System.EventHandler(this.btnLapHoaDon_Click);
            // 
            // nudNam
            // 
            this.nudNam.Location = new System.Drawing.Point(440, 28);
            this.nudNam.Maximum = new decimal(new int[] {
            2035,
            0,
            0,
            0});
            this.nudNam.Minimum = new decimal(new int[] {
            2020,
            0,
            0,
            0});
            this.nudNam.Name = "nudNam";
            this.nudNam.Size = new System.Drawing.Size(75, 25);
            this.nudNam.TabIndex = 4;
            this.nudNam.Value = new decimal(new int[] {
            2025,
            0,
            0,
            0});
            // 
            // nudThang
            // 
            this.nudThang.Location = new System.Drawing.Point(375, 28);
            this.nudThang.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudThang.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudThang.Name = "nudThang";
            this.nudThang.Size = new System.Drawing.Size(55, 25);
            this.nudThang.TabIndex = 3;
            this.nudThang.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblThangNam
            // 
            this.lblThangNam.AutoSize = true;
            this.lblThangNam.Location = new System.Drawing.Point(290, 31);
            this.lblThangNam.Name = "lblThangNam";
            this.lblThangNam.Size = new System.Drawing.Size(84, 19);
            this.lblThangNam.TabIndex = 2;
            this.lblThangNam.Text = "Kỳ (Th/Năm):";
            // 
            // cboPhong
            // 
            this.cboPhong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPhong.FormattingEnabled = true;
            this.cboPhong.Location = new System.Drawing.Point(95, 28);
            this.cboPhong.Name = "cboPhong";
            this.cboPhong.Size = new System.Drawing.Size(170, 25);
            this.cboPhong.TabIndex = 1;
            // 
            // lblPhong
            // 
            this.lblPhong.AutoSize = true;
            this.lblPhong.Location = new System.Drawing.Point(15, 31);
            this.lblPhong.Name = "lblPhong";
            this.lblPhong.Size = new System.Drawing.Size(51, 19);
            this.lblPhong.TabIndex = 0;
            this.lblPhong.Text = "Phòng:";
            // 
            // tabThanhToan
            // 
            this.tabThanhToan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabThanhToan.Controls.Add(this.grpLichSu);
            this.tabThanhToan.Controls.Add(this.grpThuTien);
            this.tabThanhToan.Controls.Add(this.lblThongTinHDChon);
            this.tabThanhToan.Controls.Add(this.grpChiTiet);
            this.tabThanhToan.Location = new System.Drawing.Point(4, 26);
            this.tabThanhToan.Name = "tabThanhToan";
            this.tabThanhToan.Padding = new System.Windows.Forms.Padding(10);
            this.tabThanhToan.Size = new System.Drawing.Size(1192, 530);
            this.tabThanhToan.TabIndex = 1;
            this.tabThanhToan.Text = "2. Chi tiết hóa đơn & Thu tiền (UC6.2, UC6.5)";
            // 
            // grpLichSu
            // 
            this.grpLichSu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLichSu.Controls.Add(this.dgvLichSuThanhToan);
            this.grpLichSu.Location = new System.Drawing.Point(10, 370);
            this.grpLichSu.Name = "grpLichSu";
            this.grpLichSu.Size = new System.Drawing.Size(1172, 150);
            this.grpLichSu.TabIndex = 3;
            this.grpLichSu.TabStop = false;
            this.grpLichSu.Text = "Lịch sử các lần nộp tiền cho hóa đơn này";
            // 
            // dgvLichSuThanhToan
            // 
            this.dgvLichSuThanhToan.AllowUserToAddRows = false;
            this.dgvLichSuThanhToan.AllowUserToDeleteRows = false;
            this.dgvLichSuThanhToan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLichSuThanhToan.BackgroundColor = System.Drawing.Color.White;
            this.dgvLichSuThanhToan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLichSuThanhToan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLichSuThanhToan.Location = new System.Drawing.Point(3, 21);
            this.dgvLichSuThanhToan.MultiSelect = false;
            this.dgvLichSuThanhToan.Name = "dgvLichSuThanhToan";
            this.dgvLichSuThanhToan.ReadOnly = true;
            this.dgvLichSuThanhToan.RowHeadersVisible = false;
            this.dgvLichSuThanhToan.RowHeadersWidth = 51;
            this.dgvLichSuThanhToan.Size = new System.Drawing.Size(1166, 126);
            this.dgvLichSuThanhToan.TabIndex = 0;
            // 
            // grpThuTien
            // 
            this.grpThuTien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpThuTien.Controls.Add(this.btnInPhieuThu);
            this.grpThuTien.Controls.Add(this.btnXacNhanThanhToan);
            this.grpThuTien.Controls.Add(this.txtGhiChuTT);
            this.grpThuTien.Controls.Add(this.lblGhiChuTT);
            this.grpThuTien.Controls.Add(this.txtNguoiThu);
            this.grpThuTien.Controls.Add(this.lblNguoiThu);
            this.grpThuTien.Controls.Add(this.cboHinhThuc);
            this.grpThuTien.Controls.Add(this.lblHinhThuc);
            this.grpThuTien.Controls.Add(this.txtSoTienTra);
            this.grpThuTien.Controls.Add(this.lblSoTienTra);
            this.grpThuTien.Location = new System.Drawing.Point(690, 45);
            this.grpThuTien.Name = "grpThuTien";
            this.grpThuTien.Size = new System.Drawing.Size(492, 315);
            this.grpThuTien.TabIndex = 2;
            this.grpThuTien.TabStop = false;
            this.grpThuTien.Text = "Xác nhận thu tiền / Lập phiếu thu (UC6.2, UC6.5)";
            // 
            // btnInPhieuThu
            // 
            this.btnInPhieuThu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnInPhieuThu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInPhieuThu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInPhieuThu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnInPhieuThu.ForeColor = System.Drawing.Color.White;
            this.btnInPhieuThu.Location = new System.Drawing.Point(30, 260);
            this.btnInPhieuThu.Name = "btnInPhieuThu";
            this.btnInPhieuThu.Size = new System.Drawing.Size(430, 38);
            this.btnInPhieuThu.TabIndex = 9;
            this.btnInPhieuThu.Text = "🖨 In phiếu thu tiền / Biên nhận điện tử";
            this.btnInPhieuThu.UseVisualStyleBackColor = false;
            this.btnInPhieuThu.Click += new System.EventHandler(this.btnInPhieuThu_Click);
            // 
            // btnXacNhanThanhToan
            // 
            this.btnXacNhanThanhToan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnXacNhanThanhToan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXacNhanThanhToan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhanThanhToan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnXacNhanThanhToan.ForeColor = System.Drawing.Color.White;
            this.btnXacNhanThanhToan.Location = new System.Drawing.Point(30, 210);
            this.btnXacNhanThanhToan.Name = "btnXacNhanThanhToan";
            this.btnXacNhanThanhToan.Size = new System.Drawing.Size(430, 38);
            this.btnXacNhanThanhToan.TabIndex = 8;
            this.btnXacNhanThanhToan.Text = "✓ XÁC NHẬN THU TIỀN";
            this.btnXacNhanThanhToan.UseVisualStyleBackColor = false;
            this.btnXacNhanThanhToan.Click += new System.EventHandler(this.btnXacNhanThanhToan_Click);
            // 
            // txtGhiChuTT
            // 
            this.txtGhiChuTT.Location = new System.Drawing.Point(145, 160);
            this.txtGhiChuTT.Name = "txtGhiChuTT";
            this.txtGhiChuTT.Size = new System.Drawing.Size(315, 25);
            this.txtGhiChuTT.TabIndex = 7;
            // 
            // lblGhiChuTT
            // 
            this.lblGhiChuTT.AutoSize = true;
            this.lblGhiChuTT.Location = new System.Drawing.Point(25, 163);
            this.lblGhiChuTT.Name = "lblGhiChuTT";
            this.lblGhiChuTT.Size = new System.Drawing.Size(58, 19);
            this.lblGhiChuTT.TabIndex = 6;
            this.lblGhiChuTT.Text = "Ghi chú:";
            // 
            // txtNguoiThu
            // 
            this.txtNguoiThu.Location = new System.Drawing.Point(145, 118);
            this.txtNguoiThu.Name = "txtNguoiThu";
            this.txtNguoiThu.Size = new System.Drawing.Size(315, 25);
            this.txtNguoiThu.TabIndex = 5;
            // 
            // lblNguoiThu
            // 
            this.lblNguoiThu.AutoSize = true;
            this.lblNguoiThu.Location = new System.Drawing.Point(25, 121);
            this.lblNguoiThu.Name = "lblNguoiThu";
            this.lblNguoiThu.Size = new System.Drawing.Size(73, 19);
            this.lblNguoiThu.TabIndex = 4;
            this.lblNguoiThu.Text = "Người thu:";
            // 
            // cboHinhThuc
            // 
            this.cboHinhThuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHinhThuc.FormattingEnabled = true;
            this.cboHinhThuc.Items.AddRange(new object[] {
            "TienMat",
            "ChuyenKhoan"});
            this.cboHinhThuc.Location = new System.Drawing.Point(145, 75);
            this.cboHinhThuc.Name = "cboHinhThuc";
            this.cboHinhThuc.Size = new System.Drawing.Size(315, 25);
            this.cboHinhThuc.TabIndex = 3;
            // 
            // lblHinhThuc
            // 
            this.lblHinhThuc.AutoSize = true;
            this.lblHinhThuc.Location = new System.Drawing.Point(25, 78);
            this.lblHinhThuc.Name = "lblHinhThuc";
            this.lblHinhThuc.Size = new System.Drawing.Size(73, 19);
            this.lblHinhThuc.TabIndex = 2;
            this.lblHinhThuc.Text = "Hình thức:";
            // 
            // txtSoTienTra
            // 
            this.txtSoTienTra.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.txtSoTienTra.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.txtSoTienTra.Location = new System.Drawing.Point(145, 30);
            this.txtSoTienTra.Name = "txtSoTienTra";
            this.txtSoTienTra.Size = new System.Drawing.Size(315, 27);
            this.txtSoTienTra.TabIndex = 1;
            // 
            // lblSoTienTra
            // 
            this.lblSoTienTra.AutoSize = true;
            this.lblSoTienTra.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSoTienTra.Location = new System.Drawing.Point(25, 35);
            this.lblSoTienTra.Name = "lblSoTienTra";
            this.lblSoTienTra.Size = new System.Drawing.Size(109, 17);
            this.lblSoTienTra.TabIndex = 0;
            this.lblSoTienTra.Text = "Số tiền thu (đ):";
            // 
            // lblThongTinHDChon
            // 
            this.lblThongTinHDChon.AutoSize = true;
            this.lblThongTinHDChon.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblThongTinHDChon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.lblThongTinHDChon.Location = new System.Drawing.Point(10, 15);
            this.lblThongTinHDChon.Name = "lblThongTinHDChon";
            this.lblThongTinHDChon.Size = new System.Drawing.Size(434, 21);
            this.lblThongTinHDChon.TabIndex = 1;
            this.lblThongTinHDChon.Text = "Chưa chọn hóa đơn (Vui lòng chọn 1 hóa đơn tại Tab 1)";
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpChiTiet.Controls.Add(this.dgvChiTiet);
            this.grpChiTiet.Location = new System.Drawing.Point(10, 45);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Size = new System.Drawing.Size(670, 315);
            this.grpChiTiet.TabIndex = 0;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Bảng kê chi tiết các mục thanh toán (Tiền nhà, điện, nước, DV)";
            // 
            // dgvChiTiet
            // 
            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.AllowUserToDeleteRows = false;
            this.dgvChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTiet.BackgroundColor = System.Drawing.Color.White;
            this.dgvChiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTiet.Location = new System.Drawing.Point(3, 21);
            this.dgvChiTiet.MultiSelect = false;
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.RowHeadersVisible = false;
            this.dgvChiTiet.RowHeadersWidth = 51;
            this.dgvChiTiet.Size = new System.Drawing.Size(664, 291);
            this.dgvChiTiet.TabIndex = 0;
            // 
            // FormHoaDonThanhToan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1200, 610);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.pnlTop);
            this.Name = "FormHoaDonThanhToan";
            this.Text = "Hóa đơn thanh toán";
            this.Load += new System.EventHandler(this.FormHoaDonThanhToan_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabHoaDon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).EndInit();
            this.grpLoc.ResumeLayout(false);
            this.grpLoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLocNam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLocThang)).EndInit();
            this.grpLapHoaDon.ResumeLayout(false);
            this.grpLapHoaDon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudThang)).EndInit();
            this.tabThanhToan.ResumeLayout(false);
            this.tabThanhToan.PerformLayout();
            this.grpLichSu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSuThanhToan)).EndInit();
            this.grpThuTien.ResumeLayout(false);
            this.grpThuTien.PerformLayout();
            this.grpChiTiet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
