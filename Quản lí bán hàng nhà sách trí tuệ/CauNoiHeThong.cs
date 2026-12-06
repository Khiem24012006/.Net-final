using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Quản_lí_bán_hàng_nhà_sách_trí_tuệ;

namespace QuanLyBanSach
{
    public static class KetNoi
    {
        public static string chuoiKetNoi = ConfigurationManager.ConnectionStrings["KetNoiNhaSach"].ConnectionString;

        public static DataTable LayDuLieu(string sql)
        {
            return LayDuLieu(new SqlCommand(sql));
        }

        public static DataTable LayDuLieu(SqlCommand cmd)
        {
            using (SqlConnection conn = new SqlConnection(chuoiKetNoi))
            {
                cmd.Connection = conn;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }

    public static class PhienDangNhap
    {
        public static string TenDangNhap => Session.TenDangNhap;
        public static string HoTen => Session.HoTen;
    }
}