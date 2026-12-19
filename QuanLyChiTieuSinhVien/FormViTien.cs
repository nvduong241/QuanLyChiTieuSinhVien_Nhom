using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyChiTieuSinhVien
{
    /// <summary>
    /// Form quản lý Ví tiền và Danh mục thu/chi.
    /// Giao diện được dựng hoàn toàn bằng code nên chỉ cần thêm 1 file này vào project
    /// (Add > Existing Item), không cần file Designer.
    /// Có thể nhúng vào pnlContent của FormMain qua OpenChildForm().
    /// </summary>
    public class FormViTien : Form
    {
        private static readonly CultureInfo VN = new CultureInfo("vi-VN");
        private readonly Color mauChinh = Color.FromArgb(0, 120, 215);
        private readonly Color mauXanh = Color.FromArgb(40, 167, 69);
        private readonly Color mauDo = Color.FromArgb(220, 53, 69);
        private readonly Color mauXam = Color.FromArgb(108, 117, 125);

        private TabControl tabMain;

        // ---------- Tab Ví tiền ----------
        private TextBox txtTimVi, txtTenVi, txtSoDu;
        private ComboBox cboLoaiVi;
        private DataGridView dgvVi;
        private Label lblTongSoDu;
        private int maViDangChon = -1;

        // ---------- Tab Danh mục ----------
        private TextBox txtTimDM, txtTenDM;
        private ComboBox cboLocLoaiDM, cboLoaiDM;
        private DataGridView dgvDM;
        private int maDMDangChon = -1;

        public FormViTien()
        {
            Text = "Quản lý Ví tiền & Danh mục";
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.White;
            ClientSize = new Size(960, 600);
            StartPosition = FormStartPosition.CenterScreen;

            BuildUi();
            Load += FormViTien_Load;
        }

        private void FormViTien_Load(object sender, EventArgs e)
        {
            try
            {
                LoadVi();
                LoadDanhMuc();
            }
            catch (Exception ex)
            {
                HienLoi("Không kết nối được cơ sở dữ liệu.\nKiểm tra MySQL đã chạy và chuỗi kết nối trong Database.cs.", ex);
            }
        }

        // =====================================================
        //  DỰNG GIAO DIỆN
        // =====================================================

        private void BuildUi()
        {
            tabMain = new TabControl { Dock = DockStyle.Fill };

            TabPage tabVi = new TabPage("Ví tiền");
            TabPage tabDM = new TabPage("Danh mục thu/chi");
            BuildTabVi(tabVi);
            BuildTabDanhMuc(tabDM);

            tabMain.TabPages.Add(tabVi);
            tabMain.TabPages.Add(tabDM);
            Controls.Add(tabMain);
        }

        private void BuildTabVi(TabPage page)
        {
            // Lưới dữ liệu (Fill) - thêm đầu tiên để docking đúng thứ tự
            dgvVi = TaoLuoi();
            dgvVi.SelectionChanged += DgvVi_SelectionChanged;

            // Khu nhập liệu (Bottom)
            Panel pnlInput = new Panel { Dock = DockStyle.Bottom, Height = 135 };
            pnlInput.Controls.Add(TaoNhan("Tên ví", 12, 12));
            txtTenVi = TaoOText(12, 36, 270);
            pnlInput.Controls.Add(txtTenVi);

            pnlInput.Controls.Add(TaoNhan("Loại ví", 300, 12));
            cboLoaiVi = TaoCombo(300, 36, 190, "Tiền mặt", "Ngân hàng", "Ví điện tử");
            pnlInput.Controls.Add(cboLoaiVi);

            pnlInput.Controls.Add(TaoNhan("Số dư (VNĐ)", 510, 12));
            txtSoDu = TaoOText(510, 36, 190);
            txtSoDu.TextAlign = HorizontalAlignment.Right;
            pnlInput.Controls.Add(txtSoDu);

            pnlInput.Controls.Add(TaoNut("Thêm", 12, 84, mauXanh, ThemVi));
            pnlInput.Controls.Add(TaoNut("Sửa", 122, 84, mauChinh, SuaVi));
            pnlInput.Controls.Add(TaoNut("Xóa", 232, 84, mauDo, XoaVi));
            pnlInput.Controls.Add(TaoNut("Làm mới", 342, 84, mauXam, LamMoiVi));

            // Thanh tìm kiếm (Top)
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 50 };
            pnlTop.Controls.Add(TaoNhan("Tìm kiếm:", 12, 15));
            txtTimVi = TaoOText(95, 11, 280);
            txtTimVi.TextChanged += (s, e) => LoadVi();
            pnlTop.Controls.Add(txtTimVi);

            lblTongSoDu = new Label
            {
                Dock = DockStyle.Right,
                Width = 340,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = mauChinh
            };
            pnlTop.Controls.Add(lblTongSoDu);

            page.Controls.Add(dgvVi);
            page.Controls.Add(pnlInput);
            page.Controls.Add(pnlTop);
        }

        private void BuildTabDanhMuc(TabPage page)
        {
            dgvDM = TaoLuoi();
            dgvDM.SelectionChanged += DgvDM_SelectionChanged;

            Panel pnlInput = new Panel { Dock = DockStyle.Bottom, Height = 135 };
            pnlInput.Controls.Add(TaoNhan("Tên danh mục", 12, 12));
            txtTenDM = TaoOText(12, 36, 270);
            pnlInput.Controls.Add(txtTenDM);

            pnlInput.Controls.Add(TaoNhan("Loại", 300, 12));
            cboLoaiDM = TaoCombo(300, 36, 190, "Chi", "Thu");
            pnlInput.Controls.Add(cboLoaiDM);

            pnlInput.Controls.Add(TaoNut("Thêm", 12, 84, mauXanh, ThemDM));
            pnlInput.Controls.Add(TaoNut("Sửa", 122, 84, mauChinh, SuaDM));
            pnlInput.Controls.Add(TaoNut("Xóa", 232, 84, mauDo, XoaDM));
            pnlInput.Controls.Add(TaoNut("Làm mới", 342, 84, mauXam, LamMoiDM));

            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 50 };
            pnlTop.Controls.Add(TaoNhan("Tìm kiếm:", 12, 15));
            txtTimDM = TaoOText(95, 11, 240);
            txtTimDM.TextChanged += (s, e) => LoadDanhMuc();
            pnlTop.Controls.Add(txtTimDM);

            pnlTop.Controls.Add(TaoNhan("Lọc loại:", 360, 15));
            cboLocLoaiDM = TaoCombo(435, 11, 130, "Tất cả", "Thu", "Chi");
            cboLocLoaiDM.SelectedIndexChanged += (s, e) => LoadDanhMuc();
            pnlTop.Controls.Add(cboLocLoaiDM);

            page.Controls.Add(dgvDM);
            page.Controls.Add(pnlInput);
            page.Controls.Add(pnlTop);
        }

        // ---------- Hàm tạo control dùng chung ----------

        private static Label TaoNhan(string text, int x, int y)
        {
            return new Label { Text = text, Left = x, Top = y, AutoSize = true };
        }

        private static TextBox TaoOText(int x, int y, int w)
        {
            return new TextBox { Left = x, Top = y, Width = w };
        }

        private static ComboBox TaoCombo(int x, int y, int w, params string[] items)
        {
            ComboBox c = new ComboBox
            {
                Left = x,
                Top = y,
                Width = w,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            c.Items.AddRange(items);
            c.SelectedIndex = 0;
            return c;
        }

        private static Button TaoNut(string text, int x, int y, Color mau, EventHandler onClick)
        {
            Button b = new Button
            {
                Text = text,
                Left = x,
                Top = y,
                Width = 100,
                Height = 36,
                BackColor = mau,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += onClick;
            return b;
        }

        private static DataGridView TaoLuoi()
        {
            DataGridView g = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 120, 215);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            g.ColumnHeadersHeight = 34;
            g.RowTemplate.Height = 30;
            return g;
        }

        // =====================================================
        //  TIỆN ÍCH
        // =====================================================

        /// <summary>Đọc số tiền: cho phép gõ 1500000 hoặc 1.500.000. Để trống = 0. Không cho số âm.</summary>
        private static bool TryParseTien(string s, out decimal value)
        {
            value = 0;
            s = (s ?? "").Trim();
            if (s.Length == 0) return true;

            string digits = s.Replace(".", "").Replace(",", "").Replace(" ", "");
            if (digits.Length == 0 || digits.Length > 15) return false;
            if (!digits.All(char.IsDigit)) return false;

            return decimal.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out value);
        }

        private void CanhBao(string noiDung, Control focus)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (focus != null) focus.Focus();
        }

        private void ThongBao(string noiDung)
        {
            MessageBox.Show(noiDung, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void HienLoi(string noiDung, Exception ex)
        {
            MessageBox.Show(noiDung + "\n\nChi tiết: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // =====================================================
        //  TAB VÍ TIỀN
        // =====================================================

        private void LoadVi()
        {
            DataTable dt = ViTienDAL.TimVi(txtTimVi.Text);
            dgvVi.DataSource = dt;

            dgvVi.Columns["MaVi"].HeaderText = "Mã ví";
            dgvVi.Columns["TenVi"].HeaderText = "Tên ví";
            dgvVi.Columns["LoaiVi"].HeaderText = "Loại ví";
            dgvVi.Columns["SoDu"].HeaderText = "Số dư (VNĐ)";
            dgvVi.Columns["SoDu"].DefaultCellStyle.Format = "N0";
            dgvVi.Columns["SoDu"].DefaultCellStyle.FormatProvider = VN;
            dgvVi.Columns["SoDu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvVi.Columns["MaVi"].FillWeight = 40;

            dgvVi.ClearSelection();
            maViDangChon = -1;

            object tong = dt.Compute("SUM(SoDu)", "");
            decimal tongSoDu = (tong == DBNull.Value) ? 0 : Convert.ToDecimal(tong);
            lblTongSoDu.Text = "Tổng số dư: " + tongSoDu.ToString("N0", VN) + " đ";
        }

        private void DgvVi_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVi.SelectedRows.Count == 0) return;

            DataGridViewRow row = dgvVi.SelectedRows[0];
            maViDangChon = Convert.ToInt32(row.Cells["MaVi"].Value);
            txtTenVi.Text = Convert.ToString(row.Cells["TenVi"].Value);
            cboLoaiVi.SelectedItem = Convert.ToString(row.Cells["LoaiVi"].Value);
            txtSoDu.Text = Convert.ToDecimal(row.Cells["SoDu"].Value).ToString("N0", VN);
        }

        private void XoaOTextVi()
        {
            maViDangChon = -1;
            txtTenVi.Clear();
            txtSoDu.Clear();
            cboLoaiVi.SelectedIndex = 0;
        }

        /// <summary>Kiểm tra dữ liệu nhập của ví. Trả về false nếu không hợp lệ.</summary>
        private bool DocDuLieuVi(out string ten, out string loai, out decimal soDu)
        {
            ten = txtTenVi.Text.Trim();
            loai = Convert.ToString(cboLoaiVi.SelectedItem);
            soDu = 0;

            if (ten.Length == 0)
            {
                CanhBao("Vui lòng nhập tên ví.", txtTenVi);
                return false;
            }
            if (ten.Length > 100)
            {
                CanhBao("Tên ví tối đa 100 ký tự.", txtTenVi);
                return false;
            }
            if (!TryParseTien(txtSoDu.Text, out soDu))
            {
                CanhBao("Số dư không hợp lệ. Chỉ nhập số không âm, ví dụ: 1500000.", txtSoDu);
                return false;
            }
            return true;
        }

        private void ThemVi(object sender, EventArgs e)
        {
            string ten, loai;
            decimal soDu;
            if (!DocDuLieuVi(out ten, out loai, out soDu)) return;

            try
            {
                if (ViTienDAL.TonTaiTenVi(ten, -1))
                {
                    CanhBao("Tên ví \"" + ten + "\" đã tồn tại.", txtTenVi);
                    return;
                }
                ViTienDAL.ThemVi(ten, loai, soDu);
                ThongBao("Thêm ví thành công.");
                XoaOTextVi();
                LoadVi();
            }
            catch (Exception ex)
            {
                HienLoi("Không thêm được ví.", ex);
            }
        }

        private void SuaVi(object sender, EventArgs e)
        {
            if (maViDangChon < 0)
            {
                CanhBao("Vui lòng chọn một ví trong danh sách để sửa.", dgvVi);
                return;
            }

            string ten, loai;
            decimal soDu;
            if (!DocDuLieuVi(out ten, out loai, out soDu)) return;

            try
            {
                if (ViTienDAL.TonTaiTenVi(ten, maViDangChon))
                {
                    CanhBao("Tên ví \"" + ten + "\" đã tồn tại.", txtTenVi);
                    return;
                }
                ViTienDAL.SuaVi(maViDangChon, ten, loai, soDu);
                ThongBao("Cập nhật ví thành công.");
                XoaOTextVi();
                LoadVi();
            }
            catch (Exception ex)
            {
                HienLoi("Không sửa được ví.", ex);
            }
        }

        private void XoaVi(object sender, EventArgs e)
        {
            if (maViDangChon < 0)
            {
                CanhBao("Vui lòng chọn một ví trong danh sách để xóa.", dgvVi);
                return;
            }

            try
            {
                int soGiaoDich = ViTienDAL.DemGiaoDichTheoVi(maViDangChon);
                if (soGiaoDich > 0)
                {
                    MessageBox.Show(
                        "Ví này đang có " + soGiaoDich + " giao dịch nên không thể xóa.\n" +
                        "Hãy xóa hoặc chuyển các giao dịch đó sang ví khác trước.",
                        "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult kq = MessageBox.Show(
                    "Bạn có chắc muốn xóa ví \"" + txtTenVi.Text + "\"?",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (kq != DialogResult.Yes) return;

                ViTienDAL.XoaVi(maViDangChon);
                ThongBao("Đã xóa ví.");
                XoaOTextVi();
                LoadVi();
            }
            catch (Exception ex)
            {
                HienLoi("Không xóa được ví.", ex);
            }
        }

        private void LamMoiVi(object sender, EventArgs e)
        {
            XoaOTextVi();
            txtTimVi.Clear();
            LoadVi();
        }

        // =====================================================
        //  TAB DANH MỤC
        // =====================================================

        private string LayLoaiLoc()
        {
            string loc = Convert.ToString(cboLocLoaiDM.SelectedItem);
            return loc == "Tất cả" ? "" : loc;
        }

        private void LoadDanhMuc()
        {
            DataTable dt = ViTienDAL.TimDanhMuc(txtTimDM.Text, LayLoaiLoc());
            dgvDM.DataSource = dt;

            dgvDM.Columns["MaDanhMuc"].HeaderText = "Mã danh mục";
            dgvDM.Columns["TenDanhMuc"].HeaderText = "Tên danh mục";
            dgvDM.Columns["LoaiDanhMuc"].HeaderText = "Loại";
            dgvDM.Columns["MaDanhMuc"].FillWeight = 40;
            dgvDM.Columns["LoaiDanhMuc"].FillWeight = 40;

            dgvDM.ClearSelection();
            maDMDangChon = -1;
        }

        private void DgvDM_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDM.SelectedRows.Count == 0) return;

            DataGridViewRow row = dgvDM.SelectedRows[0];
            maDMDangChon = Convert.ToInt32(row.Cells["MaDanhMuc"].Value);
            txtTenDM.Text = Convert.ToString(row.Cells["TenDanhMuc"].Value);
            cboLoaiDM.SelectedItem = Convert.ToString(row.Cells["LoaiDanhMuc"].Value);
        }

        private void XoaOTextDM()
        {
            maDMDangChon = -1;
            txtTenDM.Clear();
            cboLoaiDM.SelectedIndex = 0;
        }

        private bool DocDuLieuDM(out string ten, out string loai)
        {
            ten = txtTenDM.Text.Trim();
            loai = Convert.ToString(cboLoaiDM.SelectedItem);

            if (ten.Length == 0)
            {
                CanhBao("Vui lòng nhập tên danh mục.", txtTenDM);
                return false;
            }
            if (ten.Length > 100)
            {
                CanhBao("Tên danh mục tối đa 100 ký tự.", txtTenDM);
                return false;
            }
            return true;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // FormViTien
            // 
            this.ClientSize = new System.Drawing.Size(1355, 733);
            this.Name = "FormViTien";
            this.ResumeLayout(false);

        }

        private void ThemDM(object sender, EventArgs e)
        {
            string ten, loai;
            if (!DocDuLieuDM(out ten, out loai)) return;

            try
            {
                if (ViTienDAL.TonTaiDanhMuc(ten, loai, -1))
                {
                    CanhBao("Danh mục \"" + ten + "\" (" + loai + ") đã tồn tại.", txtTenDM);
                    return;
                }
                ViTienDAL.ThemDanhMuc(ten, loai);
                ThongBao("Thêm danh mục thành công.");
                XoaOTextDM();
                LoadDanhMuc();
            }
            catch (Exception ex)
            {
                HienLoi("Không thêm được danh mục.", ex);
            }
        }

        private void SuaDM(object sender, EventArgs e)
        {
            if (maDMDangChon < 0)
            {
                CanhBao("Vui lòng chọn một danh mục trong danh sách để sửa.", dgvDM);
                return;
            }

            string ten, loai;
            if (!DocDuLieuDM(out ten, out loai)) return;

            try
            {
                if (ViTienDAL.TonTaiDanhMuc(ten, loai, maDMDangChon))
                {
                    CanhBao("Danh mục \"" + ten + "\" (" + loai + ") đã tồn tại.", txtTenDM);
                    return;
                }
                ViTienDAL.SuaDanhMuc(maDMDangChon, ten, loai);
                ThongBao("Cập nhật danh mục thành công.");
                XoaOTextDM();
                LoadDanhMuc();
            }
            catch (Exception ex)
            {
                HienLoi("Không sửa được danh mục.", ex);
            }
        }

        private void XoaDM(object sender, EventArgs e)
        {
            if (maDMDangChon < 0)
            {
                CanhBao("Vui lòng chọn một danh mục trong danh sách để xóa.", dgvDM);
                return;
            }

            try
            {
                int soGD = ViTienDAL.DemGiaoDichTheoDanhMuc(maDMDangChon);
                int soHM = ViTienDAL.DemHanMucTheoDanhMuc(maDMDangChon);
                if (soGD > 0 || soHM > 0)
                {
                    MessageBox.Show(
                        "Danh mục này đang được sử dụng (" + soGD + " giao dịch, " + soHM + " hạn mức) nên không thể xóa.",
                        "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult kq = MessageBox.Show(
                    "Bạn có chắc muốn xóa danh mục \"" + txtTenDM.Text + "\"?",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (kq != DialogResult.Yes) return;

                ViTienDAL.XoaDanhMuc(maDMDangChon);
                ThongBao("Đã xóa danh mục.");
                XoaOTextDM();
                LoadDanhMuc();
            }
            catch (Exception ex)
            {
                HienLoi("Không xóa được danh mục.", ex);
            }
        }

        private void LamMoiDM(object sender, EventArgs e)
        {
            XoaOTextDM();
            txtTimDM.Clear();
            cboLocLoaiDM.SelectedIndex = 0;
            LoadDanhMuc();
        }
    }
}
