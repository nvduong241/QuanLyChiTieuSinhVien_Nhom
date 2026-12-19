using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuanLyChiTieuSinhVien
{
    public partial class FormGiaoDich : Form
    {
        private readonly GiaoDichDAL dal = new GiaoDichDAL();
        private int selectedMaGiaoDich = -1;
        private string currentImageRelativePath = null;
        private string selectedSourceImagePath = null;

        public FormGiaoDich()
        {
            InitializeComponent();
            this.AutoScroll = true; // Nếu màn hình nhỏ sẽ tự hiện thanh cuộn, KHÔNG bao giờ mất nút
                                    // Nếu bên trái có Panel chứa ô nhập, mở comment dòng dưới và sửa đúng tên:
                                    // pnlNhapLieu.AutoScroll = true;

            // Khóa bảng giao dịch tự giãn đều 4 phía:
            dgvGiaoDich.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvGiaoDich.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Đẩy dòng Tổng Thu / Tổng Chi / Chênh lệch xuống sát đáy bên phải, ngang hàng với 2 nút Xóa / Làm mới
            lblTongKet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTongKet.Top = this.ClientSize.Height - lblTongKet.Height - 18;
            lblTongKet.Left = dgvGiaoDich.Left;
            lblTongKet.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        private void FormGiaoDich_Load(object sender, EventArgs e)
        {
            try
            {
                dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                dtpDenNgay.Value = DateTime.Now;
                cboHinhThucTT.SelectedIndex = 0;

                LoadComboBoxVi();
                LoadComboBoxDanhMucNhap();
                LoadComboBoxDanhMucLoc();
                LoadDanhSachGiaoDich();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu ban đầu: " + ex.Message, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboBoxVi()
        {
            object oldLocVi = cboLocVi.SelectedValue;

            DataTable dtViNhap = dal.GetDanhSachVi();
            cboVi.DataSource = dtViNhap;
            cboVi.DisplayMember = "HienThiVi";
            cboVi.ValueMember = "MaVi";

            DataTable dtViLoc = dal.GetDanhSachVi();
            DataRow rowAll = dtViLoc.NewRow();
            rowAll["MaVi"] = 0;
            rowAll["TenVi"] = "-- Tất cả ví --";
            rowAll["LoaiVi"] = "";
            rowAll["SoDuHienTai"] = 0;
            rowAll["HienThiVi"] = "-- Tất cả ví --";
            dtViLoc.Rows.InsertAt(rowAll, 0);

            cboLocVi.DataSource = dtViLoc;
            cboLocVi.DisplayMember = "TenVi";
            cboLocVi.ValueMember = "MaVi";

            if (oldLocVi != null && int.TryParse(oldLocVi.ToString(), out int oldId))
                cboLocVi.SelectedValue = oldId;
        }

        private void LoadComboBoxDanhMucNhap()
        {
            string loaiDanhMuc = radThu.Checked ? "Thu nhập" : "Chi tiêu";
            cboDanhMuc.DataSource = dal.GetDanhSachDanhMuc(loaiDanhMuc);
            cboDanhMuc.DisplayMember = "TenDanhMuc";
            cboDanhMuc.ValueMember = "MaDanhMuc";
        }

        private void LoadComboBoxDanhMucLoc()
        {
            DataTable dtDM = dal.GetDanhSachDanhMuc();
            DataRow rowAll = dtDM.NewRow();
            rowAll["MaDanhMuc"] = 0;
            rowAll["TenDanhMuc"] = "-- Tất cả danh mục --";
            rowAll["LoaiDanhMuc"] = "";
            dtDM.Rows.InsertAt(rowAll, 0);

            cboLocDanhMuc.DataSource = dtDM;
            cboLocDanhMuc.DisplayMember = "TenDanhMuc";
            cboLocDanhMuc.ValueMember = "MaDanhMuc";
        }

        private void LoadDanhSachGiaoDich()
        {
            DateTime? tuNgay = chkLocNgay.Checked ? (DateTime?)dtpTuNgay.Value.Date : null;
            DateTime? denNgay = chkLocNgay.Checked ? (DateTime?)dtpDenNgay.Value.Date : null;

            int? maVi = null;
            if (int.TryParse(cboLocVi.SelectedValue?.ToString(), out int viId) && viId > 0)
                maVi = viId;

            int? maDanhMuc = null;
            if (int.TryParse(cboLocDanhMuc.SelectedValue?.ToString(), out int dmId) && dmId > 0)
                maDanhMuc = dmId;

            DataTable dt = dal.GetDanhSachGiaoDich(tuNgay, denNgay, maVi, maDanhMuc);
            dgvGiaoDich.DataSource = dt;

            FormatDataGridView();
            TinhTongThuChi(dt);
        }

        private void FormatDataGridView()
        {
            if (dgvGiaoDich.Columns.Count == 0) return;

            dgvGiaoDich.Columns["MaGiaoDich"].HeaderText = "Mã GD";
            dgvGiaoDich.Columns["MaGiaoDich"].Width = 60;
            dgvGiaoDich.Columns["NgayThucHien"].HeaderText = "Ngày thực hiện";
            dgvGiaoDich.Columns["NgayThucHien"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvGiaoDich.Columns["LoaiDanhMuc"].HeaderText = "Loại";
            dgvGiaoDich.Columns["LoaiDanhMuc"].Width = 80;
            dgvGiaoDich.Columns["TenDanhMuc"].HeaderText = "Danh mục";
            dgvGiaoDich.Columns["TenVi"].HeaderText = "Ví tiền";
            dgvGiaoDich.Columns["SoTien"].HeaderText = "Số tiền (VNĐ)";
            dgvGiaoDich.Columns["SoTien"].DefaultCellStyle.Format = "N0";
            dgvGiaoDich.Columns["SoTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvGiaoDich.Columns["HinhThucThanhToan"].HeaderText = "Hình thức TT";
            dgvGiaoDich.Columns["GhiChu"].HeaderText = "Ghi chú";

            dgvGiaoDich.Columns["AnhHoaDon"].Visible = false;
            dgvGiaoDich.Columns["MaVi"].Visible = false;
            dgvGiaoDich.Columns["MaDanhMuc"].Visible = false;
        }

        private void TinhTongThuChi(DataTable dt)
        {
            decimal tongThu = 0, tongChi = 0;
            foreach (DataRow row in dt.Rows)
            {
                decimal soTien = Convert.ToDecimal(row["SoTien"]);
                if (row["LoaiDanhMuc"].ToString() == "Thu nhập")
                    tongThu += soTien;
                else
                    tongChi += soTien;
            }
            lblTongKet.Text = $"Tổng Thu: {tongThu:N0} đ   |   Tổng Chi: {tongChi:N0} đ   |   Chênh lệch: {(tongThu - tongChi):N0} đ";
        }

        private void dgvGiaoDich_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string colName = dgvGiaoDich.Columns[e.ColumnIndex].Name;
            if (colName == "SoTien" || colName == "LoaiDanhMuc")
            {
                string loai = dgvGiaoDich.Rows[e.RowIndex].Cells["LoaiDanhMuc"].Value?.ToString();
                e.CellStyle.ForeColor = (loai == "Thu nhập") ? Color.SeaGreen : Color.Crimson;
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }
        }

        private void radLoaiGD_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rad = sender as RadioButton;
            if (rad != null && rad.Checked)
            {
                LoadComboBoxDanhMucNhap();
            }
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn ảnh hóa đơn giao dịch";
                ofd.Filter = "File ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedSourceImagePath = ofd.FileName;
                    HienThiAnhKhongKhoaFile(selectedSourceImagePath);
                }
            }
        }

        private void btnXoaAnh_Click(object sender, EventArgs e)
        {
            selectedSourceImagePath = null;
            currentImageRelativePath = null;
            GiaiPhongAnhHienTai();
        }

        private string LuuAnhHoaDon()
        {
            if (string.IsNullOrEmpty(selectedSourceImagePath))
                return currentImageRelativePath;

            string folderPath = Path.Combine(Application.StartupPath, "HoaDon");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string ext = Path.GetExtension(selectedSourceImagePath);
            string fileName = $"HD_{DateTime.Now:yyyyMMdd_HHmmss_fff}{ext}";
            string destFullPath = Path.Combine(folderPath, fileName);

            File.Copy(selectedSourceImagePath, destFullPath, true);
            return Path.Combine("HoaDon", fileName);
        }

        private void GiaiPhongAnhHienTai()
        {
            if (picHoaDon.Image != null)
            {
                Image oldImg = picHoaDon.Image;
                picHoaDon.Image = null;
                oldImg.Dispose();
            }
        }

        private void HienThiAnhKhongKhoaFile(string fullPath)
        {
            GiaiPhongAnhHienTai();
            if (string.IsNullOrEmpty(fullPath) || !File.Exists(fullPath))
                return;

            byte[] bytes = File.ReadAllBytes(fullPath);
            using (MemoryStream ms = new MemoryStream(bytes))
            {
                picHoaDon.Image = Image.FromStream(ms);
            }
        }

        private bool ValidateInput(out decimal soTien)
        {
            soTien = 0;
            if (cboVi.SelectedValue == null || cboDanhMuc.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ Ví tiền và Danh mục!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!decimal.TryParse(txtSoTien.Text.Trim().Replace(",", "").Replace(".", ""), out soTien) || soTien <= 0)
            {
                MessageBox.Show("Số tiền giao dịch phải là số lớn hơn 0!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoTien.Focus();
                return false;
            }
            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out decimal soTien)) return;

            try
            {
                int maVi = Convert.ToInt32(cboVi.SelectedValue);
                int maDanhMuc = Convert.ToInt32(cboDanhMuc.SelectedValue);
                string hinhThucTT = cboHinhThucTT.Text.Trim();
                string anhHoaDon = LuuAnhHoaDon();

                if (dal.ThemGiaoDich(maVi, maDanhMuc, soTien, dtpNgayGD.Value, hinhThucTT, txtGhiChu.Text.Trim(), anhHoaDon))
                {
                    MessageBox.Show("Lưu giao dịch thành công! Số dư ví đã được tự động cập nhật.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoiForm();
                    LoadComboBoxVi();
                    LoadDanhSachGiaoDich();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu giao dịch: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (selectedMaGiaoDich == -1)
            {
                MessageBox.Show("Vui lòng chọn một giao dịch trên bảng để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInput(out decimal soTien)) return;

            try
            {
                int maVi = Convert.ToInt32(cboVi.SelectedValue);
                int maDanhMuc = Convert.ToInt32(cboDanhMuc.SelectedValue);
                string hinhThucTT = cboHinhThucTT.Text.Trim();
                string anhHoaDon = LuuAnhHoaDon();

                if (dal.SuaGiaoDich(selectedMaGiaoDich, maVi, maDanhMuc, soTien, dtpNgayGD.Value, hinhThucTT, txtGhiChu.Text.Trim(), anhHoaDon))
                {
                    MessageBox.Show("Cập nhật giao dịch thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoiForm();
                    LoadComboBoxVi();
                    LoadDanhSachGiaoDich();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (selectedMaGiaoDich == -1)
            {
                MessageBox.Show("Vui lòng chọn giao dịch cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa giao dịch này? Số dư ví sẽ được hoàn tác tự động.", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (dal.XoaGiaoDich(selectedMaGiaoDich))
                    {
                        MessageBox.Show("Đã xóa giao dịch thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LamMoiForm();
                        LoadComboBoxVi();
                        LoadDanhSachGiaoDich();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvGiaoDich_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvGiaoDich.Rows[e.RowIndex];
            selectedMaGiaoDich = Convert.ToInt32(row.Cells["MaGiaoDich"].Value);

            string loaiDanhMuc = row.Cells["LoaiDanhMuc"].Value?.ToString();
            if (loaiDanhMuc == "Thu nhập") radThu.Checked = true;
            else radChi.Checked = true;

            cboVi.SelectedValue = Convert.ToInt32(row.Cells["MaVi"].Value);
            cboDanhMuc.SelectedValue = Convert.ToInt32(row.Cells["MaDanhMuc"].Value);
            txtSoTien.Text = Convert.ToDecimal(row.Cells["SoTien"].Value).ToString("0");
            cboHinhThucTT.Text = row.Cells["HinhThucThanhToan"].Value?.ToString() ?? "";

            if (row.Cells["NgayThucHien"].Value != DBNull.Value)
                dtpNgayGD.Value = Convert.ToDateTime(row.Cells["NgayThucHien"].Value);

            txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString() ?? "";

            selectedSourceImagePath = null;
            currentImageRelativePath = row.Cells["AnhHoaDon"].Value?.ToString();
            if (!string.IsNullOrEmpty(currentImageRelativePath))
            {
                string fullPath = Path.Combine(Application.StartupPath, currentImageRelativePath);
                HienThiAnhKhongKhoaFile(fullPath);
            }
            else
            {
                GiaiPhongAnhHienTai();
            }
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            LoadDanhSachGiaoDich();
        }

        private void btnBoLoc_Click(object sender, EventArgs e)
        {
            chkLocNgay.Checked = false;
            cboLocVi.SelectedIndex = 0;
            cboLocDanhMuc.SelectedIndex = 0;
            LoadDanhSachGiaoDich();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void LamMoiForm()
        {
            selectedMaGiaoDich = -1;
            radChi.Checked = true;
            txtSoTien.Clear();
            cboHinhThucTT.SelectedIndex = 0;
            dtpNgayGD.Value = DateTime.Now;
            txtGhiChu.Clear();
            selectedSourceImagePath = null;
            currentImageRelativePath = null;
            GiaiPhongAnhHienTai();
            dgvGiaoDich.ClearSelection();
        }
    }
}