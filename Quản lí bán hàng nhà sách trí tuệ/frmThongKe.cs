using Quản_lí_bán_hàng_nhà_sách_trí_tuệ;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Charting = System.Windows.Forms.DataVisualization.Charting;

namespace báo_cáo_doanh_thu
{
    public partial class frmBaoCaoDoanhThu : UserControl
    {
        private readonly string chuoiKetNoi =
    ConfigurationManager.ConnectionStrings["KetNoiNhaSach"].ConnectionString;

        private readonly CultureInfo vn = new CultureInfo("vi-VN");

        // Kết quả thống kê gần nhất (dùng cho in báo cáo)
        private DataTable dtKetQua;
        private string moTaKy = "";
        private decimal tongDoanhThu;
        private int tongSoDon;
        private int tongSanPham;

        // Trạng thái khi in
        private int chiSoDongIn;
        private bool trangDauTien;

        public frmBaoCaoDoanhThu()
        {
            InitializeComponent();
        }

        private void bao_cao_doanh_thu_Load(object sender, EventArgs e)
        {
            cboKieuThongKe.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKieuThongKe.SelectedIndex = 0;
            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            NapDanhSachNhanVien();
            ThemeHelper.ApDungDongBo(this);
            // Thống kê sẵn khi mở form
            ThongKe();
        }

        /// <summary>
        /// Nạp danh sách nhân viên (mã NV - họ tên) vào ô lọc, dòng đầu là "Tất cả nhân viên".
        /// </summary>
        private void NapDanhSachNhanVien()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("MaNV", typeof(string));
            dt.Columns.Add("HienThi", typeof(string));

            try
            {
                using (SqlConnection conn = new SqlConnection(chuoiKetNoi))
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT TenDangNhap, TenDangNhap + N' - ' + HoTen AS HienThi " +
                    "FROM TaiKhoan " +
                    "WHERE TenDangNhap IS NOT NULL AND VaiTro = N'Nhân viên' " +
                    "ORDER BY TenDangNhap", conn))
                {
                    da.Fill(dt);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không đọc được danh sách nhân viên.\n\nChi tiết: " + ex.Message,
                    "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            DataRow tatCa = dt.NewRow();
            tatCa["TenDangNhap"] = "";
            tatCa["HienThi"] = "Tất cả nhân viên";
            dt.Rows.InsertAt(tatCa, 0);

            // Gán Display/ValueMember TRƯỚC DataSource để SelectedValue luôn là chuỗi MaNV
            cboNhanVien.DisplayMember = "HienThi";
            cboNhanVien.ValueMember = "TenDangNhap";
            cboNhanVien.DataSource = dt;
            cboNhanVien.SelectedIndex = 0;
        }

        private void dtpketthuc_ValueChanged(object sender, EventArgs e)
        {
            if (dtpketthuc.Value < dtpBatDau.Value)
            {
                dtpBatDau.Value = dtpketthuc.Value;
            }
        }

        private void dtpBatDau_ValueChanged(object sender, EventArgs e)
        {
            if (dtpketthuc.Value < dtpBatDau.Value)
            {
                dtpketthuc.Value = dtpBatDau.Value;
            }
        }

        private void cboKieuThongKe_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime homNay = DateTime.Today;

            if (cboKieuThongKe.SelectedIndex == 0)
            {
                dtpBatDau.Format = DateTimePickerFormat.Short;
                dtpketthuc.Format = DateTimePickerFormat.Short;

                dtpBatDau.ShowUpDown = false;
                dtpketthuc.ShowUpDown = false;

                // Mặc định: 30 ngày gần nhất
                dtpketthuc.Value = homNay;
                dtpBatDau.Value = homNay.AddDays(-30);
            }

            else if (cboKieuThongKe.SelectedIndex == 1)
            {
                dtpBatDau.Format = DateTimePickerFormat.Custom;
                dtpketthuc.Format = DateTimePickerFormat.Custom;


                dtpBatDau.CustomFormat = "MM/yyyy";
                dtpketthuc.CustomFormat = "MM/yyyy";

                dtpBatDau.ShowUpDown = true;
                dtpketthuc.ShowUpDown = true;

                // Mặc định: 3 tháng gần nhất
                dtpketthuc.Value = homNay;
                dtpBatDau.Value = homNay.AddMonths(-2);
            }

