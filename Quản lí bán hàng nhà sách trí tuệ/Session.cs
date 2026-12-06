using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quản_lí_bán_hàng_nhà_sách_trí_tuệ
{
    internal class Session
    {
        public static string TenDangNhap { get; set; }
        public static string HoTen { get; set; }
        public static string VaiTro { get; set; }
        public static DateTime GioDangNhap { get; set; }

        public static bool DaDangXuat { get; set; } = false;

        public static void Clear()
        {
            TenDangNhap = null;
            HoTen = null;
            VaiTro = null;
            GioDangNhap = DateTime.MinValue;
        }
    }

}
