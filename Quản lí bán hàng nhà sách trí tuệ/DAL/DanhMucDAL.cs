using System.Data;
using System.Data.SqlClient;
using DANH_MỤC_VÀ_SẢN_PHẨM.DTO;

namespace DANH_MỤC_VÀ_SẢN_PHẨM.DAL
{
    public class DanhMucDAL
    {
        public DataTable LoadFormDM()
        {
            using (SqlConnection conn = KETNOIDB.TaoKetNoi())
            {
                conn.Open();
                string sql = "SELECT CAST(MaTL AS VARCHAR(20)) AS MaDM, TenTL AS TenDM FROM TheLoai ORDER BY MaTL";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public bool ThemDanhMuc(DanhMucDTO dm)
        {
            using (SqlConnection conn = KETNOIDB.TaoKetNoi())
            {
                conn.Open();
                string sql = "INSERT INTO TheLoai (MaTL, TenTL) VALUES (@MaTL, @TenTL)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaTL", SqlDbType.VarChar, 20).Value = dm.MaDM;
                    cmd.Parameters.Add("@TenTL", SqlDbType.NVarChar, 100).Value = dm.TenDM;
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool SuaDanhMuc(DanhMucDTO dm)
        {
            
            using (SqlConnection conn = KETNOIDB.TaoKetNoi())
            {
                conn.Open();
                string sql = "UPDATE TheLoai SET TenTL = @TenTL WHERE MaTL = @MaTL";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaTL", SqlDbType.VarChar, 10).Value = dm.MaDM.Trim();
                    cmd.Parameters.Add("@TenTL", SqlDbType.NVarChar, 100).Value = dm.TenDM.Trim();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool XoaDanhMuc(string maDM)
        {
           

            using (SqlConnection conn = KETNOIDB.TaoKetNoi())
            {
                conn.Open();
                string sql = "DELETE FROM TheLoai WHERE MaTL = @MaTL";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaTL", SqlDbType.VarChar, 10).Value = maDM.Trim();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}