            else if (cboKieuThongKe.SelectedIndex == 2)
            {
                dtpBatDau.Format = DateTimePickerFormat.Custom;
                dtpketthuc.Format = DateTimePickerFormat.Custom;


                dtpBatDau.CustomFormat = "yyyy";
                dtpketthuc.CustomFormat = "yyyy";

                dtpBatDau.ShowUpDown = true;
                dtpketthuc.ShowUpDown = true;

                // Mặc định: 2 năm gần nhất
                dtpketthuc.Value = homNay;
                dtpBatDau.Value = homNay.AddYears(-1);
            }
        }

        // =====================================================
        //  THỐNG KÊ
        // =====================================================

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            ThongKe();
        }

        /// <summary>
        /// Lấy khoảng thời gian [tu, den) theo kiểu thống kê đang chọn.
        /// 'den' là mốc loại trừ (đầu ngày/tháng/năm kế tiếp).
        /// </summary>
        private void LayKhoangThoiGian(out DateTime tu, out DateTime den)
        {
            DateTime b = dtpBatDau.Value;
            DateTime k = dtpketthuc.Value;

            switch (cboKieuThongKe.SelectedIndex)
            {
                case 1: // theo tháng
                    tu = new DateTime(b.Year, b.Month, 1);
                    den = new DateTime(k.Year, k.Month, 1).AddMonths(1);
                    break;
                case 2: // theo năm
                    tu = new DateTime(b.Year, 1, 1);
                    den = new DateTime(k.Year, 1, 1).AddYears(1);
                    break;
                default: // theo ngày
                    tu = b.Date;
                    den = k.Date.AddDays(1);
                    break;
            }
        }

        private DateTime BuocTiep(DateTime d, int kieu)
        {
            switch (kieu)
            {
                case 1: return d.AddMonths(1);
                case 2: return d.AddYears(1);
                default: return d.AddDays(1);
            }
        }

        private string NhanKy(DateTime d, int kieu)
        {
            switch (kieu)
            {
                case 1: return d.ToString("MM/yyyy", vn);
                case 2: return d.ToString("yyyy", vn);
                default: return d.ToString("dd/MM/yyyy", vn);
            }
        }

        private void ThongKe()
        {
            int kieu = cboKieuThongKe.SelectedIndex;
            if (kieu < 0) return;

            DateTime tu, den;
            LayKhoangThoiGian(out tu, out den);

            // Biểu thức gom nhóm theo ngày / tháng / năm
            string bieuThucNhom;
            switch (kieu)
            {
                case 1:
                    bieuThucNhom = "DATEFROMPARTS(YEAR(dh.NgayDat), MONTH(dh.NgayDat), 1)";
                    break;
                case 2:
                    bieuThucNhom = "DATEFROMPARTS(YEAR(dh.NgayDat), 1, 1)";
                    break;
                default:
                    bieuThucNhom = "CAST(dh.NgayDat AS DATE)";
                    break;
            }

            // Lọc theo nhân viên hoàn thành đơn ("" = tất cả nhân viên)
            string maNV = (cboNhanVien.SelectedValue as string) ?? "";
            bool locNhanVien = maNV != "";

            // Chỉ tính các đơn đã hoàn thành
            string sql =
                "SELECT " + bieuThucNhom + " AS Moc, " +
                "       COUNT(DISTINCT dh.MaDH) AS SoDon, " +
                "       SUM(ct.SoLuong) AS SoSanPham, " +
                "       SUM(ct.SoLuong * ct.DonGia) AS DoanhThu " +
                "FROM DonHang dh " +
                "JOIN ChiTietDonHang ct ON ct.MaDH = dh.MaDH " +
                "WHERE dh.TrangThai = N'Hoàn thành' " +
                "  AND dh.NgayDat >= @Tu AND dh.NgayDat < @Den " +
                (locNhanVien ? "  AND dh.TenDangNhap = @TenDangNhap " : "") +
                "GROUP BY " + bieuThucNhom + " " +
                "ORDER BY Moc";

            DataTable raw = new DataTable();

            try
            {
                this.Cursor = Cursors.WaitCursor;
                using (SqlConnection conn = new SqlConnection(chuoiKetNoi))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@Tu", SqlDbType.DateTime).Value = tu;
                    cmd.Parameters.Add("@Den", SqlDbType.DateTime).Value = den;
                    if (locNhanVien)
                        cmd.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 20).Value = maNV;
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(raw);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Không thể kết nối hoặc đọc dữ liệu từ CSDL 'NhaSachTriTue'.\n" +
                    "Hãy chắc chắn đã chạy script data\\NhaSachTriTue.sql trong SQL Server " +
                    "và chuỗi kết nối đúng.\n\nChi tiết: " + ex.Message,
                    "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }

            // Đưa kết quả về bảng đầy đủ các kỳ (kỳ không có đơn = 0)
            Dictionary<DateTime, DataRow> theoMoc = new Dictionary<DateTime, DataRow>();
            foreach (DataRow r in raw.Rows)
            {
                theoMoc[Convert.ToDateTime(r["Moc"]).Date] = r;
            }

            DataTable kq = new DataTable();
            kq.Columns.Add("Kỳ", typeof(string));
            kq.Columns.Add("Số đơn", typeof(int));
            kq.Columns.Add("Sản phẩm bán ra", typeof(int));
            kq.Columns.Add("Doanh thu", typeof(decimal));

            decimal tongTien = 0;
            int tongDon = 0;
            int tongSP = 0;

            for (DateTime d = tu; d < den; d = BuocTiep(d, kieu))
            {
                int soDon = 0;
                int soSP = 0;
                decimal tien = 0;

                DataRow r;
                if (theoMoc.TryGetValue(d.Date, out r))
                {
                    soDon = Convert.ToInt32(r["SoDon"]);
                    soSP = Convert.ToInt32(r["SoSanPham"]);
                    tien = Convert.ToDecimal(r["DoanhThu"]);
                }

                kq.Rows.Add(NhanKy(d, kieu), soDon, soSP, tien);
                tongDon += soDon;
                tongSP += soSP;
                tongTien += tien;
            }

            dtKetQua = kq;
            tongDoanhThu = tongTien;
            tongSoDon = tongDon;
            tongSanPham = tongSP;

            string kieuText = kieu == 0 ? "ngày" : (kieu == 1 ? "tháng" : "năm");
            moTaKy = "Thống kê theo " + kieuText + ": từ " +
                     NhanKy(tu, kieu) + " đến " + NhanKy(den.AddDays(-1), kieu);
            if (locNhanVien)
                moTaKy += " | Nhân viên: " + cboNhanVien.Text;

            HienThiKetQua(kieu);

            if (tongSoDon == 0)
            {
                MessageBox.Show("Không có đơn hàng hoàn thành trong khoảng thời gian đã chọn.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void HienThiKetQua(int kieu)
        {
            // 3 ô tổng hợp
            lblTongDoanhThu.Text = tongDoanhThu.ToString("N0", vn) + " đ";
            lblSoDon.Text = tongSoDon.ToString("N0", vn);
            lblSanPham.Text = tongSanPham.ToString("N0", vn) + " cuốn";

            // Bảng
            dgvDoanhThu.DataSource = dtKetQua;
            if (dgvDoanhThu.Columns.Count == 4)
            {
                DataGridViewCellStyle soNguyen = new DataGridViewCellStyle();
                soNguyen.Alignment = DataGridViewContentAlignment.MiddleRight;
                soNguyen.Format = "N0";
                soNguyen.FormatProvider = vn;

                dgvDoanhThu.Columns["Số đơn"].DefaultCellStyle = soNguyen;
                dgvDoanhThu.Columns["Sản phẩm bán ra"].DefaultCellStyle = soNguyen;
                dgvDoanhThu.Columns["Doanh thu"].DefaultCellStyle = soNguyen;
            }

            // Biểu đồ cột: doanh thu tính theo TRIỆU ĐỒNG
            Charting.Chart ch = chartDoanhThu;
            ch.Series.Clear();
            ch.Titles.Clear();

            Font fChu = new Font("Times New Roman", 10F, FontStyle.Regular);
            Font fDam = new Font("Times New Roman", 11F, FontStyle.Bold);
            Font fTieuDe = new Font("Times New Roman", 14F, FontStyle.Bold);

            Charting.Series s = new Charting.Series("Doanh thu (triệu đồng)");
            s.ChartArea = "ChartArea1";
            s.Legend = "Legend1";
            s.ChartType = Charting.SeriesChartType.Column;
            s.XValueType = Charting.ChartValueType.String;
            s.YValueType = Charting.ChartValueType.Double;
            s.Color = Color.FromArgb(79, 129, 189);
            s.BorderColor = Color.FromArgb(56, 93, 138);
            s.Font = fChu;
            s["PointWidth"] = "0.7";
            s.ToolTip = "#VALX: #VAL{#,##0.##} triệu đồng";

            // Chỉ hiện số trên đầu cột khi số cột ít, tránh chồng chữ
            bool hienNhan = dtKetQua.Rows.Count <= 12;
            s.IsValueShownAsLabel = hienNhan;
            s.LabelFormat = "#,##0.##";

            foreach (DataRow r in dtKetQua.Rows)
            {
                double trieu = Convert.ToDouble(r["Doanh thu"]) / 1000000.0;
                s.Points.AddXY(r["Kỳ"].ToString(), trieu);
            }
            ch.Series.Add(s);

            Charting.ChartArea area = ch.ChartAreas[0];
            area.AxisY.LabelStyle.Format = "#,##0.##";
            area.AxisY.LabelStyle.Font = fChu;
            area.AxisY.Title = "Doanh thu (triệu đồng)";
            area.AxisY.TitleFont = fDam;
            area.AxisY.Minimum = 0;
            area.AxisY.MajorGrid.LineColor = Color.Gainsboro;

            area.AxisX.LabelStyle.Font = fChu;
            area.AxisX.LabelStyle.Angle = -45;      //xoay nghiêng 45 độ
            area.AxisX.Interval = 0;               // tự chọn số nhãn phù hợp với bề rộng biểu đồ
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.Title = kieu == 0 ? "Ngày" : (kieu == 1 ? "Tháng" : "Năm");
            area.AxisX.TitleFont = fDam;

            ch.Legends[0].Font = fChu;
            ch.Legends[0].Docking = Charting.Docking.Bottom;

            ch.Titles.Add(new Charting.Title("BIỂU ĐỒ DOANH THU", Charting.Docking.Top, fTieuDe, Color.Black));
        }

        // =====================================================
        //  IN BÁO CÁO
        // =====================================================

        private void btnInBaoCao_Click(object sender, EventArgs e)
        {
            if (dtKetQua == null || dtKetQua.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu để in. Hãy bấm 'Thống kê' trước.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (PrintDocument pd = new PrintDocument())
            using (PrintPreviewDialog xemTruoc = new PrintPreviewDialog())
            {
                pd.DocumentName = "Báo cáo doanh thu";
                pd.BeginPrint += delegate
                {
                    chiSoDongIn = 0;
                    trangDauTien = true;
                };
                pd.PrintPage += pd_PrintPage;

                xemTruoc.Document = pd;
                xemTruoc.Width = 1000;
                xemTruoc.Height = 700;
                xemTruoc.StartPosition = FormStartPosition.CenterParent;
                xemTruoc.ShowDialog(this.FindForm());
            }
        }

        private void pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle m = e.MarginBounds;
            float y = m.Top;

            using (Font fTieuDe = new Font("Times New Roman", 16F, FontStyle.Bold))
            using (Font fDam = new Font("Times New Roman", 10F, FontStyle.Bold))
            using (Font fThuong = new Font("Times New Roman", 10F, FontStyle.Regular))
            {
                float cao = fThuong.GetHeight(g) + 6;

                if (trangDauTien)
                {
                    string tieuDe = "BÁO CÁO DOANH THU";
                    SizeF kt = g.MeasureString(tieuDe, fTieuDe);
                    g.DrawString(tieuDe, fTieuDe, Brushes.Black, m.Left + (m.Width - kt.Width) / 2, y);
                    y += kt.Height + 6;

                    g.DrawString(moTaKy, fThuong, Brushes.Black, m.Left, y);
                    y += cao;
                    g.DrawString("Tổng doanh thu: " + tongDoanhThu.ToString("N0", vn) + " đ", fDam, Brushes.Black, m.Left, y);
                    y += cao;
                    g.DrawString("Số đơn: " + tongSoDon.ToString("N0", vn) +
                                 "     Sản phẩm bán ra: " + tongSanPham.ToString("N0", vn), fDam, Brushes.Black, m.Left, y);
                    y += cao + 6;

                    // Biểu đồ
                    using (MemoryStream ms = new MemoryStream())
                    {
                        chartDoanhThu.SaveImage(ms, Charting.ChartImageFormat.Png);
                        ms.Position = 0;
                        using (Image anh = Image.FromStream(ms))
                        {
                            float rong = m.Width;
                            float caoAnh = rong * anh.Height / anh.Width;
                            if (caoAnh > 260)
                            {
                                caoAnh = 260;
                                rong = caoAnh * anh.Width / anh.Height;
                            }
                            g.DrawImage(anh, m.Left + (m.Width - rong) / 2, y, rong, caoAnh);
                            y += caoAnh + 10;
                        }
                    }

                    trangDauTien = false;
                }

                // Bảng dữ liệu
                float[] tiLe = { 0.28F, 0.20F, 0.24F, 0.28F };
                string[] tieuDeCot = { "Kỳ", "Số đơn", "Sản phẩm bán ra", "Doanh thu (đ)" };

                StringFormat phai = new StringFormat();
                phai.Alignment = StringAlignment.Far;
                StringFormat trai = new StringFormat();
                trai.Alignment = StringAlignment.Near;

                // Dòng tiêu đề cột (lặp lại ở mỗi trang)
                float x = m.Left;
                for (int i = 0; i < 4; i++)
                {
                    float w = m.Width * tiLe[i];
                    RectangleF o = new RectangleF(x, y, w, cao);
                    g.DrawRectangle(Pens.Black, o.X, o.Y, o.Width, o.Height);
                    g.DrawString(tieuDeCot[i], fDam, Brushes.Black,
                        new RectangleF(o.X + 3, o.Y + 3, o.Width - 6, o.Height),
                        i == 0 ? trai : phai);
                    x += w;
                }
                y += cao;

                while (chiSoDongIn < dtKetQua.Rows.Count)
                {
                    if (y + cao > m.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    DataRow r = dtKetQua.Rows[chiSoDongIn];
                    string[] giaTri =
                    {
                        r["Kỳ"].ToString(),
                        Convert.ToInt32(r["Số đơn"]).ToString("N0", vn),
                        Convert.ToInt32(r["Sản phẩm bán ra"]).ToString("N0", vn),
                        Convert.ToDecimal(r["Doanh thu"]).ToString("N0", vn)
                    };

                    x = m.Left;
                    for (int i = 0; i < 4; i++)
                    {
                        float w = m.Width * tiLe[i];
                        RectangleF o = new RectangleF(x, y, w, cao);
                        g.DrawRectangle(Pens.Gray, o.X, o.Y, o.Width, o.Height);
                        g.DrawString(giaTri[i], fThuong, Brushes.Black,
                            new RectangleF(o.X + 3, o.Y + 3, o.Width - 6, o.Height),
                            i == 0 ? trai : phai);
                        x += w;
                    }
                    y += cao;
                    chiSoDongIn++;
                }

                e.HasMorePages = false;
            }
        }


    }
}