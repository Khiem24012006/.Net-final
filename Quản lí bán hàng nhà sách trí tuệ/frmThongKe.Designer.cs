namespace báo_cáo_doanh_thu
{
    partial class frmBaoCaoDoanhThu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.grbLoc = new System.Windows.Forms.GroupBox();
            this.tlpLoc = new System.Windows.Forms.TableLayoutPanel();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cboKieuThongKe = new System.Windows.Forms.ComboBox();
            this.dtpBatDau = new System.Windows.Forms.DateTimePicker();
            this.dtpketthuc = new System.Windows.Forms.DateTimePicker();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.tlpTong = new System.Windows.Forms.TableLayoutPanel();
            this.grbTongDoanhThu = new System.Windows.Forms.GroupBox();
            this.lblTongDoanhThu = new System.Windows.Forms.Label();
            this.grbSoDon = new System.Windows.Forms.GroupBox();
            this.lblSoDon = new System.Windows.Forms.Label();
            this.grbSanPham = new System.Windows.Forms.GroupBox();
            this.lblSanPham = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.chartDoanhThu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvDoanhThu = new System.Windows.Forms.DataGridView();
            this.flpNut = new System.Windows.Forms.FlowLayoutPanel();
            this.btnInBaoCao = new System.Windows.Forms.Button();
            this.tlpMain.SuspendLayout();
            this.grbLoc.SuspendLayout();
            this.tlpLoc.SuspendLayout();
            this.tlpTong.SuspendLayout();
            this.grbTongDoanhThu.SuspendLayout();
            this.grbSoDon.SuspendLayout();
            this.grbSanPham.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).BeginInit();
            this.flpNut.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 1;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Controls.Add(this.grbLoc, 0, 0);
            this.tlpMain.Controls.Add(this.tlpTong, 0, 1);
            this.tlpMain.Controls.Add(this.tableLayoutPanel1, 0, 2);
            this.tlpMain.Controls.Add(this.flpNut, 0, 3);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 0);
            this.tlpMain.Margin = new System.Windows.Forms.Padding(4);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.Padding = new System.Windows.Forms.Padding(12);
            this.tlpMain.RowCount = 4;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 144F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tlpMain.Size = new System.Drawing.Size(1250, 800);
            this.tlpMain.TabIndex = 0;
            // 
            // grbLoc
            // 
            this.grbLoc.Controls.Add(this.tlpLoc);
            this.grbLoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grbLoc.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.grbLoc.Location = new System.Drawing.Point(16, 16);
            this.grbLoc.Margin = new System.Windows.Forms.Padding(4);
            this.grbLoc.Name = "grbLoc";
            this.grbLoc.Padding = new System.Windows.Forms.Padding(4);
            this.grbLoc.Size = new System.Drawing.Size(1218, 136);
            this.grbLoc.TabIndex = 0;
            this.grbLoc.TabStop = false;
            this.grbLoc.Text = "Điều kiện lọc";
            // 
            // tlpLoc
            // 
            this.tlpLoc.ColumnCount = 5;
            this.tlpLoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpLoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpLoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpLoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpLoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 214F));
            this.tlpLoc.Controls.Add(this.label4, 3, 0);
            this.tlpLoc.Controls.Add(this.label1, 0, 0);
            this.tlpLoc.Controls.Add(this.label2, 1, 0);
            this.tlpLoc.Controls.Add(this.label3, 2, 0);
            this.tlpLoc.Controls.Add(this.cboKieuThongKe, 0, 1);
            this.tlpLoc.Controls.Add(this.dtpBatDau, 1, 1);
            this.tlpLoc.Controls.Add(this.dtpketthuc, 2, 1);
            this.tlpLoc.Controls.Add(this.btnThongKe, 4, 1);
            this.tlpLoc.Controls.Add(this.cboNhanVien, 3, 1);
            this.tlpLoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLoc.Location = new System.Drawing.Point(4, 27);
            this.tlpLoc.Margin = new System.Windows.Forms.Padding(4);
            this.tlpLoc.Name = "tlpLoc";
            this.tlpLoc.Padding = new System.Windows.Forms.Padding(10, 0, 10, 5);
            this.tlpLoc.RowCount = 2;
            this.tlpLoc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlpLoc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLoc.Size = new System.Drawing.Size(1210, 105);
            this.tlpLoc.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label4.Location = new System.Drawing.Point(746, 6);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(159, 22);
            this.label4.TabIndex = 8;
            this.label4.Text = "Nhân viên thu ngân";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(14, 6);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 22);
            this.label1.TabIndex = 4;
            this.label1.Text = "Thống kê theo";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.Location = new System.Drawing.Point(258, 6);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 22);
            this.label2.TabIndex = 5;
            this.label2.Text = "Từ ngày";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.Location = new System.Drawing.Point(502, 6);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 22);
            this.label3.TabIndex = 6;
            this.label3.Text = "Đến ngày";
            // 
            // cboKieuThongKe
            // 
            this.cboKieuThongKe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboKieuThongKe.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cboKieuThongKe.FormattingEnabled = true;
            this.cboKieuThongKe.Items.AddRange(new object[] {
            "Theo ngày",
            "Theo tháng",
            "Theo năm"});
            this.cboKieuThongKe.Location = new System.Drawing.Point(14, 52);
            this.cboKieuThongKe.Margin = new System.Windows.Forms.Padding(4, 4, 15, 4);
            this.cboKieuThongKe.Name = "cboKieuThongKe";
            this.cboKieuThongKe.Size = new System.Drawing.Size(225, 30);
            this.cboKieuThongKe.TabIndex = 0;
            this.cboKieuThongKe.SelectedIndexChanged += new System.EventHandler(this.cboKieuThongKe_SelectedIndexChanged);
            // 
            // dtpBatDau
            // 
            this.dtpBatDau.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpBatDau.CalendarFont = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.dtpBatDau.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.dtpBatDau.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBatDau.Location = new System.Drawing.Point(258, 52);
            this.dtpBatDau.Margin = new System.Windows.Forms.Padding(4, 4, 15, 4);
            this.dtpBatDau.Name = "dtpBatDau";
            this.dtpBatDau.Size = new System.Drawing.Size(225, 30);
            this.dtpBatDau.TabIndex = 1;
            this.dtpBatDau.Value = new System.DateTime(2026, 11, 24, 0, 0, 0, 0);
            this.dtpBatDau.ValueChanged += new System.EventHandler(this.dtpBatDau_ValueChanged);
            // 
            // dtpketthuc
            // 
            this.dtpketthuc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpketthuc.CalendarFont = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.dtpketthuc.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.dtpketthuc.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpketthuc.Location = new System.Drawing.Point(502, 52);
            this.dtpketthuc.Margin = new System.Windows.Forms.Padding(4, 4, 15, 4);
            this.dtpketthuc.Name = "dtpketthuc";
            this.dtpketthuc.Size = new System.Drawing.Size(225, 30);
            this.dtpketthuc.TabIndex = 2;
            this.dtpketthuc.ValueChanged += new System.EventHandler(this.dtpketthuc_ValueChanged);
            // 
            // btnThongKe
            // 
            this.btnThongKe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThongKe.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnThongKe.Location = new System.Drawing.Point(990, 46);
            this.btnThongKe.Margin = new System.Windows.Forms.Padding(4);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(206, 42);
            this.btnThongKe.TabIndex = 3;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = true;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // cboNhanVien
            // 
            this.cboNhanVien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboNhanVien.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cboNhanVien.FormattingEnabled = true;
            this.cboNhanVien.Location = new System.Drawing.Point(746, 52);
            this.cboNhanVien.Margin = new System.Windows.Forms.Padding(4, 4, 15, 4);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(225, 30);
            this.cboNhanVien.TabIndex = 7;
            // 
            // tlpTong
            // 
            this.tlpTong.ColumnCount = 3;
            this.tlpTong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpTong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpTong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tlpTong.Controls.Add(this.grbTongDoanhThu, 0, 0);
            this.tlpTong.Controls.Add(this.grbSoDon, 1, 0);
            this.tlpTong.Controls.Add(this.grbSanPham, 2, 0);
            this.tlpTong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTong.Location = new System.Drawing.Point(12, 160);
            this.tlpTong.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.tlpTong.Name = "tlpTong";
            this.tlpTong.RowCount = 1;
            this.tlpTong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTong.Size = new System.Drawing.Size(1226, 104);
            this.tlpTong.TabIndex = 1;
            // 
            // grbTongDoanhThu
            // 
            this.grbTongDoanhThu.Controls.Add(this.lblTongDoanhThu);
            this.grbTongDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grbTongDoanhThu.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.grbTongDoanhThu.Location = new System.Drawing.Point(4, 4);
            this.grbTongDoanhThu.Margin = new System.Windows.Forms.Padding(4);
            this.grbTongDoanhThu.Name = "grbTongDoanhThu";
            this.grbTongDoanhThu.Padding = new System.Windows.Forms.Padding(4);
            this.grbTongDoanhThu.Size = new System.Drawing.Size(400, 96);
            this.grbTongDoanhThu.TabIndex = 4;
            this.grbTongDoanhThu.TabStop = false;
            this.grbTongDoanhThu.Text = "Tổng doanh thu";
            // 
            // lblTongDoanhThu
            // 
            this.lblTongDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTongDoanhThu.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTongDoanhThu.Location = new System.Drawing.Point(4, 27);
            this.lblTongDoanhThu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTongDoanhThu.Name = "lblTongDoanhThu";
            this.lblTongDoanhThu.Size = new System.Drawing.Size(392, 65);
            this.lblTongDoanhThu.TabIndex = 1;
            this.lblTongDoanhThu.Text = "0 đ";
            this.lblTongDoanhThu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grbSoDon
            // 
            this.grbSoDon.Controls.Add(this.lblSoDon);
            this.grbSoDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grbSoDon.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.grbSoDon.Location = new System.Drawing.Point(412, 4);
            this.grbSoDon.Margin = new System.Windows.Forms.Padding(4);
            this.grbSoDon.Name = "grbSoDon";
            this.grbSoDon.Padding = new System.Windows.Forms.Padding(4);
            this.grbSoDon.Size = new System.Drawing.Size(400, 96);
            this.grbSoDon.TabIndex = 5;
            this.grbSoDon.TabStop = false;
            this.grbSoDon.Text = "Số đơn";
            // 
            // lblSoDon
            // 
            this.lblSoDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSoDon.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblSoDon.Location = new System.Drawing.Point(4, 27);
            this.lblSoDon.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSoDon.Name = "lblSoDon";
            this.lblSoDon.Size = new System.Drawing.Size(392, 65);
            this.lblSoDon.TabIndex = 2;
            this.lblSoDon.Text = "0";
            this.lblSoDon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grbSanPham
            // 
            this.grbSanPham.Controls.Add(this.lblSanPham);
            this.grbSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grbSanPham.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.grbSanPham.Location = new System.Drawing.Point(820, 4);
            this.grbSanPham.Margin = new System.Windows.Forms.Padding(4);
            this.grbSanPham.Name = "grbSanPham";
            this.grbSanPham.Padding = new System.Windows.Forms.Padding(4);
            this.grbSanPham.Size = new System.Drawing.Size(402, 96);
            this.grbSanPham.TabIndex = 6;
            this.grbSanPham.TabStop = false;
            this.grbSanPham.Text = "Sản phẩm bán ra";
            // 
            // lblSanPham
            // 
            this.lblSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSanPham.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblSanPham.Location = new System.Drawing.Point(4, 27);
            this.lblSanPham.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSanPham.Name = "lblSanPham";
            this.lblSanPham.Size = new System.Drawing.Size(394, 65);
            this.lblSanPham.TabIndex = 3;
            this.lblSanPham.Text = "0 cuốn";
            this.lblSanPham.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.Controls.Add(this.chartDoanhThu, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.dgvDoanhThu, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 272);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1226, 442);
            this.tableLayoutPanel1.TabIndex = 7;
            // 
            // chartDoanhThu
            // 
            chartArea3.Name = "ChartArea1";
            this.chartDoanhThu.ChartAreas.Add(chartArea3);
            this.chartDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            legend3.Name = "Legend1";
            this.chartDoanhThu.Legends.Add(legend3);
            this.chartDoanhThu.Location = new System.Drawing.Point(4, 4);
            this.chartDoanhThu.Margin = new System.Windows.Forms.Padding(4);
            this.chartDoanhThu.Name = "chartDoanhThu";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chartDoanhThu.Series.Add(series3);
            this.chartDoanhThu.Size = new System.Drawing.Size(727, 434);
            this.chartDoanhThu.TabIndex = 0;
            this.chartDoanhThu.Text = "chart1";
            // 
            // dgvDoanhThu
            // 
            this.dgvDoanhThu.AllowUserToAddRows = false;
            this.dgvDoanhThu.AllowUserToDeleteRows = false;
            this.dgvDoanhThu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDoanhThu.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDoanhThu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDoanhThu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDoanhThu.Location = new System.Drawing.Point(739, 4);
            this.dgvDoanhThu.Margin = new System.Windows.Forms.Padding(4);
            this.dgvDoanhThu.Name = "dgvDoanhThu";
            this.dgvDoanhThu.ReadOnly = true;
            this.dgvDoanhThu.RowHeadersWidth = 51;
            this.dgvDoanhThu.RowTemplate.Height = 24;
            this.dgvDoanhThu.Size = new System.Drawing.Size(483, 434);
            this.dgvDoanhThu.TabIndex = 1;
            // 
            // flpNut
            // 
            this.flpNut.Controls.Add(this.btnInBaoCao);
            this.flpNut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpNut.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpNut.Location = new System.Drawing.Point(12, 718);
            this.flpNut.Margin = new System.Windows.Forms.Padding(0);
            this.flpNut.Name = "flpNut";
            this.flpNut.Size = new System.Drawing.Size(1226, 70);
            this.flpNut.TabIndex = 8;
            this.flpNut.WrapContents = false;
            // 
            // btnInBaoCao
            // 
            this.btnInBaoCao.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnInBaoCao.Location = new System.Drawing.Point(1075, 10);
            this.btnInBaoCao.Margin = new System.Windows.Forms.Padding(8, 10, 0, 4);
            this.btnInBaoCao.Name = "btnInBaoCao";
            this.btnInBaoCao.Size = new System.Drawing.Size(151, 48);
            this.btnInBaoCao.TabIndex = 9;
            this.btnInBaoCao.Text = "In báo cáo";
            this.btnInBaoCao.UseVisualStyleBackColor = true;
            this.btnInBaoCao.Click += new System.EventHandler(this.btnInBaoCao_Click);
            // 
            // frmBaoCaoDoanhThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tlpMain);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmBaoCaoDoanhThu";
            this.Size = new System.Drawing.Size(1250, 800);
            this.Load += new System.EventHandler(this.bao_cao_doanh_thu_Load);
            this.tlpMain.ResumeLayout(false);
            this.grbLoc.ResumeLayout(false);
            this.tlpLoc.ResumeLayout(false);
            this.tlpLoc.PerformLayout();
            this.tlpTong.ResumeLayout(false);
            this.grbTongDoanhThu.ResumeLayout(false);
            this.grbSoDon.ResumeLayout(false);
            this.grbSanPham.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).EndInit();
            this.flpNut.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbLoc;
        private System.Windows.Forms.ComboBox cboKieuThongKe;
        private System.Windows.Forms.DateTimePicker dtpketthuc;
        private System.Windows.Forms.DateTimePicker dtpBatDau;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Label lblTongDoanhThu;
        private System.Windows.Forms.Label lblSoDon;
        private System.Windows.Forms.Label lblSanPham;
        private System.Windows.Forms.GroupBox grbTongDoanhThu;
        private System.Windows.Forms.GroupBox grbSoDon;
        private System.Windows.Forms.GroupBox grbSanPham;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDoanhThu;
        private System.Windows.Forms.DataGridView dgvDoanhThu;
        private System.Windows.Forms.Button btnInBaoCao;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.TableLayoutPanel tlpLoc;
        private System.Windows.Forms.TableLayoutPanel tlpTong;
        private System.Windows.Forms.FlowLayoutPanel flpNut;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboNhanVien;
    }
}

