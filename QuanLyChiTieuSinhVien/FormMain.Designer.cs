namespace QuanLyChiTieuSinhVien
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblClock = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.btnHanMuc = new System.Windows.Forms.Button();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.btnGiaoDich = new System.Windows.Forms.Button();
            this.btnViTien = new System.Windows.Forms.Button();
            this.btnTrangChu = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.dgvGiaoDichGanDay = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlCardChi = new System.Windows.Forms.Panel();
            this.lblTongChiThang = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlCardThu = new System.Windows.Forms.Panel();
            this.lblTongThuThang = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlCardSoDu = new System.Windows.Forms.Panel();
            this.lblTongSoDu = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGiaoDichGanDay)).BeginInit();
            this.pnlCardChi.SuspendLayout();
            this.pnlCardThu.SuspendLayout();
            this.pnlCardSoDu.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.IndianRed;
            this.pnlHeader.Controls.Add(this.lblClock);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1579, 74);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblClock
            // 
            this.lblClock.AutoSize = true;
            this.lblClock.Location = new System.Drawing.Point(923, 26);
            this.lblClock.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblClock.Name = "lblClock";
            this.lblClock.Size = new System.Drawing.Size(39, 16);
            this.lblClock.TabIndex = 1;
            this.lblClock.Text = "TIME";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.SystemColors.Control;
            this.lblTitle.Location = new System.Drawing.Point(211, 18);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(374, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "QUẢN LÝ CHI TIÊU SINH VIÊN";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.IndianRed;
            this.pnlSidebar.Controls.Add(this.btnDangXuat);
            this.pnlSidebar.Controls.Add(this.btnHanMuc);
            this.pnlSidebar.Controls.Add(this.btnThongKe);
            this.pnlSidebar.Controls.Add(this.btnGiaoDich);
            this.pnlSidebar.Controls.Add(this.btnViTien);
            this.pnlSidebar.Controls.Add(this.btnTrangChu);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 74);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(293, 740);
            this.pnlSidebar.TabIndex = 1;
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.Location = new System.Drawing.Point(45, 379);
            this.btnDangXuat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(203, 28);
            this.btnDangXuat.TabIndex = 5;
            this.btnDangXuat.Text = "🚪 Thoát";
            this.btnDangXuat.UseVisualStyleBackColor = true;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // btnHanMuc
            // 
            this.btnHanMuc.Location = new System.Drawing.Point(45, 315);
            this.btnHanMuc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnHanMuc.Name = "btnHanMuc";
            this.btnHanMuc.Size = new System.Drawing.Size(203, 28);
            this.btnHanMuc.TabIndex = 4;
            this.btnHanMuc.Text = "🎯 Hạn mức Ngân sách";
            this.btnHanMuc.UseVisualStyleBackColor = true;
            this.btnHanMuc.Click += new System.EventHandler(this.btnHanMuc_Click);
            // 
            // btnThongKe
            // 
            this.btnThongKe.Location = new System.Drawing.Point(45, 256);
            this.btnThongKe.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(203, 28);
            this.btnThongKe.TabIndex = 3;
            this.btnThongKe.Text = "📊 Báo cáo / Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = true;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // btnGiaoDich
            // 
            this.btnGiaoDich.Location = new System.Drawing.Point(45, 188);
            this.btnGiaoDich.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnGiaoDich.Name = "btnGiaoDich";
            this.btnGiaoDich.Size = new System.Drawing.Size(203, 28);
            this.btnGiaoDich.TabIndex = 2;
            this.btnGiaoDich.Text = "🛒 Giao dịch Thu/Chi";
            this.btnGiaoDich.UseVisualStyleBackColor = true;
            this.btnGiaoDich.Click += new System.EventHandler(this.btnGiaoDich_Click);
            // 
            // btnViTien
            // 
            this.btnViTien.Location = new System.Drawing.Point(45, 121);
            this.btnViTien.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnViTien.Name = "btnViTien";
            this.btnViTien.Size = new System.Drawing.Size(203, 28);
            this.btnViTien.TabIndex = 1;
            this.btnViTien.Text = "💳 Quản lý Ví tiền";
            this.btnViTien.UseVisualStyleBackColor = true;
            this.btnViTien.Click += new System.EventHandler(this.btnViTien_Click);
            // 
            // btnTrangChu
            // 
            this.btnTrangChu.Location = new System.Drawing.Point(45, 53);
            this.btnTrangChu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTrangChu.Name = "btnTrangChu";
            this.btnTrangChu.Size = new System.Drawing.Size(203, 28);
            this.btnTrangChu.TabIndex = 0;
            this.btnTrangChu.Text = "🏠 Trang chủ";
            this.btnTrangChu.UseVisualStyleBackColor = true;
            this.btnTrangChu.Click += new System.EventHandler(this.btnTrangChu_Click);
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.Bisque;
            this.pnlContent.Controls.Add(this.dgvGiaoDichGanDay);
            this.pnlContent.Controls.Add(this.label4);
            this.pnlContent.Controls.Add(this.pnlCardChi);
            this.pnlContent.Controls.Add(this.pnlCardThu);
            this.pnlContent.Controls.Add(this.pnlCardSoDu);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(293, 74);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1286, 740);
            this.pnlContent.TabIndex = 2;
            // 
            // dgvGiaoDichGanDay
            // 
            this.dgvGiaoDichGanDay.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvGiaoDichGanDay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGiaoDichGanDay.Location = new System.Drawing.Point(96, 220);
            this.dgvGiaoDichGanDay.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvGiaoDichGanDay.Name = "dgvGiaoDichGanDay";
            this.dgvGiaoDichGanDay.RowHeadersWidth = 51;
            this.dgvGiaoDichGanDay.Size = new System.Drawing.Size(949, 252);
            this.dgvGiaoDichGanDay.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(416, 160);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(236, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "GIAO DỊCH MỚI NHẤT";
            // 
            // pnlCardChi
            // 
            this.pnlCardChi.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.pnlCardChi.Controls.Add(this.lblTongChiThang);
            this.pnlCardChi.Controls.Add(this.label3);
            this.pnlCardChi.Location = new System.Drawing.Point(0, 80);
            this.pnlCardChi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCardChi.Name = "pnlCardChi";
            this.pnlCardChi.Size = new System.Drawing.Size(1147, 41);
            this.pnlCardChi.TabIndex = 2;
            // 
            // lblTongChiThang
            // 
            this.lblTongChiThang.AutoSize = true;
            this.lblTongChiThang.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongChiThang.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTongChiThang.Location = new System.Drawing.Point(444, 4);
            this.lblTongChiThang.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTongChiThang.Name = "lblTongChiThang";
            this.lblTongChiThang.Size = new System.Drawing.Size(87, 29);
            this.lblTongChiThang.TabIndex = 1;
            this.lblTongChiThang.Text = "0 VNĐ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(85, 9);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(248, 25);
            this.label3.TabIndex = 0;
            this.label3.Text = "TỔNG CHI THÁNG NÀY";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // pnlCardThu
            // 
            this.pnlCardThu.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.pnlCardThu.Controls.Add(this.lblTongThuThang);
            this.pnlCardThu.Controls.Add(this.label2);
            this.pnlCardThu.Location = new System.Drawing.Point(0, 38);
            this.pnlCardThu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCardThu.Name = "pnlCardThu";
            this.pnlCardThu.Size = new System.Drawing.Size(1139, 43);
            this.pnlCardThu.TabIndex = 1;
            // 
            // lblTongThuThang
            // 
            this.lblTongThuThang.AutoSize = true;
            this.lblTongThuThang.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongThuThang.Location = new System.Drawing.Point(444, 5);
            this.lblTongThuThang.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTongThuThang.Name = "lblTongThuThang";
            this.lblTongThuThang.Size = new System.Drawing.Size(87, 29);
            this.lblTongThuThang.TabIndex = 1;
            this.lblTongThuThang.Text = "0 VNĐ";
            this.lblTongThuThang.Click += new System.EventHandler(this.lblTongThuThang_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(85, 9);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(255, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "TỔNG THU THÁNG NÀY";
            // 
            // pnlCardSoDu
            // 
            this.pnlCardSoDu.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.pnlCardSoDu.Controls.Add(this.lblTongSoDu);
            this.pnlCardSoDu.Controls.Add(this.label1);
            this.pnlCardSoDu.Location = new System.Drawing.Point(0, 0);
            this.pnlCardSoDu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCardSoDu.Name = "pnlCardSoDu";
            this.pnlCardSoDu.Size = new System.Drawing.Size(1139, 39);
            this.pnlCardSoDu.TabIndex = 0;
            // 
            // lblTongSoDu
            // 
            this.lblTongSoDu.AutoSize = true;
            this.lblTongSoDu.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongSoDu.Location = new System.Drawing.Point(444, 5);
            this.lblTongSoDu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTongSoDu.Name = "lblTongSoDu";
            this.lblTongSoDu.Size = new System.Drawing.Size(87, 29);
            this.lblTongSoDu.TabIndex = 1;
            this.lblTongSoDu.Text = "0 VNĐ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(85, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(245, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "TỔNG SỐ DƯ HIỆN TẠI";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1579, 814);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormMain";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGiaoDichGanDay)).EndInit();
            this.pnlCardChi.ResumeLayout(false);
            this.pnlCardChi.PerformLayout();
            this.pnlCardThu.ResumeLayout(false);
            this.pnlCardThu.PerformLayout();
            this.pnlCardSoDu.ResumeLayout(false);
            this.pnlCardSoDu.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblClock;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Button btnHanMuc;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnGiaoDich;
        private System.Windows.Forms.Button btnViTien;
        private System.Windows.Forms.Button btnTrangChu;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlCardThu;
        private System.Windows.Forms.Panel pnlCardChi;
        private System.Windows.Forms.Panel pnlCardSoDu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTongSoDu;
        private System.Windows.Forms.Label lblTongThuThang;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTongChiThang;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvGiaoDichGanDay;
        private System.Windows.Forms.Label label4;
    }
}