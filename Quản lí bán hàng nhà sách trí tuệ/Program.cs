//using QuanLyBanSach;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quản_lí_bán_hàng_nhà_sách_trí_tuệ
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                // 1. Hiện Form đăng nhập
                using (FrmDangNhap fLogin = new FrmDangNhap())
                {
                    if (fLogin.ShowDialog() != DialogResult.OK)
                        break; // Bấm Thoát hoặc nút X -> tắt hẳn chương trình
                }

                // 2. Điều hướng theo đúng vai trò (mặc định từ chối nếu vai trò lạ)
                Form formDich = null;
                string vaiTro = (Session.VaiTro ?? "").Trim();

                if (vaiTro == "Quản lý" || vaiTro == "Nhân viên")
                {
                    formDich = new FrmMain();
                }
                else if (vaiTro == "Khách hàng")
                {
                    //formDich = new frmMuaHang();
                }
                else
                {
                    MessageBox.Show($"Vai trò '{vaiTro}' không hợp lệ!", "Lỗi phân quyền",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Session.Clear();
                    continue;
                }

                // 3. Chạy Form tương ứng với vai trò
                using (formDich)
                {
                    Application.Run(formDich);
                }

                // 4. Chỉ mở lại Form đăng nhập nếu người dùng bấm Đăng xuất
                if (!Session.DaDangXuat)
                    break;
            }
        }
    }
}
