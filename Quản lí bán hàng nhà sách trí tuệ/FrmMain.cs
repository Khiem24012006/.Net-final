//using báo_cáo_doanh_thu;
//using QuanLyBanSach;
using báo_cáo_doanh_thu;
using DANH_MỤC_VÀ_SẢN_PHẨM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using DANH_MỤC_VÀ_SẢN_PHẨM;

namespace Quản_lí_bán_hàng_nhà_sách_trí_tuệ
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
            //btnQuanLyThanhToan.Click += btnQuanLyThanhToan_Click;
            btnQuanLySanPham.Click += btnQuanLySanPham_Click;
            btnThongKe.Click += btnThongKe_Click;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            // Ẩn sẵn khung Profile khi mới vào Trang chủ
            pnlProfile.Visible = false;

            // Hiển thị Tên đăng nhập lên cả 2 vị trí
            lblUserTop.Text = Session.TenDangNhap;
            lblTenProfile.Text = $"{Session.TenDangNhap} ({Session.VaiTro})";

            lblUserTop.Text = Session.TenDangNhap;
            lblVaiTro.Text = Session.VaiTro;

            ThemeHelper.ApDungDongBo(this);

            // Gọi hàm phân quyền cho Quản lý / Nhân viên

            PhanQuyen();
        }

        private void PhanQuyen()
        {
            int yHienTai = btnQuanLyTaiKhoan.Top;
            int khoangCach = btnQuanLySanPham.Top - btnQuanLyTaiKhoan.Top;

            bool laQuanLy = (Session.VaiTro != null && Session.VaiTro.Trim() == "Quản lý");

            // 1. Bật / tắt hiển thị từng nút theo vai trò
            btnQuanLyTaiKhoan.Visible = laQuanLy;
            btnQuanLySanPham.Visible = laQuanLy;
            btnQuanLyThanhToan.Visible = !laQuanLy; // Chỉ Nhân viên mới thấy nút Thanh toán
            btnThongKe.Visible = laQuanLy;

            // 2. Tự động dồn các nút đang Visible lên trên cho đều khoảng cách
            Button[] danhSachNut = { btnQuanLyTaiKhoan, btnQuanLySanPham, btnQuanLyThanhToan, btnThongKe };
            foreach (Button btn in danhSachNut)
            {
                if (btn.Visible)
                {
                    btn.Top = yHienTai;
                    yHienTai += khoangCach;
                }
            }
        }

       

        private void picUser_Click(object sender, EventArgs e)
        {
            pnlProfile.Visible = !pnlProfile.Visible;
            pnlProfile.BringToFront();
        }

        private void lblTen01_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.DaDangXuat = true;
            this.Close();
        }

        private void lblVaiTro_Click(object sender, EventArgs e)
        {

        }

        private UserControl currentUC = null;
        private void HienThiUC(UserControl uc)
        {
            if (currentUC != null)
            {
                pnlMain.Controls.Remove(currentUC);
                currentUC.Dispose();
            }

            currentUC = uc;
            uc.Dock = DockStyle.Fill;
            pnlMain.Controls.Add(uc);
            uc.BringToFront();
            
            pnlProfile.BringToFront(); // Đảm bảo khung Profile luôn nổi lên trên khi bấm mở
        }

        private void btnQuanLyTaiKhoan_Click(object sender, EventArgs e)
        {
            HienThiUC(new UC_QLTaiKhoan());
        }

        private void btnQuanLyThanhToan_Click(object sender, EventArgs e)
        {
            HienThiUC(new frmMuaHang());
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            HienThiUC(new frmBaoCaoDoanhThu());
        }
        private void btnQuanLySanPham_Click(object sender, EventArgs e)
        {
            HienThiUC(new UC_QLSanPham());
        }

        private void btnQuanLyThanhToan_Click_1(object sender, EventArgs e)
        {
            HienThiUC(new frmMuaHang());
        }
    }
}
