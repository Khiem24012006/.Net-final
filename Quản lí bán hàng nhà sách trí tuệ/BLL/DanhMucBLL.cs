using DANH_MỤC_VÀ_SẢN_PHẨM.DAL;
using DANH_MỤC_VÀ_SẢN_PHẨM.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;  
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DANH_MỤC_VÀ_SẢN_PHẨM.BLL
{
    public class DanhMucBLL
    {
        public DataTable LoadFormDM(out string errorMessage)
        {
            errorMessage = null;
            try
            {
                return dmDAL.LoadFormDM();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 53 || ex.Number == 4060)//53 — Không tìm thấy máy chủ ,4060 — Không mở được Database
                    errorMessage = "Không thể kết nối đến máy chủ SQL Server!";
                else
                    errorMessage = "Lỗi cơ sở dữ liệu khi tải danh mục: " + ex.Message;
                return new DataTable();
            }
            catch (Exception ex)
            {
                errorMessage = "Lỗi hệ thống: " + ex.Message;
                return new DataTable();
            }
        }

        DanhMucDAL dmDAL = new DanhMucDAL();
        // Các phương thức xử lý nghiệp vụ liên quan đến danh mục

        public bool ThemDM(DanhMucDTO dm, out string thongbao)
        {
            thongbao=KiemTra(dm);
            if (!string.IsNullOrEmpty(thongbao)) return false;
            try
            {
                if (dmDAL.ThemDanhMuc(dm))
                {
                    thongbao = "Thêm danh mục thành công";
                    return true;
                }
                thongbao = "Thêm danh mục thất bại";
            }
            catch (Exception ex)
            {
                thongbao = BaoLoi(ex, dm.MaDM);
            }
            return false;
        }

        public bool SuaDM(DanhMucDTO dm,out string thongbao)
        {
            thongbao=KiemTra(dm);
            if (!string.IsNullOrEmpty(thongbao)) return false ;
            try
            {
                if (dmDAL.SuaDanhMuc(dm))
                {
                    thongbao = "Sửa danh mục thành công";
                    return true;
                }
                thongbao = "Sửa danh mục thất bại";
            }
            catch(Exception ex)
            {
                thongbao = BaoLoi(ex, dm.MaDM);
            }
            return false;
        }
        
        public bool XoaDanhMuc(string maDM,out string thongbao)
        {
           try
            {
                if(dmDAL.XoaDanhMuc(maDM))
                {
                    thongbao = "Xóa danh mục thành công";
                    return true;
                }
                thongbao = "Xóa danh mục thất bại";
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                thongbao = "Danh mục đang có sản phẩm, không thể xóa.";
            }
            catch (Exception ex) { thongbao = BaoLoi(ex, maDM); }
            return false;
        }
        private string KiemTra(DanhMucDTO dm)
        {
            if (string.IsNullOrWhiteSpace(dm.MaDM) || string.IsNullOrWhiteSpace(dm.TenDM))
                return "Mã danh mục và tên danh mục không được để trống.";
            if (dm.MaDM.Length > 10)
                return "Mã danh mục không được vượt quá 10 ký tự.";
            if (dm.TenDM.Length > 100)
                return "Tên danh mục không được vượt quá 100 ký tự.";
            return null;
        }
        private string BaoLoi(Exception ex, string maDM)
        {
            SqlException sqlEx = ex as SqlException;
            if (sqlEx == null)
                return "Lỗi hệ thống: " + ex.Message;

            if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                return $"Mã danh mục '{maDM}' đã tồn tại, vui lòng nhập mã khác!";
            if (sqlEx.Number == 547)
                return "Danh mục đã chọn không tồn tại.";
            if (sqlEx.Number == 53 || sqlEx.Number == 4060)
                return "Không thể kết nối đến máy chủ SQL Server (Mr-khieem)!";
            return "Lỗi cơ sở dữ liệu: " + ex.Message;
        }
    }
    
}
