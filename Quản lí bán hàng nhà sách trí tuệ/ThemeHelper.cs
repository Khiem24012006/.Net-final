using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Quản_lí_bán_hàng_nhà_sách_trí_tuệ
{
    public static class ThemeHelper
    {
        // Tông màu ấm hài hòa với FrmDangNhap (#CBAE69) và FrmMain (NavajoWhite)
        public static readonly Color MauNauChuDao = Color.FromArgb(109, 76, 65);     // #6D4C41 Nâu gỗ trầm
        public static readonly Color MauVangDong = Color.FromArgb(203, 174, 105);    // #CBAE69 Màu gốc từ FrmDangNhap
        public static readonly Color MauVangDam = Color.FromArgb(176, 141, 69);      // #B08D45 Vàng đồng đậm cho nút +/-
        public static readonly Color MauDoDat = Color.FromArgb(168, 74, 50);         // #A84A32 Nâu đỏ đất cho nút In / Tổng tiền
        public static readonly Color MauNenKem = Color.FromArgb(250, 246, 238);      // #FAF6EE Kem sáng dịu
        public static readonly Color MauDongXenKe = Color.FromArgb(252, 249, 242);   // #FCF9F2 Kem rất nhạt
        public static readonly Color MauChonDong = Color.FromArgb(239, 227, 200);    // #EFE3C8 Vàng kem khi chọn dòng
        public static readonly Color MauChuChinh = Color.FromArgb(62, 39, 35);       // #3E2723 Nâu đen dễ đọc

        // Các màu lạnh cũ cần tự động thay thế
        private static readonly Color CuIndigo = Color.FromArgb(63, 81, 181);
        private static readonly Color CuNavy = Color.FromArgb(23, 37, 64);
        private static readonly Color CuTeal = Color.FromArgb(0, 150, 136);
        private static readonly Color CuTealDam = Color.FromArgb(0, 121, 107);
        private static readonly Color CuCoral = Color.FromArgb(255, 111, 97);
        private static readonly Color CuXamLanh = Color.FromArgb(244, 246, 249);
        private static readonly Color CuVangChanh = Color.FromArgb(255, 193, 7);

        public static void ApDungDongBo(Control goc)
        {
            // Giữ nguyên nền FrmDangNhap nếu có TransparencyKey cắt viền ảnh
            bool giuNenForm = (goc is Form f && f.TransparencyKey != Color.Empty);
            if (!giuNenForm && (goc is Form || goc is UserControl))
            {
                goc.BackColor = MauNenKem;
            }

            DuyetControl(goc);
        }

        private static void DuyetControl(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                // 1. Chỉ đồng bộ Font chữ sang Segoe UI (giữ nguyên Consolas của tờ hóa đơn)
                if (ctrl.Font != null && ctrl.Font.Name != "Segoe UI" && ctrl.Font.Name != "Consolas")
                {
                    float tyLe = ctrl.Font.Name == "Times New Roman" ? 0.92f : 1.0f;
                    float coMoi = Math.Max(8.5f, ctrl.Font.Size * tyLe);
                    ctrl.Font = new Font("Segoe UI", coMoi, ctrl.Font.Style);
                }

                // 2. Phối lại màu nền đang bị chỏi (giữ nguyên NavajoWhite và White)
                if (TrungMau(ctrl.BackColor, Color.CadetBlue) ||
                    TrungMau(ctrl.BackColor, CuXamLanh) ||
                    TrungMau(ctrl.BackColor, Color.WhiteSmoke) ||
                    (ctrl is TabPage))
                {
                    ctrl.BackColor = MauNenKem;
                }
                else if (TrungMau(ctrl.BackColor, CuIndigo) || TrungMau(ctrl.BackColor, CuNavy))
                {
                    ctrl.BackColor = MauNauChuDao;
                }
                else if (TrungMau(ctrl.BackColor, CuTeal))
                {
                    ctrl.BackColor = MauVangDam;
                }
                else if (TrungMau(ctrl.BackColor, CuCoral))
                {
                    ctrl.BackColor = MauDoDat;
                }
                else if (TrungMau(ctrl.BackColor, CuVangChanh))
                {
                    ctrl.BackColor = MauVangDong;
                }

                // 3. Phối lại màu chữ đang dùng Indigo / Teal / Coral
                if (TrungMau(ctrl.ForeColor, CuIndigo))
                {
                    ctrl.ForeColor = MauNauChuDao;
                }
                else if (TrungMau(ctrl.ForeColor, CuCoral))
                {
                    ctrl.ForeColor = MauDoDat;
                }
                else if (TrungMau(ctrl.ForeColor, CuTealDam))
                {
                    ctrl.ForeColor = MauVangDam;
                }

                // 4. Đồng bộ màu & font DataGridView (bỏ qua bảng trắng trên hóa đơn in)
                if (ctrl is DataGridView dgv && dgv.Name != "dgvChiTiet")
                {
                    DongBoBang(dgv);
                }
                // 5. Đồng bộ màu & font Biểu đồ thống kê
                else if (ctrl is Chart chart)
                {
                    DongBoBieuDo(chart);
                }

                if (ctrl.HasChildren)
                    DuyetControl(ctrl);
            }
        }

        private static void DongBoBang(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.BackgroundColor = Color.White;
            dgv.GridColor = Color.FromArgb(232, 224, 210);

            dgv.ColumnHeadersDefaultCellStyle.BackColor = MauNauChuDao;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = MauNauChuDao;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = MauChuChinh;
            dgv.DefaultCellStyle.SelectionBackColor = MauChonDong;
            dgv.DefaultCellStyle.SelectionForeColor = MauChuChinh;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = MauDongXenKe;
        }

        private static void DongBoBieuDo(Chart chart)
        {
            chart.BackColor = Color.White;
            foreach (var title in chart.Titles)
            {
                title.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
                title.ForeColor = MauChuChinh;
            }
            foreach (var area in chart.ChartAreas)
            {
                area.BackColor = Color.White;
                area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5f);
                area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5f);
                area.AxisX.TitleFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                area.AxisY.TitleFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                area.AxisX.MajorGrid.LineColor = Color.FromArgb(235, 228, 216);
                area.AxisY.MajorGrid.LineColor = Color.FromArgb(235, 228, 216);
            }
            foreach (var series in chart.Series)
            {
                series.Color = MauNauChuDao;
                series.Font = new Font("Segoe UI", 9f);
            }
            foreach (var legend in chart.Legends)
            {
                legend.Font = new Font("Segoe UI", 9f);
            }
        }

        private static bool TrungMau(Color a, Color b)
        {
            return a.ToArgb() == b.ToArgb();
        }
    }
}