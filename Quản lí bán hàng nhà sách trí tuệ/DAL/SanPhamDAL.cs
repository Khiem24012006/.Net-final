using System.Data;
using System.Data.SqlClient;
using DANH_MỤC_VÀ_SẢN_PHẨM.DTO;

namespace DANH_MỤC_VÀ_SẢN_PHẨM.DAL
{
    public class SanPhamDAL
    {
        public DataTable LayDanhSach()
        {
            using (SqlConnection conn = KETNOIDB.TaoKetNoi())
            {
                string sql = @"SELECT CAST(sp.MaSach AS VARCHAR(20)) AS MaSP,
                                      sp.TenSach AS TenSP,
                                      CAST(sp.MaTL AS VARCHAR(20)) AS MaDM,
                                      dm.TenTL AS TenDM,
                                      sp.GiaBan AS DonGia,
                                      sp.SoLuongTon AS SoLuong,
                                      ISNULL(sp.MoTa, N'') AS MoTa,
                                      ISNULL(sp.HinhAnh, N'') AS HinhAnh
                               FROM Sach sp
                               INNER JOIN TheLoai dm ON sp.MaTL = dm.MaTL
                               WHERE sp.DangBan = 1
                               ORDER BY sp.MaTL, sp.TenSach";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public bool ThemSanPham(SanPhamDTO sp)
        {
           
            using (SqlConnection conn = KETNOIDB.TaoKetNoi())
            {
                conn.Open();
                string sql = @"INSERT INTO Sach (MaSach, MaTL, TenSach, TacGia, GiaBan, SoLuongTon, MoTa, HinhAnh, DangBan)
                               VALUES (@MaSach, @MaTL, @TenSP, N'Đang cập nhật', @DonGia, @SoLuong, @MoTa, @HinhAnh, 1)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaSach", SqlDbType.VarChar, 20).Value = sp.MaSP;   
                    cmd.Parameters.Add("@MaTL", SqlDbType.VarChar, 20).Value = sp.MaDM;
                    cmd.Parameters.Add("@TenSP", SqlDbType.NVarChar, 200).Value = sp.TenSP;
                    cmd.Parameters.Add("@DonGia", SqlDbType.Decimal).Value = sp.DonGia;
                    cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = sp.SoLuong;
                    cmd.Parameters.Add("@MoTa", SqlDbType.NVarChar, 1000).Value = sp.MoTa ?? "";
                    cmd.Parameters.Add("@HinhAnh", SqlDbType.NVarChar, 260).Value = sp.HinhAnh ?? "";
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool SuaSanPham(SanPhamDTO sp)
        {
          

            using (SqlConnection conn = KETNOIDB.TaoKetNoi())
            {
                conn.Open();
                string sql = @"UPDATE Sach
                               SET MaTL = @MaTL, TenSach = @TenSP, GiaBan = @DonGia,
                                   SoLuongTon = @SoLuong, MoTa = @MoTa, HinhAnh = @HinhAnh
                               WHERE MaSach = @MaSach";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaSach", SqlDbType.VarChar, 20).Value = sp.MaSP;
                    cmd.Parameters.Add("@MaTL", SqlDbType.VarChar, 20).Value = sp.MaDM;
                    cmd.Parameters.Add("@TenSP", SqlDbType.NVarChar, 200).Value = sp.TenSP;
                    cmd.Parameters.Add("@DonGia", SqlDbType.Decimal).Value = sp.DonGia;
                    cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = sp.SoLuong;
                    cmd.Parameters.Add("@MoTa", SqlDbType.NVarChar, 1000).Value = sp.MoTa ?? "";
                    cmd.Parameters.Add("@HinhAnh", SqlDbType.NVarChar, 260).Value = sp.HinhAnh ?? "";
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool XoaSanPham(string maSP)
        {
            using (SqlConnection conn = KETNOIDB.TaoKetNoi())
            {
                conn.Open();
                string sql = "DELETE FROM Sach WHERE MaSach = @MaSach";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaSach", SqlDbType.VarChar, 20).Value = maSP;
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}