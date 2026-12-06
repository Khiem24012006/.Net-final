using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Quản_lí_bán_hàng_nhà_sách_trí_tuệ
{
    public partial class UC_QLTaiKhoan : UserControl
    {
        public UC_QLTaiKhoan()
        {
            InitializeComponent();

            cboVaiTro.Items.Clear();
            cboVaiTro.Items.AddRange(new object[] { "Quản lý", "Nhân viên" });
            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            txtMatKhau.UseSystemPasswordChar = true;

            // 2. Nối lại toàn bộ sự kiện bị mất kết nối
            this.Load += UC_QLTaiKhoan_Load;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLuu.Click += btnLuu_Click;
            btnTimKiem.Click += btnTimKiem_Click;
            dgvTaiKhoan.CellClick += dgvTaiKhoan_CellClick;
            chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;
            txtMatKhau.TextChanged += (s, e) => txtMatKhau.BackColor = SystemColors.Window;
            txtEmail.TextChanged += (s, e) => txtEmail.BackColor = SystemColors.Window;
            txtMaNV.CharacterCasing = CharacterCasing.Upper;
            txtMaNV.Leave += (s, e) => txtMaNV.Text = txtMaNV.Text.Trim().ToUpper();
            txtMaNV.TextChanged += (s, e) => txtMaNV.BackColor = SystemColors.Window;
            txtHoTen.TextChanged += (s, e) => txtHoTen.BackColor = SystemColors.Window;
            txtTenDangNhap.TextChanged += (s, e) => txtTenDangNhap.BackColor = SystemColors.Window;
            txtHoTen.Leave += (s, e) => txtHoTen.Text = Regex.Replace(txtHoTen.Text.Trim(), @"\s+", " ");
            txtTenDangNhap.Leave += (s, e) => txtTenDangNhap.Text = txtTenDangNhap.Text.Trim();
        }

        
        private bool dangThemMoi = true;

        string strKetNoi = ConfigurationManager.ConnectionStrings["KetNoiNhaSach"].ConnectionString;

        private void UC_QLTaiKhoan_Load(object sender, EventArgs e)
        {
            pnlThongTin.Visible = false; // Ẩn mặc định -> dgvTaiKhoan tự giãn kín 100%
            cboVaiTro.SelectedIndex = 1; // Mặc định chọn "Nhân viên"
            chkTrangThai.Checked = true; // Mặc định đang hoạt động
            LoadDanhSach();
            ThemeHelper.ApDungDongBo(this);
        }

        // 1. Tải danh sách lên DataGridView (có hỗ trợ tìm kiếm)
        private void LoadDanhSach(string tuKhoa = "")
        {
            using (SqlConnection conn = new SqlConnection(strKetNoi))
            {
                string sql = @"SELECT MaNV AS [Mã NV],
                              TenDangNhap AS [Tên đăng nhập],
                              HoTen AS [Họ và tên],
                              Email AS [Email],
                              VaiTro AS [Vai trò],
                              TrangThai AS [Hoạt động]
                       FROM TaiKhoan
                       WHERE MaNV LIKE @kw OR TenDangNhap LIKE @kw OR HoTen LIKE @kw OR Email LIKE @kw";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@kw", "%" + tuKhoa + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvTaiKhoan.DataSource = dt;
            }
        }

        // 2. Ẩn / Hiện mật khẩu khi đang nhập
        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

         //3. Click vào 1 dòng trên bảng->đổ dữ liệu sang khung bên trái
        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && pnlThongTin.Visible && !dangThemMoi)
            {
                DoDuLieuTuDongHienTai();
            }
        }

        // 4. Nút THÊM MỚI
        private void btnThem_Click(object sender, EventArgs e)
        {
            dangThemMoi = true;
            LamMoi();
            btnLuu.Text = "Thêm";
            txtTenDangNhap.Enabled = true;
            pnlThongTin.Visible = true;
        }
        

        // 5. Nút SỬA (giữ nguyên mật khẩu cũ nếu ô Mật khẩu để trống)
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvTaiKhoan.CurrentRow == null || dgvTaiKhoan.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản trong bảng để sửa!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dangThemMoi = false;
            DoDuLieuTuDongHienTai();
            btnLuu.Text = "Lưu";
            txtTenDangNhap.Enabled = false;
            pnlThongTin.Visible = true;
        }
        

        // 6. Nút XÓA
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvTaiKhoan.CurrentRow == null || dgvTaiKhoan.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa trên bảng!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tk = dgvTaiKhoan.CurrentRow.Cells["Tên đăng nhập"].Value?.ToString() ?? "";
            if (string.IsNullOrEmpty(tk)) return;

            if (tk.Equals(Session.TenDangNhap, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Không thể tự xóa tài khoản đang đăng nhập!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa tài khoản '{tk}'?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(strKetNoi))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM TaiKhoan WHERE TenDangNhap = @tk", conn);
                    cmd.Parameters.AddWithValue("@tk", tk);
                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Xóa tài khoản thành công!",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhSach();
                        LamMoi();
                        pnlThongTin.Visible = false;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi xóa tài khoản: " + ex.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // 7. Nút TÌM KIẾM và LÀM MỚI
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDanhSach(txtTimKiem.Text.Trim());
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (dangThemMoi)
            {
                LamMoi(); // Đang thêm mới -> xóa trắng toàn bộ
            }
            else
            {
                DoDuLieuTuDongHienTai(); // Đang sửa -> khôi phục lại dữ liệu gốc của dòng đang chọn
            }
        }

        private void LamMoi()
        {
            txtMaNV.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            chkHienMatKhau.Checked = false; // Đặt lại trạng thái ẩn mật khẩu cho lần mở sau
            txtHoTen.Clear();
            txtEmail.Clear();
            txtTimKiem.Clear();
            cboVaiTro.SelectedIndex = 1;
            chkTrangThai.Checked = true;
            txtTenDangNhap.Enabled = true;
            txtMaNV.Focus();
            txtMatKhau.BackColor = SystemColors.Window;
            txtEmail.BackColor = SystemColors.Window;
            txtMaNV.BackColor = SystemColors.Window;
            txtHoTen.BackColor = SystemColors.Window;
            txtTenDangNhap.BackColor = SystemColors.Window;
        }
        private void btnMoThemMoi_Click(object sender, EventArgs e)
        {
            dangThemMoi = true;
            LamMoi();
            btnLuu.Text = "Thêm";          // Đổi chữ nút thành "Thêm"
            txtTenDangNhap.Enabled = true; // Mở khóa ô Tên đăng nhập
            pnlThongTin.Visible = true;
        }

        private void btnMoSua_Click(object sender, EventArgs e)
        {
            if (dgvTaiKhoan.CurrentRow == null || dgvTaiKhoan.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản trong bảng để sửa!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dangThemMoi = false;
            DoDuLieuTuDongHienTai();        // Đổ dữ liệu dòng đang chọn vào các ô nhập
            btnLuu.Text = "Lưu";            // Đổi chữ nút thành "Lưu"
            txtTenDangNhap.Enabled = false; // Khóa khóa chính
            pnlThongTin.Visible = true;
        }

        private void DoDuLieuTuDongHienTai()
        {
            DataGridViewRow row = dgvTaiKhoan.CurrentRow;
            txtMaNV.Text = row.Cells["Mã NV"].Value?.ToString() ?? "";
            txtTenDangNhap.Text = row.Cells["Tên đăng nhập"].Value?.ToString() ?? "";
            txtHoTen.Text = row.Cells["Họ và tên"].Value?.ToString() ?? "";
            txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
            cboVaiTro.Text = row.Cells["Vai trò"].Value?.ToString() ?? "Nhân viên";
            chkTrangThai.Checked = row.Cells["Hoạt động"].Value != DBNull.Value
                                   && Convert.ToBoolean(row.Cells["Hoạt động"].Value);
            txtMatKhau.Clear();
        }
        private void ThemTaiKhoan()
        {
            string maNV = txtMaNV.Text.Trim();
            string tk = txtTenDangNhap.Text.Trim();
            string mk = txtMatKhau.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            string email = txtEmail.Text.Trim();
            if (!KiemTraTatCaHopLe()) return;

            if (string.IsNullOrEmpty(maNV) || string.IsNullOrEmpty(tk) || string.IsNullOrEmpty(mk) || string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã NV, Tên đăng nhập, Mật khẩu và Họ tên!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(strKetNoi))
            {
                string sql = @"INSERT INTO TaiKhoan (MaNV, TenDangNhap, MatKhau, HoTen, Email, VaiTro, TrangThai)
                       VALUES (@manv, @tk, @mk, @ten, @email, @vaitro, @trangthai)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@manv", maNV);
                cmd.Parameters.AddWithValue("@tk", tk);
                cmd.Parameters.AddWithValue("@mk", SecurityHelper.BamSHA256(mk)); // Băm SHA-256
                cmd.Parameters.AddWithValue("@ten", hoTen);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@vaitro", cboVaiTro.Text);
                cmd.Parameters.AddWithValue("@trangthai", chkTrangThai.Checked);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhSach();
                    LamMoi();
                    pnlThongTin.Visible = false; // Tự động đóng khung khi đã lưu xong vào SQL
                
                }
                catch (SqlException ex) when (ex.Number == 2627)
                {
                    MessageBox.Show("Tên đăng nhập này đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi thêm tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CapNhatTaiKhoan()
        {
            string maNV = txtMaNV.Text.Trim();
            string tk = txtTenDangNhap.Text.Trim();
            string mkMoi = txtMatKhau.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            string email = txtEmail.Text.Trim();
            if (!KiemTraTatCaHopLe()) return;

            if (string.IsNullOrEmpty(tk) || string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa từ bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Chặn tự khóa chính mình
            if (tk.Equals(Session.TenDangNhap, StringComparison.OrdinalIgnoreCase) && !chkTrangThai.Checked)
            {
                MessageBox.Show("Không thể tự khóa tài khoản đang đăng nhập!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(strKetNoi))
            {
                SqlCommand cmd = new SqlCommand { Connection = conn };

                if (string.IsNullOrEmpty(mkMoi))
                {
                    cmd.CommandText = @"UPDATE TaiKhoan
                                SET MaNV = @manv, HoTen = @ten, Email = @email, VaiTro = @vaitro, TrangThai = @trangthai
                                WHERE TenDangNhap = @tk";
                }
                else
                {
                    cmd.CommandText = @"UPDATE TaiKhoan
                                SET MaNV = @manv, MatKhau = @mk, HoTen = @ten, Email = @email, VaiTro = @vaitro, TrangThai = @trangthai
                                WHERE TenDangNhap = @tk";
                    cmd.Parameters.AddWithValue("@mk", SecurityHelper.BamSHA256(mkMoi));
                }

                cmd.Parameters.AddWithValue("@manv", maNV);
                cmd.Parameters.AddWithValue("@tk", tk);
                cmd.Parameters.AddWithValue("@ten", hoTen);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@vaitro", cboVaiTro.Text);
                cmd.Parameters.AddWithValue("@trangthai", chkTrangThai.Checked);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhSach();
                    LamMoi();
                    pnlThongTin.Visible = false; // Đóng khung thông tin -> dgvTaiKhoan tự giãn kín lại
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (dangThemMoi)
            {
                ThemTaiKhoan(); // Gọi đoạn code INSERT đã viết ở bước trước
            }
            else
            {
                CapNhatTaiKhoan(); // Gọi đoạn code UPDATE đã viết ở bước trước
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            LamMoi();
            pnlThongTin.Visible = false;
        }
        private bool KiemTraMatKhau()
        {
            string mk = txtMatKhau.Text;

            // Nếu đang ở chế độ Sửa và không nhập mật khẩu mới -> bỏ qua kiểm tra (giữ mật khẩu cũ)
            if (!dangThemMoi && string.IsNullOrEmpty(mk))
            {
                txtMatKhau.BackColor = SystemColors.Window;
                return true;
            }

            bool duDoDai = mk.Length > 7; // Dài trên 7 ký tự (từ 8 ký tự trở lên)
            bool khongKhoangTrang = !mk.Contains(" ");
            bool coChuHoa = Regex.IsMatch(mk, @"[A-Z]");
            bool coSo = Regex.IsMatch(mk, @"\d");
            bool coKyTuDacBiet = Regex.IsMatch(mk, @"[^a-zA-Z0-9\s]");

            if (!duDoDai || !khongKhoangTrang || !coChuHoa || !coSo || !coKyTuDacBiet)
            {
                // Tô đỏ nhạt ô mật khẩu và đưa con trỏ chuột về đây
                txtMatKhau.BackColor = Color.MistyRose;
                txtMatKhau.Focus();
                txtMatKhau.SelectAll();

                MessageBox.Show(
                    "Mật khẩu chưa đạt yêu cầu! Vui lòng nhập lại theo đúng quy tắc sau:\n\n" +
                    "• Độ dài lớn hơn 7 ký tự (ít nhất 8 ký tự)\n" +
                    "• Có ít nhất 1 chữ cái viết hoa (A - Z)\n" +
                    "• Có ít nhất 1 chữ số (0 - 9)\n" +
                    "• Có ít nhất 1 ký tự đặc biệt (!, @, #, $, %...)\n" +
                    "• Không chứa dấu cách (khoảng trắng)\n\n" +
                    "Ví dụ hợp lệ: Nhanvien@123",
                    "Mật khẩu không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            txtMatKhau.BackColor = SystemColors.Window;
            return true;
        }
        private bool KiemTraEmail()
        {
            // Chuẩn hóa chữ thường và cắt khoảng trắng thừa trước khi kiểm tra
            txtEmail.Text = txtEmail.Text.Trim().ToLower();
            string email = txtEmail.Text;

            // Kiểm tra đúng cấu trúc ten@tenmien.duoi (không khoảng trắng, không 2 dấu chấm liền nhau)
            bool hopLe = !string.IsNullOrEmpty(email)
                         && !email.Contains("..")
                         && Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");

            if (!hopLe)
            {
                txtEmail.BackColor = Color.MistyRose;
                txtEmail.Focus();
                txtEmail.SelectAll();

                MessageBox.Show(
                    "Email chưa đúng định dạng! Vui lòng nhập lại theo quy tắc:\n\n" +
                    "• Không được để trống và không chứa dấu cách\n" +
                    "• Phải có ký tự '@' ngăn cách tên và tên miền\n" +
                    "• Phải có dấu chấm '.' và đuôi tên miền hợp lệ (.com, .vn, .edu.vn...)\n\n" +
                    "Ví dụ hợp lệ: nhanvien@gmail.com",
                    "Email không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            txtEmail.BackColor = SystemColors.Window;
            return true;
        }
        private bool KiemTraMaNV()
        {
            // Chuẩn hóa: cắt khoảng trắng hai đầu và viết hoa toàn bộ
            txtMaNV.Text = txtMaNV.Text.Trim().ToUpper();
            string maNV = txtMaNV.Text;

            // Ràng buộc đủ 5 ký tự theo chuẩn: 2 chữ cái in hoa + 3 chữ số (VD: NV001, QL002)
            bool hopLe = maNV.Length == 5 && Regex.IsMatch(maNV, @"^[A-Z]{2}\d{3}$");

            if (!hopLe)
            {
                txtMaNV.BackColor = Color.MistyRose;
                txtMaNV.Focus();
                txtMaNV.SelectAll();

                MessageBox.Show(
                    "Mã nhân viên chưa đúng định dạng! Vui lòng nhập lại theo quy tắc:\n\n" +
                    "• Phải đủ 5 ký tự (không chứa khoảng trắng)\n" +
                    "• 2 ký tự đầu là chữ cái (VD: NV, QL)\n" +
                    "• 3 ký tự sau là chữ số (VD: 001, 015)\n\n" +
                    "Ví dụ hợp lệ: NV001",
                    "Mã nhân viên không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            txtMaNV.BackColor = SystemColors.Window;
            return true;
        }
        private bool KiemTraHoTen()
        {
            // Chuẩn hóa: xóa khoảng trắng đầu/cuối và gộp nhiều dấu cách liên tiếp thành 1
            txtHoTen.Text = Regex.Replace(txtHoTen.Text.Trim(), @"\s+", " ");
            string hoTen = txtHoTen.Text;

            // Không được để trống và không chứa chữ số
            if (string.IsNullOrWhiteSpace(hoTen) || Regex.IsMatch(hoTen, @"\d"))
            {
                txtHoTen.BackColor = Color.MistyRose;
                txtHoTen.Focus();
                txtHoTen.SelectAll();

                MessageBox.Show(
                    "Họ và tên không hợp lệ! Vui lòng nhập lại:\n\n" +
                    "• Không được để trống hoặc chỉ nhập dấu cách\n" +
                    "• Không được chứa chữ số (0 - 9)\n\n" +
                    "Ví dụ hợp lệ: Nguyễn Văn An",
                    "Họ và tên không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            txtHoTen.BackColor = SystemColors.Window;
            return true;
        }

        private bool KiemTraTenDangNhap()
        {
            txtTenDangNhap.Text = txtTenDangNhap.Text.Trim();
            string tk = txtTenDangNhap.Text;

            // Không được trống, không dấu cách, chỉ gồm chữ không dấu, số, dấu gạch dưới hoặc dấu chấm
            if (string.IsNullOrWhiteSpace(tk) || !Regex.IsMatch(tk, @"^[a-zA-Z0-9._]{3,}$"))
            {
                txtTenDangNhap.BackColor = Color.MistyRose;
                txtTenDangNhap.Focus();
                txtTenDangNhap.SelectAll();

                MessageBox.Show(
                    "Tên đăng nhập chưa đạt yêu cầu! Vui lòng nhập lại:\n\n" +
                    "• Không được để trống và tối thiểu 3 ký tự\n" +
                    "• Viết liền không dấu, không chứa khoảng trắng\n" +
                    "• Chỉ dùng chữ cái (a-z), số (0-9), dấu chấm (.) hoặc gạch dưới (_)\n\n" +
                    "Ví dụ hợp lệ: nhanvien01",
                    "Tên đăng nhập không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            txtTenDangNhap.BackColor = SystemColors.Window;
            return true;
        }
        private bool KiemTraTatCaHopLe()
        {
            if (!KiemTraMaNV()) return false;
            if (!KiemTraHoTen()) return false;
            if (!KiemTraTenDangNhap()) return false;
            if (!KiemTraMatKhau()) return false; // Tự động cho phép trống khi đang Sửa
            if (!KiemTraEmail()) return false;

            if (cboVaiTro.SelectedIndex < 0 || string.IsNullOrWhiteSpace(cboVaiTro.Text))
            {
                MessageBox.Show("Vui lòng chọn Vai trò cho tài khoản!",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboVaiTro.Focus();
                return false;
            }

            return true;
        }
    }
}
