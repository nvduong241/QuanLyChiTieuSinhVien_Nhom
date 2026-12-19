using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyChiTieuSinhVien
{
    /// <summary>
    /// Lớp truy xuất dữ liệu cho màn hình Báo cáo / Thống kê (người phụ trách: Kiên).
    /// Dùng câu lệnh có tham số (SqlParameter) nên không bị lỗi SQL Injection.
    /// </summary>
    public class ThongKeDAL
    {
        private const string LOAI_CHI = "Chi tiêu";
        private const string LOAI_THU = "Thu nhập";

        // Giống GiaoDichDAL: nếu Database.cs trỏ tới máy khác thì tự chuyển sang .\SQLEXPRESS,
        // nhờ vậy mỗi thành viên chạy trên máy mình mà không phải sửa Database.cs.
        private SqlConnection GetConnection()
        {
            string teamConnStr;
            using (SqlConnection tempConn = Database.GetConnection())
            {
                teamConnStr = tempConn.ConnectionString;
            }

            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(teamConnStr);
            string dataSource = (builder.DataSource ?? string.Empty).Trim();

            bool isCurrentMachine =
                dataSource.Equals(Environment.MachineName, StringComparison.OrdinalIgnoreCase)
                || dataSource.StartsWith(Environment.MachineName + @"\", StringComparison.OrdinalIgnoreCase)
                || dataSource.Equals(".", StringComparison.OrdinalIgnoreCase)
                || dataSource.StartsWith(@".\", StringComparison.OrdinalIgnoreCase)
                || dataSource.StartsWith("(local)", StringComparison.OrdinalIgnoreCase)
                || dataSource.StartsWith("localhost", StringComparison.OrdinalIgnoreCase)
                || dataSource.StartsWith("(localdb)", StringComparison.OrdinalIgnoreCase);

            if (!isCurrentMachine)
            {
                builder.DataSource = @".\SQLEXPRESS";
                return new SqlConnection(builder.ConnectionString);
            }

            return new SqlConnection(teamConnStr);
        }

        // Danh sách ví (có dòng "Tất cả ví" ở đầu) để đổ vào ComboBox lọc
        public DataTable GetDanhSachViLoc()
        {
            DataTable dt = ExecuteQuery("SELECT MaVi, TenVi FROM dbo.ViTien ORDER BY MaVi");
            DataRow all = dt.NewRow();
            all["MaVi"] = 0;
            all["TenVi"] = "-- Tất cả ví --";
            dt.Rows.InsertAt(all, 0);
            return dt;
        }

        // Các năm có phát sinh giao dịch (luôn có năm hiện tại)
        public DataTable GetDanhSachNam()
        {
            DataTable dt = ExecuteQuery(
                "SELECT DISTINCT YEAR(NgayThucHien) AS Nam FROM dbo.GiaoDich ORDER BY Nam DESC");

            bool coNamHienTai = false;
            foreach (DataRow r in dt.Rows)
                if (Convert.ToInt32(r["Nam"]) == DateTime.Now.Year) { coNamHienTai = true; break; }

            if (!coNamHienTai)
            {
                DataRow row = dt.NewRow();
                row["Nam"] = DateTime.Now.Year;
                dt.Rows.InsertAt(row, 0);
            }
            return dt;
        }

        // Tổng thu / tổng chi trong khoảng thời gian (dùng cho các ô tổng quan)
        // thang = 0 -> cả năm. maVi = 0 -> tất cả ví.
        public void GetTongQuan(int nam, int thang, int maVi, out decimal tongThu, out decimal tongChi)
        {
            string query = @"
                SELECT
                    ISNULL(SUM(CASE WHEN dm.LoaiDanhMuc = @LoaiThu THEN gd.SoTien END), 0) AS TongThu,
                    ISNULL(SUM(CASE WHEN dm.LoaiDanhMuc = @LoaiChi THEN gd.SoTien END), 0) AS TongChi
                FROM dbo.GiaoDich gd
                INNER JOIN dbo.DanhMuc dm ON gd.MaDanhMuc = dm.MaDanhMuc
                WHERE YEAR(gd.NgayThucHien) = @Nam
                  AND (@Thang = 0 OR MONTH(gd.NgayThucHien) = @Thang)
                  AND (@MaVi = 0 OR gd.MaVi = @MaVi)";

            DataTable dt = ExecuteQuery(query, ThamSoLoc(nam, thang, maVi));
            tongThu = Convert.ToDecimal(dt.Rows[0]["TongThu"]);
            tongChi = Convert.ToDecimal(dt.Rows[0]["TongChi"]);
        }

        // Biểu đồ tròn: tổng chi tiêu theo từng danh mục (cột: TenDanhMuc, TongTien)
        public DataTable GetChiTieuTheoDanhMuc(int nam, int thang, int maVi)
        {
            string query = @"
                SELECT dm.TenDanhMuc, SUM(gd.SoTien) AS TongTien
                FROM dbo.GiaoDich gd
                INNER JOIN dbo.DanhMuc dm ON gd.MaDanhMuc = dm.MaDanhMuc
                WHERE dm.LoaiDanhMuc = @LoaiChi
                  AND YEAR(gd.NgayThucHien) = @Nam
                  AND (@Thang = 0 OR MONTH(gd.NgayThucHien) = @Thang)
                  AND (@MaVi = 0 OR gd.MaVi = @MaVi)
                GROUP BY dm.TenDanhMuc
                ORDER BY SUM(gd.SoTien) DESC";

            return ExecuteQuery(query, ThamSoLoc(nam, thang, maVi));
        }

        // Biểu đồ cột: thu / chi của 12 tháng trong năm (luôn trả đủ 12 dòng: Thang, TongThu, TongChi)
        public DataTable GetThuChiTheoThang(int nam, int maVi)
        {
            string query = @"
                SELECT
                    MONTH(gd.NgayThucHien) AS Thang,
                    SUM(CASE WHEN dm.LoaiDanhMuc = @LoaiThu THEN gd.SoTien ELSE 0 END) AS TongThu,
                    SUM(CASE WHEN dm.LoaiDanhMuc = @LoaiChi THEN gd.SoTien ELSE 0 END) AS TongChi
                FROM dbo.GiaoDich gd
                INNER JOIN dbo.DanhMuc dm ON gd.MaDanhMuc = dm.MaDanhMuc
                WHERE YEAR(gd.NgayThucHien) = @Nam
                  AND (@MaVi = 0 OR gd.MaVi = @MaVi)
                GROUP BY MONTH(gd.NgayThucHien)";

            DataTable raw = ExecuteQuery(query, ThamSoLoc(nam, 0, maVi));

            DataTable kq = new DataTable();
            kq.Columns.Add("Thang", typeof(int));
            kq.Columns.Add("TongThu", typeof(decimal));
            kq.Columns.Add("TongChi", typeof(decimal));

            for (int m = 1; m <= 12; m++)
            {
                decimal thu = 0, chi = 0;
                DataRow[] found = raw.Select("Thang = " + m);
                if (found.Length > 0)
                {
                    thu = Convert.ToDecimal(found[0]["TongThu"]);
                    chi = Convert.ToDecimal(found[0]["TongChi"]);
                }
                kq.Rows.Add(m, thu, chi);
            }
            return kq;
        }

        // Chi tiết giao dịch theo bộ lọc (dùng khi xuất báo cáo Excel)
        public DataTable GetChiTietGiaoDich(int nam, int thang, int maVi)
        {
            string query = @"
                SELECT
                    gd.NgayThucHien AS [Ngày],
                    dm.LoaiDanhMuc AS [Loại],
                    dm.TenDanhMuc AS [Danh mục],
                    v.TenVi AS [Ví],
                    gd.SoTien AS [Số tiền],
                    gd.HinhThucThanhToan AS [Hình thức],
                    gd.GhiChu AS [Ghi chú]
                FROM dbo.GiaoDich gd
                INNER JOIN dbo.DanhMuc dm ON gd.MaDanhMuc = dm.MaDanhMuc
                INNER JOIN dbo.ViTien v ON gd.MaVi = v.MaVi
                WHERE YEAR(gd.NgayThucHien) = @Nam
                  AND (@Thang = 0 OR MONTH(gd.NgayThucHien) = @Thang)
                  AND (@MaVi = 0 OR gd.MaVi = @MaVi)
                ORDER BY gd.NgayThucHien DESC, gd.MaGiaoDich DESC";

            return ExecuteQuery(query, ThamSoLoc(nam, thang, maVi));
        }

        // ---------------------------------------------------------------
        private static SqlParameter[] ThamSoLoc(int nam, int thang, int maVi)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@Nam", SqlDbType.Int) { Value = nam },
                new SqlParameter("@Thang", SqlDbType.Int) { Value = thang },
                new SqlParameter("@MaVi", SqlDbType.Int) { Value = maVi },
                new SqlParameter("@LoaiThu", SqlDbType.NVarChar, 20) { Value = LOAI_THU },
                new SqlParameter("@LoaiChi", SqlDbType.NVarChar, 20) { Value = LOAI_CHI }
            };
        }

        private DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }
    }
}
