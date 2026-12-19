using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Security;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyChiTieuSinhVien
{
    /// <summary>
    /// Màn hình Báo cáo / Thống kê (người phụ trách: Kiên).
    /// - Biểu đồ tròn: tỷ lệ chi tiêu theo danh mục.
    /// - Biểu đồ cột: thu / chi theo tháng trong năm.
    /// - Xuất báo cáo ra Excel (.xlsx) và PDF.
    /// Toàn bộ giao diện được dựng bằng code trong BuildUI() nên KHÔNG cần sửa FormThongKe.Designer.cs
    /// (tránh xung đột khi gộp code trên GitHub).
    /// </summary>
    public partial class FormThongKe : Form
    {
        private static readonly CultureInfo VN = new CultureInfo("vi-VN");
        private readonly ThongKeDAL dal = new ThongKeDAL();

        // Điều khiển
        private ComboBox cboNam, cboThang, cboVi;
        private Button btnLamMoi, btnExcel, btnPdf;
        private Label lblTongThu, lblTongChi, lblChenhLech;
        private Chart chartTron, chartCot;

        // Dữ liệu đang hiển thị (dùng lại khi xuất báo cáo)
        private DataTable dtDanhMuc, dtThang;
        private decimal tongThu, tongChi;
        private int locNam, locThang, locMaVi;
        private string locTenVi = "";
        private bool daTai = false;
        private bool dangNap = false;

        public FormThongKe()
        {
            InitializeComponent();
            BuildUI();
            this.Load += FormThongKe_Load;
        }

        // =====================================================
        //  DỰNG GIAO DIỆN
        // =====================================================
        private void BuildUI()
        {
            this.Text = "Báo cáo / Thống kê";
            this.BackColor = Color.White;

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 3;
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.Padding = new Padding(10);

            // ---- Hàng 1: bộ lọc + nút ----
            FlowLayoutPanel pnlLoc = new FlowLayoutPanel();
            pnlLoc.AutoSize = true;
            pnlLoc.Dock = DockStyle.Fill;
            pnlLoc.WrapContents = true;

            cboNam = TaoComboBox(90);
            cboThang = TaoComboBox(110);
            cboThang.Items.Add("Cả năm");
            for (int m = 1; m <= 12; m++) cboThang.Items.Add("Tháng " + m);
            cboThang.SelectedIndex = 0;
            cboVi = TaoComboBox(180);

            pnlLoc.Controls.Add(TaoNhan("Năm:"));
            pnlLoc.Controls.Add(cboNam);
            pnlLoc.Controls.Add(TaoNhan("Tháng:"));
            pnlLoc.Controls.Add(cboThang);
            pnlLoc.Controls.Add(TaoNhan("Ví:"));
            pnlLoc.Controls.Add(cboVi);

            btnLamMoi = TaoNut("Làm mới", Color.FromArgb(33, 150, 243));
            btnExcel = TaoNut("Xuất Excel", Color.FromArgb(46, 125, 50));
            btnPdf = TaoNut("Xuất PDF", Color.FromArgb(198, 40, 40));
            btnLamMoi.Click += delegate { TaiThongKe(); };
            btnExcel.Click += btnExcel_Click;
            btnPdf.Click += btnPdf_Click;
            pnlLoc.Controls.Add(btnLamMoi);
            pnlLoc.Controls.Add(btnExcel);
            pnlLoc.Controls.Add(btnPdf);

            cboNam.SelectionChangeCommitted += delegate { TaiThongKe(); };
            cboThang.SelectionChangeCommitted += delegate { TaiThongKe(); };
            cboVi.SelectionChangeCommitted += delegate { TaiThongKe(); };

            // ---- Hàng 2: 3 ô tổng quan ----
            TableLayoutPanel pnlTong = new TableLayoutPanel();
            pnlTong.Dock = DockStyle.Fill;
            pnlTong.AutoSize = true;
            pnlTong.ColumnCount = 3;
            pnlTong.RowCount = 1;
            for (int i = 0; i < 3; i++)
                pnlTong.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));

            lblTongThu = TaoOTongQuan("TỔNG THU", Color.FromArgb(46, 125, 50), pnlTong, 0);
            lblTongChi = TaoOTongQuan("TỔNG CHI", Color.FromArgb(198, 40, 40), pnlTong, 1);
            lblChenhLech = TaoOTongQuan("CHÊNH LỆCH (THU - CHI)", Color.FromArgb(21, 101, 192), pnlTong, 2);

            // ---- Hàng 3: 2 biểu đồ ----
            TableLayoutPanel pnlChart = new TableLayoutPanel();
            pnlChart.Dock = DockStyle.Fill;
            pnlChart.ColumnCount = 2;
            pnlChart.RowCount = 1;
            pnlChart.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            pnlChart.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));

            chartTron = TaoChart("chartTron");
            chartCot = TaoChart("chartCot");
            pnlChart.Controls.Add(chartTron, 0, 0);
            pnlChart.Controls.Add(chartCot, 1, 0);

            root.Controls.Add(pnlLoc, 0, 0);
            root.Controls.Add(pnlTong, 0, 1);
            root.Controls.Add(pnlChart, 0, 2);
            this.Controls.Add(root);
        }

        private Label TaoNhan(string text)
        {
            Label lb = new Label();
            lb.Text = text;
            lb.AutoSize = true;
            lb.Margin = new Padding(8, 8, 3, 0);
            lb.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            return lb;
        }

        private ComboBox TaoComboBox(int width)
        {
            ComboBox cbo = new ComboBox();
            cbo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo.Width = width;
            cbo.Font = new Font("Segoe UI", 10F);
            cbo.Margin = new Padding(3, 4, 8, 3);
            return cbo;
        }

        private Button TaoNut(string text, Color mau)
        {
            Button b = new Button();
            b.Text = text;
            b.Size = new Size(110, 32);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = mau;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.Margin = new Padding(8, 3, 3, 3);
            return b;
        }

        private Label TaoOTongQuan(string tieuDe, Color mau, TableLayoutPanel parent, int col)
        {
            Panel p = new Panel();
            p.Dock = DockStyle.Fill;
            p.Height = 70;
            p.Margin = new Padding(4);
            p.BackColor = Color.FromArgb(245, 247, 250);

            Label lbTitle = new Label();
            lbTitle.Text = tieuDe;
            lbTitle.Dock = DockStyle.Top;
            lbTitle.Height = 26;
            lbTitle.TextAlign = ContentAlignment.MiddleCenter;
            lbTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbTitle.ForeColor = Color.DimGray;

            Label lbValue = new Label();
            lbValue.Text = "0 đ";
            lbValue.Dock = DockStyle.Fill;
            lbValue.TextAlign = ContentAlignment.MiddleCenter;
            lbValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lbValue.ForeColor = mau;

            p.Controls.Add(lbValue);
            p.Controls.Add(lbTitle);
            parent.Controls.Add(p, col, 0);
            return lbValue;
        }

        private Chart TaoChart(string name)
        {
            Chart c = new Chart();
            c.Name = name;
            c.Dock = DockStyle.Fill;
            c.BackColor = Color.White;
            c.AntiAliasing = AntiAliasingStyles.All;
            c.TextAntiAliasingQuality = TextAntiAliasingQuality.High;

            ChartArea area = new ChartArea("area");
            area.BackColor = Color.White;
            c.ChartAreas.Add(area);

            Legend lg = new Legend("legend");
            lg.Docking = Docking.Bottom;
            lg.Font = new Font("Segoe UI", 9F);
            c.Legends.Add(lg);
            return c;
        }

        // =====================================================
        //  NẠP DỮ LIỆU
        // =====================================================
        private void FormThongKe_Load(object sender, EventArgs e)
        {
            try
            {
                dangNap = true;

                cboNam.DisplayMember = "Nam";
                cboNam.ValueMember = "Nam";
                cboNam.DataSource = dal.GetDanhSachNam();
                cboNam.SelectedValue = DateTime.Now.Year;

                cboVi.DisplayMember = "TenVi";
                cboVi.ValueMember = "MaVi";
                cboVi.DataSource = dal.GetDanhSachViLoc();

                dangNap = false;
                TaiThongKe();
            }
            catch (Exception ex)
            {
                dangNap = false;
                MessageBox.Show("Lỗi tải dữ liệu thống kê: " + ex.Message, "Lỗi kết nối",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TaiThongKe()
        {
            if (dangNap || cboNam.SelectedValue == null || cboVi.SelectedValue == null) return;

            try
            {
                locNam = Convert.ToInt32(cboNam.SelectedValue);
                locThang = cboThang.SelectedIndex;           // 0 = cả năm, 1..12 = tháng
                locMaVi = Convert.ToInt32(cboVi.SelectedValue); // 0 = tất cả ví
                locTenVi = cboVi.Text;

                dal.GetTongQuan(locNam, locThang, locMaVi, out tongThu, out tongChi);
                dtDanhMuc = dal.GetChiTieuTheoDanhMuc(locNam, locThang, locMaVi);
                dtThang = dal.GetThuChiTheoThang(locNam, locMaVi);

                CapNhatTongQuan();
                VeBieuDoTron();
                VeBieuDoCot();
                daTai = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thống kê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string Tien(decimal v)
        {
            return v.ToString("N0", VN) + " đ";
        }

        private string MoTaKy()
        {
            string ky = locThang == 0 ? "Năm " + locNam : "Tháng " + locThang + "/" + locNam;
            return ky;
        }

        private void CapNhatTongQuan()
        {
            lblTongThu.Text = Tien(tongThu);
            lblTongChi.Text = Tien(tongChi);
            decimal cl = tongThu - tongChi;
            lblChenhLech.Text = (cl > 0 ? "+" : "") + Tien(cl);
            lblChenhLech.ForeColor = cl >= 0 ? Color.FromArgb(21, 101, 192) : Color.FromArgb(230, 81, 0);
        }

        // ---------- Biểu đồ tròn: tỷ lệ chi tiêu theo danh mục ----------
        private void VeBieuDoTron()
        {
            chartTron.Series.Clear();
            chartTron.Titles.Clear();

            Series s = new Series("Chi tiêu");
            s.ChartType = SeriesChartType.Pie;
            s.ChartArea = "area";
            s.Legend = "legend";
            s.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            s["PieLabelStyle"] = "Outside";
            s["PieLineColor"] = "Gray";

            decimal tong = 0;
            foreach (DataRow r in dtDanhMuc.Rows) tong += Convert.ToDecimal(r["TongTien"]);

            foreach (DataRow r in dtDanhMuc.Rows)
            {
                string ten = Convert.ToString(r["TenDanhMuc"]);
                decimal tien = Convert.ToDecimal(r["TongTien"]);
                int idx = s.Points.AddXY(ten, tien);
                DataPoint pt = s.Points[idx];
                pt.Label = tong > 0 ? (tien / tong).ToString("P1", VN) : "";
                pt.LegendText = ten;
                pt.ToolTip = ten + ": " + Tien(tien);
            }
            chartTron.Series.Add(s);

            string tieuDe = "Tỷ lệ chi tiêu theo danh mục (" + MoTaKy() + ")";
            if (dtDanhMuc.Rows.Count == 0) tieuDe += "\nChưa có dữ liệu chi tiêu";
            Title t = new Title(tieuDe, Docking.Top, new Font("Segoe UI", 11F, FontStyle.Bold), Color.FromArgb(40, 40, 40));
            chartTron.Titles.Add(t);
        }

        // ---------- Biểu đồ cột: thu / chi theo tháng ----------
        private void VeBieuDoCot()
        {
            chartCot.Series.Clear();
            chartCot.Titles.Clear();

            Series sThu = new Series("Thu nhập");
            sThu.ChartType = SeriesChartType.Column;
            sThu.ChartArea = "area";
            sThu.Legend = "legend";
            sThu.Color = Color.FromArgb(76, 175, 80);

            Series sChi = new Series("Chi tiêu");
            sChi.ChartType = SeriesChartType.Column;
            sChi.ChartArea = "area";
            sChi.Legend = "legend";
            sChi.Color = Color.FromArgb(229, 57, 53);

            foreach (DataRow r in dtThang.Rows)
            {
                string nhan = "T" + Convert.ToInt32(r["Thang"]);
                decimal thu = Convert.ToDecimal(r["TongThu"]);
                decimal chi = Convert.ToDecimal(r["TongChi"]);

                int i1 = sThu.Points.AddXY(nhan, thu);
                sThu.Points[i1].ToolTip = "Thu " + nhan + ": " + Tien(thu);
                int i2 = sChi.Points.AddXY(nhan, chi);
                sChi.Points[i2].ToolTip = "Chi " + nhan + ": " + Tien(chi);
            }
            chartCot.Series.Add(sThu);
            chartCot.Series.Add(sChi);

            ChartArea a = chartCot.ChartAreas["area"];
            a.AxisX.Interval = 1;
            a.AxisX.MajorGrid.Enabled = false;
            a.AxisY.LabelStyle.Format = "N0";
            a.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            a.AxisY.Title = "Số tiền (đ)";

            chartCot.Titles.Add(new Title("Thu / Chi theo tháng - năm " + locNam,
                Docking.Top, new Font("Segoe UI", 11F, FontStyle.Bold), Color.FromArgb(40, 40, 40)));
        }

        // =====================================================
        //  XUẤT EXCEL
        // =====================================================
        private void btnExcel_Click(object sender, EventArgs e)
        {
            if (!daTai) { MessageBox.Show("Chưa có dữ liệu để xuất.", "Thông báo"); return; }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                sfd.FileName = "BaoCaoThuChi_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    XuatExcel(sfd.FileName);
                    HoiMoFile(sfd.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không xuất được file Excel (file có thể đang mở).\n" + ex.Message,
                        "Lỗi xuất Excel", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void XuatExcel(string path)
        {
            const int B = XlsxWriter.S_BOLD, N = XlsxWriter.S_NUM, H = XlsxWriter.S_HEADER;

            // ----- Sheet 1: Tổng hợp -----
            XSheet s1 = new XSheet("Tổng hợp", new double[] { 28, 20, 20, 20 });
            s1.Add(new XCell("BÁO CÁO THU CHI CÁ NHÂN", XlsxWriter.S_TITLE));
            s1.Add(new XCell("Kỳ báo cáo: " + MoTaKy() + "   |   Ví: " + locTenVi));
            s1.Add(new XCell("Ngày xuất: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm")));
            s1.AddEmpty();
            s1.Add(new XCell("Tổng thu", B), new XCell(tongThu, XlsxWriter.S_BOLDNUM));
            s1.Add(new XCell("Tổng chi", B), new XCell(tongChi, XlsxWriter.S_BOLDNUM));
            s1.Add(new XCell("Chênh lệch (Thu - Chi)", B), new XCell(tongThu - tongChi, XlsxWriter.S_BOLDNUM));
            s1.AddEmpty();

            s1.Add(new XCell("CHI TIÊU THEO DANH MỤC", B));
            s1.Add(new XCell("Danh mục", H), new XCell("Số tiền (đ)", H), new XCell("Tỷ lệ", H));
            decimal tong = 0;
            foreach (DataRow r in dtDanhMuc.Rows) tong += Convert.ToDecimal(r["TongTien"]);
            foreach (DataRow r in dtDanhMuc.Rows)
            {
                decimal tien = Convert.ToDecimal(r["TongTien"]);
                s1.Add(new XCell(Convert.ToString(r["TenDanhMuc"])),
                       new XCell(tien, N),
                       new XCell(tong > 0 ? tien / tong : 0m, XlsxWriter.S_PCT));
            }
            s1.Add(new XCell("Cộng", B), new XCell(tong, XlsxWriter.S_BOLDNUM));
            s1.AddEmpty();

            s1.Add(new XCell("THU / CHI THEO THÁNG - NĂM " + locNam, B));
            s1.Add(new XCell("Tháng", H), new XCell("Thu (đ)", H), new XCell("Chi (đ)", H), new XCell("Chênh lệch (đ)", H));
            foreach (DataRow r in dtThang.Rows)
            {
                decimal thu = Convert.ToDecimal(r["TongThu"]);
                decimal chi = Convert.ToDecimal(r["TongChi"]);
                s1.Add(new XCell("Tháng " + Convert.ToInt32(r["Thang"])),
                       new XCell(thu, N), new XCell(chi, N), new XCell(thu - chi, N));
            }

            // ----- Sheet 2: Chi tiết giao dịch -----
            XSheet s2 = new XSheet("Chi tiết giao dịch", new double[] { 14, 12, 22, 18, 16, 18, 40 });
            s2.Add(new XCell("Ngày", H), new XCell("Loại", H), new XCell("Danh mục", H), new XCell("Ví", H),
                   new XCell("Số tiền (đ)", H), new XCell("Hình thức", H), new XCell("Ghi chú", H));
            DataTable ct = dal.GetChiTietGiaoDich(locNam, locThang, locMaVi);
            foreach (DataRow r in ct.Rows)
            {
                s2.Add(new XCell(r["Ngày"] == DBNull.Value ? null : (object)Convert.ToDateTime(r["Ngày"]), XlsxWriter.S_DATE),
                       new XCell(Convert.ToString(r["Loại"])),
                       new XCell(Convert.ToString(r["Danh mục"])),
                       new XCell(Convert.ToString(r["Ví"])),
                       new XCell(Convert.ToDecimal(r["Số tiền"]), N),
                       new XCell(r["Hình thức"] == DBNull.Value ? "" : Convert.ToString(r["Hình thức"])),
                       new XCell(r["Ghi chú"] == DBNull.Value ? "" : Convert.ToString(r["Ghi chú"])));
            }

            XlsxWriter.Save(path, new List<XSheet> { s1, s2 });
        }

        // =====================================================
        //  XUẤT PDF
        // =====================================================
        private void btnPdf_Click(object sender, EventArgs e)
        {
            if (!daTai) { MessageBox.Show("Chưa có dữ liệu để xuất.", "Thông báo"); return; }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF (*.pdf)|*.pdf";
                sfd.FileName = "BaoCaoThuChi_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".pdf";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    XuatPdf(sfd.FileName);
                    HoiMoFile(sfd.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không xuất được file PDF (file có thể đang mở).\n" + ex.Message,
                        "Lỗi xuất PDF", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void XuatPdf(string path)
        {
            ReportPages rp = new ReportPages();
            try
            {
                rp.Center("BÁO CÁO THU CHI CÁ NHÂN", rp.FTitle, Brushes.Black);
                rp.Center("Kỳ báo cáo: " + MoTaKy() + "   |   Ví: " + locTenVi, rp.FBody, Brushes.DimGray);
                rp.Center("Ngày xuất: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), rp.FBody, Brushes.DimGray);
                rp.Space(20);

                rp.Line("Tổng thu: " + Tien(tongThu), rp.FBold, Brushes.SeaGreen);
                rp.Line("Tổng chi: " + Tien(tongChi), rp.FBold, Brushes.Firebrick);
                rp.Line("Chênh lệch (Thu - Chi): " + Tien(tongThu - tongChi), rp.FBold, Brushes.MidnightBlue);
                rp.Space(15);

                rp.ChartImage(chartTron, 520);
                rp.Space(10);
                rp.ChartImage(chartCot, 520);
                rp.Space(15);

                // Bảng chi tiêu theo danh mục
                decimal tong = 0;
                foreach (DataRow r in dtDanhMuc.Rows) tong += Convert.ToDecimal(r["TongTien"]);

                rp.EnsureSpace(120);
                rp.Line("CHI TIÊU THEO DANH MỤC", rp.FBold, Brushes.Black);
                float[] w1 = { 520, 340, 190 };
                rp.Row(new[] { "Danh mục", "Số tiền (đ)", "Tỷ lệ" }, w1, true);
                foreach (DataRow r in dtDanhMuc.Rows)
                {
                    decimal tien = Convert.ToDecimal(r["TongTien"]);
                    rp.Row(new[] { Convert.ToString(r["TenDanhMuc"]), tien.ToString("N0", VN),
                                   (tong > 0 ? tien / tong : 0m).ToString("P1", VN) }, w1, false);
                }
                rp.Row(new[] { "Cộng", tong.ToString("N0", VN), tong > 0 ? "100%" : "" }, w1, true);
                rp.Space(20);

                // Bảng thu chi theo tháng
                rp.EnsureSpace(120);
                rp.Line("THU / CHI THEO THÁNG - NĂM " + locNam, rp.FBold, Brushes.Black);
                float[] w2 = { 250, 267, 267, 266 };
                rp.Row(new[] { "Tháng", "Thu (đ)", "Chi (đ)", "Chênh lệch (đ)" }, w2, true);
                foreach (DataRow r in dtThang.Rows)
                {
                    decimal thu = Convert.ToDecimal(r["TongThu"]);
                    decimal chi = Convert.ToDecimal(r["TongChi"]);
                    rp.Row(new[] { "Tháng " + Convert.ToInt32(r["Thang"]), thu.ToString("N0", VN),
                                   chi.ToString("N0", VN), (thu - chi).ToString("N0", VN) }, w2, false);
                }

                rp.Finish();
                PdfWriter.Save(path, rp.Pages);
            }
            finally
            {
                rp.DisposeAll();
            }
        }

        private void HoiMoFile(string path)
        {
            if (MessageBox.Show("Xuất báo cáo thành công!\n" + path + "\n\nBạn có muốn mở file ngay không?",
                    "Thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                try { Process.Start(path); }
                catch (Exception ex) { MessageBox.Show("Không mở được file: " + ex.Message); }
            }
        }

        // =====================================================
        //  CÁC LỚP HỖ TRỢ XUẤT BÁO CÁO (không cần cài thêm thư viện NuGet)
        // =====================================================

        // ---------- Dựng các trang báo cáo thành ảnh A4 (vẽ bằng GDI+ nên hiển thị đúng tiếng Việt) ----------
        private class ReportPages
        {
            private const int W = 1240, H = 1754, M = 90; // A4 ở 150 dpi
            public readonly List<Bitmap> Pages = new List<Bitmap>();
            public readonly Font FTitle = new Font("Arial", 22F, FontStyle.Bold);
            public readonly Font FBold = new Font("Arial", 12F, FontStyle.Bold);
            public readonly Font FBody = new Font("Arial", 11F);
            private Graphics g;
            private float y;

            public ReportPages() { NewPage(); }

            private void NewPage()
            {
                if (g != null) g.Dispose();
                Bitmap bmp = new Bitmap(W, H, PixelFormat.Format24bppRgb);
                bmp.SetResolution(150, 150);
                g = Graphics.FromImage(bmp);
                g.Clear(Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.TextRenderingHint = TextRenderingHint.AntiAlias;
                Pages.Add(bmp);
                y = M;
            }

            public void EnsureSpace(float h) { if (y + h > H - M) NewPage(); }
            public void Space(float h) { y += h; }

            public void Center(string text, Font f, Brush b)
            {
                EnsureSpace(f.Height + 6);
                SizeF sz = g.MeasureString(text, f);
                g.DrawString(text, f, b, (W - sz.Width) / 2, y);
                y += sz.Height + 6;
            }

            public void Line(string text, Font f, Brush b)
            {
                EnsureSpace(f.Height + 8);
                g.DrawString(text, f, b, M, y);
                y += f.Height + 8;
            }

            public void ChartImage(Chart chart, float maxH)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    chart.SaveImage(ms, ChartImageFormat.Png);
                    using (Image img = Image.FromStream(ms))
                    {
                        float maxW = W - 2 * M;
                        float scale = Math.Min(maxW / img.Width, maxH / img.Height);
                        float w = img.Width * scale, h = img.Height * scale;
                        EnsureSpace(h);
                        g.DrawImage(img, (W - w) / 2, y, w, h);
                        y += h;
                    }
                }
            }

            public void Row(string[] cols, float[] widths, bool header)
            {
                float h = FBody.Height + 12;
                EnsureSpace(h);
                float x = M;
                using (Pen pen = new Pen(Color.Silver))
                using (Brush bg = new SolidBrush(Color.FromArgb(232, 238, 246)))
                {
                    for (int i = 0; i < cols.Length; i++)
                    {
                        RectangleF rc = new RectangleF(x, y, widths[i], h);
                        if (header) g.FillRectangle(bg, rc);
                        g.DrawRectangle(pen, rc.X, rc.Y, rc.Width, rc.Height);

                        StringFormat sf = new StringFormat();
                        sf.Alignment = i == 0 ? StringAlignment.Near : StringAlignment.Far;
                        sf.LineAlignment = StringAlignment.Center;
                        sf.Trimming = StringTrimming.EllipsisCharacter;
                        sf.FormatFlags = StringFormatFlags.NoWrap;
                        RectangleF text = new RectangleF(rc.X + 8, rc.Y, rc.Width - 16, rc.Height);
                        g.DrawString(cols[i], header ? FBold : FBody, Brushes.Black, text, sf);
                        x += widths[i];
                    }
                }
                y += h;
            }

            public void Finish() { if (g != null) { g.Dispose(); g = null; } }

            public void DisposeAll()
            {
                Finish();
                foreach (Bitmap b in Pages) b.Dispose();
                Pages.Clear();
                FTitle.Dispose(); FBold.Dispose(); FBody.Dispose();
            }
        }

        // ---------- Ghi file PDF thuần (mỗi trang là 1 ảnh JPEG khổ A4) ----------
        private static class PdfWriter
        {
            public static void Save(string path, List<Bitmap> pages)
            {
                ImageCodecInfo jpg = null;
                foreach (ImageCodecInfo c in ImageCodecInfo.GetImageEncoders())
                    if (c.MimeType == "image/jpeg") { jpg = c; break; }
                EncoderParameters ep = new EncoderParameters(1);
                ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 92L);

                List<long> offsets = new List<long>();
                using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    Action<string> w = delegate (string s)
                    {
                        byte[] b = Encoding.ASCII.GetBytes(s);
                        fs.Write(b, 0, b.Length);
                    };
                    Action<int> begin = delegate (int num)
                    {
                        offsets.Add(fs.Position);
                        w(num + " 0 obj\n");
                    };

                    w("%PDF-1.4\n");

                    // 1: Catalog, 2: Pages, sau đó mỗi trang gồm 3 object: Page, Content, Image
                    begin(1);
                    w("<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");

                    StringBuilder kids = new StringBuilder();
                    for (int i = 0; i < pages.Count; i++) kids.Append((3 + 3 * i) + " 0 R ");
                    begin(2);
                    w("<< /Type /Pages /Kids [" + kids + "] /Count " + pages.Count + " >>\nendobj\n");

                    for (int i = 0; i < pages.Count; i++)
                    {
                        int pageObj = 3 + 3 * i, contentObj = pageObj + 1, imageObj = pageObj + 2;

                        begin(pageObj);
                        w("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] " +
                          "/Resources << /XObject << /Im0 " + imageObj + " 0 R >> >> " +
                          "/Contents " + contentObj + " 0 R >>\nendobj\n");

                        string content = "q 595 0 0 842 0 0 cm /Im0 Do Q";
                        begin(contentObj);
                        w("<< /Length " + content.Length + " >>\nstream\n" + content + "\nendstream\nendobj\n");

                        byte[] jpeg;
                        using (MemoryStream ms = new MemoryStream())
                        {
                            pages[i].Save(ms, jpg, ep);
                            jpeg = ms.ToArray();
                        }
                        begin(imageObj);
                        w("<< /Type /XObject /Subtype /Image /Width " + pages[i].Width +
                          " /Height " + pages[i].Height +
                          " /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length " +
                          jpeg.Length + " >>\nstream\n");
                        fs.Write(jpeg, 0, jpeg.Length);
                        w("\nendstream\nendobj\n");
                    }

                    long xref = fs.Position;
                    w("xref\n0 " + (offsets.Count + 1) + "\n");
                    w("0000000000 65535 f \n");
                    foreach (long off in offsets)
                        w(off.ToString("D10", CultureInfo.InvariantCulture) + " 00000 n \n");
                    w("trailer\n<< /Size " + (offsets.Count + 1) + " /Root 1 0 R >>\nstartxref\n" + xref + "\n%%EOF");
                }
            }
        }
    }

    // ---------- Ghi file .xlsx thuần bằng ZipArchive (không cần cài Excel / thư viện ngoài) ----------
    internal class XCell
    {
        public object Value;
        public int Style;
        public XCell(object value, int style = 0) { Value = value; Style = style; }
    }

    internal class XSheet
    {
        public string Name;
        public double[] Widths;
        public List<XCell[]> Rows = new List<XCell[]>();
        public XSheet(string name, double[] widths) { Name = name; Widths = widths; }
        public void Add(params XCell[] cells) { Rows.Add(cells); }
        public void AddEmpty() { Rows.Add(new XCell[0]); }
    }

    internal static class XlsxWriter
    {
        public const int S_NORMAL = 0, S_BOLD = 1, S_NUM = 2, S_DATE = 3, S_PCT = 4,
                         S_BOLDNUM = 5, S_TITLE = 6, S_HEADER = 7;

        private const string NS = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        private const string NSR = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

        public static void Save(string path, List<XSheet> sheets)
        {
            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            using (ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Create))
            {
                // [Content_Types].xml
                StringBuilder ct = new StringBuilder();
                ct.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
                ct.Append("<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">");
                ct.Append("<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>");
                ct.Append("<Default Extension=\"xml\" ContentType=\"application/xml\"/>");
                ct.Append("<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>");
                ct.Append("<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>");
                for (int i = 1; i <= sheets.Count; i++)
                    ct.Append("<Override PartName=\"/xl/worksheets/sheet" + i + ".xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>");
                ct.Append("</Types>");
                AddEntry(zip, "[Content_Types].xml", ct.ToString());

                // _rels/.rels
                AddEntry(zip, "_rels/.rels",
                    "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                    "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                    "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>" +
                    "</Relationships>");

                // xl/workbook.xml + rels
                StringBuilder wb = new StringBuilder();
                wb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
                wb.Append("<workbook xmlns=\"" + NS + "\" xmlns:r=\"" + NSR + "\"><sheets>");
                StringBuilder rels = new StringBuilder();
                rels.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
                rels.Append("<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">");
                for (int i = 0; i < sheets.Count; i++)
                {
                    int id = i + 1;
                    wb.Append("<sheet name=\"" + SecurityElement.Escape(sheets[i].Name) + "\" sheetId=\"" + id + "\" r:id=\"rId" + id + "\"/>");
                    rels.Append("<Relationship Id=\"rId" + id + "\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet" + id + ".xml\"/>");
                }
                wb.Append("</sheets></workbook>");
                rels.Append("<Relationship Id=\"rId" + (sheets.Count + 1) + "\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>");
                rels.Append("</Relationships>");
                AddEntry(zip, "xl/workbook.xml", wb.ToString());
                AddEntry(zip, "xl/_rels/workbook.xml.rels", rels.ToString());

                // xl/styles.xml
                AddEntry(zip, "xl/styles.xml",
                    "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                    "<styleSheet xmlns=\"" + NS + "\">" +
                    "<numFmts count=\"1\"><numFmt numFmtId=\"164\" formatCode=\"dd/mm/yyyy\"/></numFmts>" +
                    "<fonts count=\"3\">" +
                    "<font><sz val=\"11\"/><name val=\"Calibri\"/></font>" +
                    "<font><b/><sz val=\"11\"/><name val=\"Calibri\"/></font>" +
                    "<font><b/><sz val=\"15\"/><name val=\"Calibri\"/></font>" +
                    "</fonts>" +
                    "<fills count=\"3\"><fill><patternFill patternType=\"none\"/></fill>" +
                    "<fill><patternFill patternType=\"gray125\"/></fill>" +
                    "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFDCE6F1\"/><bgColor indexed=\"64\"/></patternFill></fill></fills>" +
                    "<borders count=\"1\"><border><left/><right/><top/><bottom/><diagonal/></border></borders>" +
                    "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>" +
                    "<cellXfs count=\"8\">" +
                    "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>" +
                    "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\"/>" +
                    "<xf numFmtId=\"3\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>" +
                    "<xf numFmtId=\"164\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>" +
                    "<xf numFmtId=\"10\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>" +
                    "<xf numFmtId=\"3\" fontId=\"1\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\"/>" +
                    "<xf numFmtId=\"0\" fontId=\"2\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\"/>" +
                    "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"2\" borderId=\"0\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\"/>" +
                    "</cellXfs>" +
                    "<cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles>" +
                    "</styleSheet>");

                // Các sheet
                for (int i = 0; i < sheets.Count; i++)
                    AddEntry(zip, "xl/worksheets/sheet" + (i + 1) + ".xml", SheetXml(sheets[i]));
            }
        }

        private static string SheetXml(XSheet sh)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            sb.Append("<worksheet xmlns=\"" + NS + "\">");

            if (sh.Widths != null && sh.Widths.Length > 0)
            {
                sb.Append("<cols>");
                for (int i = 0; i < sh.Widths.Length; i++)
                    sb.Append("<col min=\"" + (i + 1) + "\" max=\"" + (i + 1) + "\" width=\"" +
                        sh.Widths[i].ToString(CultureInfo.InvariantCulture) + "\" customWidth=\"1\"/>");
                sb.Append("</cols>");
            }

            sb.Append("<sheetData>");
            for (int r = 0; r < sh.Rows.Count; r++)
            {
                XCell[] row = sh.Rows[r];
                if (row.Length == 0) continue;
                sb.Append("<row r=\"" + (r + 1) + "\">");
                for (int c = 0; c < row.Length; c++)
                {
                    XCell cell = row[c];
                    if (cell == null || cell.Value == null) continue;
                    string rf = ColName(c) + (r + 1);
                    object v = cell.Value;

                    if (v is DateTime)
                        sb.Append("<c r=\"" + rf + "\" s=\"" + cell.Style + "\"><v>" +
                            ((DateTime)v).ToOADate().ToString(CultureInfo.InvariantCulture) + "</v></c>");
                    else if (v is decimal || v is int || v is long || v is double)
                        sb.Append("<c r=\"" + rf + "\" s=\"" + cell.Style + "\"><v>" +
                            Convert.ToString(v, CultureInfo.InvariantCulture) + "</v></c>");
                    else
                        sb.Append("<c r=\"" + rf + "\" s=\"" + cell.Style + "\" t=\"inlineStr\"><is><t xml:space=\"preserve\">" +
                            SecurityElement.Escape(Convert.ToString(v)) + "</t></is></c>");
                }
                sb.Append("</row>");
            }
            sb.Append("</sheetData></worksheet>");
            return sb.ToString();
        }

        private static string ColName(int index)
        {
            string s = "";
            index++;
            while (index > 0)
            {
                int m = (index - 1) % 26;
                s = (char)('A' + m) + s;
                index = (index - 1) / 26;
            }
            return s;
        }

        private static void AddEntry(ZipArchive zip, string name, string content)
        {
            ZipArchiveEntry e = zip.CreateEntry(name);
            using (StreamWriter sw = new StreamWriter(e.Open(), new UTF8Encoding(false)))
                sw.Write(content);
        }
    }
}
