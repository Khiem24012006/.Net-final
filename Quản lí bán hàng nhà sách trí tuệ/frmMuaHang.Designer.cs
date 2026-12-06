namespace Quản_lí_bán_hàng_nhà_sách_trí_tuệ
{
    partial class frmMuaHang
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlThan = new System.Windows.Forms.Panel();
            this.tlpThan = new System.Windows.Forms.TableLayoutPanel();
            this.pnlGioHang = new System.Windows.Forms.Panel();
            this.dgvGioHang = new System.Windows.Forms.DataGridView();
            this.tlpNutGio = new System.Windows.Forms.TableLayoutPanel();
            this.btnGiam = new System.Windows.Forms.Button();
            this.btnTang = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.pnlTong = new System.Windows.Forms.Panel();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.lblTongTienText = new System.Windows.Forms.Label();
            this.tlpNguoiNhan = new System.Windows.Forms.TableLayoutPanel();
            this.flpHinhThuc = new System.Windows.Forms.FlowLayoutPanel();
            this.rbQuay = new System.Windows.Forms.RadioButton();
            this.rbOnline = new System.Windows.Forms.RadioButton();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.btnInHoaDon = new System.Windows.Forms.Button();
            this.lblTen = new System.Windows.Forms.Label();
            this.lblGioHangTieuDe = new System.Windows.Forms.Label();
            this.pnlSach = new System.Windows.Forms.Panel();
            this.dgvSach = new System.Windows.Forms.DataGridView();
            this.lblGoiY = new System.Windows.Forms.Label();
            this.pnlLoc = new System.Windows.Forms.Panel();
            this.lblTheLoaiLoc = new System.Windows.Forms.Label();
            this.cmbTheLoai = new System.Windows.Forms.ComboBox();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblSachTieuDe = new System.Windows.Forms.Label();
            this.pnlVach = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTenHeThong = new System.Windows.Forms.Label();
            this.lblTaiKhoan = new System.Windows.Forms.Label();
            this.pnlThan.SuspendLayout();
            this.tlpThan.SuspendLayout();
            this.pnlGioHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).BeginInit();
            this.tlpNutGio.SuspendLayout();
            this.pnlTong.SuspendLayout();
            this.tlpNguoiNhan.SuspendLayout();
            this.flpHinhThuc.SuspendLayout();
            this.pnlSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSach)).BeginInit();
            this.pnlLoc.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlThan
            // 
            this.pnlThan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.pnlThan.Controls.Add(this.tlpThan);
            this.pnlThan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlThan.Location = new System.Drawing.Point(0, 68);
            this.pnlThan.Name = "pnlThan";
            this.pnlThan.Padding = new System.Windows.Forms.Padding(12);
            this.pnlThan.Size = new System.Drawing.Size(1280, 692);
            this.pnlThan.TabIndex = 0;
            // 
            // tlpThan
            // 
            this.tlpThan.ColumnCount = 2;
            this.tlpThan.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpThan.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpThan.Controls.Add(this.pnlGioHang, 0, 0);
            this.tlpThan.Controls.Add(this.pnlSach, 1, 0);
            this.tlpThan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpThan.Location = new System.Drawing.Point(12, 12);
            this.tlpThan.Name = "tlpThan";
            this.tlpThan.RowCount = 1;
            this.tlpThan.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpThan.Size = new System.Drawing.Size(1256, 668);
            this.tlpThan.TabIndex = 0;
            // 
            // pnlGioHang
            // 
            this.pnlGioHang.BackColor = System.Drawing.Color.White;
            this.pnlGioHang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGioHang.Controls.Add(this.dgvGioHang);
            this.pnlGioHang.Controls.Add(this.tlpNutGio);
            this.pnlGioHang.Controls.Add(this.pnlTong);
            this.pnlGioHang.Controls.Add(this.tlpNguoiNhan);
            this.pnlGioHang.Controls.Add(this.lblGioHangTieuDe);
            this.pnlGioHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGioHang.Location = new System.Drawing.Point(0, 0);
            this.pnlGioHang.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.pnlGioHang.Name = "pnlGioHang";
            this.pnlGioHang.Size = new System.Drawing.Size(521, 668);
            this.pnlGioHang.TabIndex = 0;
            // 
            // dgvGioHang
            // 
            this.dgvGioHang.AllowUserToAddRows = false;
            this.dgvGioHang.AllowUserToDeleteRows = false;
            this.dgvGioHang.AllowUserToResizeRows = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.dgvGioHang.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvGioHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGioHang.BackgroundColor = System.Drawing.Color.White;
            this.dgvGioHang.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvGioHang.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvGioHang.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
            this.dgvGioHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvGioHang.ColumnHeadersHeight = 36;
            this.dgvGioHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            dataGridViewCellStyle9.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvGioHang.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgvGioHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGioHang.EnableHeadersVisualStyles = false;
            this.dgvGioHang.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(233)))), ((int)(((byte)(240)))));
            this.dgvGioHang.Location = new System.Drawing.Point(0, 40);
            this.dgvGioHang.MultiSelect = false;
            this.dgvGioHang.Name = "dgvGioHang";
            this.dgvGioHang.ReadOnly = true;
            this.dgvGioHang.RowHeadersVisible = false;
            this.dgvGioHang.RowHeadersWidth = 51;
            this.dgvGioHang.RowTemplate.Height = 36;
            this.dgvGioHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGioHang.Size = new System.Drawing.Size(519, 208);
            this.dgvGioHang.TabIndex = 0;
            // 
            // tlpNutGio
            // 
            this.tlpNutGio.BackColor = System.Drawing.Color.White;
            this.tlpNutGio.ColumnCount = 4;
            this.tlpNutGio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpNutGio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpNutGio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNutGio.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.tlpNutGio.Controls.Add(this.btnGiam, 0, 0);
            this.tlpNutGio.Controls.Add(this.btnTang, 1, 0);
            this.tlpNutGio.Controls.Add(this.btnXoa, 3, 0);
            this.tlpNutGio.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlpNutGio.Location = new System.Drawing.Point(0, 248);
            this.tlpNutGio.Name = "tlpNutGio";
            this.tlpNutGio.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.tlpNutGio.RowCount = 1;
            this.tlpNutGio.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNutGio.Size = new System.Drawing.Size(519, 56);
            this.tlpNutGio.TabIndex = 1;
            // 
            // btnGiam
            // 
            this.btnGiam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnGiam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGiam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnGiam.FlatAppearance.BorderSize = 0;
            this.btnGiam.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(105)))), ((int)(((byte)(92)))));
            this.btnGiam.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(121)))), ((int)(((byte)(107)))));
            this.btnGiam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiam.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnGiam.ForeColor = System.Drawing.Color.White;
            this.btnGiam.Location = new System.Drawing.Point(10, 8);
            this.btnGiam.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnGiam.Name = "btnGiam";
            this.btnGiam.Size = new System.Drawing.Size(44, 40);
            this.btnGiam.TabIndex = 0;
            this.btnGiam.Text = "➖";
            this.btnGiam.UseVisualStyleBackColor = false;
            this.btnGiam.Click += new System.EventHandler(this.btnGiam_Click);
            // 
            // btnTang
            // 
            this.btnTang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnTang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTang.FlatAppearance.BorderSize = 0;
            this.btnTang.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(105)))), ((int)(((byte)(92)))));
            this.btnTang.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(121)))), ((int)(((byte)(107)))));
            this.btnTang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTang.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnTang.ForeColor = System.Drawing.Color.White;
            this.btnTang.Location = new System.Drawing.Point(60, 8);
            this.btnTang.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnTang.Name = "btnTang";
            this.btnTang.Size = new System.Drawing.Size(44, 40);
            this.btnTang.TabIndex = 1;
            this.btnTang.Text = "➕";
            this.btnTang.UseVisualStyleBackColor = false;
            this.btnTang.Click += new System.EventHandler(this.btnTang_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.White;
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnXoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(111)))), ((int)(((byte)(97)))));
            this.btnXoa.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(205)))), ((int)(((byte)(198)))));
            this.btnXoa.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(235)))), ((int)(((byte)(232)))));
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(64)))), ((int)(((byte)(48)))));
            this.btnXoa.Location = new System.Drawing.Point(339, 8);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(0);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(170, 40);
            this.btnXoa.TabIndex = 2;
            this.btnXoa.Text = "🗑  Xóa khỏi giỏ";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // pnlTong
            // 
            this.pnlTong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(225)))));
            this.pnlTong.Controls.Add(this.lblTongTien);
            this.pnlTong.Controls.Add(this.lblTongTienText);
            this.pnlTong.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTong.Location = new System.Drawing.Point(0, 304);
            this.pnlTong.Name = "pnlTong";
            this.pnlTong.Size = new System.Drawing.Size(519, 62);
            this.pnlTong.TabIndex = 2;
            // 
            // lblTongTien
            // 
            this.lblTongTien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTongTien.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTongTien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(111)))), ((int)(((byte)(97)))));
            this.lblTongTien.Location = new System.Drawing.Point(160, 0);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Padding = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.lblTongTien.Size = new System.Drawing.Size(359, 62);
            this.lblTongTien.TabIndex = 1;
            this.lblTongTien.Text = "0 đ";
            this.lblTongTien.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTongTienText
            // 
            this.lblTongTienText.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblTongTienText.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTongTienText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            this.lblTongTienText.Location = new System.Drawing.Point(0, 0);
            this.lblTongTienText.Name = "lblTongTienText";
            this.lblTongTienText.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.lblTongTienText.Size = new System.Drawing.Size(160, 62);
            this.lblTongTienText.TabIndex = 0;
            this.lblTongTienText.Text = "💰 TỔNG TIỀN";
            this.lblTongTienText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlpNguoiNhan
            // 
            this.tlpNguoiNhan.AutoSize = true;
            this.tlpNguoiNhan.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpNguoiNhan.BackColor = System.Drawing.Color.White;
            this.tlpNguoiNhan.ColumnCount = 2;
            this.tlpNguoiNhan.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 141F));
            this.tlpNguoiNhan.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNguoiNhan.Controls.Add(this.flpHinhThuc, 0, 0);
            this.tlpNguoiNhan.Controls.Add(this.txtTen, 1, 1);
            this.tlpNguoiNhan.Controls.Add(this.lblSDT, 0, 2);
            this.tlpNguoiNhan.Controls.Add(this.txtSDT, 1, 2);
            this.tlpNguoiNhan.Controls.Add(this.lblDiaChi, 0, 3);
            this.tlpNguoiNhan.Controls.Add(this.txtDiaChi, 1, 3);
            this.tlpNguoiNhan.Controls.Add(this.lblGhiChu, 0, 4);
            this.tlpNguoiNhan.Controls.Add(this.txtGhiChu, 1, 4);
            this.tlpNguoiNhan.Controls.Add(this.btnInHoaDon, 0, 5);
            this.tlpNguoiNhan.Controls.Add(this.lblTen, 0, 1);
            this.tlpNguoiNhan.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlpNguoiNhan.Location = new System.Drawing.Point(0, 366);
            this.tlpNguoiNhan.Name = "tlpNguoiNhan";
            this.tlpNguoiNhan.Padding = new System.Windows.Forms.Padding(12, 8, 12, 12);
            this.tlpNguoiNhan.RowCount = 6;
            this.tlpNguoiNhan.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpNguoiNhan.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpNguoiNhan.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpNguoiNhan.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpNguoiNhan.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpNguoiNhan.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpNguoiNhan.Size = new System.Drawing.Size(519, 300);
            this.tlpNguoiNhan.TabIndex = 3;
            // 
            // flpHinhThuc
            // 
            this.flpHinhThuc.AutoSize = true;
            this.tlpNguoiNhan.SetColumnSpan(this.flpHinhThuc, 2);
            this.flpHinhThuc.Controls.Add(this.rbQuay);
            this.flpHinhThuc.Controls.Add(this.rbOnline);
            this.flpHinhThuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpHinhThuc.Location = new System.Drawing.Point(12, 8);
            this.flpHinhThuc.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.flpHinhThuc.Name = "flpHinhThuc";
            this.flpHinhThuc.Size = new System.Drawing.Size(495, 33);
            this.flpHinhThuc.TabIndex = 0;
            // 
            // rbQuay
            // 
            this.rbQuay.AutoSize = true;
            this.rbQuay.Checked = true;
            this.rbQuay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbQuay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rbQuay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            this.rbQuay.Location = new System.Drawing.Point(0, 3);
            this.rbQuay.Margin = new System.Windows.Forms.Padding(0, 3, 18, 3);
            this.rbQuay.Name = "rbQuay";
            this.rbQuay.Size = new System.Drawing.Size(165, 27);
            this.rbQuay.TabIndex = 0;
            this.rbQuay.TabStop = true;
            this.rbQuay.Text = "🏪 Mua tại quầy";
            this.rbQuay.UseVisualStyleBackColor = true;
            // 
            // rbOnline
            // 
            this.rbOnline.AutoSize = true;
            this.rbOnline.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbOnline.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rbOnline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(64)))), ((int)(((byte)(48)))));
            this.rbOnline.Location = new System.Drawing.Point(183, 3);
            this.rbOnline.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.rbOnline.Name = "rbOnline";
            this.rbOnline.Size = new System.Drawing.Size(246, 27);
            this.rbOnline.TabIndex = 1;
            this.rbOnline.Text = "🚚 Mua online (giao hàng)";
            this.rbOnline.UseVisualStyleBackColor = true;
            this.rbOnline.Visible = false;
            // 
            // txtTen
            // 
            this.txtTen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtTen.Location = new System.Drawing.Point(153, 51);
            this.txtTen.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.txtTen.MaxLength = 100;
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(354, 31);
            this.txtTen.TabIndex = 2;
            // 
            // lblSDT
            // 
            this.lblSDT.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSDT.AutoSize = true;
            this.lblSDT.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSDT.Location = new System.Drawing.Point(15, 93);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(100, 46);
            this.lblSDT.TabIndex = 3;
            this.lblSDT.Text = "📞 Số điện thoại";
            // 
            // txtSDT
            // 
            this.txtSDT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSDT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSDT.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSDT.Location = new System.Drawing.Point(153, 97);
            this.txtSDT.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.txtSDT.MaxLength = 11;
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(354, 31);
            this.txtSDT.TabIndex = 4;
            this.txtSDT.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSDT_KeyPress);
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDiaChi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(64)))), ((int)(((byte)(48)))));
            this.lblDiaChi.Location = new System.Drawing.Point(15, 139);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(133, 46);
            this.lblDiaChi.TabIndex = 5;
            this.lblDiaChi.Text = "📍 Địa chỉ giao *";
            this.lblDiaChi.Visible = false;
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDiaChi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDiaChi.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtDiaChi.Location = new System.Drawing.Point(153, 143);
            this.txtDiaChi.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.txtDiaChi.MaxLength = 200;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(354, 31);
            this.txtDiaChi.TabIndex = 6;
            this.txtDiaChi.Visible = false;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGhiChu.Location = new System.Drawing.Point(15, 193);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(97, 23);
            this.lblGhiChu.TabIndex = 7;
            this.lblGhiChu.Text = "📝 Ghi chú";
            this.lblGhiChu.Visible = false;
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGhiChu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtGhiChu.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtGhiChu.Location = new System.Drawing.Point(153, 189);
            this.txtGhiChu.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.txtGhiChu.MaxLength = 200;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(354, 31);
            this.txtGhiChu.TabIndex = 8;
            this.txtGhiChu.Visible = false;
            // 
            // btnInHoaDon
            // 
            this.btnInHoaDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(111)))), ((int)(((byte)(97)))));
            this.tlpNguoiNhan.SetColumnSpan(this.btnInHoaDon, 2);
            this.btnInHoaDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInHoaDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnInHoaDon.FlatAppearance.BorderSize = 0;
            this.btnInHoaDon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(64)))), ((int)(((byte)(48)))));
            this.btnInHoaDon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(84)))), ((int)(((byte)(66)))));
            this.btnInHoaDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInHoaDon.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnInHoaDon.ForeColor = System.Drawing.Color.White;
            this.btnInHoaDon.Location = new System.Drawing.Point(12, 234);
            this.btnInHoaDon.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.btnInHoaDon.Name = "btnInHoaDon";
            this.btnInHoaDon.Size = new System.Drawing.Size(495, 54);
            this.btnInHoaDon.TabIndex = 9;
            this.btnInHoaDon.Text = "🧾  IN HÓA ĐƠN";
            this.btnInHoaDon.UseVisualStyleBackColor = false;
            this.btnInHoaDon.Click += new System.EventHandler(this.btnInHoaDon_Click);
            // 
            // lblTen
            // 
            this.lblTen.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTen.AutoSize = true;
            this.lblTen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTen.Location = new System.Drawing.Point(15, 47);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(118, 46);
            this.lblTen.TabIndex = 1;
            this.lblTen.Text = "👤 Tên người mua";
            // 
            // lblGioHangTieuDe
            // 
            this.lblGioHangTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGioHangTieuDe.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblGioHangTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            this.lblGioHangTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblGioHangTieuDe.Name = "lblGioHangTieuDe";
            this.lblGioHangTieuDe.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblGioHangTieuDe.Size = new System.Drawing.Size(519, 40);
            this.lblGioHangTieuDe.TabIndex = 4;
            this.lblGioHangTieuDe.Text = "🛒  Giỏ hàng";
            this.lblGioHangTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlSach
            // 
            this.pnlSach.BackColor = System.Drawing.Color.White;
            this.pnlSach.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSach.Controls.Add(this.dgvSach);
            this.pnlSach.Controls.Add(this.lblGoiY);
            this.pnlSach.Controls.Add(this.pnlLoc);
            this.pnlSach.Controls.Add(this.lblSachTieuDe);
            this.pnlSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSach.Location = new System.Drawing.Point(533, 0);
            this.pnlSach.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlSach.Name = "pnlSach";
            this.pnlSach.Size = new System.Drawing.Size(723, 668);
            this.pnlSach.TabIndex = 1;
            // 
            // dgvSach
            // 
            this.dgvSach.AllowUserToAddRows = false;
            this.dgvSach.AllowUserToDeleteRows = false;
            this.dgvSach.AllowUserToResizeRows = false;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.dgvSach.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            this.dgvSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSach.BackgroundColor = System.Drawing.Color.White;
            this.dgvSach.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSach.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvSach.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle11.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.White;
            this.dgvSach.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.dgvSach.ColumnHeadersHeight = 38;
            this.dgvSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSach.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            dataGridViewCellStyle12.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSach.DefaultCellStyle = dataGridViewCellStyle12;
            this.dgvSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSach.EnableHeadersVisualStyles = false;
            this.dgvSach.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(233)))), ((int)(((byte)(240)))));
            this.dgvSach.Location = new System.Drawing.Point(0, 96);
            this.dgvSach.MultiSelect = false;
            this.dgvSach.Name = "dgvSach";
            this.dgvSach.ReadOnly = true;
            this.dgvSach.RowHeadersVisible = false;
            this.dgvSach.RowHeadersWidth = 51;
            this.dgvSach.RowTemplate.Height = 38;
            this.dgvSach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSach.Size = new System.Drawing.Size(721, 530);
            this.dgvSach.TabIndex = 0;
            this.dgvSach.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSach_CellClick);
            this.dgvSach.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvSach_CellFormatting);
            // 
            // lblGoiY
            // 
            this.lblGoiY.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblGoiY.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
            this.lblGoiY.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(121)))), ((int)(((byte)(107)))));
            this.lblGoiY.Location = new System.Drawing.Point(0, 626);
            this.lblGoiY.Name = "lblGoiY";
            this.lblGoiY.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblGoiY.Size = new System.Drawing.Size(721, 40);
            this.lblGoiY.TabIndex = 1;
            this.lblGoiY.Text = "💡 Bấm vào một cuốn sách để xem chi tiết – sách sẽ tự động được thêm vào giỏ hàng" +
    " bên trái.";
            this.lblGoiY.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlLoc
            // 
            this.pnlLoc.BackColor = System.Drawing.Color.White;
            this.pnlLoc.Controls.Add(this.lblTheLoaiLoc);
            this.pnlLoc.Controls.Add(this.cmbTheLoai);
            this.pnlLoc.Controls.Add(this.lblTimKiem);
            this.pnlLoc.Controls.Add(this.txtTimKiem);
            this.pnlLoc.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLoc.Location = new System.Drawing.Point(0, 40);
            this.pnlLoc.Name = "pnlLoc";
            this.pnlLoc.Size = new System.Drawing.Size(721, 56);
            this.pnlLoc.TabIndex = 2;
            // 
            // lblTheLoaiLoc
            // 
            this.lblTheLoaiLoc.AutoSize = true;
            this.lblTheLoaiLoc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTheLoaiLoc.Location = new System.Drawing.Point(3, 18);
            this.lblTheLoaiLoc.Name = "lblTheLoaiLoc";
            this.lblTheLoaiLoc.Size = new System.Drawing.Size(102, 23);
            this.lblTheLoaiLoc.TabIndex = 0;
            this.lblTheLoaiLoc.Text = "🏷 Thể loại:";
            // 
            // cmbTheLoai
            // 
            this.cmbTheLoai.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbTheLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTheLoai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbTheLoai.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbTheLoai.Location = new System.Drawing.Point(108, 15);
            this.cmbTheLoai.Name = "cmbTheLoai";
            this.cmbTheLoai.Size = new System.Drawing.Size(190, 31);
            this.cmbTheLoai.TabIndex = 1;
            this.cmbTheLoai.SelectedIndexChanged += new System.EventHandler(this.cmbTheLoai_SelectedIndexChanged);
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTimKiem.Location = new System.Drawing.Point(295, 18);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(111, 23);
            this.lblTimKiem.TabIndex = 2;
            this.lblTimKiem.Text = "🔍 Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtTimKiem.Location = new System.Drawing.Point(412, 13);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(292, 31);
            this.txtTimKiem.TabIndex = 3;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // 
            // lblSachTieuDe
            // 
            this.lblSachTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSachTieuDe.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblSachTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            this.lblSachTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblSachTieuDe.Name = "lblSachTieuDe";
            this.lblSachTieuDe.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblSachTieuDe.Size = new System.Drawing.Size(721, 40);
            this.lblSachTieuDe.TabIndex = 3;
            this.lblSachTieuDe.Text = "📚  Danh sách sách";
            this.lblSachTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlVach
            // 
            this.pnlVach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.pnlVach.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlVach.Location = new System.Drawing.Point(0, 64);
            this.pnlVach.Name = "pnlVach";
            this.pnlVach.Size = new System.Drawing.Size(1280, 4);
            this.pnlVach.TabIndex = 1;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            this.pnlHeader.Controls.Add(this.lblTenHeThong);
            this.pnlHeader.Controls.Add(this.lblTaiKhoan);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1280, 64);
            this.pnlHeader.TabIndex = 2;
            // 
            // lblTenHeThong
            // 
            this.lblTenHeThong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTenHeThong.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTenHeThong.ForeColor = System.Drawing.Color.White;
            this.lblTenHeThong.Location = new System.Drawing.Point(0, 0);
            this.lblTenHeThong.Name = "lblTenHeThong";
            this.lblTenHeThong.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblTenHeThong.Size = new System.Drawing.Size(880, 64);
            this.lblTenHeThong.TabIndex = 0;
            this.lblTenHeThong.Text = "📚  NHÀ SÁCH TRÍ TUỆ  –  Mua hàng";
            this.lblTenHeThong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTaiKhoan
            // 
            this.lblTaiKhoan.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTaiKhoan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(130)))));
            this.lblTaiKhoan.Location = new System.Drawing.Point(880, 0);
            this.lblTaiKhoan.Name = "lblTaiKhoan";
            this.lblTaiKhoan.Padding = new System.Windows.Forms.Padding(0, 0, 20, 0);
            this.lblTaiKhoan.Size = new System.Drawing.Size(400, 64);
            this.lblTaiKhoan.TabIndex = 1;
            this.lblTaiKhoan.Text = "👤 Tài khoản";
            this.lblTaiKhoan.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // frmMuaHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.pnlThan);
            this.Controls.Add(this.pnlVach);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "frmMuaHang";
            this.Size = new System.Drawing.Size(1280, 760);
            this.Load += new System.EventHandler(this.frmMuaHang_Load);
            this.pnlThan.ResumeLayout(false);
            this.tlpThan.ResumeLayout(false);
            this.pnlGioHang.ResumeLayout(false);
            this.pnlGioHang.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).EndInit();
            this.tlpNutGio.ResumeLayout(false);
            this.pnlTong.ResumeLayout(false);
            this.tlpNguoiNhan.ResumeLayout(false);
            this.tlpNguoiNhan.PerformLayout();
            this.flpHinhThuc.ResumeLayout(false);
            this.flpHinhThuc.PerformLayout();
            this.pnlSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSach)).EndInit();
            this.pnlLoc.ResumeLayout(false);
            this.pnlLoc.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTenHeThong;
        private System.Windows.Forms.Label lblTaiKhoan;
        private System.Windows.Forms.Panel pnlVach;
        private System.Windows.Forms.Panel pnlThan;
        private System.Windows.Forms.TableLayoutPanel tlpThan;
        private System.Windows.Forms.Panel pnlGioHang;
        private System.Windows.Forms.Label lblGioHangTieuDe;
        private System.Windows.Forms.DataGridView dgvGioHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioSL;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioThanhTien;
        private System.Windows.Forms.TableLayoutPanel tlpNutGio;
        private System.Windows.Forms.Button btnGiam;
        private System.Windows.Forms.Button btnTang;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Panel pnlTong;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Label lblTongTienText;
        private System.Windows.Forms.TableLayoutPanel tlpNguoiNhan;
        private System.Windows.Forms.FlowLayoutPanel flpHinhThuc;
        private System.Windows.Forms.RadioButton rbQuay;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Button btnInHoaDon;
        private System.Windows.Forms.Panel pnlSach;
        private System.Windows.Forms.Label lblSachTieuDe;
        private System.Windows.Forms.Panel pnlLoc;
        private System.Windows.Forms.Label lblTheLoaiLoc;
        private System.Windows.Forms.ComboBox cmbTheLoai;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.DataGridView dgvSach;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaSach;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenSach;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTheLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTacGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiaBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTonKho;
        private System.Windows.Forms.Label lblGoiY;
        private System.Windows.Forms.RadioButton rbOnline;
    }
}
