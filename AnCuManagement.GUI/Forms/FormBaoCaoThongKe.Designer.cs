namespace AnCuManagement.GUI.Forms
{
    partial class FormBaoCaoThongKe
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.TabControl tabReports;
        private System.Windows.Forms.TabPage tabDashboard;
        private System.Windows.Forms.TabPage tabDoanhThu;
        private System.Windows.Forms.TabPage tabCongNo;
        private System.Windows.Forms.TabPage tabPhongKhach;

        // Dashboard controls
        private AnCuManagement.GUI.UserControls.UCDashboardCard cardTyLeLapDay;
        private AnCuManagement.GUI.UserControls.UCDashboardCard cardDoanhThu;
        private AnCuManagement.GUI.UserControls.UCDashboardCard cardCongNo;
        private AnCuManagement.GUI.UserControls.UCDashboardCard cardKhachThue;
        private System.Windows.Forms.Button btnLamMoiDashboard;
        private System.Windows.Forms.GroupBox grpDoanhThuNam;
        private System.Windows.Forms.SplitContainer splitDashboard;
        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.DataGridView dgvDoanhThuNam;

        // Doanh thu controls
        private System.Windows.Forms.Panel pnlFilterDT;
        private System.Windows.Forms.Label lblThangDT;
        private System.Windows.Forms.NumericUpDown nudThangDT;
        private System.Windows.Forms.Label lblNamDT;
        private System.Windows.Forms.NumericUpDown nudNamDT;
        private System.Windows.Forms.Button btnXemDT;
        private System.Windows.Forms.Button btnXuatExcelDT;
        private System.Windows.Forms.Label lblTongDoanhThu;
        private System.Windows.Forms.DataGridView dgvDoanhThu;

        // Cong no controls
        private System.Windows.Forms.Panel pnlFilterCN;
        private System.Windows.Forms.Label lblThangCN;
        private System.Windows.Forms.NumericUpDown nudThangCN;
        private System.Windows.Forms.Label lblNamCN;
        private System.Windows.Forms.NumericUpDown nudNamCN;
        private System.Windows.Forms.Button btnXemCN;
        private System.Windows.Forms.Button btnXuatExcelCN;
        private System.Windows.Forms.DataGridView dgvCongNo;

        // Phong & Khach controls
        private System.Windows.Forms.SplitContainer splitPhongKhach;
        private System.Windows.Forms.GroupBox grpPhong;
        private System.Windows.Forms.DataGridView dgvPhong;
        private System.Windows.Forms.Button btnXuatExcelPhong;
        private System.Windows.Forms.GroupBox grpKhach;
        private System.Windows.Forms.DataGridView dgvKhach;
        private System.Windows.Forms.Button btnXuatExcelKhach;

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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.tabReports = new System.Windows.Forms.TabControl();
            this.tabDashboard = new System.Windows.Forms.TabPage();
            this.btnLamMoiDashboard = new System.Windows.Forms.Button();
            this.grpDoanhThuNam = new System.Windows.Forms.GroupBox();
            this.splitDashboard = new System.Windows.Forms.SplitContainer();
            this.pnlChart = new System.Windows.Forms.Panel();
            this.dgvDoanhThuNam = new System.Windows.Forms.DataGridView();
            this.cardKhachThue = new AnCuManagement.GUI.UserControls.UCDashboardCard();
            this.cardCongNo = new AnCuManagement.GUI.UserControls.UCDashboardCard();
            this.cardDoanhThu = new AnCuManagement.GUI.UserControls.UCDashboardCard();
            this.cardTyLeLapDay = new AnCuManagement.GUI.UserControls.UCDashboardCard();
            this.tabDoanhThu = new System.Windows.Forms.TabPage();
            this.dgvDoanhThu = new System.Windows.Forms.DataGridView();
            this.pnlFilterDT = new System.Windows.Forms.Panel();
            this.lblTongDoanhThu = new System.Windows.Forms.Label();
            this.btnXuatExcelDT = new System.Windows.Forms.Button();
            this.btnXemDT = new System.Windows.Forms.Button();
            this.nudNamDT = new System.Windows.Forms.NumericUpDown();
            this.lblNamDT = new System.Windows.Forms.Label();
            this.nudThangDT = new System.Windows.Forms.NumericUpDown();
            this.lblThangDT = new System.Windows.Forms.Label();
            this.tabCongNo = new System.Windows.Forms.TabPage();
            this.dgvCongNo = new System.Windows.Forms.DataGridView();
            this.pnlFilterCN = new System.Windows.Forms.Panel();
            this.btnXuatExcelCN = new System.Windows.Forms.Button();
            this.btnXemCN = new System.Windows.Forms.Button();
            this.nudNamCN = new System.Windows.Forms.NumericUpDown();
            this.lblNamCN = new System.Windows.Forms.Label();
            this.nudThangCN = new System.Windows.Forms.NumericUpDown();
            this.lblThangCN = new System.Windows.Forms.Label();
            this.tabPhongKhach = new System.Windows.Forms.TabPage();
            this.splitPhongKhach = new System.Windows.Forms.SplitContainer();
            this.grpPhong = new System.Windows.Forms.GroupBox();
            this.btnXuatExcelPhong = new System.Windows.Forms.Button();
            this.dgvPhong = new System.Windows.Forms.DataGridView();
            this.grpKhach = new System.Windows.Forms.GroupBox();
            this.btnXuatExcelKhach = new System.Windows.Forms.Button();
            this.dgvKhach = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.tabReports.SuspendLayout();
            this.tabDashboard.SuspendLayout();
            this.grpDoanhThuNam.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThuNam)).BeginInit();
            this.tabDoanhThu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).BeginInit();
            this.pnlFilterDT.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNamDT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudThangDT)).BeginInit();
            this.tabCongNo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCongNo)).BeginInit();
            this.pnlFilterCN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNamCN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudThangCN)).BeginInit();
            this.tabPhongKhach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitPhongKhach)).BeginInit();
            this.splitPhongKhach.Panel1.SuspendLayout();
            this.splitPhongKhach.Panel2.SuspendLayout();
            this.splitPhongKhach.SuspendLayout();
            this.grpPhong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhong)).BeginInit();
            this.grpKhach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhach)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1200, 48);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(12, 11);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(785, 25);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "UC8: BÁO CÁO THỐNG KÊ TÀI CHÍNH, DOANH THU & TỶ LỆ LẤP ĐẦY PHÒNG CHUNG CƯ";
            // 
            // tabReports
            // 
            this.tabReports.Controls.Add(this.tabDashboard);
            this.tabReports.Controls.Add(this.tabDoanhThu);
            this.tabReports.Controls.Add(this.tabCongNo);
            this.tabReports.Controls.Add(this.tabPhongKhach);
            this.tabReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabReports.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.tabReports.Location = new System.Drawing.Point(0, 48);
            this.tabReports.Name = "tabReports";
            this.tabReports.SelectedIndex = 0;
            this.tabReports.Size = new System.Drawing.Size(1200, 562);
            this.tabReports.TabIndex = 1;
            // 
            // tabDashboard
            // 
            this.tabDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabDashboard.Controls.Add(this.btnLamMoiDashboard);
            this.tabDashboard.Controls.Add(this.grpDoanhThuNam);
            this.tabDashboard.Controls.Add(this.cardKhachThue);
            this.tabDashboard.Controls.Add(this.cardCongNo);
            this.tabDashboard.Controls.Add(this.cardDoanhThu);
            this.tabDashboard.Controls.Add(this.cardTyLeLapDay);
            this.tabDashboard.Location = new System.Drawing.Point(4, 26);
            this.tabDashboard.Name = "tabDashboard";
            this.tabDashboard.Padding = new System.Windows.Forms.Padding(12);
            this.tabDashboard.Size = new System.Drawing.Size(1192, 532);
            this.tabDashboard.TabIndex = 0;
            this.tabDashboard.Text = "📊 Dashboard Tổng quan";
            // 
            // btnLamMoiDashboard
            // 
            this.btnLamMoiDashboard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLamMoiDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(136)))), ((int)(((byte)(229)))));
            this.btnLamMoiDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoiDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoiDashboard.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnLamMoiDashboard.ForeColor = System.Drawing.Color.White;
            this.btnLamMoiDashboard.Location = new System.Drawing.Point(1020, 136);
            this.btnLamMoiDashboard.Name = "btnLamMoiDashboard";
            this.btnLamMoiDashboard.Size = new System.Drawing.Size(160, 32);
            this.btnLamMoiDashboard.TabIndex = 5;
            this.btnLamMoiDashboard.Text = "🔄 Làm mới số liệu";
            this.btnLamMoiDashboard.UseVisualStyleBackColor = false;
            this.btnLamMoiDashboard.Click += new System.EventHandler(this.btnLamMoiDashboard_Click);
            // 
            // grpDoanhThuNam
            // 
            this.grpDoanhThuNam.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDoanhThuNam.Controls.Add(this.splitDashboard);
            this.grpDoanhThuNam.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpDoanhThuNam.Location = new System.Drawing.Point(12, 175);
            this.grpDoanhThuNam.Name = "grpDoanhThuNam";
            this.grpDoanhThuNam.Size = new System.Drawing.Size(1168, 345);
            this.grpDoanhThuNam.TabIndex = 4;
            this.grpDoanhThuNam.TabStop = false;
            this.grpDoanhThuNam.Text = "Biểu đồ & Bảng kê doanh thu theo từng tháng trong năm";
            // 
            // splitDashboard
            // 
            this.splitDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitDashboard.Location = new System.Drawing.Point(3, 21);
            this.splitDashboard.Name = "splitDashboard";
            this.splitDashboard.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.splitDashboard.Panel1.Controls.Add(this.pnlChart);
            this.splitDashboard.Panel2.Controls.Add(this.dgvDoanhThuNam);
            this.splitDashboard.Size = new System.Drawing.Size(1162, 348);
            this.splitDashboard.SplitterDistance = 620;
            this.splitDashboard.TabIndex = 0;
            // 
            // pnlChart
            // 
            this.pnlChart.BackColor = System.Drawing.Color.White;
            this.pnlChart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChart.Location = new System.Drawing.Point(0, 0);
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.Size = new System.Drawing.Size(620, 348);
            this.pnlChart.TabIndex = 0;
            this.pnlChart.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChart_Paint);
            // 
            // dgvDoanhThuNam
            // 
            this.dgvDoanhThuNam.AllowUserToAddRows = false;
            this.dgvDoanhThuNam.AllowUserToDeleteRows = false;
            this.dgvDoanhThuNam.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDoanhThuNam.BackgroundColor = System.Drawing.Color.White;
            this.dgvDoanhThuNam.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDoanhThuNam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDoanhThuNam.Location = new System.Drawing.Point(0, 0);
            this.dgvDoanhThuNam.Name = "dgvDoanhThuNam";
            this.dgvDoanhThuNam.ReadOnly = true;
            this.dgvDoanhThuNam.RowHeadersVisible = false;
            this.dgvDoanhThuNam.Size = new System.Drawing.Size(538, 348);
            this.dgvDoanhThuNam.TabIndex = 0;
            // 
            // cardKhachThue
            // 
            this.cardKhachThue.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(124)))), ((int)(((byte)(0)))));
            this.cardKhachThue.BackColor = System.Drawing.Color.White;
            this.cardKhachThue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardKhachThue.Location = new System.Drawing.Point(888, 12);
            this.cardKhachThue.Name = "cardKhachThue";
            this.cardKhachThue.Size = new System.Drawing.Size(280, 120);
            this.cardKhachThue.SubText = "Đang lưu trú tạm trú";
            this.cardKhachThue.TabIndex = 3;
            this.cardKhachThue.Title = "TỔNG CƯ DÂN";
            this.cardKhachThue.Value = "120 người";
            this.cardKhachThue.ValueColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(81)))), ((int)(((byte)(0)))));
            // 
            // cardCongNo
            // 
            this.cardCongNo.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            this.cardCongNo.BackColor = System.Drawing.Color.White;
            this.cardCongNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardCongNo.Location = new System.Drawing.Point(596, 12);
            this.cardCongNo.Name = "cardCongNo";
            this.cardCongNo.Size = new System.Drawing.Size(280, 120);
            this.cardCongNo.SubText = "Cần đôn đốc thanh toán";
            this.cardCongNo.TabIndex = 2;
            this.cardCongNo.Title = "TỔNG CÔNG NỢ";
            this.cardCongNo.Value = "0 đ";
            this.cardCongNo.ValueColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            // 
            // cardDoanhThu
            // 
            this.cardDoanhThu.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.cardDoanhThu.BackColor = System.Drawing.Color.White;
            this.cardDoanhThu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardDoanhThu.Location = new System.Drawing.Point(304, 12);
            this.cardDoanhThu.Name = "cardDoanhThu";
            this.cardDoanhThu.Size = new System.Drawing.Size(280, 120);
            this.cardDoanhThu.SubText = "Tháng hiện tại";
            this.cardDoanhThu.TabIndex = 1;
            this.cardDoanhThu.Title = "DOANH THU THÁNG";
            this.cardDoanhThu.Value = "0 đ";
            this.cardDoanhThu.ValueColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(101)))), ((int)(((byte)(192)))));
            // 
            // cardTyLeLapDay
            // 
            this.cardTyLeLapDay.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.cardTyLeLapDay.BackColor = System.Drawing.Color.White;
            this.cardTyLeLapDay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardTyLeLapDay.Location = new System.Drawing.Point(12, 12);
            this.cardTyLeLapDay.Name = "cardTyLeLapDay";
            this.cardTyLeLapDay.Size = new System.Drawing.Size(280, 120);
            this.cardTyLeLapDay.SubText = "0/0 phòng";
            this.cardTyLeLapDay.TabIndex = 0;
            this.cardTyLeLapDay.Title = "TỶ LỆ LẤP ĐẦY";
            this.cardTyLeLapDay.Value = "0%";
            this.cardTyLeLapDay.ValueColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            // 
            // tabDoanhThu
            // 
            this.tabDoanhThu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabDoanhThu.Controls.Add(this.dgvDoanhThu);
            this.tabDoanhThu.Controls.Add(this.pnlFilterDT);
            this.tabDoanhThu.Location = new System.Drawing.Point(4, 26);
            this.tabDoanhThu.Name = "tabDoanhThu";
            this.tabDoanhThu.Padding = new System.Windows.Forms.Padding(10);
            this.tabDoanhThu.Size = new System.Drawing.Size(1192, 532);
            this.tabDoanhThu.TabIndex = 1;
            this.tabDoanhThu.Text = "💰 Báo cáo Doanh thu";
            // 
            // dgvDoanhThu
            // 
            this.dgvDoanhThu.AllowUserToAddRows = false;
            this.dgvDoanhThu.AllowUserToDeleteRows = false;
            this.dgvDoanhThu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDoanhThu.BackgroundColor = System.Drawing.Color.White;
            this.dgvDoanhThu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDoanhThu.Location = new System.Drawing.Point(10, 60);
            this.dgvDoanhThu.Name = "dgvDoanhThu";
            this.dgvDoanhThu.ReadOnly = true;
            this.dgvDoanhThu.RowHeadersVisible = false;
            this.dgvDoanhThu.Size = new System.Drawing.Size(1172, 462);
            this.dgvDoanhThu.TabIndex = 1;
            // 
            // pnlFilterDT
            // 
            this.pnlFilterDT.Controls.Add(this.lblTongDoanhThu);
            this.pnlFilterDT.Controls.Add(this.btnXuatExcelDT);
            this.pnlFilterDT.Controls.Add(this.btnXemDT);
            this.pnlFilterDT.Controls.Add(this.nudNamDT);
            this.pnlFilterDT.Controls.Add(this.lblNamDT);
            this.pnlFilterDT.Controls.Add(this.nudThangDT);
            this.pnlFilterDT.Controls.Add(this.lblThangDT);
            this.pnlFilterDT.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterDT.Location = new System.Drawing.Point(10, 10);
            this.pnlFilterDT.Name = "pnlFilterDT";
            this.pnlFilterDT.Size = new System.Drawing.Size(1172, 50);
            this.pnlFilterDT.TabIndex = 0;
            // 
            // lblTongDoanhThu
            // 
            this.lblTongDoanhThu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTongDoanhThu.AutoSize = true;
            this.lblTongDoanhThu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTongDoanhThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(35)))), ((int)(((byte)(126)))));
            this.lblTongDoanhThu.Location = new System.Drawing.Point(820, 14);
            this.lblTongDoanhThu.Name = "lblTongDoanhThu";
            this.lblTongDoanhThu.Size = new System.Drawing.Size(148, 20);
            this.lblTongDoanhThu.TabIndex = 6;
            this.lblTongDoanhThu.Text = "Tổng cộng: 0 VNĐ";
            // 
            // btnXuatExcelDT
            // 
            this.btnXuatExcelDT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnXuatExcelDT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXuatExcelDT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatExcelDT.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnXuatExcelDT.ForeColor = System.Drawing.Color.White;
            this.btnXuatExcelDT.Location = new System.Drawing.Point(440, 9);
            this.btnXuatExcelDT.Name = "btnXuatExcelDT";
            this.btnXuatExcelDT.Size = new System.Drawing.Size(150, 32);
            this.btnXuatExcelDT.TabIndex = 5;
            this.btnXuatExcelDT.Text = "📥 Xuất Excel (UC8.5)";
            this.btnXuatExcelDT.UseVisualStyleBackColor = false;
            this.btnXuatExcelDT.Click += new System.EventHandler(this.btnXuatExcelDT_Click);
            // 
            // btnXemDT
            // 
            this.btnXemDT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnXemDT.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXemDT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemDT.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnXemDT.ForeColor = System.Drawing.Color.White;
            this.btnXemDT.Location = new System.Drawing.Point(300, 9);
            this.btnXemDT.Name = "btnXemDT";
            this.btnXemDT.Size = new System.Drawing.Size(130, 32);
            this.btnXemDT.TabIndex = 4;
            this.btnXemDT.Text = "🔍 Xem báo cáo";
            this.btnXemDT.UseVisualStyleBackColor = false;
            this.btnXemDT.Click += new System.EventHandler(this.btnXemDT_Click);
            // 
            // nudNamDT
            // 
            this.nudNamDT.Location = new System.Drawing.Point(195, 12);
            this.nudNamDT.Maximum = new decimal(new int[] {
            2050,
            0,
            0,
            0});
            this.nudNamDT.Minimum = new decimal(new int[] {
            2020,
            0,
            0,
            0});
            this.nudNamDT.Name = "nudNamDT";
            this.nudNamDT.Size = new System.Drawing.Size(80, 25);
            this.nudNamDT.TabIndex = 3;
            this.nudNamDT.Value = new decimal(new int[] {
            2026,
            0,
            0,
            0});
            // 
            // lblNamDT
            // 
            this.lblNamDT.AutoSize = true;
            this.lblNamDT.Location = new System.Drawing.Point(150, 16);
            this.lblNamDT.Name = "lblNamDT";
            this.lblNamDT.Size = new System.Drawing.Size(41, 19);
            this.lblNamDT.TabIndex = 2;
            this.lblNamDT.Text = "Năm:";
            // 
            // nudThangDT
            // 
            this.nudThangDT.Location = new System.Drawing.Point(65, 12);
            this.nudThangDT.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudThangDT.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudThangDT.Name = "nudThangDT";
            this.nudThangDT.Size = new System.Drawing.Size(65, 25);
            this.nudThangDT.TabIndex = 1;
            this.nudThangDT.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lblThangDT
            // 
            this.lblThangDT.AutoSize = true;
            this.lblThangDT.Location = new System.Drawing.Point(10, 16);
            this.lblThangDT.Name = "lblThangDT";
            this.lblThangDT.Size = new System.Drawing.Size(50, 19);
            this.lblThangDT.TabIndex = 0;
            this.lblThangDT.Text = "Tháng:";
            // 
            // tabCongNo
            // 
            this.tabCongNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabCongNo.Controls.Add(this.dgvCongNo);
            this.tabCongNo.Controls.Add(this.pnlFilterCN);
            this.tabCongNo.Location = new System.Drawing.Point(4, 26);
            this.tabCongNo.Name = "tabCongNo";
            this.tabCongNo.Padding = new System.Windows.Forms.Padding(10);
            this.tabCongNo.Size = new System.Drawing.Size(1192, 532);
            this.tabCongNo.TabIndex = 2;
            this.tabCongNo.Text = "⚠️ Báo cáo Công nợ";
            // 
            // dgvCongNo
            // 
            this.dgvCongNo.AllowUserToAddRows = false;
            this.dgvCongNo.AllowUserToDeleteRows = false;
            this.dgvCongNo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCongNo.BackgroundColor = System.Drawing.Color.White;
            this.dgvCongNo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCongNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCongNo.Location = new System.Drawing.Point(10, 60);
            this.dgvCongNo.Name = "dgvCongNo";
            this.dgvCongNo.ReadOnly = true;
            this.dgvCongNo.RowHeadersVisible = false;
            this.dgvCongNo.Size = new System.Drawing.Size(1172, 462);
            this.dgvCongNo.TabIndex = 3;
            // 
            // pnlFilterCN
            // 
            this.pnlFilterCN.Controls.Add(this.btnXuatExcelCN);
            this.pnlFilterCN.Controls.Add(this.btnXemCN);
            this.pnlFilterCN.Controls.Add(this.nudNamCN);
            this.pnlFilterCN.Controls.Add(this.lblNamCN);
            this.pnlFilterCN.Controls.Add(this.nudThangCN);
            this.pnlFilterCN.Controls.Add(this.lblThangCN);
            this.pnlFilterCN.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterCN.Location = new System.Drawing.Point(10, 10);
            this.pnlFilterCN.Name = "pnlFilterCN";
            this.pnlFilterCN.Size = new System.Drawing.Size(1172, 50);
            this.pnlFilterCN.TabIndex = 2;
            // 
            // btnXuatExcelCN
            // 
            this.btnXuatExcelCN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnXuatExcelCN.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXuatExcelCN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatExcelCN.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnXuatExcelCN.ForeColor = System.Drawing.Color.White;
            this.btnXuatExcelCN.Location = new System.Drawing.Point(440, 9);
            this.btnXuatExcelCN.Name = "btnXuatExcelCN";
            this.btnXuatExcelCN.Size = new System.Drawing.Size(150, 32);
            this.btnXuatExcelCN.TabIndex = 5;
            this.btnXuatExcelCN.Text = "📥 Xuất Excel (UC8.5)";
            this.btnXuatExcelCN.UseVisualStyleBackColor = false;
            this.btnXuatExcelCN.Click += new System.EventHandler(this.btnXuatExcelCN_Click);
            // 
            // btnXemCN
            // 
            this.btnXemCN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnXemCN.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXemCN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemCN.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnXemCN.ForeColor = System.Drawing.Color.White;
            this.btnXemCN.Location = new System.Drawing.Point(300, 9);
            this.btnXemCN.Name = "btnXemCN";
            this.btnXemCN.Size = new System.Drawing.Size(130, 32);
            this.btnXemCN.TabIndex = 4;
            this.btnXemCN.Text = "🔍 Xem công nợ";
            this.btnXemCN.UseVisualStyleBackColor = false;
            this.btnXemCN.Click += new System.EventHandler(this.btnXemCN_Click);
            // 
            // nudNamCN
            // 
            this.nudNamCN.Location = new System.Drawing.Point(195, 12);
            this.nudNamCN.Maximum = new decimal(new int[] {
            2050,
            0,
            0,
            0});
            this.nudNamCN.Minimum = new decimal(new int[] {
            2020,
            0,
            0,
            0});
            this.nudNamCN.Name = "nudNamCN";
            this.nudNamCN.Size = new System.Drawing.Size(80, 25);
            this.nudNamCN.TabIndex = 3;
            this.nudNamCN.Value = new decimal(new int[] {
            2026,
            0,
            0,
            0});
            // 
            // lblNamCN
            // 
            this.lblNamCN.AutoSize = true;
            this.lblNamCN.Location = new System.Drawing.Point(150, 16);
            this.lblNamCN.Name = "lblNamCN";
            this.lblNamCN.Size = new System.Drawing.Size(41, 19);
            this.lblNamCN.TabIndex = 2;
            this.lblNamCN.Text = "Năm:";
            // 
            // nudThangCN
            // 
            this.nudThangCN.Location = new System.Drawing.Point(65, 12);
            this.nudThangCN.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudThangCN.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudThangCN.Name = "nudThangCN";
            this.nudThangCN.Size = new System.Drawing.Size(65, 25);
            this.nudThangCN.TabIndex = 1;
            this.nudThangCN.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lblThangCN
            // 
            this.lblThangCN.AutoSize = true;
            this.lblThangCN.Location = new System.Drawing.Point(10, 16);
            this.lblThangCN.Name = "lblThangCN";
            this.lblThangCN.Size = new System.Drawing.Size(50, 19);
            this.lblThangCN.TabIndex = 0;
            this.lblThangCN.Text = "Tháng:";
            // 
            // tabPhongKhach
            // 
            this.tabPhongKhach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabPhongKhach.Controls.Add(this.splitPhongKhach);
            this.tabPhongKhach.Location = new System.Drawing.Point(4, 26);
            this.tabPhongKhach.Name = "tabPhongKhach";
            this.tabPhongKhach.Padding = new System.Windows.Forms.Padding(10);
            this.tabPhongKhach.Size = new System.Drawing.Size(1192, 532);
            this.tabPhongKhach.TabIndex = 3;
            this.tabPhongKhach.Text = "🏢 Tình trạng phòng & Khách thuê";
            // 
            // splitPhongKhach
            // 
            this.splitPhongKhach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitPhongKhach.Location = new System.Drawing.Point(10, 10);
            this.splitPhongKhach.Name = "splitPhongKhach";
            // 
            // splitPhongKhach.Panel1
            // 
            this.splitPhongKhach.Panel1.Controls.Add(this.grpPhong);
            // 
            // splitPhongKhach.Panel2
            // 
            this.splitPhongKhach.Panel2.Controls.Add(this.grpKhach);
            this.splitPhongKhach.Size = new System.Drawing.Size(1172, 512);
            this.splitPhongKhach.SplitterDistance = 580;
            this.splitPhongKhach.TabIndex = 0;
            // 
            // grpPhong
            // 
            this.grpPhong.Controls.Add(this.btnXuatExcelPhong);
            this.grpPhong.Controls.Add(this.dgvPhong);
            this.grpPhong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPhong.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpPhong.Location = new System.Drawing.Point(0, 0);
            this.grpPhong.Name = "grpPhong";
            this.grpPhong.Size = new System.Drawing.Size(580, 512);
            this.grpPhong.TabIndex = 0;
            this.grpPhong.TabStop = false;
            this.grpPhong.Text = "Tình trạng phòng (UC8.2)";
            // 
            // btnXuatExcelPhong
            // 
            this.btnXuatExcelPhong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXuatExcelPhong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnXuatExcelPhong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXuatExcelPhong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatExcelPhong.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnXuatExcelPhong.ForeColor = System.Drawing.Color.White;
            this.btnXuatExcelPhong.Location = new System.Drawing.Point(420, 475);
            this.btnXuatExcelPhong.Name = "btnXuatExcelPhong";
            this.btnXuatExcelPhong.Size = new System.Drawing.Size(150, 30);
            this.btnXuatExcelPhong.TabIndex = 1;
            this.btnXuatExcelPhong.Text = "📥 Xuất Excel phòng";
            this.btnXuatExcelPhong.UseVisualStyleBackColor = false;
            this.btnXuatExcelPhong.Click += new System.EventHandler(this.btnXuatExcelPhong_Click);
            // 
            // dgvPhong
            // 
            this.dgvPhong.AllowUserToAddRows = false;
            this.dgvPhong.AllowUserToDeleteRows = false;
            this.dgvPhong.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPhong.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhong.BackgroundColor = System.Drawing.Color.White;
            this.dgvPhong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhong.Location = new System.Drawing.Point(6, 24);
            this.dgvPhong.Name = "dgvPhong";
            this.dgvPhong.ReadOnly = true;
            this.dgvPhong.RowHeadersVisible = false;
            this.dgvPhong.Size = new System.Drawing.Size(568, 445);
            this.dgvPhong.TabIndex = 0;
            // 
            // grpKhach
            // 
            this.grpKhach.Controls.Add(this.btnXuatExcelKhach);
            this.grpKhach.Controls.Add(this.dgvKhach);
            this.grpKhach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKhach.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.grpKhach.Location = new System.Drawing.Point(0, 0);
            this.grpKhach.Name = "grpKhach";
            this.grpKhach.Size = new System.Drawing.Size(588, 512);
            this.grpKhach.TabIndex = 1;
            this.grpKhach.TabStop = false;
            this.grpKhach.Text = "Danh sách cư dân & Khách thuê (UC8.4)";
            // 
            // btnXuatExcelKhach
            // 
            this.btnXuatExcelKhach.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXuatExcelKhach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnXuatExcelKhach.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXuatExcelKhach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatExcelKhach.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnXuatExcelKhach.ForeColor = System.Drawing.Color.White;
            this.btnXuatExcelKhach.Location = new System.Drawing.Point(428, 475);
            this.btnXuatExcelKhach.Name = "btnXuatExcelKhach";
            this.btnXuatExcelKhach.Size = new System.Drawing.Size(150, 30);
            this.btnXuatExcelKhach.TabIndex = 2;
            this.btnXuatExcelKhach.Text = "📥 Xuất Excel khách";
            this.btnXuatExcelKhach.UseVisualStyleBackColor = false;
            this.btnXuatExcelKhach.Click += new System.EventHandler(this.btnXuatExcelKhach_Click);
            // 
            // dgvKhach
            // 
            this.dgvKhach.AllowUserToAddRows = false;
            this.dgvKhach.AllowUserToDeleteRows = false;
            this.dgvKhach.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvKhach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKhach.BackgroundColor = System.Drawing.Color.White;
            this.dgvKhach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKhach.Location = new System.Drawing.Point(6, 24);
            this.dgvKhach.Name = "dgvKhach";
            this.dgvKhach.ReadOnly = true;
            this.dgvKhach.RowHeadersVisible = false;
            this.dgvKhach.Size = new System.Drawing.Size(576, 445);
            this.dgvKhach.TabIndex = 0;
            // 
            // FormBaoCaoThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1200, 610);
            this.Controls.Add(this.tabReports);
            this.Controls.Add(this.pnlHeader);
            this.Name = "FormBaoCaoThongKe";
            this.Text = "Báo cáo & Thống kê";
            this.Load += new System.EventHandler(this.FormBaoCaoThongKe_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tabReports.ResumeLayout(false);
            this.tabDashboard.ResumeLayout(false);
            this.grpDoanhThuNam.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThuNam)).EndInit();
            this.tabDoanhThu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).EndInit();
            this.pnlFilterDT.ResumeLayout(false);
            this.pnlFilterDT.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNamDT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudThangDT)).EndInit();
            this.tabCongNo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCongNo)).EndInit();
            this.pnlFilterCN.ResumeLayout(false);
            this.pnlFilterCN.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNamCN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudThangCN)).EndInit();
            this.tabPhongKhach.ResumeLayout(false);
            this.splitPhongKhach.Panel1.ResumeLayout(false);
            this.splitPhongKhach.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitPhongKhach)).EndInit();
            this.splitPhongKhach.ResumeLayout(false);
            this.grpPhong.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhong)).EndInit();
            this.grpKhach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhach)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
