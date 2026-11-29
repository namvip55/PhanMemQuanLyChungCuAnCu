namespace AnCuManagement.GUI.Forms
{
    partial class FormChiSoDienNuoc
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpGhiChiSo;
        private System.Windows.Forms.Label lblPhong;
        private System.Windows.Forms.ComboBox cboPhong;
        private System.Windows.Forms.Label lblThangNam;
        private System.Windows.Forms.NumericUpDown nudThang;
        private System.Windows.Forms.NumericUpDown nudNam;
        private System.Windows.Forms.Label lblDienCu;
        private System.Windows.Forms.TextBox txtDienCu;
        private System.Windows.Forms.Label lblDienMoi;
        private System.Windows.Forms.TextBox txtDienMoi;
        private System.Windows.Forms.Label lblNuocCu;
        private System.Windows.Forms.TextBox txtNuocCu;
        private System.Windows.Forms.Label lblNuocMoi;
        private System.Windows.Forms.TextBox txtNuocMoi;
        private System.Windows.Forms.Label lblNguoiGhi;
        private System.Windows.Forms.TextBox txtNguoiGhi;
        private System.Windows.Forms.Label lblDienCalc;
        private System.Windows.Forms.Label lblNuocCalc;
        private System.Windows.Forms.Button btnGhiChiSo;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.GroupBox grpLoc;
        private System.Windows.Forms.Label lblLocPhong;
        private System.Windows.Forms.ComboBox cboLocPhong;
        private System.Windows.Forms.Label lblLocThang;
        private System.Windows.Forms.NumericUpDown nudLocThang;
        private System.Windows.Forms.NumericUpDown nudLocNam;
        private System.Windows.Forms.Button btnLoc;
        private System.Windows.Forms.Button btnTatCa;
        private System.Windows.Forms.DataGridView dgvChiSo;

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
            this.grpGhiChiSo = new System.Windows.Forms.GroupBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.btnGhiChiSo = new System.Windows.Forms.Button();
            this.lblNuocCalc = new System.Windows.Forms.Label();
            this.lblDienCalc = new System.Windows.Forms.Label();
            this.txtNguoiGhi = new System.Windows.Forms.TextBox();
            this.lblNguoiGhi = new System.Windows.Forms.Label();
            this.txtNuocMoi = new System.Windows.Forms.TextBox();
            this.lblNuocMoi = new System.Windows.Forms.Label();
            this.txtNuocCu = new System.Windows.Forms.TextBox();
            this.lblNuocCu = new System.Windows.Forms.Label();
            this.txtDienMoi = new System.Windows.Forms.TextBox();
            this.lblDienMoi = new System.Windows.Forms.Label();
            this.txtDienCu = new System.Windows.Forms.TextBox();
            this.lblDienCu = new System.Windows.Forms.Label();
            this.nudNam = new System.Windows.Forms.NumericUpDown();
            this.nudThang = new System.Windows.Forms.NumericUpDown();
            this.lblThangNam = new System.Windows.Forms.Label();
            this.cboPhong = new System.Windows.Forms.ComboBox();
            this.lblPhong = new System.Windows.Forms.Label();
            this.grpLoc = new System.Windows.Forms.GroupBox();
            this.btnTatCa = new System.Windows.Forms.Button();
            this.btnLoc = new System.Windows.Forms.Button();
            this.nudLocNam = new System.Windows.Forms.NumericUpDown();
            this.nudLocThang = new System.Windows.Forms.NumericUpDown();
            this.lblLocThang = new System.Windows.Forms.Label();
            this.cboLocPhong = new System.Windows.Forms.ComboBox();
            this.lblLocPhong = new System.Windows.Forms.Label();
            this.dgvChiSo = new System.Windows.Forms.DataGridView();
            this.pnlTop.SuspendLayout();
            this.grpGhiChiSo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudThang)).BeginInit();
            this.grpLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLocNam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLocThang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiSo)).BeginInit();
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
            this.lblTitle.Size = new System.Drawing.Size(564, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "UC5: GHI CHỐT CHỈ SỐ CÔNG TƠ ĐIỆN NƯỚC (NGÀY 29-30 HÀNG THÁNG)";
            // 
            // grpGhiChiSo
            // 
            this.grpGhiChiSo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpGhiChiSo.Controls.Add(this.btnLamMoi);
            this.grpGhiChiSo.Controls.Add(this.btnCapNhat);
            this.grpGhiChiSo.Controls.Add(this.btnGhiChiSo);
            this.grpGhiChiSo.Controls.Add(this.lblNuocCalc);
            this.grpGhiChiSo.Controls.Add(this.lblDienCalc);
            this.grpGhiChiSo.Controls.Add(this.txtNguoiGhi);
            this.grpGhiChiSo.Controls.Add(this.lblNguoiGhi);
            this.grpGhiChiSo.Controls.Add(this.txtNuocMoi);
            this.grpGhiChiSo.Controls.Add(this.lblNuocMoi);
            this.grpGhiChiSo.Controls.Add(this.txtNuocCu);
            this.grpGhiChiSo.Controls.Add(this.lblNuocCu);
            this.grpGhiChiSo.Controls.Add(this.txtDienMoi);
            this.grpGhiChiSo.Controls.Add(this.lblDienMoi);
            this.grpGhiChiSo.Controls.Add(this.txtDienCu);
            this.grpGhiChiSo.Controls.Add(this.lblDienCu);
            this.grpGhiChiSo.Controls.Add(this.nudNam);
            this.grpGhiChiSo.Controls.Add(this.nudThang);
            this.grpGhiChiSo.Controls.Add(this.lblThangNam);
            this.grpGhiChiSo.Controls.Add(this.cboPhong);
            this.grpGhiChiSo.Controls.Add(this.lblPhong);
            this.grpGhiChiSo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpGhiChiSo.Location = new System.Drawing.Point(12, 56);
            this.grpGhiChiSo.Name = "grpGhiChiSo";
            this.grpGhiChiSo.Size = new System.Drawing.Size(1176, 175);
            this.grpGhiChiSo.TabIndex = 1;
            this.grpGhiChiSo.TabStop = false;
            this.grpGhiChiSo.Text = "Nhập và tính toán chỉ số công tơ";
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Location = new System.Drawing.Point(920, 130);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(100, 32);
            this.btnLamMoi.TabIndex = 19;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.btnCapNhat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCapNhat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCapNhat.ForeColor = System.Drawing.Color.White;
            this.btnCapNhat.Location = new System.Drawing.Point(800, 130);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(100, 32);
            this.btnCapNhat.TabIndex = 18;
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.UseVisualStyleBackColor = false;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnGhiChiSo
            // 
            this.btnGhiChiSo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnGhiChiSo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGhiChiSo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGhiChiSo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnGhiChiSo.ForeColor = System.Drawing.Color.White;
            this.btnGhiChiSo.Location = new System.Drawing.Point(645, 130);
            this.btnGhiChiSo.Name = "btnGhiChiSo";
            this.btnGhiChiSo.Size = new System.Drawing.Size(140, 32);
            this.btnGhiChiSo.TabIndex = 17;
            this.btnGhiChiSo.Text = "💾 Lưu chốt chỉ số";
            this.btnGhiChiSo.UseVisualStyleBackColor = false;
            this.btnGhiChiSo.Click += new System.EventHandler(this.btnGhiChiSo_Click);
            // 
            // lblNuocCalc
            // 
            this.lblNuocCalc.AutoSize = true;
            this.lblNuocCalc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblNuocCalc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.lblNuocCalc.Location = new System.Drawing.Point(400, 105);
            this.lblNuocCalc.Name = "lblNuocCalc";
            this.lblNuocCalc.Size = new System.Drawing.Size(217, 17);
            this.lblNuocCalc.TabIndex = 16;
            this.lblNuocCalc.Text = "Nước dùng: 0 m³ (~ 0 đ tiền nước)";
            // 
            // lblDienCalc
            // 
            this.lblDienCalc.AutoSize = true;
            this.lblDienCalc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDienCalc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(81)))), ((int)(((byte)(0)))));
            this.lblDienCalc.Location = new System.Drawing.Point(400, 68);
            this.lblDienCalc.Name = "lblDienCalc";
            this.lblDienCalc.Size = new System.Drawing.Size(262, 17);
            this.lblDienCalc.TabIndex = 15;
            this.lblDienCalc.Text = "Điện dùng: 0 kWh (~ 0 đ theo bậc thang EVN)";
            // 
            // txtNguoiGhi
            // 
            this.txtNguoiGhi.Location = new System.Drawing.Point(105, 135);
            this.txtNguoiGhi.Name = "txtNguoiGhi";
            this.txtNguoiGhi.Size = new System.Drawing.Size(250, 24);
            this.txtNguoiGhi.TabIndex = 14;
            // 
            // lblNguoiGhi
            // 
            this.lblNguoiGhi.AutoSize = true;
            this.lblNguoiGhi.Location = new System.Drawing.Point(15, 138);
            this.lblNguoiGhi.Name = "lblNguoiGhi";
            this.lblNguoiGhi.Size = new System.Drawing.Size(69, 17);
            this.lblNguoiGhi.TabIndex = 13;
            this.lblNguoiGhi.Text = "Người ghi:";
            // 
            // txtNuocMoi
            // 
            this.txtNuocMoi.Location = new System.Drawing.Point(265, 100);
            this.txtNuocMoi.Name = "txtNuocMoi";
            this.txtNuocMoi.Size = new System.Drawing.Size(90, 24);
            this.txtNuocMoi.TabIndex = 12;
            this.txtNuocMoi.Text = "0";
            this.txtNuocMoi.TextChanged += new System.EventHandler(this.txtNuocMoi_TextChanged);
            // 
            // lblNuocMoi
            // 
            this.lblNuocMoi.AutoSize = true;
            this.lblNuocMoi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblNuocMoi.Location = new System.Drawing.Point(195, 103);
            this.lblNuocMoi.Name = "lblNuocMoi";
            this.lblNuocMoi.Size = new System.Drawing.Size(71, 17);
            this.lblNuocMoi.TabIndex = 11;
            this.lblNuocMoi.Text = "Nước mới:";
            // 
            // txtNuocCu
            // 
            this.txtNuocCu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.txtNuocCu.Location = new System.Drawing.Point(85, 100);
            this.txtNuocCu.Name = "txtNuocCu";
            this.txtNuocCu.Size = new System.Drawing.Size(90, 24);
            this.txtNuocCu.TabIndex = 10;
            this.txtNuocCu.Text = "0";
            this.txtNuocCu.TextChanged += new System.EventHandler(this.txtNuocCu_TextChanged);
            // 
            // lblNuocCu
            // 
            this.lblNuocCu.AutoSize = true;
            this.lblNuocCu.Location = new System.Drawing.Point(15, 103);
            this.lblNuocCu.Name = "lblNuocCu";
            this.lblNuocCu.Size = new System.Drawing.Size(60, 17);
            this.lblNuocCu.TabIndex = 9;
            this.lblNuocCu.Text = "Nước cũ:";
            // 
            // txtDienMoi
            // 
            this.txtDienMoi.Location = new System.Drawing.Point(265, 65);
            this.txtDienMoi.Name = "txtDienMoi";
            this.txtDienMoi.Size = new System.Drawing.Size(90, 24);
            this.txtDienMoi.TabIndex = 8;
            this.txtDienMoi.Text = "0";
            this.txtDienMoi.TextChanged += new System.EventHandler(this.txtDienMoi_TextChanged);
            // 
            // lblDienMoi
            // 
            this.lblDienMoi.AutoSize = true;
            this.lblDienMoi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDienMoi.Location = new System.Drawing.Point(195, 68);
            this.lblDienMoi.Name = "lblDienMoi";
            this.lblDienMoi.Size = new System.Drawing.Size(68, 17);
            this.lblDienMoi.TabIndex = 7;
            this.lblDienMoi.Text = "Điện mới:";
            // 
            // txtDienCu
            // 
            this.txtDienCu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.txtDienCu.Location = new System.Drawing.Point(85, 65);
            this.txtDienCu.Name = "txtDienCu";
            this.txtDienCu.Size = new System.Drawing.Size(90, 24);
            this.txtDienCu.TabIndex = 6;
            this.txtDienCu.Text = "0";
            this.txtDienCu.TextChanged += new System.EventHandler(this.txtDienCu_TextChanged);
            // 
            // lblDienCu
            // 
            this.lblDienCu.AutoSize = true;
            this.lblDienCu.Location = new System.Drawing.Point(15, 68);
            this.lblDienCu.Name = "lblDienCu";
            this.lblDienCu.Size = new System.Drawing.Size(57, 17);
            this.lblDienCu.TabIndex = 5;
            this.lblDienCu.Text = "Điện cũ:";
            // 
            // nudNam
            // 
            this.nudNam.Location = new System.Drawing.Point(400, 28);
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
            this.nudNam.Size = new System.Drawing.Size(75, 24);
            this.nudNam.TabIndex = 4;
            this.nudNam.Value = new decimal(new int[] {
            2025,
            0,
            0,
            0});
            this.nudNam.ValueChanged += new System.EventHandler(this.nudThangNam_ValueChanged);
            // 
            // nudThang
            // 
            this.nudThang.Location = new System.Drawing.Point(335, 28);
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
            this.nudThang.Size = new System.Drawing.Size(55, 24);
            this.nudThang.TabIndex = 3;
            this.nudThang.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudThang.ValueChanged += new System.EventHandler(this.nudThangNam_ValueChanged);
            // 
            // lblThangNam
            // 
            this.lblThangNam.AutoSize = true;
            this.lblThangNam.Location = new System.Drawing.Point(250, 31);
            this.lblThangNam.Name = "lblThangNam";
            this.lblThangNam.Size = new System.Drawing.Size(78, 17);
            this.lblThangNam.TabIndex = 2;
            this.lblThangNam.Text = "Kỳ (Th/Năm):";
            // 
            // cboPhong
            // 
            this.cboPhong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPhong.FormattingEnabled = true;
            this.cboPhong.Location = new System.Drawing.Point(85, 28);
            this.cboPhong.Name = "cboPhong";
            this.cboPhong.Size = new System.Drawing.Size(140, 25);
            this.cboPhong.TabIndex = 1;
            this.cboPhong.SelectedIndexChanged += new System.EventHandler(this.cboPhong_SelectedIndexChanged);
            // 
            // lblPhong
            // 
            this.lblPhong.AutoSize = true;
            this.lblPhong.Location = new System.Drawing.Point(15, 31);
            this.lblPhong.Name = "lblPhong";
            this.lblPhong.Size = new System.Drawing.Size(47, 17);
            this.lblPhong.TabIndex = 0;
            this.lblPhong.Text = "Phòng:";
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
            this.grpLoc.Controls.Add(this.cboLocPhong);
            this.grpLoc.Controls.Add(this.lblLocPhong);
            this.grpLoc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpLoc.Location = new System.Drawing.Point(12, 237);
            this.grpLoc.Name = "grpLoc";
            this.grpLoc.Size = new System.Drawing.Size(1176, 65);
            this.grpLoc.TabIndex = 2;
            this.grpLoc.TabStop = false;
            this.grpLoc.Text = "Tra cứu lịch sử tiêu thụ điện nước";
            // 
            // btnTatCa
            // 
            this.btnTatCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.btnTatCa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTatCa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTatCa.Location = new System.Drawing.Point(620, 24);
            this.btnTatCa.Name = "btnTatCa";
            this.btnTatCa.Size = new System.Drawing.Size(120, 28);
            this.btnTatCa.TabIndex = 6;
            this.btnTatCa.Text = "Hiển thị tất cả";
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
            this.btnLoc.Location = new System.Drawing.Point(490, 24);
            this.btnLoc.Name = "btnLoc";
            this.btnLoc.Size = new System.Drawing.Size(110, 28);
            this.btnLoc.TabIndex = 5;
            this.btnLoc.Text = "Lọc dữ liệu";
            this.btnLoc.UseVisualStyleBackColor = false;
            this.btnLoc.Click += new System.EventHandler(this.btnLoc_Click);
            // 
            // nudLocNam
            // 
            this.nudLocNam.Location = new System.Drawing.Point(385, 27);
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
            this.nudLocNam.Size = new System.Drawing.Size(75, 24);
            this.nudLocNam.TabIndex = 4;
            this.nudLocNam.Value = new decimal(new int[] {
            2025,
            0,
            0,
            0});
            // 
            // nudLocThang
            // 
            this.nudLocThang.Location = new System.Drawing.Point(320, 27);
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
            this.nudLocThang.Size = new System.Drawing.Size(55, 24);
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
            this.lblLocThang.Location = new System.Drawing.Point(235, 30);
            this.lblLocThang.Name = "lblLocThang";
            this.lblLocThang.Size = new System.Drawing.Size(78, 17);
            this.lblLocThang.TabIndex = 2;
            this.lblLocThang.Text = "Kỳ (Th/Năm):";
            // 
            // cboLocPhong
            // 
            this.cboLocPhong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocPhong.FormattingEnabled = true;
            this.cboLocPhong.Location = new System.Drawing.Point(70, 27);
            this.cboLocPhong.Name = "cboLocPhong";
            this.cboLocPhong.Size = new System.Drawing.Size(140, 25);
            this.cboLocPhong.TabIndex = 1;
            // 
            // lblLocPhong
            // 
            this.lblLocPhong.AutoSize = true;
            this.lblLocPhong.Location = new System.Drawing.Point(15, 30);
            this.lblLocPhong.Name = "lblLocPhong";
            this.lblLocPhong.Size = new System.Drawing.Size(47, 17);
            this.lblLocPhong.TabIndex = 0;
            this.lblLocPhong.Text = "Phòng:";
            // 
            // dgvChiSo
            // 
            this.dgvChiSo.AllowUserToAddRows = false;
            this.dgvChiSo.AllowUserToDeleteRows = false;
            this.dgvChiSo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvChiSo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiSo.BackgroundColor = System.Drawing.Color.White;
            this.dgvChiSo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiSo.Location = new System.Drawing.Point(12, 310);
            this.dgvChiSo.MultiSelect = false;
            this.dgvChiSo.Name = "dgvChiSo";
            this.dgvChiSo.ReadOnly = true;
            this.dgvChiSo.RowHeadersVisible = false;
            this.dgvChiSo.RowHeadersWidth = 51;
            this.dgvChiSo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiSo.Size = new System.Drawing.Size(1176, 290);
            this.dgvChiSo.TabIndex = 3;
            this.dgvChiSo.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvChiSo_CellClick);
            // 
            // FormChiSoDienNuoc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1200, 610);
            this.Controls.Add(this.dgvChiSo);
            this.Controls.Add(this.grpLoc);
            this.Controls.Add(this.grpGhiChiSo);
            this.Controls.Add(this.pnlTop);
            this.Name = "FormChiSoDienNuoc";
            this.Text = "Chỉ số điện nước";
            this.Load += new System.EventHandler(this.FormChiSoDienNuoc_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.grpGhiChiSo.ResumeLayout(false);
            this.grpGhiChiSo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudThang)).EndInit();
            this.grpLoc.ResumeLayout(false);
            this.grpLoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLocNam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLocThang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiSo)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
