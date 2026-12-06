using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using QuanLyBanSach;

namespace Quản_lí_bán_hàng_nhà_sách_trí_tuệ
{

    public partial class frmMuaHang : UserControl
    {
        private readonly CultureInfo vn = new CultureInfo("vi-VN");

        private DataTable dtSach;
        private DataView dvSach;
        private DataTable dtGio;
        private bool _dangNap;

        public frmMuaHang()
        {
            InitializeComponent();
            KhoiTaoGioHang();

            TaoCotSach();

            // Nhập SĐT xong, bấm sang ô tên -> tự hiện tên khách thân thiết
            this.txtSDT.Leave += new EventHandler(this.txtSDT_Leave);
        }


        //  KHỞI TẠO

        private void KhoiTaoGioHang()
        {
            dtGio = new DataTable("GioHang");
            dtGio.Columns.Add("MaSach", typeof(string));
            dtGio.Columns.Add("TenSach", typeof(string));
            dtGio.Columns.Add("DonGia", typeof(decimal));
            dtGio.Columns.Add("SoLuong", typeof(int));
            dtGio.Columns.Add("ThanhTien", typeof(decimal), "DonGia * SoLuong");

            dgvGioHang.AutoGenerateColumns = false;
            dgvGioHang.Columns.Clear();
            ThemCotGio("MaSach", "Mã sách", "MaSach", 70, false);
            ThemCotGio("TenSach", "Tên sách", "TenSach", 200, false);
            ThemCotGio("DonGia", "Đơn giá", "DonGia", 100, true);
            ThemCotGio("SoLuong", "Số lượng", "SoLuong", 80, false);
            ThemCotGio("ThanhTien", "Thành tiền", "ThanhTien", 110, true);
            dgvGioHang.DataSource = dtGio;
        }

        // Cột giỏ hàng: căn giữa cả tiêu đề lẫn dữ liệu (Name giữ nguyên để ChonDongGio vẫn dùng được)
        private void ThemCotGio(string ten, string tieuDe, string truongDL, int fillWeight, bool laTien)
        {
            DataGridViewTextBoxColumn c = new DataGridViewTextBoxColumn();
            c.Name = ten;
            c.HeaderText = tieuDe;
            c.DataPropertyName = truongDL;
            c.FillWeight = fillWeight;
            c.SortMode = DataGridViewColumnSortMode.NotSortable;
            c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            c.DefaultCellStyle.Padding = new Padding(0);
            c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            c.HeaderCell.Style.Padding = new Padding(0);
            if (laTien)
            {
                c.DefaultCellStyle.Format = "N0";
                c.DefaultCellStyle.FormatProvider = vn;
            }
            dgvGioHang.Columns.Add(c);
        }

        private void TaoCotSach()
        {
            dgvSach.AutoGenerateColumns = false;
            dgvSach.Columns.Clear();

            colMaSach = ThemCot("colMaSach", "Mã sách", "MaSach", 60);
            colTenSach = ThemCot("colTenSach", "Tên sách", "TenSach", 220);
            colTheLoai = ThemCot("colTheLoai", "Thể loại", "TenTL", 110);
            colTacGia = ThemCot("colTacGia", "Tác giả", "TacGia", 140);
            colGiaBan = ThemCot("colGiaBan", "Giá bán", "GiaBan", 90);
            colTonKho = ThemCot("colTonKho", "Tồn kho", "SoLuongTon", 80);

            colGiaBan.DefaultCellStyle.Format = "N0";
            colGiaBan.DefaultCellStyle.FormatProvider = vn;
            colGiaBan.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colMaSach.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTonKho.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            colMaSach.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colGiaBan.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTonKho.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            colGiaBan.DefaultCellStyle.Padding = new Padding(0, 0, 12, 0);
            colGiaBan.HeaderCell.Style.Padding = new Padding(0, 0, 12, 0);
        }

        private DataGridViewTextBoxColumn ThemCot(string ten, string tieuDe, string truongDL, int fillWeight)
        {
            DataGridViewTextBoxColumn c = new DataGridViewTextBoxColumn();
            c.Name = ten;
            c.HeaderText = tieuDe;
            c.DataPropertyName = truongDL;
            c.FillWeight = fillWeight;
            c.SortMode = DataGridViewColumnSortMode.NotSortable;
            dgvSach.Columns.Add(c);
            return c;
        }

