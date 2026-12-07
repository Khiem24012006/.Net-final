using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using DANH_MỤC_VÀ_SẢN_PHẨM.DTO ;
using DANH_MỤC_VÀ_SẢN_PHẨM.BLL;
using System.IO;
using System.Text.RegularExpressions;
using Quản_lí_bán_hàng_nhà_sách_trí_tuệ;

namespace DANH_MỤC_VÀ_SẢN_PHẨM
{
    public partial class UC_QLSanPham : UserControl
    {

        public UC_QLSanPham()
        {
            InitializeComponent();
        }
        
        DanhMucBLL dmBLL = new DanhMucBLL();
        DanhMucDTO dmDTO=new DanhMucDTO();
        SanPhamBLL spBLL = new SanPhamBLL();
        DataTable bangSanPham;
        DataTable bangDanhMuc;
        string maSPDangChon = "";               // "" = chưa chọn dòng nào
        string cheDo = "";                      // "them" / "sua" / "" (đang xem)
        string tenFileAnh = "";                 // tên file ảnh của sản phẩm đang nhập
        string thuMucAnh = Path.Combine(Application.StartupPath, "HinhAnh"); // thư mục chứa ảnh. Lấy đường dẫn thư mục hiện tại nơi file .exe của phần mềm đang chạy (thường là ...\bin\Debug\).
        private void Form1_Load(object sender, EventArgs e)
        {
            TaiDanhSachDanhMuc();
            Directory.CreateDirectory(thuMucAnh); // tạo thư mục ảnh nếu chưa có
            ThemeHelper.ApDungDongBo(this);
            TaiTabSanPham();
        }
        private void TaiDanhSachDanhMuc()
        {
            DataTable dt = dmBLL.LoadFormDM(out string err);
            if (!string.IsNullOrEmpty(err) || dt == null)
            {
                MessageBox.Show("Lỗi tải danh mục:\n" + err, "Lỗi tải dữ liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dgvDanhMuc.DataSource = dt;
            bangDanhMuc = dt;// giữ dữ liệu trong bộ nhớ để lọc bằng dataRow cho TaoDMTuBang

            dgvDanhMuc.Columns["MaDM"].HeaderText = "Mã thể loại";
             dgvDanhMuc.Columns["TenDM"].HeaderText = "Tên thể loại";

            DataTable dtSP = spBLL.LayDanhSach(out string errSP);
            lblTongDanhMuc.Text = dgvDanhMuc.Rows.Count.ToString();
            lblTongSach.Text = (dtSP != null) ? dtSP.Rows.Count.ToString() : "0";

            txtMaDM.Text = TaoMaDMTuBang();
            txtMaDM.Enabled = false;
        }

        private string TaoMaDMTuBang()
        {
            int max = 0;
            foreach (DataRow row in bangDanhMuc.Rows)
            {
                    string ma = row["MaDM"].ToString(); 
                    if (ma.StartsWith("TL") && int.TryParse(ma.Substring(2), out int so))
                    {
                        if (so > max) max = so;
                    }
            }
            return "TL" + (max + 1).ToString("D2");
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            dmDTO.MaDM = TaoMaDMTuBang();
            dmDTO.TenDM = txtTenDM.Text.Trim();

            string thongbao;
            if (dmBLL.ThemDM(dmDTO, out thongbao))
            {
                MessageBox.Show(thongbao);
                TaiDanhSachDanhMuc();
                TaiTabSanPham();
                btnLamMoi_Click(null, null);
            }
            else
            {
                MessageBox.Show(thongbao);
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            dmDTO.MaDM = txtMaDM.Text.Trim();
            dmDTO.TenDM = txtTenDM.Text.Trim();
            string thongbao;

            if (dmBLL.SuaDM(dmDTO, out thongbao))
            {
                MessageBox.Show(thongbao);
                TaiDanhSachDanhMuc();
                TaiTabSanPham();
                btnLamMoi_Click(null, null);
            }
            else
            {
                MessageBox.Show(thongbao);
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            int tong = dgvDanhMuc.SelectedRows.Count;
            if (tong == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một thể loại để xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa {tong} thể loại đã chọn không?",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int ok = 0;
            var loi = new List<string>();

            foreach (DataGridViewRow row in dgvDanhMuc.SelectedRows)
            {
                if (row.IsNewRow) continue;

                string maDM = row.Cells["MaDM"].Value?.ToString();
                if (string.IsNullOrEmpty(maDM)) continue;

                if (dmBLL.XoaDanhMuc(maDM, out string tb)) ok++;
                else loi.Add(maDM + ": " + tb);
            }

            string msg = $"Đã xóa {ok}/{tong} thể loại.";
            if (loi.Count > 0)
                msg += "\n\nKhông xóa được:\n" + string.Join("\n", loi);
            MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK,
                loi.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

            TaiDanhSachDanhMuc();
            TaiTabSanPham();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaDM.Clear();
            txtTenDM.Clear();
            
            txtMaDM.Enabled = true;
            TaiDanhSachDanhMuc();

        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

           
            // tránh lỗi khi gõ các ký tự đặc biệt: ' [ ] * %
            string tuKhoa = Regex.Replace(txtTimKiemTL.Text.Trim(), @"[\[\]*%]", "[$0]").Replace("'", "''");
            bangDanhMuc.DefaultView.RowFilter = "TenDM LIKE '%" + tuKhoa + "%' OR MaDM LIKE '%" + tuKhoa + "%'";
        }

        private void dgvDanhMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvDanhMuc.Rows[e.RowIndex];
            if (row.IsNewRow) return; // Bỏ qua dòng trống cuối bảng

            txtMaDM.Text = row.Cells["MaDM"].Value?.ToString() ?? "";
            txtTenDM.Text = row.Cells["TenDM"].Value?.ToString() ?? "";
            txtMaDM.Enabled = false;
        }
          
        

        // ===================== TAB SẢN PHẨM =====================

        // Nạp lại danh mục cho ComboBox, danh sách sách và 3 ô thống kê
        private void TaiTabSanPham()
        {
            DataTable dtDM = dmBLL.LoadFormDM(out string errDM);
            DataTable dtSP = spBLL.LayDanhSach(out string errSP);
            if (errDM != null || errSP != null)
            {
                MessageBox.Show(errDM ?? errSP, "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            cboDanhMuc.DisplayMember = "TenDM";
            cboDanhMuc.ValueMember = "MaDM";
            cboDanhMuc.DataSource = dtDM;
            

            bangSanPham = dtSP;
            dgvSach.DataSource = bangSanPham;

            // Đặt tiêu đề cột và ẩn các cột không cần hiển thị
            dgvSach.Columns["MaSP"].HeaderText = "Mã sách";
            dgvSach.Columns["TenSP"].HeaderText = "Tên sách";
            dgvSach.Columns["TenDM"].HeaderText = "Thể loại";
            dgvSach.Columns["DonGia"].HeaderText = "Đơn giá";
            dgvSach.Columns["SoLuong"].HeaderText = "Số lượng";
            dgvSach.Columns["MaDM"].Visible = false;
            dgvSach.Columns["MoTa"].Visible = false;
            dgvSach.Columns["HinhAnh"].Visible = false;
            dgvSach.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dgvSach.Columns["TenSP"].FillWeight = 180;

            lblTongSP.Text = bangSanPham.Rows.Count.ToString();
            decimal tongTien = 0;
            foreach (DataRow dong in bangSanPham.Rows)
                tongTien += Convert.ToDecimal(dong["DonGia"]) * Convert.ToInt32(dong["SoLuong"]);
            lblTongTien.Text = tongTien.ToString("N0") + " đ";
            lblTongDM.Text = dtDM.Rows.Count.ToString();
        }
       
        private void LamMoiSanPham()
        {
            maSPDangChon = "";
            cheDo = "";
            txtMaSP.Clear();
            txtMaSP.Enabled = true;
            txtTenSP.Clear();
            cboDanhMuc.SelectedIndex = -1;
            numGiaBan.Value = 0;
            numSoLuong.Value = 0;
            txtMoTa.Clear();
            tenFileAnh = "";
            HienThiAnh("");
        }

        

    
        private void txtTimKiemSp_TextChanged(object sender, EventArgs e)
        {
            
            if (bangSanPham == null) return;

            // tránh lỗi khi gõ các ký tự đặc biệt: ' [ ] * %
            string tuKhoa = Regex.Replace(txtTimKiemSp.Text.Trim(), @"[\[\]*%]", "[$0]").Replace("'", "''");
            bangSanPham.DefaultView.RowFilter = "TenSP LIKE '%" + tuKhoa + "%' OR MaSP LIKE '%" + tuKhoa + "%'";
        }

   

        // Bấm vào một dòng -> đổ dữ liệu lên phần nhập liệu
        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow dong = dgvSach.Rows[e.RowIndex];
            cheDo = "";
            maSPDangChon = dong.Cells["MaSP"].Value.ToString();
            txtMaSP.Text = maSPDangChon;
            txtMaSP.Enabled = false;
            txtTenSP.Text = dong.Cells["TenSP"].Value.ToString();
            cboDanhMuc.SelectedValue = dong.Cells["MaDM"].Value;
            numGiaBan.Value = Convert.ToDecimal(dong.Cells["DonGia"].Value);
            numSoLuong.Value = Convert.ToInt32(dong.Cells["SoLuong"].Value);
            txtMoTa.Text = dong.Cells["MoTa"].Value.ToString();
            tenFileAnh = dong.Cells["HinhAnh"].Value.ToString();
            HienThiAnh(tenFileAnh);
        }
        // Hiện ảnh sản phẩm từ thư mục HinhAnh lên PictureBox
        private void HienThiAnh(string tenFile)
        {
            ptbAnhBia.ImageLocation = null;
            ptbAnhBia.Image = null;
            if (tenFile == "") return;

            string duongDan = Path.Combine(thuMucAnh, tenFile);
            if (File.Exists(duongDan))
            {
                ptbAnhBia.ImageLocation = duongDan;
            }
        }

        // Chọn ảnh bằng OpenFileDialog rồi chép vào thư mục HinhAnh
        private void btnThemAnh_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return;

            try
            {
                // Đặt tên mới theo thời gian để không trùng tên file cũ, giữ nguyên đuôi (.jpg/.png)
                string tenMoi = "sach_" + DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetExtension(openFileDialog1.FileName);
                File.Copy(openFileDialog1.FileName, Path.Combine(thuMucAnh, tenMoi));

                tenFileAnh = tenMoi;
                HienThiAnh(tenFileAnh);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Không chép được ảnh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void brnXoaAnh_Click(object sender, EventArgs e)
        {
            tenFileAnh = "";
            HienThiAnh("");
        }
        private string TaoMaSPTuBang()
        {
            int max = 0;
            foreach (DataRow row in bangSanPham.Rows)
            {
                
                    string ma = row["MaSP"].ToString(); // Ví dụ: "SP05"
                    if (ma.StartsWith("S") && int.TryParse(ma.Substring(1), out int so))
                    {
                        if (so > max) max = so;
                    }
                
            }
            return "S" + (max + 1).ToString("D3");
        }
        
        private void btnThemSP_Click(object sender, EventArgs e)
        {
            LamMoiSanPham();
            cheDo = "them";
            btnLuu.Text = "Tạo";
            pnlThongTinSp.Visible = true;
            txtMaSP.Enabled = false;
            txtMaSP.Text = TaoMaSPTuBang();
        }

        // Sửa: sửa dòng đang chọn (bấm Lưu để ghi vào CSDL)
        private void btnSuaSP_Click(object sender, EventArgs e)
        {
            pnlThongTinSp.Visible = true;
            btnLuu.Text = "Lưu";
            if (maSPDangChon == "")
            {
                MessageBox.Show("Hãy chọn một sản phẩm trong bảng");
                return;
            }
            cheDo = "sua";
            txtTenSP.Focus();
        }

        

        private void btnXoaSp_Click(object sender, EventArgs e)
        {
            int tong = dgvSach.SelectedRows.Count;
            if (tong == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một sách để xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa {tong} sách đã chọn không?",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int ok = 0;
            var loi = new List<string>();

            foreach (DataGridViewRow row in dgvSach.SelectedRows)
            {
                if (row.IsNewRow) continue;

                string maSP = row.Cells["MaSP"].Value?.ToString();
                string tenAnh = row.Cells["HinhAnh"].Value?.ToString();
                if (string.IsNullOrEmpty(maSP)) continue;

                if (spBLL.XoaSanPham(maSP, out string tb))
                {
                    ok++;

                    // Chỉ xóa file ảnh khi đã xóa sách thành công
                    if (!string.IsNullOrEmpty(tenAnh))
                    {
                        string duongDanAnh = Path.Combine(thuMucAnh, tenAnh);
                        if (File.Exists(duongDanAnh))
                        {
                            try { File.Delete(duongDanAnh); } catch { }
                        }
                    }
                }
                else loi.Add(maSP + ": " + tb);
            }

            string msg = $"Đã xóa {ok}/{tong} sách.";
            if (loi.Count > 0)
                msg += "\n\nKhông xóa được:\n" + string.Join("\n", loi);
            MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK,
                loi.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);

            TaiTabSanPham();
            LamMoiSanPham();

        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cheDo == "")
            {
                MessageBox.Show("Hãy bấm Thêm hoặc Sửa trước khi lưu");
                return;
            }
            SanPhamDTO sp = new SanPhamDTO
            {
                MaSP = txtMaSP.Text.Trim(),
                MaDM = Convert.ToString(cboDanhMuc.SelectedValue),
                TenSP = txtTenSP.Text.Trim(),
                DonGia = numGiaBan.Value,
                SoLuong = (int)numSoLuong.Value,
                MoTa = txtMoTa.Text.Trim(),
                HinhAnh = tenFileAnh
            };

            string thongBao;
            bool thanhCong = cheDo == "them" ? spBLL.ThemSanPham(sp, out thongBao) : spBLL.SuaSanPham(sp, out thongBao);
            MessageBox.Show(thongBao);
            if (thanhCong)
            {
                TaiTabSanPham();
                LamMoiSanPham();            // cheDo = "", xóa ô nhập
               
            }
            
            
        }
        private void btnLoad_Click(object sender, EventArgs e)
        {
            LamMoiSanPham();
        }

        
        private void txtTimKiemSp_Click(object sender, EventArgs e)
        {
            txtTimKiemSp.Text = "";
        }

        private void txtTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiemTL.Text = "";
        }
    }
}
