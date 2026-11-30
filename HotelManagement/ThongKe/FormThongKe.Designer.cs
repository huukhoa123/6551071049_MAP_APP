namespace HotelManagement.ThongKe
{
    partial class FormThongKe
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            btnXemThongKe = new Button();
            dtpDenNgay = new DateTimePicker();
            label2 = new Label();
            dtpTuNgay = new DateTimePicker();
            label1 = new Label();
            pnlCards = new Panel();
            pnlCard3 = new Panel();
            picCard3 = new PictureBox();
            lblSoPhongDat = new Label();
            lblTitle3 = new Label();
            pnlCard2 = new Panel();
            picCard2 = new PictureBox();
            lblDoanhThuDV = new Label();
            lblTitle2 = new Label();
            pnlCard1 = new Panel();
            picCard1 = new PictureBox();
            lblDoanhThuThue = new Label();
            lblTitle1 = new Label();
            pnlMainContent = new Panel();
            pnlRightCharts = new Panel();
            pnlBarSoPhong = new Panel();
            pnlBarDoanhThu = new Panel();
            pnlLeftHighlights = new Panel();
            pnlPieDichVu = new Panel();
            pnlTop3 = new Panel();
            lblTop3 = new Label();
            lblTitleTop3 = new Label();
            picTop3 = new PictureBox();
            pnlTop2 = new Panel();
            lblTop2 = new Label();
            lblTitleTop2 = new Label();
            picTop2 = new PictureBox();
            pnlTop1 = new Panel();
            lblTop1 = new Label();
            lblTitleTop1 = new Label();
            picTop1 = new PictureBox();
            pnlHeader.SuspendLayout();
            pnlCards.SuspendLayout();
            pnlCard3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCard3).BeginInit();
            pnlCard2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCard2).BeginInit();
            pnlCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCard1).BeginInit();
            pnlMainContent.SuspendLayout();
            pnlRightCharts.SuspendLayout();
            pnlLeftHighlights.SuspendLayout();
            pnlTop3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picTop3).BeginInit();
            pnlTop2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picTop2).BeginInit();
            pnlTop1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picTop1).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(btnXemThongKe);
            pnlHeader.Controls.Add(dtpDenNgay);
            pnlHeader.Controls.Add(label2);
            pnlHeader.Controls.Add(dtpTuNgay);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1182, 55);
            pnlHeader.TabIndex = 0;
            // 
            // btnXemThongKe
            // 
            btnXemThongKe.BackColor = Color.SteelBlue;
            btnXemThongKe.Cursor = Cursors.Hand;
            btnXemThongKe.FlatStyle = FlatStyle.Flat;
            btnXemThongKe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnXemThongKe.ForeColor = Color.White;
            btnXemThongKe.Location = new Point(780, 10);
            btnXemThongKe.Name = "btnXemThongKe";
            btnXemThongKe.Size = new Size(140, 35);
            btnXemThongKe.TabIndex = 4;
            btnXemThongKe.Text = "Xem thống kê";
            btnXemThongKe.UseVisualStyleBackColor = false;
            btnXemThongKe.Click += btnXemThongKe_Click;
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Font = new Font("Segoe UI", 10F);
            dtpDenNgay.Format = DateTimePickerFormat.Short;
            dtpDenNgay.Location = new Point(540, 13);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(200, 30);
            dtpDenNgay.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            label2.Location = new Point(445, 15);
            label2.Name = "label2";
            label2.Size = new Size(94, 25);
            label2.TabIndex = 2;
            label2.Text = "Đến ngày:";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Font = new Font("Segoe UI", 10F);
            dtpTuNgay.Format = DateTimePickerFormat.Short;
            dtpTuNgay.Location = new Point(210, 13);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(200, 30);
            dtpTuNgay.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            label1.Location = new Point(125, 15);
            label1.Name = "label1";
            label1.Size = new Size(82, 25);
            label1.TabIndex = 0;
            label1.Text = "Từ ngày:";
            // 
            // pnlCards
            // 
            pnlCards.BackColor = SystemColors.Control;
            pnlCards.Controls.Add(pnlCard3);
            pnlCards.Controls.Add(pnlCard2);
            pnlCards.Controls.Add(pnlCard1);
            pnlCards.Dock = DockStyle.Top;
            pnlCards.Location = new Point(0, 55);
            pnlCards.Name = "pnlCards";
            pnlCards.Padding = new Padding(15, 10, 15, 10);
            pnlCards.Size = new Size(1182, 100);
            pnlCards.TabIndex = 1;
            // 
            // pnlCard3
            // 
            pnlCard3.BackColor = Color.FromArgb(120, 180, 80);
            pnlCard3.Controls.Add(picCard3);
            pnlCard3.Controls.Add(lblSoPhongDat);
            pnlCard3.Controls.Add(lblTitle3);
            pnlCard3.Location = new Point(780, 10);
            pnlCard3.Name = "pnlCard3";
            pnlCard3.Size = new Size(350, 78);
            pnlCard3.TabIndex = 2;
            // 
            // picCard3
            // 
            picCard3.Image = Properties.Resources.DatPhongChart;
            picCard3.Location = new Point(15, 14);
            picCard3.Name = "picCard3";
            picCard3.Size = new Size(50, 50);
            picCard3.SizeMode = PictureBoxSizeMode.Zoom;
            picCard3.TabIndex = 2;
            picCard3.TabStop = false;
            // 
            // lblSoPhongDat
            // 
            lblSoPhongDat.AutoSize = true;
            lblSoPhongDat.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSoPhongDat.ForeColor = Color.White;
            lblSoPhongDat.Location = new Point(75, 38);
            lblSoPhongDat.Name = "lblSoPhongDat";
            lblSoPhongDat.Size = new Size(28, 32);
            lblSoPhongDat.TabIndex = 1;
            lblSoPhongDat.Text = "0";
            // 
            // lblTitle3
            // 
            lblTitle3.AutoSize = true;
            lblTitle3.Font = new Font("Segoe UI", 10F);
            lblTitle3.ForeColor = Color.White;
            lblTitle3.Location = new Point(75, 12);
            lblTitle3.Name = "lblTitle3";
            lblTitle3.Size = new Size(112, 23);
            lblTitle3.TabIndex = 0;
            lblTitle3.Text = "Số phòng đặt";
            // 
            // pnlCard2
            // 
            pnlCard2.BackColor = Color.FromArgb(215, 165, 80);
            pnlCard2.Controls.Add(picCard2);
            pnlCard2.Controls.Add(lblDoanhThuDV);
            pnlCard2.Controls.Add(lblTitle2);
            pnlCard2.Location = new Point(400, 10);
            pnlCard2.Name = "pnlCard2";
            pnlCard2.Size = new Size(350, 78);
            pnlCard2.TabIndex = 1;
            // 
            // picCard2
            // 
            picCard2.Image = Properties.Resources.DoanhThu;
            picCard2.Location = new Point(15, 14);
            picCard2.Name = "picCard2";
            picCard2.Size = new Size(50, 50);
            picCard2.SizeMode = PictureBoxSizeMode.Zoom;
            picCard2.TabIndex = 2;
            picCard2.TabStop = false;
            // 
            // lblDoanhThuDV
            // 
            lblDoanhThuDV.AutoSize = true;
            lblDoanhThuDV.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblDoanhThuDV.ForeColor = Color.White;
            lblDoanhThuDV.Location = new Point(75, 38);
            lblDoanhThuDV.Name = "lblDoanhThuDV";
            lblDoanhThuDV.Size = new Size(77, 30);
            lblDoanhThuDV.TabIndex = 1;
            lblDoanhThuDV.Text = "0 VND";
            // 
            // lblTitle2
            // 
            lblTitle2.AutoSize = true;
            lblTitle2.Font = new Font("Segoe UI", 10F);
            lblTitle2.ForeColor = Color.White;
            lblTitle2.Location = new Point(75, 12);
            lblTitle2.Name = "lblTitle2";
            lblTitle2.Size = new Size(150, 23);
            lblTitle2.TabIndex = 0;
            lblTitle2.Text = "Doanh thu dịch vụ";
            // 
            // pnlCard1
            // 
            pnlCard1.BackColor = Color.FromArgb(245, 105, 95);
            pnlCard1.Controls.Add(picCard1);
            pnlCard1.Controls.Add(lblDoanhThuThue);
            pnlCard1.Controls.Add(lblTitle1);
            pnlCard1.Location = new Point(20, 10);
            pnlCard1.Name = "pnlCard1";
            pnlCard1.Size = new Size(350, 78);
            pnlCard1.TabIndex = 0;
            // 
            // picCard1
            // 
            picCard1.Image = Properties.Resources.DoanhThuThue;
            picCard1.Location = new Point(15, 14);
            picCard1.Name = "picCard1";
            picCard1.Size = new Size(50, 50);
            picCard1.SizeMode = PictureBoxSizeMode.Zoom;
            picCard1.TabIndex = 2;
            picCard1.TabStop = false;
            // 
            // lblDoanhThuThue
            // 
            lblDoanhThuThue.AutoSize = true;
            lblDoanhThuThue.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblDoanhThuThue.ForeColor = Color.White;
            lblDoanhThuThue.Location = new Point(75, 38);
            lblDoanhThuThue.Name = "lblDoanhThuThue";
            lblDoanhThuThue.Size = new Size(77, 30);
            lblDoanhThuThue.TabIndex = 1;
            lblDoanhThuThue.Text = "0 VND";
            // 
            // lblTitle1
            // 
            lblTitle1.AutoSize = true;
            lblTitle1.Font = new Font("Segoe UI", 10F);
            lblTitle1.ForeColor = Color.White;
            lblTitle1.Location = new Point(75, 12);
            lblTitle1.Name = "lblTitle1";
            lblTitle1.Size = new Size(182, 23);
            lblTitle1.TabIndex = 0;
            lblTitle1.Text = "Doanh thu thuê phòng";
            // 
            // pnlMainContent
            // 
            pnlMainContent.Controls.Add(pnlRightCharts);
            pnlMainContent.Controls.Add(pnlLeftHighlights);
            pnlMainContent.Dock = DockStyle.Fill;
            pnlMainContent.Location = new Point(0, 155);
            pnlMainContent.Name = "pnlMainContent";
            pnlMainContent.Padding = new Padding(15, 5, 15, 15);
            pnlMainContent.Size = new Size(1182, 650);
            pnlMainContent.TabIndex = 2;
            // 
            // pnlRightCharts
            // 
            pnlRightCharts.Controls.Add(pnlBarSoPhong);
            pnlRightCharts.Controls.Add(pnlBarDoanhThu);
            pnlRightCharts.Dock = DockStyle.Fill;
            pnlRightCharts.Location = new Point(485, 5);
            pnlRightCharts.Name = "pnlRightCharts";
            pnlRightCharts.Size = new Size(682, 630);
            pnlRightCharts.TabIndex = 1;
            // 
            // pnlBarSoPhong
            // 
            pnlBarSoPhong.BackColor = Color.White;
            pnlBarSoPhong.Dock = DockStyle.Fill;
            pnlBarSoPhong.Location = new Point(0, 310);
            pnlBarSoPhong.Name = "pnlBarSoPhong";
            pnlBarSoPhong.Size = new Size(682, 320);
            pnlBarSoPhong.TabIndex = 1;
            pnlBarSoPhong.Paint += pnlBarSoPhong_Paint;
            // 
            // pnlBarDoanhThu
            // 
            pnlBarDoanhThu.BackColor = Color.White;
            pnlBarDoanhThu.Dock = DockStyle.Top;
            pnlBarDoanhThu.Location = new Point(0, 0);
            pnlBarDoanhThu.Name = "pnlBarDoanhThu";
            pnlBarDoanhThu.Size = new Size(682, 300);
            pnlBarDoanhThu.TabIndex = 0;
            pnlBarDoanhThu.Paint += pnlBarDoanhThu_Paint;
            // 
            // pnlLeftHighlights
            // 
            pnlLeftHighlights.Controls.Add(pnlPieDichVu);
            pnlLeftHighlights.Controls.Add(pnlTop3);
            pnlLeftHighlights.Controls.Add(pnlTop2);
            pnlLeftHighlights.Controls.Add(pnlTop1);
            pnlLeftHighlights.Dock = DockStyle.Left;
            pnlLeftHighlights.Location = new Point(15, 5);
            pnlLeftHighlights.Name = "pnlLeftHighlights";
            pnlLeftHighlights.Size = new Size(470, 630);
            pnlLeftHighlights.TabIndex = 0;
            // 
            // pnlPieDichVu
            // 
            pnlPieDichVu.BackColor = Color.White;
            pnlPieDichVu.Dock = DockStyle.Fill;
            pnlPieDichVu.Location = new Point(0, 260);
            pnlPieDichVu.Name = "pnlPieDichVu";
            pnlPieDichVu.Size = new Size(470, 370);
            pnlPieDichVu.TabIndex = 3;
            pnlPieDichVu.Paint += pnlPieDichVu_Paint;
            // 
            // pnlTop3
            // 
            pnlTop3.BackColor = Color.FromArgb(248, 230, 240);
            pnlTop3.Controls.Add(lblTop3);
            pnlTop3.Controls.Add(lblTitleTop3);
            pnlTop3.Controls.Add(picTop3);
            pnlTop3.Dock = DockStyle.Top;
            pnlTop3.Location = new Point(0, 170);
            pnlTop3.Name = "pnlTop3";
            pnlTop3.Size = new Size(470, 80);
            pnlTop3.TabIndex = 2;
            // 
            // lblTop3
            // 
            lblTop3.AutoSize = true;
            lblTop3.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTop3.ForeColor = Color.DarkMagenta;
            lblTop3.Location = new Point(75, 42);
            lblTop3.Name = "lblTop3";
            lblTop3.Size = new Size(130, 25);
            lblTop3.TabIndex = 2;
            lblTop3.Text = "Chưa có số liệu";
            // 
            // lblTitleTop3
            // 
            lblTitleTop3.AutoSize = true;
            lblTitleTop3.Font = new Font("Segoe UI", 9.5F);
            lblTitleTop3.ForeColor = Color.Black;
            lblTitleTop3.Location = new Point(75, 15);
            lblTitleTop3.Name = "lblTitleTop3";
            lblTitleTop3.Size = new Size(187, 21);
            lblTitleTop3.TabIndex = 1;
            lblTitleTop3.Text = "Dịch vụ doanh thu cao nhất";
            // 
            // picTop3
            // 
            picTop3.Image = Properties.Resources.top3;
            picTop3.Location = new Point(15, 16);
            picTop3.Name = "picTop3";
            picTop3.Size = new Size(48, 48);
            picTop3.SizeMode = PictureBoxSizeMode.Zoom;
            picTop3.TabIndex = 0;
            picTop3.TabStop = false;
            // 
            // pnlTop2
            // 
            pnlTop2.BackColor = Color.FromArgb(248, 230, 240);
            pnlTop2.Controls.Add(lblTop2);
            pnlTop2.Controls.Add(lblTitleTop2);
            pnlTop2.Controls.Add(picTop2);
            pnlTop2.Dock = DockStyle.Top;
            pnlTop2.Location = new Point(0, 85);
            pnlTop2.Name = "pnlTop2";
            pnlTop2.Size = new Size(470, 80);
            pnlTop2.TabIndex = 1;
            // 
            // lblTop2
            // 
            lblTop2.AutoSize = true;
            lblTop2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTop2.ForeColor = Color.DarkMagenta;
            lblTop2.Location = new Point(75, 42);
            lblTop2.Name = "lblTop2";
            lblTop2.Size = new Size(130, 25);
            lblTop2.TabIndex = 2;
            lblTop2.Text = "Chưa có số liệu";
            // 
            // lblTitleTop2
            // 
            lblTitleTop2.AutoSize = true;
            lblTitleTop2.Font = new Font("Segoe UI", 9.5F);
            lblTitleTop2.ForeColor = Color.Black;
            lblTitleTop2.Location = new Point(75, 15);
            lblTitleTop2.Name = "lblTitleTop2";
            lblTitleTop2.Size = new Size(208, 21);
            lblTitleTop2.TabIndex = 1;
            lblTitleTop2.Text = "Loại phòng được đặt nhiều nhất";
            // 
            // picTop2
            // 
            picTop2.Image = Properties.Resources.top2;
            picTop2.Location = new Point(15, 16);
            picTop2.Name = "picTop2";
            picTop2.Size = new Size(48, 48);
            picTop2.SizeMode = PictureBoxSizeMode.Zoom;
            picTop2.TabIndex = 0;
            picTop2.TabStop = false;
            // 
            // pnlTop1
            // 
            pnlTop1.BackColor = Color.FromArgb(248, 230, 240);
            pnlTop1.Controls.Add(lblTop1);
            pnlTop1.Controls.Add(lblTitleTop1);
            pnlTop1.Controls.Add(picTop1);
            pnlTop1.Dock = DockStyle.Top;
            pnlTop1.Location = new Point(0, 0);
            pnlTop1.Name = "pnlTop1";
            pnlTop1.Size = new Size(470, 80);
            pnlTop1.TabIndex = 0;
            // 
            // lblTop1
            // 
            lblTop1.AutoSize = true;
            lblTop1.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTop1.ForeColor = Color.DarkMagenta;
            lblTop1.Location = new Point(75, 42);
            lblTop1.Name = "lblTop1";
            lblTop1.Size = new Size(130, 25);
            lblTop1.TabIndex = 2;
            lblTop1.Text = "Chưa có số liệu";
            // 
            // lblTitleTop1
            // 
            lblTitleTop1.AutoSize = true;
            lblTitleTop1.Font = new Font("Segoe UI", 9.5F);
            lblTitleTop1.ForeColor = Color.Black;
            lblTitleTop1.Location = new Point(75, 15);
            lblTitleTop1.Name = "lblTitleTop1";
            lblTitleTop1.Size = new Size(207, 21);
            lblTitleTop1.TabIndex = 1;
            lblTitleTop1.Text = "Loại phòng doanh thu cao nhất";
            // 
            // picTop1
            // 
            picTop1.Image = Properties.Resources.top1;
            picTop1.Location = new Point(15, 16);
            picTop1.Name = "picTop1";
            picTop1.Size = new Size(48, 48);
            picTop1.SizeMode = PictureBoxSizeMode.Zoom;
            picTop1.TabIndex = 0;
            picTop1.TabStop = false;
            // 
            // FormThongKe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 245, 245);
            ClientSize = new Size(1182, 805);
            Controls.Add(pnlMainContent);
            Controls.Add(pnlCards);
            Controls.Add(pnlHeader);
            Name = "FormThongKe";
            Text = "Báo cáo thống kê tình hình kinh doanh";
            Load += FormThongKe_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCards.ResumeLayout(false);
            pnlCard3.ResumeLayout(false);
            pnlCard3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCard3).EndInit();
            pnlCard2.ResumeLayout(false);
            pnlCard2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCard2).EndInit();
            pnlCard1.ResumeLayout(false);
            pnlCard1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCard1).EndInit();
            pnlMainContent.ResumeLayout(false);
            pnlRightCharts.ResumeLayout(false);
            pnlLeftHighlights.ResumeLayout(false);
            pnlTop3.ResumeLayout(false);
            pnlTop3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picTop3).EndInit();
            pnlTop2.ResumeLayout(false);
            pnlTop2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picTop2).EndInit();
            pnlTop1.ResumeLayout(false);
            pnlTop1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picTop1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label label1;
        private DateTimePicker dtpTuNgay;
        private Label label2;
        private DateTimePicker dtpDenNgay;
        private Button btnXemThongKe;
        private Panel pnlCards;
        private Panel pnlCard1;
        private PictureBox picCard1;
        private Label lblDoanhThuThue;
        private Label lblTitle1;
        private Panel pnlCard2;
        private PictureBox picCard2;
        private Label lblDoanhThuDV;
        private Label lblTitle2;
        private Panel pnlCard3;
        private PictureBox picCard3;
        private Label lblSoPhongDat;
        private Label lblTitle3;
        private Panel pnlMainContent;
        private Panel pnlLeftHighlights;
        private Panel pnlTop1;
        private PictureBox picTop1;
        private Label lblTitleTop1;
        private Label lblTop1;
        private Panel pnlTop2;
        private Label lblTop2;
        private Label lblTitleTop2;
        private PictureBox picTop2;
        private Panel pnlTop3;
        private Label lblTop3;
        private Label lblTitleTop3;
        private PictureBox picTop3;
        private Panel pnlPieDichVu;
        private Panel pnlRightCharts;
        private Panel pnlBarDoanhThu;
        private Panel pnlBarSoPhong;
    }
}
