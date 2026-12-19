using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyChiTieuSinhVien
{
    public partial class FormMain : Form
    {
        private Form activeForm = null;

        public FormMain()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            pnlContent.Dock = DockStyle.Fill;
            ApDungGiaoDienDep();
            LoadDashboardData();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            // Tự động làm đẹp Sidebar, Header và vẽ lại Trang chủ ngay trong pnlContent
            ApDungGiaoDienDep();
            LoadDashboardData();
        }

        // --- HÀM CHỈNH ĐẸP MÀU SẮC TỔNG THỂ CHO FORMMAIN ---
        private void ApDungGiaoDienDep()
        {
            // 1. Bảng màu chuẩn theo ảnh mẫu "Ngân sách nhanh chóng"
            Color mauXanhHeader = Color.FromArgb(33, 150, 243);   // #2196F3 (Thanh trên)
            Color mauNenChinh = Color.FromArgb(242, 244, 247);    // #F2F4F7 (Nền xám nhạt)
            Color mauTrang = Color.White;
            Color mauChuToi = Color.FromArgb(33, 37, 41);
            Color mauChuPhu = Color.FromArgb(108, 117, 125);
            Color mauXanhLa = Color.FromArgb(67, 160, 71);        // #43A047 (Thu nhập)
            Color mauDo = Color.FromArgb(229, 57, 53);            // #E53935 (Chi tiêu)

            this.BackColor = mauNenChinh;

            // 2. Sidebar TRẮNG bên trái (giống mẫu)
            pnlSidebar.BackColor = mauTrang;
            pnlSidebar.Width = 225;
            foreach (Control c in pnlSidebar.Controls)
            {
                if (c is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(227, 242, 253);
                    btn.BackColor = mauTrang;
                    btn.ForeColor = (btn.Name == "btnTrangChu") ? mauXanhHeader : Color.FromArgb(73, 80, 87);
                    btn.Font = new Font("Segoe UI", 10, (btn.Name == "btnTrangChu") ? FontStyle.Bold : FontStyle.Regular);
                    btn.TextAlign = ContentAlignment.MiddleLeft;
                    btn.Padding = new Padding(14, 0, 0, 0);
                    btn.Width = pnlSidebar.Width - 10;
                    btn.Left = 5;
                    btn.Height = 40;
                    btn.Cursor = Cursors.Hand;
                }
            }

            // 3. Header XANH DƯƠNG bên trên (giống mẫu)
            pnlHeader.BackColor = mauXanhHeader;
            pnlHeader.Height = 56;
            foreach (Control c in pnlHeader.Controls)
            {
                if (c is Label lbl)
                {
                    lbl.BackColor = Color.Transparent;
                    lbl.ForeColor = Color.White;
                    lbl.Font = (lbl == lblClock)
                        ? new Font("Segoe UI", 10, FontStyle.Regular)
                        : new Font("Segoe UI", 13.5f, FontStyle.Bold);
                }
            }

            if (timer1 != null)
            {
                timer1.Interval = 1000;
                timer1.Tick -= timer1_Tick;
                timer1.Tick += timer1_Tick;
                timer1.Start();
            }

            // 4. Dựng lại toàn bộ vùng pnlContent thành các Card trắng giống mẫu
            pnlContent.BackColor = mauNenChinh;
            pnlContent.Controls.Clear();
            pnlContent.Padding = new Padding(16);
            pnlContent.AutoScroll = true;

            // Lấy dữ liệu thật từ SQL Server
            decimal tongSoDu = 0, thuThangNay = 0, chiThangNay = 0, thuThangTruoc = 0, chiThangTruoc = 0;
            try
            {
                tongSoDu = LaySo("SELECT ISNULL(SUM(SoDuHienTai), 0) FROM ViTien");
                thuThangNay = LaySo("SELECT ISNULL(SUM(g.SoTien), 0) FROM GiaoDich g JOIN DanhMuc d ON g.MaDanhMuc=d.MaDanhMuc WHERE d.LoaiDanhMuc LIKE N'%Thu%' AND MONTH(g.NgayThucHien)=MONTH(GETDATE()) AND YEAR(g.NgayThucHien)=YEAR(GETDATE())");
                chiThangNay = LaySo("SELECT ISNULL(SUM(g.SoTien), 0) FROM GiaoDich g JOIN DanhMuc d ON g.MaDanhMuc=d.MaDanhMuc WHERE d.LoaiDanhMuc LIKE N'%Chi%' AND MONTH(g.NgayThucHien)=MONTH(GETDATE()) AND YEAR(g.NgayThucHien)=YEAR(GETDATE())");
                thuThangTruoc = LaySo("SELECT ISNULL(SUM(g.SoTien), 0) FROM GiaoDich g JOIN DanhMuc d ON g.MaDanhMuc=d.MaDanhMuc WHERE d.LoaiDanhMuc LIKE N'%Thu%' AND MONTH(g.NgayThucHien)=MONTH(DATEADD(MONTH,-1,GETDATE())) AND YEAR(g.NgayThucHien)=YEAR(DATEADD(MONTH,-1,GETDATE()))");
                chiThangTruoc = LaySo("SELECT ISNULL(SUM(g.SoTien), 0) FROM GiaoDich g JOIN DanhMuc d ON g.MaDanhMuc=d.MaDanhMuc WHERE d.LoaiDanhMuc LIKE N'%Chi%' AND MONTH(g.NgayThucHien)=MONTH(DATEADD(MONTH,-1,GETDATE())) AND YEAR(g.NgayThucHien)=YEAR(DATEADD(MONTH,-1,GETDATE()))");
            }
            catch { }

            // --- HÀNG 1: 3 THẺ TỔNG QUAN (Sơ lược | Tháng này | Tháng trước) ---
            TableLayoutPanel rowTop = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 145,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 12)
            };
            rowTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            rowTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            rowTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));

            rowTop.Controls.Add(TaoCardSoLuoc(tongSoDu, thuThangNay - chiThangNay, mauChuToi, mauXanhLa, mauDo), 0, 0);
            rowTop.Controls.Add(TaoCardThang("Tháng này", thuThangNay, chiThangNay, mauXanhLa, mauDo), 1, 0);
            rowTop.Controls.Add(TaoCardThang("Tháng trước", thuThangTruoc, chiThangTruoc, mauXanhLa, mauDo), 2, 0);

            // --- HÀNG 2: CÁC TÀI KHOẢN (Trái) & GIAO DỊCH MỚI NHẤT (Phải) ---
            TableLayoutPanel rowBottom = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 12, 0, 0)
            };
            rowBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
            rowBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));

            // Card trái: Danh sách ví tiền
            Panel cardVi = TaoCardTrang("Các tài khoản");
            DataGridView dgvVi = TaoBangDep();
            try
            {
                dgvVi.DataSource = Database.GetData("SELECT TenVi AS [Tên ví], LoaiVi AS [Loại], FORMAT(SoDuHienTai, 'N0') + N' đ' AS [Số dư] FROM ViTien");
            }
            catch { }
            cardVi.Controls.Add(dgvVi);
            dgvVi.BringToFront();

            // Card phải: Giao dịch gần đây
            Panel cardGD = TaoCardTrang("Các giao dịch gần đây");
            DataGridView dgvGD = TaoBangDep();
            try
            {
                dgvGD.DataSource = Database.GetData(
                    "SELECT TOP 10 CONVERT(varchar, g.NgayThucHien, 103) AS [Ngày], d.TenDanhMuc AS [Danh mục], " +
                    "v.TenVi AS [Ví], FORMAT(g.SoTien, 'N0') + N' đ' AS [Số tiền], g.GhiChu AS [Ghi chú] " +
                    "FROM GiaoDich g LEFT JOIN ViTien v ON g.MaVi=v.MaVi LEFT JOIN DanhMuc d ON g.MaDanhMuc=d.MaDanhMuc " +
                    "ORDER BY g.NgayThucHien DESC");
            }
            catch { }
            cardGD.Controls.Add(dgvGD);
            dgvGD.BringToFront();

            rowBottom.Controls.Add(cardVi, 0, 0);
            rowBottom.Controls.Add(cardGD, 1, 0);

            pnlContent.Controls.Add(rowBottom);
            pnlContent.Controls.Add(rowTop);
        }

        private decimal LaySo(string sql)
        {
            DataTable dt = Database.GetData(sql);
            if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
                return Convert.ToDecimal(dt.Rows[0][0]);
            return 0;
        }

        private Panel TaoCardTrang(string tieuDe)
        {
            Panel p = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(6),
                Padding = new Padding(14)
            };
            Label lbl = new Label
            {
                Text = tieuDe,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 37, 41),
                Dock = DockStyle.Top,
                Height = 30
            };
            p.Controls.Add(lbl);
            return p;
        }

        private Panel TaoCardSoLuoc(decimal soDu, decimal chenhLech, Color mauChu, Color mauXanhLa, Color mauDo)
        {
            Panel p = TaoCardTrang("Sơ lược");
            TableLayoutPanel t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55f));

            t.Controls.Add(new Label { Text = "Số dư:", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10), ForeColor = mauChu, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            t.Controls.Add(new Label { Text = $"{soDu:N0} đ", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = mauXanhLa, TextAlign = ContentAlignment.MiddleRight }, 1, 0);

            t.Controls.Add(new Label { Text = "Chênh lệch tháng:", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f), ForeColor = Color.Gray, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
            t.Controls.Add(new Label { Text = $"{chenhLech:N0} đ", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = (chenhLech >= 0 ? mauXanhLa : mauDo), TextAlign = ContentAlignment.MiddleRight }, 1, 1);

            p.Controls.Add(t);
            t.BringToFront();
            return p;
        }

        private Panel TaoCardThang(string tieuDe, decimal thu, decimal chi, Color mauXanhLa, Color mauDo)
        {
            Panel p = TaoCardTrang(tieuDe);
            decimal conLai = thu - chi;
            TableLayoutPanel t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60f));

            t.Controls.Add(new Label { Text = "▲ Thu nhập:", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f), ForeColor = mauXanhLa, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            t.Controls.Add(new Label { Text = $"{thu:N0} đ", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = mauXanhLa, TextAlign = ContentAlignment.MiddleRight }, 1, 0);

            t.Controls.Add(new Label { Text = "▼ Chi tiêu:", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f), ForeColor = mauDo, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
            t.Controls.Add(new Label { Text = $"{chi:N0} đ", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = mauDo, TextAlign = ContentAlignment.MiddleRight }, 1, 1);

            t.Controls.Add(new Label { Text = "Còn lại:", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.Gray, TextAlign = ContentAlignment.MiddleLeft }, 0, 2);
            t.Controls.Add(new Label { Text = $"{conLai:N0} đ", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = (conLai >= 0 ? mauXanhLa : mauDo), TextAlign = ContentAlignment.MiddleRight }, 1, 2);

            p.Controls.Add(t);
            t.BringToFront();
            return p;
        }

        private DataGridView TaoBangDep()
        {
            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(233, 236, 239),
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeight = 32,
                RowTemplate = { Height = 30 }
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(108, 117, 125);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 242, 253);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(33, 37, 41);
            return dgv;
        }

        // Hàm nhúng Form con trực tiếp vào Panel pnlContent ở giữa
        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null)
                activeForm.Close();

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        // --- BỘ SỰ KIỆN CLICK MENU SIDEBAR ---

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            if (activeForm != null)
            {
                activeForm.Close();
                activeForm = null;
            }
            ApDungGiaoDienDep();
        }

        private void btnViTien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormViTien());
        }

        private void btnGiaoDich_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormGiaoDich());
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormThongKe());
        }

        private void btnHanMuc_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormHanMuc());
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát ứng dụng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // Đồng hồ chạy thời gian thực ở góc trên Header
        private void timer1_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void lblTongThuThang_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }

        // --- HÀM TẢI DỮ LIỆU TRANG CHỦ (ĐÃ SỬA CHUẨN SQL SERVER) ---
        private void LoadDashboardData()
        {
            try
            {
                // 1. Tính tổng số dư các ví
                string sqlSoDu = "SELECT ISNULL(SUM(SoDuHienTai), 0) FROM ViTien";
                DataTable dtSoDu = Database.GetData(sqlSoDu);
                if (dtSoDu.Rows.Count > 0 && dtSoDu.Rows[0][0] != DBNull.Value)
                    lblTongSoDu.Text = Convert.ToDecimal(dtSoDu.Rows[0][0]).ToString("N0") + " VNĐ";

                // 2. Tính tổng Thu tháng này (dùng GETDATE() cho SQL Server)
                string sqlThu = @"SELECT ISNULL(SUM(g.SoTien), 0) FROM GiaoDich g 
                          JOIN DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc 
                          WHERE (d.LoaiDanhMuc LIKE N'%Thu%') 
                            AND MONTH(g.NgayThucHien) = MONTH(GETDATE()) 
                            AND YEAR(g.NgayThucHien) = YEAR(GETDATE())";
                DataTable dtThu = Database.GetData(sqlThu);
                if (dtThu.Rows.Count > 0 && dtThu.Rows[0][0] != DBNull.Value)
                    lblTongThuThang.Text = Convert.ToDecimal(dtThu.Rows[0][0]).ToString("N0") + " VNĐ";

                // 3. Tính tổng Chi tháng này (dùng GETDATE() cho SQL Server)
                string sqlChi = @"SELECT ISNULL(SUM(g.SoTien), 0) FROM GiaoDich g 
                          JOIN DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc 
                          WHERE (d.LoaiDanhMuc LIKE N'%Chi%') 
                            AND MONTH(g.NgayThucHien) = MONTH(GETDATE()) 
                            AND YEAR(g.NgayThucHien) = YEAR(GETDATE())";
                DataTable dtChi = Database.GetData(sqlChi);
                if (dtChi.Rows.Count > 0 && dtChi.Rows[0][0] != DBNull.Value)
                    lblTongChiThang.Text = Convert.ToDecimal(dtChi.Rows[0][0]).ToString("N0") + " VNĐ";

                // 4. Lấy 5 giao dịch gần nhất (dùng TOP 5 thay cho LIMIT 5 của MySQL)
                string sqlRecent = @"SELECT TOP 5 g.MaGiaoDich AS [Mã GD], g.NgayThucHien AS [Ngày], 
                                    v.TenVi AS [Ví], d.TenDanhMuc AS [Danh Mục], 
                                    g.SoTien AS [Số Tiền], g.GhiChu AS [Ghi Chú]
                             FROM GiaoDich g 
                             LEFT JOIN ViTien v ON g.MaVi = v.MaVi 
                             LEFT JOIN DanhMuc d ON g.MaDanhMuc = d.MaDanhMuc 
                             ORDER BY g.NgayThucHien DESC";
                dgvGiaoDichGanDay.DataSource = Database.GetData(sqlRecent);
            }
            catch { }
        }
    }
}