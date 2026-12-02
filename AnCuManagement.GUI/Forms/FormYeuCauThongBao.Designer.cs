namespace AnCuManagement.GUI.Forms
{
    partial class FormYeuCauThongBao
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabYeuCau;
        private System.Windows.Forms.GroupBox grpGuiYeuCau;
        private System.Windows.Forms.Label lblPhong;
        private System.Windows.Forms.ComboBox cboPhong;
        private System.Windows.Forms.Label lblLoai;
        private System.Windows.Forms.ComboBox cboLoaiYeuCau;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.TextBox txtTieuDe;
        private System.Windows.Forms.Label lblNoiDung;
        private System.Windows.Forms.TextBox txtNoiDung;
        private System.Windows.Forms.Button btnGuiYeuCau;
        private System.Windows.Forms.DataGridView dgvYeuCau;
        private System.Windows.Forms.GroupBox grpXuLy;
        private System.Windows.Forms.Label lblTrangThaiXL;
        private System.Windows.Forms.ComboBox cboTrangThaiXL;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.TextBox txtKetQua;
        private System.Windows.Forms.Button btnCapNhatXuLy;
        private System.Windows.Forms.GroupBox grpDanhGia;
        private System.Windows.Forms.Label lblSao;
        private System.Windows.Forms.NumericUpDown nudSao;
        private System.Windows.Forms.Button btnDanhGia;
        private System.Windows.Forms.TabPage tabThongBao;
        private System.Windows.Forms.GroupBox grpDangTB;
        private System.Windows.Forms.Label lblTieuDeTB;
        private System.Windows.Forms.TextBox txtTieuDeTB;
        private System.Windows.Forms.Label lblNoiDungTB;
        private System.Windows.Forms.TextBox txtNoiDungTB;
        private System.Windows.Forms.Label lblLoaiTB;
        private System.Windows.Forms.ComboBox cboLoaiTB;
        private System.Windows.Forms.Label lblPhongTB;
        private System.Windows.Forms.ComboBox cboPhongTB;
        private System.Windows.Forms.Button btnDangThongBao;
        private System.Windows.Forms.DataGridView dgvThongBao;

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
            this.tabYeuCau = new System.Windows.Forms.TabPage();
            this.grpDanhGia = new System.Windows.Forms.GroupBox();
            this.btnDanhGia = new System.Windows.Forms.Button();
            this.nudSao = new System.Windows.Forms.NumericUpDown();
            this.lblSao = new System.Windows.Forms.Label();
            this.grpXuLy = new System.Windows.Forms.GroupBox();
            this.btnCapNhatXuLy = new System.Windows.Forms.Button();
            this.txtKetQua = new System.Windows.Forms.TextBox();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.cboTrangThaiXL = new System.Windows.Forms.ComboBox();
            this.lblTrangThaiXL = new System.Windows.Forms.Label();
            this.dgvYeuCau = new System.Windows.Forms.DataGridView();
            this.grpGuiYeuCau = new System.Windows.Forms.GroupBox();
            this.btnGuiYeuCau = new System.Windows.Forms.Button();
            this.txtNoiDung = new System.Windows.Forms.TextBox();
            this.lblNoiDung = new System.Windows.Forms.Label();
            this.txtTieuDe = new System.Windows.Forms.TextBox();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.cboLoaiYeuCau = new System.Windows.Forms.ComboBox();
            this.lblLoai = new System.Windows.Forms.Label();
            this.cboPhong = new System.Windows.Forms.ComboBox();
            this.lblPhong = new System.Windows.Forms.Label();
            this.tabThongBao = new System.Windows.Forms.TabPage();
            this.dgvThongBao = new System.Windows.Forms.DataGridView();
            this.grpDangTB = new System.Windows.Forms.GroupBox();
            this.btnDangThongBao = new System.Windows.Forms.Button();
            this.cboPhongTB = new System.Windows.Forms.ComboBox();
            this.lblPhongTB = new System.Windows.Forms.Label();
            this.cboLoaiTB = new System.Windows.Forms.ComboBox();
            this.lblLoaiTB = new System.Windows.Forms.Label();
            this.txtNoiDungTB = new System.Windows.Forms.TextBox();
            this.lblNoiDungTB = new System.Windows.Forms.Label();
            this.txtTieuDeTB = new System.Windows.Forms.TextBox();
            this.lblTieuDeTB = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabYeuCau.SuspendLayout();
            this.grpDanhGia.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSao)).BeginInit();
            this.grpXuLy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYeuCau)).BeginInit();
            this.grpGuiYeuCau.SuspendLayout();
            this.tabThongBao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongBao)).BeginInit();
            this.grpDangTB.SuspendLayout();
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
            this.lblTitle.Size = new System.Drawing.Size(655, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "UC7: TIẾP NHẬN XỬ LÝ SỰ CỐ BÁO HỎNG & ĐĂNG THÔNG BÁO TÒA NHÀ";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabYeuCau);
            this.tabControl1.Controls.Add(this.tabThongBao);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.tabControl1.Location = new System.Drawing.Point(0, 50);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1200, 560);
            this.tabControl1.TabIndex = 1;
            // 
            // tabYeuCau
            // 
            this.tabYeuCau.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabYeuCau.Controls.Add(this.grpDanhGia);
            this.tabYeuCau.Controls.Add(this.grpXuLy);
            this.tabYeuCau.Controls.Add(this.dgvYeuCau);
            this.tabYeuCau.Controls.Add(this.grpGuiYeuCau);
            this.tabYeuCau.Location = new System.Drawing.Point(4, 26);
            this.tabYeuCau.Name = "tabYeuCau";
            this.tabYeuCau.Padding = new System.Windows.Forms.Padding(10);
            this.tabYeuCau.Size = new System.Drawing.Size(1192, 530);
            this.tabYeuCau.TabIndex = 0;
            this.tabYeuCau.Text = "1. Yêu cầu báo hỏng sự cố & Tiếp nhận xử lý (UC7.1 - UC7.3)";
            // 
            // grpDanhGia
            // 
            this.grpDanhGia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDanhGia.Controls.Add(this.btnDanhGia);
            this.grpDanhGia.Controls.Add(this.nudSao);
            this.grpDanhGia.Controls.Add(this.lblSao);
            this.grpDanhGia.Location = new System.Drawing.Point(850, 445);
            this.grpDanhGia.Name = "grpDanhGia";
            this.grpDanhGia.Size = new System.Drawing.Size(332, 75);
            this.grpDanhGia.TabIndex = 3;
            this.grpDanhGia.TabStop = false;
            this.grpDanhGia.Text = "Đánh giá chất lượng (Khách thuê - UC7.3)";
            // 
            // btnDanhGia
            // 
            this.btnDanhGia.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.btnDanhGia.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDanhGia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDanhGia.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDanhGia.ForeColor = System.Drawing.Color.White;
            this.btnDanhGia.Location = new System.Drawing.Point(190, 27);
            this.btnDanhGia.Name = "btnDanhGia";
            this.btnDanhGia.Size = new System.Drawing.Size(130, 32);
            this.btnDanhGia.TabIndex = 2;
            this.btnDanhGia.Text = "★ Gửi đánh giá";
            this.btnDanhGia.UseVisualStyleBackColor = false;
            this.btnDanhGia.Click += new System.EventHandler(this.btnDanhGia_Click);
            // 
            // nudSao
            // 
            this.nudSao.Location = new System.Drawing.Point(115, 31);
            this.nudSao.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudSao.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudSao.Name = "nudSao";
            this.nudSao.Size = new System.Drawing.Size(60, 25);
            this.nudSao.TabIndex = 1;
            this.nudSao.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // lblSao
            // 
            this.lblSao.AutoSize = true;
            this.lblSao.Location = new System.Drawing.Point(10, 34);
            this.lblSao.Name = "lblSao";
            this.lblSao.Size = new System.Drawing.Size(100, 19);
            this.lblSao.TabIndex = 0;
            this.lblSao.Text = "Mức độ (1-5★):";
            // 
            // grpXuLy
            // 
            this.grpXuLy.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpXuLy.Controls.Add(this.btnCapNhatXuLy);
            this.grpXuLy.Controls.Add(this.txtKetQua);
            this.grpXuLy.Controls.Add(this.lblKetQua);
            this.grpXuLy.Controls.Add(this.cboTrangThaiXL);
            this.grpXuLy.Controls.Add(this.lblTrangThaiXL);
            this.grpXuLy.Location = new System.Drawing.Point(10, 445);
            this.grpXuLy.Name = "grpXuLy";
            this.grpXuLy.Size = new System.Drawing.Size(830, 75);
            this.grpXuLy.TabIndex = 2;
            this.grpXuLy.TabStop = false;
            this.grpXuLy.Text = "Tiếp nhận & Cập nhật kết quả sửa chữa (Quản lý - UC7.2)";
            // 
            // btnCapNhatXuLy
            // 
            this.btnCapNhatXuLy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnCapNhatXuLy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhatXuLy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCapNhatXuLy.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCapNhatXuLy.ForeColor = System.Drawing.Color.White;
            this.btnCapNhatXuLy.Location = new System.Drawing.Point(680, 27);
            this.btnCapNhatXuLy.Name = "btnCapNhatXuLy";
            this.btnCapNhatXuLy.Size = new System.Drawing.Size(135, 32);
            this.btnCapNhatXuLy.TabIndex = 4;
            this.btnCapNhatXuLy.Text = "Cập nhật tiến độ";
            this.btnCapNhatXuLy.UseVisualStyleBackColor = false;
            this.btnCapNhatXuLy.Click += new System.EventHandler(this.btnCapNhatXuLy_Click);
            // 
            // txtKetQua
            // 
            this.txtKetQua.Location = new System.Drawing.Point(340, 31);
            this.txtKetQua.Name = "txtKetQua";
            this.txtKetQua.Size = new System.Drawing.Size(325, 25);
            this.txtKetQua.TabIndex = 3;
            // 
            // lblKetQua
            // 
            this.lblKetQua.AutoSize = true;
            this.lblKetQua.Location = new System.Drawing.Point(235, 34);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(99, 19);
            this.lblKetQua.TabIndex = 2;
            this.lblKetQua.Text = "Kết quả sửa trị:";
            // 
            // cboTrangThaiXL
            // 
            this.cboTrangThaiXL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThaiXL.FormattingEnabled = true;
            this.cboTrangThaiXL.Items.AddRange(new object[] {
            "DangXuLy",
            "HoanThanh",
            "TuChoi"});
            this.cboTrangThaiXL.Location = new System.Drawing.Point(90, 31);
            this.cboTrangThaiXL.Name = "cboTrangThaiXL";
            this.cboTrangThaiXL.Size = new System.Drawing.Size(130, 25);
            this.cboTrangThaiXL.TabIndex = 1;
            // 
            // lblTrangThaiXL
            // 
            this.lblTrangThaiXL.AutoSize = true;
            this.lblTrangThaiXL.Location = new System.Drawing.Point(10, 34);
            this.lblTrangThaiXL.Name = "lblTrangThaiXL";
            this.lblTrangThaiXL.Size = new System.Drawing.Size(73, 19);
            this.lblTrangThaiXL.TabIndex = 0;
            this.lblTrangThaiXL.Text = "Trạng thái:";
            // 
            // dgvYeuCau
            // 
            this.dgvYeuCau.AllowUserToAddRows = false;
            this.dgvYeuCau.AllowUserToDeleteRows = false;
            this.dgvYeuCau.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvYeuCau.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvYeuCau.BackgroundColor = System.Drawing.Color.White;
            this.dgvYeuCau.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvYeuCau.Location = new System.Drawing.Point(10, 135);
            this.dgvYeuCau.MultiSelect = false;
            this.dgvYeuCau.Name = "dgvYeuCau";
            this.dgvYeuCau.ReadOnly = true;
            this.dgvYeuCau.RowHeadersVisible = false;
            this.dgvYeuCau.RowHeadersWidth = 51;
            this.dgvYeuCau.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvYeuCau.Size = new System.Drawing.Size(1172, 300);
            this.dgvYeuCau.TabIndex = 1;
            this.dgvYeuCau.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvYeuCau_CellClick);
            // 
            // grpGuiYeuCau
            // 
            this.grpGuiYeuCau.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpGuiYeuCau.Controls.Add(this.btnGuiYeuCau);
            this.grpGuiYeuCau.Controls.Add(this.txtNoiDung);
            this.grpGuiYeuCau.Controls.Add(this.lblNoiDung);
            this.grpGuiYeuCau.Controls.Add(this.txtTieuDe);
            this.grpGuiYeuCau.Controls.Add(this.lblTieuDe);
            this.grpGuiYeuCau.Controls.Add(this.cboLoaiYeuCau);
            this.grpGuiYeuCau.Controls.Add(this.lblLoai);
            this.grpGuiYeuCau.Controls.Add(this.cboPhong);
            this.grpGuiYeuCau.Controls.Add(this.lblPhong);
            this.grpGuiYeuCau.Location = new System.Drawing.Point(10, 10);
            this.grpGuiYeuCau.Name = "grpGuiYeuCau";
            this.grpGuiYeuCau.Size = new System.Drawing.Size(1172, 115);
            this.grpGuiYeuCau.TabIndex = 0;
            this.grpGuiYeuCau.TabStop = false;
            this.grpGuiYeuCau.Text = "Gửi yêu cầu báo hỏng / Phản ánh sự cố (Khách thuê - UC7.1)";
            // 
            // btnGuiYeuCau
            // 
            this.btnGuiYeuCau.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnGuiYeuCau.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuiYeuCau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuiYeuCau.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnGuiYeuCau.ForeColor = System.Drawing.Color.White;
            this.btnGuiYeuCau.Location = new System.Drawing.Point(990, 70);
            this.btnGuiYeuCau.Name = "btnGuiYeuCau";
            this.btnGuiYeuCau.Size = new System.Drawing.Size(160, 32);
            this.btnGuiYeuCau.TabIndex = 8;
            this.btnGuiYeuCau.Text = "✈ Gửi yêu cầu";
            this.btnGuiYeuCau.UseVisualStyleBackColor = false;
            this.btnGuiYeuCau.Click += new System.EventHandler(this.btnGuiYeuCau_Click);
            // 
            // txtNoiDung
            // 
            this.txtNoiDung.Location = new System.Drawing.Point(105, 73);
            this.txtNoiDung.Name = "txtNoiDung";
            this.txtNoiDung.Size = new System.Drawing.Size(860, 25);
            this.txtNoiDung.TabIndex = 7;
            // 
            // lblNoiDung
            // 
            this.lblNoiDung.AutoSize = true;
            this.lblNoiDung.Location = new System.Drawing.Point(15, 76);
            this.lblNoiDung.Name = "lblNoiDung";
            this.lblNoiDung.Size = new System.Drawing.Size(68, 19);
            this.lblNoiDung.TabIndex = 6;
            this.lblNoiDung.Text = "Nội dung:";
            // 
            // txtTieuDe
            // 
            this.txtTieuDe.Location = new System.Drawing.Point(540, 28);
            this.txtTieuDe.Name = "txtTieuDe";
            this.txtTieuDe.Size = new System.Drawing.Size(610, 25);
            this.txtTieuDe.TabIndex = 5;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTieuDe.Location = new System.Drawing.Point(475, 31);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(58, 17);
            this.lblTieuDe.TabIndex = 4;
            this.lblTieuDe.Text = "Tiêu đề:";
            // 
            // cboLoaiYeuCau
            // 
            this.cboLoaiYeuCau.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiYeuCau.FormattingEnabled = true;
            this.cboLoaiYeuCau.Items.AddRange(new object[] {
            "BaoHong",
            "YeuCauKhac"});
            this.cboLoaiYeuCau.Location = new System.Drawing.Point(315, 28);
            this.cboLoaiYeuCau.Name = "cboLoaiYeuCau";
            this.cboLoaiYeuCau.Size = new System.Drawing.Size(140, 25);
            this.cboLoaiYeuCau.TabIndex = 3;
            // 
            // lblLoai
            // 
            this.lblLoai.AutoSize = true;
            this.lblLoai.Location = new System.Drawing.Point(225, 31);
            this.lblLoai.Name = "lblLoai";
            this.lblLoai.Size = new System.Drawing.Size(86, 19);
            this.lblLoai.TabIndex = 2;
            this.lblLoai.Text = "Loại yêu cầu:";
            // 
            // cboPhong
            // 
            this.cboPhong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPhong.FormattingEnabled = true;
            this.cboPhong.Location = new System.Drawing.Point(105, 28);
            this.cboPhong.Name = "cboPhong";
            this.cboPhong.Size = new System.Drawing.Size(100, 25);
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
            // tabThongBao
            // 
            this.tabThongBao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabThongBao.Controls.Add(this.dgvThongBao);
            this.tabThongBao.Controls.Add(this.grpDangTB);
            this.tabThongBao.Location = new System.Drawing.Point(4, 26);
            this.tabThongBao.Name = "tabThongBao";
            this.tabThongBao.Padding = new System.Windows.Forms.Padding(10);
            this.tabThongBao.Size = new System.Drawing.Size(1192, 530);
            this.tabThongBao.TabIndex = 1;
            this.tabThongBao.Text = "2. Bảng tin thông báo chung cư (UC7.4 - UC7.5)";
            // 
            // dgvThongBao
            // 
            this.dgvThongBao.AllowUserToAddRows = false;
            this.dgvThongBao.AllowUserToDeleteRows = false;
            this.dgvThongBao.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvThongBao.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThongBao.BackgroundColor = System.Drawing.Color.White;
            this.dgvThongBao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvThongBao.Location = new System.Drawing.Point(10, 135);
            this.dgvThongBao.MultiSelect = false;
            this.dgvThongBao.Name = "dgvThongBao";
            this.dgvThongBao.ReadOnly = true;
            this.dgvThongBao.RowHeadersVisible = false;
            this.dgvThongBao.RowHeadersWidth = 51;
            this.dgvThongBao.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvThongBao.Size = new System.Drawing.Size(1172, 385);
            this.dgvThongBao.TabIndex = 1;
            // 
            // grpDangTB
            // 
            this.grpDangTB.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDangTB.Controls.Add(this.btnDangThongBao);
            this.grpDangTB.Controls.Add(this.cboPhongTB);
            this.grpDangTB.Controls.Add(this.lblPhongTB);
            this.grpDangTB.Controls.Add(this.cboLoaiTB);
            this.grpDangTB.Controls.Add(this.lblLoaiTB);
            this.grpDangTB.Controls.Add(this.txtNoiDungTB);
            this.grpDangTB.Controls.Add(this.lblNoiDungTB);
            this.grpDangTB.Controls.Add(this.txtTieuDeTB);
            this.grpDangTB.Controls.Add(this.lblTieuDeTB);
            this.grpDangTB.Location = new System.Drawing.Point(10, 10);
            this.grpDangTB.Name = "grpDangTB";
            this.grpDangTB.Size = new System.Drawing.Size(1172, 115);
            this.grpDangTB.TabIndex = 0;
            this.grpDangTB.TabStop = false;
            this.grpDangTB.Text = "Đăng tin thông báo mới (Ban Quản lý - UC7.4)";
            // 
            // btnDangThongBao
            // 
            this.btnDangThongBao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnDangThongBao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangThongBao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangThongBao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnDangThongBao.ForeColor = System.Drawing.Color.White;
            this.btnDangThongBao.Location = new System.Drawing.Point(990, 70);
            this.btnDangThongBao.Name = "btnDangThongBao";
            this.btnDangThongBao.Size = new System.Drawing.Size(160, 32);
            this.btnDangThongBao.TabIndex = 8;
            this.btnDangThongBao.Text = "📢 Đăng thông báo";
            this.btnDangThongBao.UseVisualStyleBackColor = false;
            this.btnDangThongBao.Click += new System.EventHandler(this.btnDangThongBao_Click);
            // 
            // cboPhongTB
            // 
            this.cboPhongTB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPhongTB.FormattingEnabled = true;
            this.cboPhongTB.Location = new System.Drawing.Point(885, 28);
            this.cboPhongTB.Name = "cboPhongTB";
            this.cboPhongTB.Size = new System.Drawing.Size(120, 25);
            this.cboPhongTB.TabIndex = 7;
            // 
            // lblPhongTB
            // 
            this.lblPhongTB.AutoSize = true;
            this.lblPhongTB.Location = new System.Drawing.Point(825, 31);
            this.lblPhongTB.Name = "lblPhongTB";
            this.lblPhongTB.Size = new System.Drawing.Size(51, 19);
            this.lblPhongTB.TabIndex = 6;
            this.lblPhongTB.Text = "Phòng:";
            // 
            // cboLoaiTB
            // 
            this.cboLoaiTB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiTB.FormattingEnabled = true;
            this.cboLoaiTB.Items.AddRange(new object[] {
            "ToanToaNha",
            "TheoPhong"});
            this.cboLoaiTB.Location = new System.Drawing.Point(665, 28);
            this.cboLoaiTB.Name = "cboLoaiTB";
            this.cboLoaiTB.Size = new System.Drawing.Size(140, 25);
            this.cboLoaiTB.TabIndex = 5;
            this.cboLoaiTB.SelectedIndexChanged += new System.EventHandler(this.cboLoaiTB_SelectedIndexChanged);
            // 
            // lblLoaiTB
            // 
            this.lblLoaiTB.AutoSize = true;
            this.lblLoaiTB.Location = new System.Drawing.Point(555, 31);
            this.lblLoaiTB.Name = "lblLoaiTB";
            this.lblLoaiTB.Size = new System.Drawing.Size(104, 19);
            this.lblLoaiTB.TabIndex = 4;
            this.lblLoaiTB.Text = "Phạm vi gửi tin:";
            // 
            // txtNoiDungTB
            // 
            this.txtNoiDungTB.Location = new System.Drawing.Point(105, 73);
            this.txtNoiDungTB.Name = "txtNoiDungTB";
            this.txtNoiDungTB.Size = new System.Drawing.Size(860, 25);
            this.txtNoiDungTB.TabIndex = 3;
            // 
            // lblNoiDungTB
            // 
            this.lblNoiDungTB.AutoSize = true;
            this.lblNoiDungTB.Location = new System.Drawing.Point(15, 76);
            this.lblNoiDungTB.Name = "lblNoiDungTB";
            this.lblNoiDungTB.Size = new System.Drawing.Size(68, 19);
            this.lblNoiDungTB.TabIndex = 2;
            this.lblNoiDungTB.Text = "Nội dung:";
            // 
            // txtTieuDeTB
            // 
            this.txtTieuDeTB.Location = new System.Drawing.Point(105, 28);
            this.txtTieuDeTB.Name = "txtTieuDeTB";
            this.txtTieuDeTB.Size = new System.Drawing.Size(430, 25);
            this.txtTieuDeTB.TabIndex = 1;
            // 
            // lblTieuDeTB
            // 
            this.lblTieuDeTB.AutoSize = true;
            this.lblTieuDeTB.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTieuDeTB.Location = new System.Drawing.Point(15, 31);
            this.lblTieuDeTB.Name = "lblTieuDeTB";
            this.lblTieuDeTB.Size = new System.Drawing.Size(58, 17);
            this.lblTieuDeTB.TabIndex = 0;
            this.lblTieuDeTB.Text = "Tiêu đề:";
            // 
            // FormYeuCauThongBao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1200, 610);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.pnlTop);
            this.Name = "FormYeuCauThongBao";
            this.Text = "Yêu cầu & Thông báo";
            this.Load += new System.EventHandler(this.FormYeuCauThongBao_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabYeuCau.ResumeLayout(false);
            this.grpDanhGia.ResumeLayout(false);
            this.grpDanhGia.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSao)).EndInit();
            this.grpXuLy.ResumeLayout(false);
            this.grpXuLy.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYeuCau)).EndInit();
            this.grpGuiYeuCau.ResumeLayout(false);
            this.grpGuiYeuCau.PerformLayout();
            this.tabThongBao.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongBao)).EndInit();
            this.grpDangTB.ResumeLayout(false);
            this.grpDangTB.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
