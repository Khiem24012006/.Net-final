using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Quản_lí_bán_hàng_nhà_sách_trí_tuệ
{
    public static class DatabaseHelper
    {
        public static string ChuoiKetNoi
        {
            get { return ConfigurationManager.ConnectionStrings["KetNoiNhaSach"].ConnectionString; }
        }

        public static SqlConnection TaoKetNoi()
        {
            return new SqlConnection(ChuoiKetNoi);
        }

        public static DataTable LayBang(SqlCommand cmd)
        {
            using (SqlConnection conn = TaoKetNoi())
            {
                cmd.Connection = conn;
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable bang = new DataTable();
                adapter.Fill(bang);
                return bang;
            }
        }

        public static DataTable LayBang(string sql)
        {
            return LayBang(new SqlCommand(sql));
        }

        public static int ThucThi(SqlCommand cmd)
        {
            using (SqlConnection conn = TaoKetNoi())
            {
                cmd.Connection = conn;
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object LayGiaTri(SqlCommand cmd)
        {
            using (SqlConnection conn = TaoKetNoi())
            {
                cmd.Connection = conn;
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}