using System;
using System.Data;
using System.Data.SqlClient;
using DANH_MỤC_VÀ_SẢN_PHẨM.DAL;
using DANH_MỤC_VÀ_SẢN_PHẨM.DTO;

namespace DANH_MỤC_VÀ_SẢN_PHẨM.BLL
{
    public class SanPhamBLL
    {
        SanPhamDAL spDAL = new SanPhamDAL();

        public DataTable LayDanhSach(out string errorMessage)
        {
            errorMessage = null;
            try
            {
                return spDAL.LayDanhSach();
            }
            catch (Exception ex)
            {
                errorMessage = BaoLoi(ex, null);
                return null;
            }
        }

        public bool ThemSanPham(SanPhamDTO sp, out string thongBao)
        {
            thongBao = KiemTra(sp);
            if (thongBao != null) return false;
            try
            {
                if (spDAL.ThemSanPham(sp))
                {
                    thongBao = "Thêm sản phẩm thành công!";
                    return true;
                }
                thongBao = "Thêm sản phẩm thất bại!";
            }
            catch (Exception ex)
            {
                thongBao = BaoLoi(ex, sp.MaSP);
            }
            return false;
        }

        public bool SuaSanPham(SanPhamDTO sp, out string thongBao)
        {
            thongBao = KiemTra(sp);
            if (thongBao != null) return false;
            try
            {
                if (spDAL.SuaSanPham(sp))
                {
                    thongBao = "Sửa sản phẩm thành công!";
                    return true;
                }
                thongBao = "Sửa sản phẩm thất bại!";
            }
            catch (Exception ex)
            {
                thongBao = BaoLoi(ex, sp.MaSP);
            }
            return false;
        }

        public bool XoaSanPham(string maSP, out string thongBao)
        {
            try
            {
                if (spDAL.XoaSanPham(maSP))
                {
                    thongBao = "Xóa sản phẩm thành công!";
                    return true;
                }
                thongBao = "Xóa sản phẩm thất bại!";
            }
            catch (Exception ex)
            {
                thongBao = BaoLoi(ex, maSP);
            }
            return false;
        }

        // Trả về null nếu dữ liệu hợp lệ, ngược lại trả về nội dung lỗi
        private string KiemTra(SanPhamDTO sp)
        {
            if (string.IsNullOrWhiteSpace(sp.MaSP) || string.IsNullOrWhiteSpace(sp.TenSP))
                return "Mã sách và tên sách không được để trống.";
            if (sp.MaSP.Length > 20)
                return "Mã sách không được vượt quá 20 ký tự.";
            if (sp.TenSP.Length > 200)
                return "Tên sách không được vượt quá 200 ký tự.";
            if (string.IsNullOrEmpty(sp.MaDM))
                return "Vui lòng chọn danh mục.";
            if (sp.DonGia <= 0)
                return "Đơn giá phải lớn hơn 0.";
            if (sp.MoTa.Length > 500)
                return "Mô tả không được vượt quá 500 ký tự.";
            return null;
        }

        private string BaoLoi(Exception ex, string maSP)
        {
            SqlException sqlEx = ex as SqlException;
            if (sqlEx == null)
                return "Lỗi hệ thống: " + ex.Message;

            if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                return $"Mã sách '{maSP}' đã tồn tại, vui lòng nhập mã khác!";
            if (sqlEx.Number == 547)
                return "Danh mục đã chọn không tồn tại.";
            if (sqlEx.Number == 53 || sqlEx.Number == 4060)
                return "Không thể kết nối đến máy chủ SQL Server (Mr-khieem)!";
            return "Lỗi cơ sở dữ liệu: " + ex.Message;
        }
    }
}
