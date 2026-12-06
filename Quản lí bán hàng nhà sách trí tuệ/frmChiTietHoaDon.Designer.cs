namespace QuanLyBanSach
{
    partial class frmChiTietHoaDon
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmChiTietHoaDon));
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.lblTieuDeForm = new System.Windows.Forms.Label();
            this.pnlNen = new System.Windows.Forms.Panel();
            this.tlpPhieu = new System.Windows.Forms.TableLayoutPanel();
            this.lblTenNhaSach = new System.Windows.Forms.Label();
            this.lblDiaChiNhaSach = new System.Windows.Forms.Label();
            this.lblHotline = new System.Windows.Forms.Label();
            this.pnlGach1 = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMaHD = new System.Windows.Forms.Label();
            this.lblNgayIn = new System.Windows.Forms.Label();
            this.lblThuNgan = new System.Windows.Forms.Label();
            this.pnlGach2 = new System.Windows.Forms.Panel();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.lblSDT = new System.Windows.Forms.Label();
            this.pnlGach3 = new System.Windows.Forms.Panel();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.colTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlGach4 = new System.Windows.Forms.Panel();
            this.lblTongSLText = new System.Windows.Forms.Label();
            this.lblTongSL = new System.Windows.Forms.Label();
            this.lblTongTienText = new System.Windows.Forms.Label();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.pnlGach5 = new System.Windows.Forms.Panel();
            this.picQR = new System.Windows.Forms.PictureBox();
            this.lblQRChuThich = new System.Windows.Forms.Label();
            this.lblCamOn = new System.Windows.Forms.Label();
            this.tlpNut = new System.Windows.Forms.TableLayoutPanel();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnIn = new System.Windows.Forms.Button();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.pnlTieuDe.SuspendLayout();
            this.pnlNen.SuspendLayout();
            this.tlpPhieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picQR)).BeginInit();
            this.tlpNut.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTieuDe
            // 
            this.pnlTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            this.pnlTieuDe.Controls.Add(this.lblTieuDeForm);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Location = new System.Drawing.Point(0, 0);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(480, 54);
            this.pnlTieuDe.TabIndex = 2;
            // 
            // lblTieuDeForm
            // 
            this.lblTieuDeForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDeForm.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeForm.ForeColor = System.Drawing.Color.White;
            this.lblTieuDeForm.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDeForm.Name = "lblTieuDeForm";
            this.lblTieuDeForm.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.lblTieuDeForm.Size = new System.Drawing.Size(480, 54);
            this.lblTieuDeForm.TabIndex = 0;
            this.lblTieuDeForm.Text = "🧾  Xem trước hóa đơn";
            this.lblTieuDeForm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlNen
            // 
            this.pnlNen.AutoScroll = true;
            this.pnlNen.AutoScrollMargin = new System.Drawing.Size(16, 16);
            this.pnlNen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.pnlNen.Controls.Add(this.tlpPhieu);
            this.pnlNen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNen.Location = new System.Drawing.Point(0, 54);
            this.pnlNen.Name = "pnlNen";
            this.pnlNen.Size = new System.Drawing.Size(480, 632);
            this.pnlNen.TabIndex = 0;
            this.pnlNen.Resize += new System.EventHandler(this.pnlNen_Resize);
            // 
            // tlpPhieu
            // 
            this.tlpPhieu.AutoSize = true;
            this.tlpPhieu.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpPhieu.BackColor = System.Drawing.Color.White;
            this.tlpPhieu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tlpPhieu.ColumnCount = 2;
            this.tlpPhieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 144F));
            this.tlpPhieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 216F));
            this.tlpPhieu.Controls.Add(this.lblTenNhaSach, 0, 0);
            this.tlpPhieu.Controls.Add(this.lblDiaChiNhaSach, 0, 1);
            this.tlpPhieu.Controls.Add(this.lblHotline, 0, 2);
            this.tlpPhieu.Controls.Add(this.pnlGach1, 0, 3);
            this.tlpPhieu.Controls.Add(this.lblTieuDe, 0, 4);
            this.tlpPhieu.Controls.Add(this.lblMaHD, 0, 5);
            this.tlpPhieu.Controls.Add(this.lblNgayIn, 0, 6);
            this.tlpPhieu.Controls.Add(this.lblThuNgan, 0, 7);
            this.tlpPhieu.Controls.Add(this.pnlGach2, 0, 9);
            this.tlpPhieu.Controls.Add(this.lblKhachHang, 0, 10);
            this.tlpPhieu.Controls.Add(this.lblSDT, 0, 11);
            this.tlpPhieu.Controls.Add(this.pnlGach3, 0, 14);
            this.tlpPhieu.Controls.Add(this.dgvChiTiet, 0, 15);
            this.tlpPhieu.Controls.Add(this.pnlGach4, 0, 16);
            this.tlpPhieu.Controls.Add(this.lblTongSLText, 0, 17);
            this.tlpPhieu.Controls.Add(this.lblTongSL, 1, 17);
            this.tlpPhieu.Controls.Add(this.lblTongTienText, 0, 18);
            this.tlpPhieu.Controls.Add(this.lblTongTien, 1, 18);
            this.tlpPhieu.Controls.Add(this.pnlGach5, 0, 19);
            this.tlpPhieu.Controls.Add(this.picQR, 0, 20);
            this.tlpPhieu.Controls.Add(this.lblQRChuThich, 0, 21);
            this.tlpPhieu.Controls.Add(this.lblCamOn, 0, 22);
            this.tlpPhieu.Location = new System.Drawing.Point(48, 16);
            this.tlpPhieu.Name = "tlpPhieu";
            this.tlpPhieu.Padding = new System.Windows.Forms.Padding(12, 14, 12, 14);
            this.tlpPhieu.RowCount = 23;
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpPhieu.Size = new System.Drawing.Size(386, 735);
            this.tlpPhieu.TabIndex = 0;
            this.tlpPhieu.SizeChanged += new System.EventHandler(this.tlpPhieu_SizeChanged);
            // 
            // lblTenNhaSach
            // 
            this.lblTenNhaSach.AutoSize = true;
            this.tlpPhieu.SetColumnSpan(this.lblTenNhaSach, 2);
            this.lblTenNhaSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTenNhaSach.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTenNhaSach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            this.lblTenNhaSach.Location = new System.Drawing.Point(12, 14);
            this.lblTenNhaSach.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.lblTenNhaSach.MaximumSize = new System.Drawing.Size(360, 0);
            this.lblTenNhaSach.Name = "lblTenNhaSach";
            this.lblTenNhaSach.Size = new System.Drawing.Size(360, 32);
            this.lblTenNhaSach.TabIndex = 0;
            this.lblTenNhaSach.Text = "📚 NHÀ SÁCH TRÍ TUỆ";
            this.lblTenNhaSach.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDiaChiNhaSach
            // 
            this.lblDiaChiNhaSach.AutoSize = true;
            this.tlpPhieu.SetColumnSpan(this.lblDiaChiNhaSach, 2);
            this.lblDiaChiNhaSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDiaChiNhaSach.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDiaChiNhaSach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.lblDiaChiNhaSach.Location = new System.Drawing.Point(12, 49);
            this.lblDiaChiNhaSach.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.lblDiaChiNhaSach.MaximumSize = new System.Drawing.Size(360, 0);
            this.lblDiaChiNhaSach.Name = "lblDiaChiNhaSach";
            this.lblDiaChiNhaSach.Size = new System.Drawing.Size(360, 20);
            this.lblDiaChiNhaSach.TabIndex = 1;
            this.lblDiaChiNhaSach.Text = "Địa chỉ nhà sách";
            this.lblDiaChiNhaSach.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHotline
            // 
            this.lblHotline.AutoSize = true;
            this.tlpPhieu.SetColumnSpan(this.lblHotline, 2);
            this.lblHotline.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHotline.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHotline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.lblHotline.Location = new System.Drawing.Point(12, 71);
            this.lblHotline.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.lblHotline.MaximumSize = new System.Drawing.Size(360, 0);
            this.lblHotline.Name = "lblHotline";
            this.lblHotline.Size = new System.Drawing.Size(360, 20);
            this.lblHotline.TabIndex = 2;
            this.lblHotline.Text = "Hotline";
            this.lblHotline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlGach1
            // 
            this.tlpPhieu.SetColumnSpan(this.pnlGach1, 2);
            this.pnlGach1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGach1.Location = new System.Drawing.Point(12, 96);
            this.pnlGach1.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.pnlGach1.Name = "pnlGach1";
            this.pnlGach1.Size = new System.Drawing.Size(360, 10);
            this.pnlGach1.TabIndex = 3;
            this.pnlGach1.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlGach_Paint);
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.tlpPhieu.SetColumnSpan(this.lblTieuDe, 2);
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.Black;
            this.lblTieuDe.Location = new System.Drawing.Point(12, 112);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(0, 2, 0, 6);
            this.lblTieuDe.MaximumSize = new System.Drawing.Size(360, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(360, 35);
            this.lblTieuDe.TabIndex = 4;
            this.lblTieuDe.Text = "HÓA ĐƠN BÁN HÀNG";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMaHD
            // 
            this.lblMaHD.AutoSize = true;
            this.tlpPhieu.SetColumnSpan(this.lblMaHD, 2);
            this.lblMaHD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMaHD.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblMaHD.Location = new System.Drawing.Point(12, 155);
            this.lblMaHD.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblMaHD.MaximumSize = new System.Drawing.Size(360, 0);
            this.lblMaHD.Name = "lblMaHD";
            this.lblMaHD.Size = new System.Drawing.Size(360, 20);
            this.lblMaHD.TabIndex = 5;
            this.lblMaHD.Text = "Mã HĐ    : HD000000";
            // 
            // lblNgayIn
            // 
            this.lblNgayIn.AutoSize = true;
            this.tlpPhieu.SetColumnSpan(this.lblNgayIn, 2);
            this.lblNgayIn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNgayIn.Font = new System.Drawing.Font("Consolas", 10F);
            this.lblNgayIn.Location = new System.Drawing.Point(12, 179);
            this.lblNgayIn.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblNgayIn.MaximumSize = new System.Drawing.Size(360, 0);
            this.lblNgayIn.Name = "lblNgayIn";
            this.lblNgayIn.Size = new System.Drawing.Size(360, 20);
            this.lblNgayIn.TabIndex = 6;
            this.lblNgayIn.Text = "Ngày in  :";
            // 
            // lblThuNgan
            // 
            this.lblThuNgan.AutoSize = true;
            this.tlpPhieu.SetColumnSpan(this.lblThuNgan, 2);
            this.lblThuNgan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblThuNgan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblThuNgan.Location = new System.Drawing.Point(12, 203);
            this.lblThuNgan.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblThuNgan.MaximumSize = new System.Drawing.Size(360, 0);
            this.lblThuNgan.Name = "lblThuNgan";
            this.lblThuNgan.Size = new System.Drawing.Size(360, 21);
            this.lblThuNgan.TabIndex = 7;
            this.lblThuNgan.Text = "Thu ngân :";
            // 
            // pnlGach2
            // 
            this.tlpPhieu.SetColumnSpan(this.pnlGach2, 2);
            this.pnlGach2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGach2.Location = new System.Drawing.Point(12, 230);
            this.pnlGach2.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.pnlGach2.Name = "pnlGach2";
            this.pnlGach2.Size = new System.Drawing.Size(360, 10);
            this.pnlGach2.TabIndex = 9;
            this.pnlGach2.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlGach_Paint);
            // 
            // lblKhachHang
            // 
            this.lblKhachHang.AutoSize = true;
            this.tlpPhieu.SetColumnSpan(this.lblKhachHang, 2);
            this.lblKhachHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKhachHang.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblKhachHang.Location = new System.Drawing.Point(12, 246);
            this.lblKhachHang.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblKhachHang.MaximumSize = new System.Drawing.Size(360, 0);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(360, 21);
            this.lblKhachHang.TabIndex = 10;
            this.lblKhachHang.Text = "Khách hàng:";
            // 
            // lblSDT
            // 
            this.lblSDT.AutoSize = true;
            this.tlpPhieu.SetColumnSpan(this.lblSDT, 2);
            this.lblSDT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSDT.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSDT.Location = new System.Drawing.Point(12, 271);
            this.lblSDT.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblSDT.MaximumSize = new System.Drawing.Size(360, 0);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(360, 21);
            this.lblSDT.TabIndex = 11;
            this.lblSDT.Text = "Điện thoại:";
            // 
            // pnlGach3
            // 
            this.tlpPhieu.SetColumnSpan(this.pnlGach3, 2);
            this.pnlGach3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGach3.Location = new System.Drawing.Point(12, 298);
            this.pnlGach3.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.pnlGach3.Name = "pnlGach3";
            this.pnlGach3.Size = new System.Drawing.Size(360, 10);
            this.pnlGach3.TabIndex = 14;
            this.pnlGach3.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlGach_Paint);
            // 
            // dgvChiTiet
            // 
            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.AllowUserToDeleteRows = false;
            this.dgvChiTiet.AllowUserToResizeColumns = false;
            this.dgvChiTiet.AllowUserToResizeRows = false;
            this.dgvChiTiet.BackgroundColor = System.Drawing.Color.White;
            this.dgvChiTiet.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvChiTiet.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvChiTiet.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvChiTiet.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvChiTiet.ColumnHeadersHeight = 26;
            this.dgvChiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvChiTiet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTen,
            this.colSL,
            this.colDonGia,
            this.colThanhTien});
            this.tlpPhieu.SetColumnSpan(this.dgvChiTiet, 2);
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvChiTiet.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTiet.EnableHeadersVisualStyles = false;
            this.dgvChiTiet.Location = new System.Drawing.Point(12, 312);
            this.dgvChiTiet.Margin = new System.Windows.Forms.Padding(0);
            this.dgvChiTiet.MultiSelect = false;
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.RowHeadersVisible = false;
            this.dgvChiTiet.RowHeadersWidth = 51;
            this.dgvChiTiet.RowTemplate.Height = 24;
            this.dgvChiTiet.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.dgvChiTiet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTiet.Size = new System.Drawing.Size(360, 90);
            this.dgvChiTiet.TabIndex = 15;
            this.dgvChiTiet.TabStop = false;
            // 
            // colTen
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.colTen.DefaultCellStyle = dataGridViewCellStyle2;
            this.colTen.HeaderText = "Tên sách";
            this.colTen.MinimumWidth = 6;
            this.colTen.Name = "colTen";
            this.colTen.ReadOnly = true;
            this.colTen.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colTen.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTen.Width = 150;
            // 
            // colSL
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Consolas", 10F);
            this.colSL.DefaultCellStyle = dataGridViewCellStyle3;
            this.colSL.HeaderText = "SL";
            this.colSL.MinimumWidth = 6;
            this.colSL.Name = "colSL";
            this.colSL.ReadOnly = true;
            this.colSL.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colSL.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSL.Width = 36;
            // 
            // colDonGia
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopRight;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Consolas", 10F);
            this.colDonGia.DefaultCellStyle = dataGridViewCellStyle4;
            this.colDonGia.HeaderText = "Đơn giá";
            this.colDonGia.MinimumWidth = 6;
            this.colDonGia.Name = "colDonGia";
            this.colDonGia.ReadOnly = true;
            this.colDonGia.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colDonGia.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colDonGia.Width = 82;
            // 
            // colThanhTien
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopRight;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.colThanhTien.DefaultCellStyle = dataGridViewCellStyle5;
            this.colThanhTien.HeaderText = "Thành tiền";
            this.colThanhTien.MinimumWidth = 6;
            this.colThanhTien.Name = "colThanhTien";
            this.colThanhTien.ReadOnly = true;
            this.colThanhTien.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colThanhTien.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colThanhTien.Width = 92;
            // 
            // pnlGach4
            // 
            this.tlpPhieu.SetColumnSpan(this.pnlGach4, 2);
            this.pnlGach4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGach4.Location = new System.Drawing.Point(12, 406);
            this.pnlGach4.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.pnlGach4.Name = "pnlGach4";
            this.pnlGach4.Size = new System.Drawing.Size(360, 10);
            this.pnlGach4.TabIndex = 16;
            this.pnlGach4.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlGach_Paint);
            // 
            // lblTongSLText
            // 
            this.lblTongSLText.AutoSize = true;
            this.lblTongSLText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTongSLText.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTongSLText.Location = new System.Drawing.Point(12, 422);
            this.lblTongSLText.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblTongSLText.Name = "lblTongSLText";
            this.lblTongSLText.Size = new System.Drawing.Size(144, 22);
            this.lblTongSLText.TabIndex = 17;
            this.lblTongSLText.Text = "Tổng số lượng:";
            this.lblTongSLText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTongSL
            // 
            this.lblTongSL.AutoSize = true;
            this.lblTongSL.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTongSL.Font = new System.Drawing.Font("Consolas", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTongSL.Location = new System.Drawing.Point(156, 422);
            this.lblTongSL.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblTongSL.Name = "lblTongSL";
            this.lblTongSL.Size = new System.Drawing.Size(216, 22);
            this.lblTongSL.TabIndex = 18;
            this.lblTongSL.Text = "0";
            this.lblTongSL.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTongTienText
            // 
            this.lblTongTienText.AutoSize = true;
            this.lblTongTienText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTongTienText.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTongTienText.Location = new System.Drawing.Point(12, 450);
            this.lblTongTienText.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblTongTienText.Name = "lblTongTienText";
            this.lblTongTienText.Size = new System.Drawing.Size(144, 34);
            this.lblTongTienText.TabIndex = 19;
            this.lblTongTienText.Text = "TỔNG TIỀN";
            this.lblTongTienText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTongTien
            // 
            this.lblTongTien.AutoSize = true;
            this.lblTongTien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTongTien.Font = new System.Drawing.Font("Consolas", 17F, System.Drawing.FontStyle.Bold);
            this.lblTongTien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(111)))), ((int)(((byte)(97)))));
            this.lblTongTien.Location = new System.Drawing.Point(156, 450);
            this.lblTongTien.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(216, 34);
            this.lblTongTien.TabIndex = 20;
            this.lblTongTien.Text = "0đ";
            this.lblTongTien.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlGach5
            // 
            this.tlpPhieu.SetColumnSpan(this.pnlGach5, 2);
            this.pnlGach5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGach5.Location = new System.Drawing.Point(12, 492);
            this.pnlGach5.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.pnlGach5.Name = "pnlGach5";
            this.pnlGach5.Size = new System.Drawing.Size(360, 10);
            this.pnlGach5.TabIndex = 21;
            this.pnlGach5.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlGach_Paint);
            // 
            // picQR
            // 
            this.picQR.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picQR.BackColor = System.Drawing.Color.White;
            this.tlpPhieu.SetColumnSpan(this.picQR, 2);
            this.picQR.Location = new System.Drawing.Point(117, 512);
            this.picQR.Margin = new System.Windows.Forms.Padding(0, 6, 0, 6);
            this.picQR.Name = "picQR";
            this.picQR.Size = new System.Drawing.Size(150, 150);
            this.picQR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picQR.TabIndex = 22;
            this.picQR.TabStop = false;
            // 
            // lblQRChuThich
            // 
            this.lblQRChuThich.AutoSize = true;
            this.tlpPhieu.SetColumnSpan(this.lblQRChuThich, 2);
            this.lblQRChuThich.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblQRChuThich.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblQRChuThich.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblQRChuThich.Location = new System.Drawing.Point(12, 668);
            this.lblQRChuThich.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.lblQRChuThich.MaximumSize = new System.Drawing.Size(360, 0);
            this.lblQRChuThich.Name = "lblQRChuThich";
            this.lblQRChuThich.Size = new System.Drawing.Size(360, 20);
            this.lblQRChuThich.TabIndex = 23;
            this.lblQRChuThich.Text = "Quét mã QR để thanh toán / tra cứu đơn hàng";
            this.lblQRChuThich.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCamOn
            // 
            this.lblCamOn.AutoSize = true;
            this.tlpPhieu.SetColumnSpan(this.lblCamOn, 2);
            this.lblCamOn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCamOn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCamOn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(81)))), ((int)(((byte)(181)))));
            this.lblCamOn.Location = new System.Drawing.Point(12, 696);
            this.lblCamOn.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.lblCamOn.MaximumSize = new System.Drawing.Size(360, 0);
            this.lblCamOn.Name = "lblCamOn";
            this.lblCamOn.Size = new System.Drawing.Size(360, 23);
            this.lblCamOn.TabIndex = 24;
            this.lblCamOn.Text = "💙 Cảm ơn quý khách – Hẹn gặp lại!";
            this.lblCamOn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tlpNut
            // 
            this.tlpNut.BackColor = System.Drawing.Color.White;
            this.tlpNut.ColumnCount = 2;
            this.tlpNut.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpNut.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpNut.Controls.Add(this.btnHuy, 0, 0);
            this.tlpNut.Controls.Add(this.btnIn, 1, 0);
            this.tlpNut.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlpNut.Location = new System.Drawing.Point(0, 686);
            this.tlpNut.Name = "tlpNut";
            this.tlpNut.Padding = new System.Windows.Forms.Padding(14, 12, 14, 12);
            this.tlpNut.RowCount = 1;
            this.tlpNut.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNut.Size = new System.Drawing.Size(480, 74);
            this.tlpNut.TabIndex = 1;
            // 
            // btnHuy
            // 
            this.btnHuy.BackColor = System.Drawing.Color.White;
            this.btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnHuy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(210)))), ((int)(((byte)(217)))));
            this.btnHuy.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(229)))), ((int)(((byte)(234)))));
            this.btnHuy.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(243)))), ((int)(((byte)(245)))));
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(85)))), ((int)(((byte)(85)))));
            this.btnHuy.Location = new System.Drawing.Point(14, 12);
            this.btnHuy.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(174, 50);
            this.btnHuy.TabIndex = 1;
            this.btnHuy.Text = "✖  Hủy bỏ";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // btnIn
            // 
            this.btnIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(111)))), ((int)(((byte)(97)))));
            this.btnIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnIn.FlatAppearance.BorderSize = 0;
            this.btnIn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(64)))), ((int)(((byte)(48)))));
            this.btnIn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(84)))), ((int)(((byte)(66)))));
            this.btnIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnIn.ForeColor = System.Drawing.Color.White;
            this.btnIn.Location = new System.Drawing.Point(200, 12);
            this.btnIn.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(266, 50);
            this.btnIn.TabIndex = 0;
            this.btnIn.Text = "🖨  In hóa đơn";
            this.btnIn.UseVisualStyleBackColor = false;
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // 
            // frmChiTietHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(480, 760);
            this.Controls.Add(this.pnlNen);
            this.Controls.Add(this.tlpNut);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(496, 560);
            this.Name = "frmChiTietHoaDon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Hóa đơn bán hàng";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmChiTietHoaDon_FormClosed);
            this.Load += new System.EventHandler(this.frmChiTietHoaDon_Load);
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlNen.ResumeLayout(false);
            this.pnlNen.PerformLayout();
            this.tlpPhieu.ResumeLayout(false);
            this.tlpPhieu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picQR)).EndInit();
            this.tlpNut.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDeForm;
        private System.Windows.Forms.Panel pnlNen;
        private System.Windows.Forms.TableLayoutPanel tlpPhieu;
        private System.Windows.Forms.Label lblTenNhaSach;
        private System.Windows.Forms.Label lblDiaChiNhaSach;
        private System.Windows.Forms.Label lblHotline;
        private System.Windows.Forms.Panel pnlGach1;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMaHD;
        private System.Windows.Forms.Label lblNgayIn;
        private System.Windows.Forms.Label lblThuNgan;
        private System.Windows.Forms.Panel pnlGach2;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.Panel pnlGach3;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSL;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
        private System.Windows.Forms.Panel pnlGach4;
        private System.Windows.Forms.Label lblTongSLText;
        private System.Windows.Forms.Label lblTongSL;
        private System.Windows.Forms.Label lblTongTienText;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Panel pnlGach5;
        private System.Windows.Forms.PictureBox picQR;
        private System.Windows.Forms.Label lblQRChuThich;
        private System.Windows.Forms.Label lblCamOn;
        private System.Windows.Forms.TableLayoutPanel tlpNut;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnIn;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
    }
}
