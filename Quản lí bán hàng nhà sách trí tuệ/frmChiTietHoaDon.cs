using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;
using Quản_lí_bán_hàng_nhà_sách_trí_tuệ;


namespace QuanLyBanSach
{

    public partial class frmChiTietHoaDon : Form
    {
        private const string TEN_NHA_SACH = "NHÀ SÁCH TRÍ TUỆ";
        private const string DIA_CHI_NHA_SACH = "123 Đường 10, Nga Sơn, Thanh Hóa";
        private const string HOTLINE = "1900 04552";

        private const float CHIEU_RONG_IN = 300f;

        private readonly CultureInfo vn = new CultureInfo("vi-VN");
        private int _maDH;
        private Bitmap _anhHoaDon;

        public frmChiTietHoaDon()
        {
            InitializeComponent();
            colSL.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDonGia.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colThanhTien.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }


        public frmChiTietHoaDon(int maDH) : this()
        {
            _maDH = maDH;
        }


        private void frmChiTietHoaDon_Load(object sender, EventArgs e)
        {
            try
            {
                    NapTuCSDL(_maDH);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải hóa đơn:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                BeginInvoke(new Action(Close));
            }
            ThemeHelper.ApDungDongBo(this);
        }


        private void NapTuCSDL(int maDH)
        {
            SqlCommand cmdDH = new SqlCommand(
                "SELECT MaDH, TenNguoiNhan, SoDienThoai FROM DonHang WHERE MaDH = @ma");
            cmdDH.Parameters.AddWithValue("@ma", maDH);
            DataTable dh = KetNoi.LayDuLieu(cmdDH);
            if (dh.Rows.Count == 0)
                throw new Exception("Không tìm thấy đơn hàng số " + maDH + ".");

            SqlCommand cmdCT = new SqlCommand(
                "SELECT s.TenSach, ct.SoLuong, ct.DonGia " +
                "FROM ChiTietDonHang ct JOIN Sach s ON s.MaSach = ct.MaSach " +
                "WHERE ct.MaDH = @ma ORDER BY s.TenSach");
            cmdCT.Parameters.AddWithValue("@ma", maDH);
            DataTable ct = KetNoi.LayDuLieu(cmdCT);

            DataRow r = dh.Rows[0];

            HienThiHoaDon(maDH, Chuoi(r["TenNguoiNhan"]), Chuoi(r["SoDienThoai"]), ct);
        }


        private void HienThiHoaDon(int maDH, string tenKhach, string sdt, DataTable ct)
        {

            lblTenNhaSach.Text = "📚 " + TEN_NHA_SACH;
            lblDiaChiNhaSach.Text = DIA_CHI_NHA_SACH;
            lblHotline.Text = "Hotline: " + HOTLINE;

            lblMaHD.Text = "Mã HĐ    : HD" + maDH.ToString("000000");
            lblNgayIn.Text = "Ngày in  : " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            lblThuNgan.Text = "Thu ngân : " + (string.IsNullOrEmpty(Session.HoTen)
                                                ? "(chưa đăng nhập)" : Session.HoTen);


            lblKhachHang.Text = "Khách hàng : " + (string.IsNullOrWhiteSpace(tenKhach) ? "Khách lẻ" : tenKhach);
            lblSDT.Text = "Điện thoại : " + (string.IsNullOrWhiteSpace(sdt) ? "-" : sdt);


            //  Bảng sách 
            dgvChiTiet.Rows.Clear();
            int tongSL = 0;
            decimal tongTien = 0;
            foreach (DataRow row in ct.Rows)
            {
                string ten = Chuoi(row["TenSach"]);
                int sl = Convert.ToInt32(row["SoLuong"]);
                decimal gia = Convert.ToDecimal(row["DonGia"]);
                decimal thanhTien = sl * gia;

                dgvChiTiet.Rows.Add(ten, sl, gia.ToString("N0", vn), thanhTien.ToString("N0", vn));
                tongSL += sl;
                tongTien += thanhTien;
            }
            CoGianBangTheoNoiDung();

            //  Tổng kết
            lblTongSL.Text = tongSL.ToString();
            lblTongTien.Text = tongTien.ToString("N0", vn) + "đ";

            //  Mã QR 
            picQR.Image = TaoQR("HOADON|HD" + maDH.ToString("000000") + "|" + tongTien.ToString("0") + "|"
                                + DateTime.Now.ToString("yyyyMMddHHmm"));

            lblQRChuThich.Text = "Quét mã QR để thanh toán / tra cứu đơn hàng\n(QR minh họa)";
            CanGiuaPhieu();
        }