        private void txtSDT_Leave(object sender, EventArgs e)
        {
            string sdt = txtSDT.Text.Trim();
            if (sdt == "") return;

            try
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT TOP 1 HoTen FROM KhachHangThanThiet WHERE SoDienThoai = @sdt");
                cmd.Parameters.AddWithValue("@sdt", sdt);
                DataTable dt = KetNoi.LayDuLieu(cmd);

                if (dt.Rows.Count > 0)
                    txtTen.Text = Convert.ToString(dt.Rows[0]["HoTen"]);
            }
            catch
            {

            }
        }

        private void frmMuaHang_Load(object sender, EventArgs e)
        {
            lblTaiKhoan.Text = "👤  " + (string.IsNullOrEmpty(Session.HoTen)
                                         ? "Chưa đăng nhập" : Session.HoTen);
            try
            {
                NapTheLoai();
                NapSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không kết nối được cơ sở dữ liệu:\n" + ex.Message +
                                "\n\nKiểm tra lại KetNoi.chuoiKetNoi (tên server, tên database) và đã chạy file SQL chưa.",
                                "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            ThemeHelper.ApDungDongBo(this);
            CapNhatTong();
        }

        //  NẠP DỮ LIỆU 

        private void NapTheLoai()
        {
            // MaTL giờ là VARCHAR -> cột MaTL của DataTable là string
            DataTable dtTL = KetNoi.LayDuLieu("SELECT MaTL, TenTL FROM TheLoai ORDER BY TenTL");
            DataRow tatCa = dtTL.NewRow();
            tatCa["MaTL"] = "0";            // giá trị đặc biệt = "Tất cả" (đừng đặt mã thể loại thật là "0")
            tatCa["TenTL"] = "Tất cả";
            dtTL.Rows.InsertAt(tatCa, 0);

            _dangNap = true;
            cmbTheLoai.DataSource = dtTL;
            cmbTheLoai.DisplayMember = "TenTL";
            cmbTheLoai.ValueMember = "MaTL";
            cmbTheLoai.SelectedIndex = 0;
            _dangNap = false;
        }

        private void NapSach()
        {
            dtSach = KetNoi.LayDuLieu(
                "SELECT s.MaSach, s.TenSach, s.MaTL, t.TenTL, s.TacGia, s.NhaXuatBan, s.NamXuatBan, " +
                "       s.MoTa, s.GiaBan, s.SoLuongTon " +
                "FROM Sach s JOIN TheLoai t ON t.MaTL = s.MaTL " +
                "WHERE s.DangBan = 1 ORDER BY s.TenSach");
            dvSach = new DataView(dtSach);
            dgvSach.DataSource = dvSach;
            LocSach();
        }


        //  LỌC THEO THỂ LOẠI + TÌM KIẾM

        private void LocSach()
        {
            if (dvSach == null) return;

            List<string> dieuKien = new List<string>();

            string maTL = Convert.ToString(cmbTheLoai.SelectedValue);
            if (!string.IsNullOrEmpty(maTL) && maTL != "0")
            {
                // MaTL là chuỗi -> bọc trong cặp dấu nháy đơn '...'
                dieuKien.Add("MaTL = '" + maTL.Trim().Replace("'", "''") + "'");
            }

            string tuKhoa = txtTimKiem.Text.Trim();
            if (tuKhoa != "")
            {
                tuKhoa = tuKhoa.Replace("'", "''").Replace("[", "[[]")
                               .Replace("%", "[%]").Replace("*", "[*]");
                dieuKien.Add("(TenSach LIKE '%" + tuKhoa + "%' OR TacGia LIKE '%" + tuKhoa + "%')");
            }

            dvSach.RowFilter = string.Join(" AND ", dieuKien.ToArray());
        }

        private void cmbTheLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_dangNap) LocSach();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            LocSach();
        }

        // Sách hết hàng: 
        private void dgvSach_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataRowView drv = dgvSach.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (drv == null) return;

            if (Convert.ToInt32(drv["SoLuongTon"]) <= 0)
            {
                e.CellStyle.ForeColor = Color.Gray;
                e.CellStyle.SelectionForeColor = Color.Gray;
                if (dgvSach.Columns[e.ColumnIndex] == colTonKho)
                {
                    e.Value = "Hết hàng";
                    e.FormattingApplied = true;
                }
            }
        }


        //  BẤM VÀO SÁCH: MỞ CHI TIẾT + THÊM VÀO GIỎ


        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataRowView drv = dgvSach.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (drv == null) return;

            string ma = Convert.ToString(drv["MaSach"]).Trim();
            int ton = Convert.ToInt32(drv["SoLuongTon"]);
            int daCo = SoLuongTrongGio(ma);

            if (ton <= 0)
            {
                MessageBox.Show("Sách đã hết hàng – không thể thêm vào giỏ.", "Hết hàng",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (daCo + 1 > ton)
            {
                MessageBox.Show("Chỉ còn " + ton + " cuốn, trong giỏ đã có " + daCo + " – không thể thêm.",
                                "Không đủ hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                ThemVaoGio(ma, Convert.ToString(drv["TenSach"]), Convert.ToDecimal(drv["GiaBan"]));
            }
        }


        //  GIỎ HÀNG

        // maSach: string (VARCHAR)
        private int SoLuongTrongGio(string maSach)
        {
            DataRow[] r = dtGio.Select("MaSach = '" + maSach.Replace("'", "''") + "'");
            return r.Length == 0 ? 0 : Convert.ToInt32(r[0]["SoLuong"]);
        }

        private int TonKhoCua(string maSach)
        {
            DataRow[] r = dtSach.Select("MaSach = '" + maSach.Replace("'", "''") + "'");
            return r.Length == 0 ? 0 : Convert.ToInt32(r[0]["SoLuongTon"]);
        }

        private void ThemVaoGio(string maSach, string tenSach, decimal gia)
        {
            DataRow[] r = dtGio.Select("MaSach = '" + maSach.Replace("'", "''") + "'");
            if (r.Length > 0)
                r[0]["SoLuong"] = Convert.ToInt32(r[0]["SoLuong"]) + 1;
            else
                dtGio.Rows.Add(maSach, tenSach, gia, 1);

            CapNhatTong();
            ChonDongGio(maSach);
        }

        private void ChonDongGio(string maSach)
        {
            foreach (DataGridViewRow row in dgvGioHang.Rows)
            {
                if (Convert.ToString(row.Cells["MaSach"].Value) == maSach)
                {
                    dgvGioHang.CurrentCell = row.Cells["TenSach"];
                    row.Selected = true;
                    return;
                }
            }
        }

        private decimal TinhTongTien()
        {
            decimal tong = 0;
            foreach (DataRow r in dtGio.Rows)
                tong += Convert.ToDecimal(r["ThanhTien"]);
            return tong;
        }

        private void CapNhatTong()
        {
            lblTongTien.Text = TinhTongTien().ToString("N0", vn) + " đ";
        }


        private DataRow DongGioDangChon()
        {
            if (dgvGioHang.CurrentRow == null) return null;
            DataRowView drv = dgvGioHang.CurrentRow.DataBoundItem as DataRowView;
            return drv == null ? null : drv.Row;
        }

        private void btnTang_Click(object sender, EventArgs e)
        {
            DataRow r = DongGioDangChon();
            if (r == null) { MessageBox.Show("Hãy chọn một dòng trong giỏ hàng.", "Thông báo"); return; }

            string ma = Convert.ToString(r["MaSach"]);
            int sl = Convert.ToInt32(r["SoLuong"]);
            if (sl + 1 > TonKhoCua(ma))
            {
                MessageBox.Show("Trong kho chỉ còn " + TonKhoCua(ma) + " cuốn.", "Không đủ hàng",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            r["SoLuong"] = sl + 1;
            CapNhatTong();
        }

        private void btnGiam_Click(object sender, EventArgs e)
        {
            DataRow r = DongGioDangChon();
            if (r == null) { MessageBox.Show("Hãy chọn một dòng trong giỏ hàng.", "Thông báo"); return; }

            int sl = Convert.ToInt32(r["SoLuong"]);
            if (sl <= 1) return;
            r["SoLuong"] = sl - 1;
            CapNhatTong();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DataRow r = DongGioDangChon();
            if (r == null) { MessageBox.Show("Hãy chọn sách cần xóa trong giỏ hàng.", "Thông báo"); return; }

            if (MessageBox.Show("Xóa \"" + r["TenSach"] + "\" khỏi giỏ hàng?", "Xác nhận",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            dtGio.Rows.Remove(r);
            CapNhatTong();
        }


        // Ô số điện thoại chỉ cho nhập chữ số
        private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }


        //  IN HÓA ĐƠN

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            if (dtGio.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống. Hãy chọn sách trước khi thanh toán.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string tenNhan = string.IsNullOrWhiteSpace(txtTen.Text) ? Session.HoTen : txtTen.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenNhan)) { Bao("Vui lòng nhập Tên người mua!", txtTen); return; }
            if (!Regex.IsMatch(sdt, @"^0\d{9,10}$"))
            {
                Bao("Số điện thoại phải bắt đầu bằng số 0 và có 10–11 chữ số.", txtSDT);
                return;
            }

            int maDH;
            try
            {
                maDH = LuuDonHang(tenNhan, sdt, diaChi, TinhTongTien());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không lưu được đơn hàng:\n" + ex.Message, "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (frmChiTietHoaDon fHD = new frmChiTietHoaDon(maDH))
            {
                fHD.ShowDialog(this);
            }

            dtGio.Clear();
            CapNhatTong();
            txtTen.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtGhiChu.Clear();
            NapSach();
        }

        private void Bao(string noiDung, Control oCanNhap)
        {
            MessageBox.Show(noiDung, "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            oCanNhap.Focus();
        }


        private int LuuDonHang(string ten, string sdt, string diaChi, decimal tong)
        {
            using (SqlConnection conn = new SqlConnection(KetNoi.chuoiKetNoi))
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        SqlCommand cmdDH = new SqlCommand(
                            "INSERT INTO DonHang (TenNguoiNhan, SoDienThoai, DiaChiGiao, TongTien, TrangThai, TenDangNhap) " +
                            "VALUES (@ten, @sdt, @dc, @tong, @tt, @tk); " +
                            "SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tran);
                        cmdDH.Parameters.AddWithValue("@ten", ten);
                        cmdDH.Parameters.AddWithValue("@sdt", sdt);
                        cmdDH.Parameters.AddWithValue("@dc", string.IsNullOrEmpty(diaChi) ? (object)DBNull.Value : diaChi);
                        cmdDH.Parameters.AddWithValue("@tong", tong);
                        cmdDH.Parameters.AddWithValue("@tt", "Hoàn thành");
                        cmdDH.Parameters.AddWithValue("@tk", string.IsNullOrEmpty(Session.TenDangNhap)
                            ? (object)DBNull.Value : Session.TenDangNhap);
                        int maDH = (int)cmdDH.ExecuteScalar();   // MaDH vẫn là INT IDENTITY

                        // Lưu khách hàng thân thiết (chưa có SĐT này thì thêm mới, có rồi thì giữ nguyên)
                        SqlCommand cmdKH = new SqlCommand(
                                                "IF NOT EXISTS (SELECT 1 FROM KhachHangThanThiet WHERE SoDienThoai = @sdt) " +
                                                "INSERT INTO KhachHangThanThiet (SoDienThoai, HoTen) VALUES (@sdt, @ten)",
                                                conn, tran);
                        cmdKH.Parameters.AddWithValue("@sdt", sdt);
                        cmdKH.Parameters.AddWithValue("@ten", ten);
                        cmdKH.ExecuteNonQuery();

                        foreach (DataRow r in dtGio.Rows)
                        {
                            string maSach = Convert.ToString(r["MaSach"]).Trim();   // string, không còn ToInt32
                            int sl = Convert.ToInt32(r["SoLuong"]);

                            SqlCommand cmdCT = new SqlCommand(
                                "INSERT INTO ChiTietDonHang (MaDH, MaSach, SoLuong, DonGia) VALUES (@dh, @sach, @sl, @gia)",
                                conn, tran);
                            cmdCT.Parameters.AddWithValue("@dh", maDH);
                            // Khai báo rõ kiểu VarChar để khớp cột VARCHAR (tránh chuyển ngầm sang NVARCHAR)
                            cmdCT.Parameters.Add("@sach", SqlDbType.VarChar).Value = maSach;
                            cmdCT.Parameters.AddWithValue("@sl", sl);
                            cmdCT.Parameters.AddWithValue("@gia", Convert.ToDecimal(r["DonGia"]));
                            cmdCT.ExecuteNonQuery();


                            SqlCommand cmdTon = new SqlCommand(
                                "UPDATE Sach SET SoLuongTon = SoLuongTon - @sl WHERE MaSach = @sach AND SoLuongTon >= @sl",
                                conn, tran);
                            cmdTon.Parameters.AddWithValue("@sl", sl);
                            cmdTon.Parameters.Add("@sach", SqlDbType.VarChar).Value = maSach;
                            if (cmdTon.ExecuteNonQuery() == 0)
                                throw new Exception("Sách \"" + r["TenSach"] + "\" không đủ số lượng trong kho.");
                        }

                        tran.Commit();
                        return maDH;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
