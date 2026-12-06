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

namespace Quản_lí_bán_hàng_nhà_sách_trí_tuệ
{
    public partial class FrmDangNhap : Form
    {
        public FrmDangNhap()
        {
            InitializeComponent();
            ThemeHelper.ApDungDongBo(this);
        }



        // Đọc chuỗi kết nối từ App.config
        string strKetNoi = ConfigurationManager.ConnectionStrings["KetNoiNhaSach"].ConnectionString;

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tk = txtTaiKhoan.Text.Trim();
            string mk = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(tk) || string.IsNullOrEmpty(mk))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Băm mật khẩu người dùng vừa nhập
            string mkDaBam = SecurityHelper.BamSHA256(mk);

            using (SqlConnection conn = new SqlConnection(strKetNoi))
            {
                string sql = "SELECT HoTen, VaiTro FROM TaiKhoan WHERE TenDangNhap = @tk AND MatKhau = @mk AND TrangThai = 1";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tk", tk);

                // 2. Truyền chuỗi đã băm vào SQL (thay cho biến mk cũ)
                cmd.Parameters.AddWithValue("@mk", mkDaBam);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        Session.TenDangNhap = tk;
                        Session.HoTen = reader["HoTen"].ToString();
                        Session.VaiTro = reader["VaiTro"].ToString();
                        Session.GioDangNhap = DateTime.Now;
                        Session.DaDangXuat = false;

                        this.DialogResult = DialogResult.OK;
                        return;

                        //this.Hide();
                        //FrmMain f = new FrmMain();
                        //f.ShowDialog();

                        //txtMatKhau.Clear();
                        //this.Show();
                    }
                    else
                    {
                        soLanSai++;

                        if (soLanSai >= 3)
                        {
                            // Khóa nút Đăng nhập (đồng thời khóa luôn phím Enter của AcceptButton)
                            btnDangNhap.Enabled = false;
                            giayConLai = 30;

                            lblDemNguoc.Text = $"Bạn đã nhập sai 3 lần! Vui lòng thử lại sau {giayConLai} giây.";
                            lblDemNguoc.Visible = true;

                            timerKhoa.Start(); // Bắt đầu đếm ngược
                        }
                        else
                        {
                            MessageBox.Show($"Sai tên đăng nhập hoặc mật khẩu! Bạn còn {3 - soLanSai} lần thử.",
                                "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }
        private int soLanSai = 0;
        private int giayConLai = 30;
        private void timerKhoa_Tick(object sender, EventArgs e)
        {
            giayConLai--;

            if (giayConLai > 0)
            {
                lblDemNguoc.Text = $"Bạn đã nhập sai 3 lần! Vui lòng thử lại sau {giayConLai} giây.";
            }
            else
            {
                timerKhoa.Stop();            // Dừng đếm ngược
                btnDangNhap.Enabled = true;  // Mở khóa lại nút Đăng nhập
                soLanSai = 0;                // Reset số lần sai
                lblDemNguoc.Visible = false; // Ẩn thông báo
            }
        }
    }
}