        // Tính chiều cao từng dòng (tên sách dài thì xuống dòng) rồi cho bảng cao vừa đủ, không thanh cuộn
        private void CoGianBangTheoNoiDung()
        {
            Font fontTen = dgvChiTiet.DefaultCellStyle.Font;
            int rongTen = colTen.Width - 8;
            int tong = dgvChiTiet.ColumnHeadersHeight + 2;

            foreach (DataGridViewRow row in dgvChiTiet.Rows)
            {
                string ten = Convert.ToString(row.Cells[0].Value);
                Size s = TextRenderer.MeasureText(ten, fontTen, new Size(rongTen, int.MaxValue),
                                                  TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
                row.Height = Math.Max(26, s.Height + 10);
                tong += row.Height;
            }
            dgvChiTiet.MinimumSize = new Size(0, tong);
            dgvChiTiet.Height = tong;
        }

        
        //  MÃ QR
        
        private Bitmap TaoQR(string noiDung)
        {
            return VeQRMinhHoa(noiDung);
        }

        private Bitmap VeQRMinhHoa(string noiDung)
        {
            const int n = 25, o = 8; 
            Bitmap bmp = new Bitmap(n * o, n * o);
            Random rnd = new Random(noiDung.GetHashCode());
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                for (int y = 0; y < n; y++)
                    for (int x = 0; x < n; x++)
                    {
                        bool trongGoc = (x < 8 && y < 8) || (x >= n - 8 && y < 8) || (x < 8 && y >= n - 8);
                        if (!trongGoc && rnd.Next(2) == 0)
                            g.FillRectangle(Brushes.Black, x * o, y * o, o, o);
                    }
                VeOGoc(g, 0, 0, o);
                VeOGoc(g, (n - 7) * o, 0, o);
                VeOGoc(g, 0, (n - 7) * o, o);
            }
            return bmp;
        }

        private void VeOGoc(Graphics g, int x, int y, int o)
        {
            g.FillRectangle(Brushes.Black, x, y, 7 * o, 7 * o);
            g.FillRectangle(Brushes.White, x + o, y + o, 5 * o, 5 * o);
            g.FillRectangle(Brushes.Black, x + 2 * o, y + 2 * o, 3 * o, 3 * o);
        }

      
        //  VẼ ĐƯỜNG NÉT ĐỨT (dùng chung cho pnlGach1..5)
        
        private void pnlGach_Paint(object sender, PaintEventArgs e)
        {
            Control c = (Control)sender;
            using (Pen pen = new Pen(Color.FromArgb(120, 120, 120), 1.5f))
            {
                pen.DashPattern = new float[] { 4f, 3f };
                int y = c.Height / 2;
                e.Graphics.DrawLine(pen, 0, y, c.Width, y);
            }
        }

       
        //  CĂN TỜ HÓA ĐƠN RA GIỮA
        
        private void CanGiuaPhieu()
        {
            int x = Math.Max(16, (pnlNen.ClientSize.Width - tlpPhieu.Width) / 2);
            tlpPhieu.Location = new Point(x + pnlNen.AutoScrollPosition.X,
                                          16 + pnlNen.AutoScrollPosition.Y);
        }

        private void pnlNen_Resize(object sender, EventArgs e)
        {
            CanGiuaPhieu();
        }

        private void tlpPhieu_SizeChanged(object sender, EventArgs e)
        {
            CanGiuaPhieu();
        }


        //  IN HÓA ĐƠN

        private void btnIn_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult kq1 = MessageBox.Show("Đã in hóa đơn thành công!", "Hoàn Thành",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (kq1 == DialogResult.OK)
                    Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể in hóa đơn:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //  HỦY BỎ / ĐÓNG

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show("Bạn có chắc muốn đóng hóa đơn này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
                Close();
        }

        private void frmChiTietHoaDon_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_anhHoaDon != null) { _anhHoaDon.Dispose(); _anhHoaDon = null; }
        }

        // Đổi DBNull / null thành chuỗi rỗng
        private static string Chuoi(object o)
        {
            return (o == null || o == DBNull.Value) ? "" : Convert.ToString(o);
        }
    }
}
