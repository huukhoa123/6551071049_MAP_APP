using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using HotelManagement.Models;

namespace HotelManagement.ThongKe
{
    public partial class FormThongKe : Form
    {
        private List<PieChartItem> dichVuPieData = new List<PieChartItem>();
        private List<BarChartItem> doanhThuLphData = new List<BarChartItem>();
        private List<BarChartItem> soPhongLphData = new List<BarChartItem>();

        public class PieChartItem
        {
            public string Name { get; set; } = "";
            public decimal Value { get; set; }
            public float Percentage { get; set; }
            public Color ItemColor { get; set; }
        }

        public class BarChartItem
        {
            public string Category { get; set; } = "";
            public decimal Value { get; set; }
        }

        public FormThongKe()
        {
            InitializeComponent();
        }

        private void FormThongKe_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;

            TaiDuLieuThongKe();
        }

        private void btnXemThongKe_Click(object sender, EventArgs e)
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Từ ngày không thể lớn hơn đến ngày!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TaiDuLieuThongKe();
        }

        private void TaiDuLieuThongKe()
        {
            try
            {
                DateTime tuNgay = dtpTuNgay.Value.Date;
                DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddTicks(-1);

                using (var context = new HotelManagementContext())
                {
                    var ctdpList = context.Ctdps
                        .Include(c => c.MaPhNavigation)
                            .ThenInclude(p => p.MaLphNavigation)
                        .Include(c => c.Ctdvs)
                            .ThenInclude(dv => dv.MaDvNavigation)
                        .Include(c => c.MaPtNavigation)
                        .Where(c => (c.DaXoa == false || c.DaXoa == null)
                                    && ((c.CheckIn >= tuNgay && c.CheckIn <= denNgay)
                                        || (c.MaPtNavigation != null && c.MaPtNavigation.NgPt >= tuNgay && c.MaPtNavigation.NgPt <= denNgay)))
                        .ToList();

                    // Doanh thu thuê phòng
                    decimal tongTienPhong = ctdpList.Sum(c => c.ThanhTien ?? 0);
                    lblDoanhThuThue.Text = string.Format("{0:N0} VND", tongTienPhong);

                    // Doanh thu dịch vụ
                    var allCtdv = ctdpList
                        .SelectMany(c => c.Ctdvs)
                        .Where(dv => dv.DaXoa == false || dv.DaXoa == null)
                        .ToList();

                    decimal tongTienDv = allCtdv.Sum(dv => dv.ThanhTien ?? (dv.Sl * (dv.DonGia ?? 0)));
                    lblDoanhThuDV.Text = string.Format("{0:N0} VND", tongTienDv);

                    // Số phòng đặt
                    int soPhongDat = ctdpList.Count;
                    lblSoPhongDat.Text = string.Format("{0} Phòng", soPhongDat);

                    // Top 1: Loại phòng doanh thu cao nhất
                    var top1Lph = ctdpList
                        .Where(c => c.MaPhNavigation?.MaLphNavigation != null)
                        .GroupBy(c => c.MaPhNavigation.MaLphNavigation.TenLph)
                        .Select(g => new { TenLph = g.Key, TongTien = g.Sum(c => c.ThanhTien ?? 0) })
                        .OrderByDescending(x => x.TongTien)
                        .FirstOrDefault();

                    if (top1Lph != null && top1Lph.TongTien > 0)
                        lblTop1.Text = $"{top1Lph.TenLph} ({top1Lph.TongTien:N0} VND)";
                    else
                        lblTop1.Text = "Chưa có số liệu";

                    // Top 2: Loại phòng được đặt nhiều nhất
                    var top2Lph = ctdpList
                        .Where(c => c.MaPhNavigation?.MaLphNavigation != null)
                        .GroupBy(c => c.MaPhNavigation.MaLphNavigation.TenLph)
                        .Select(g => new { TenLph = g.Key, SoLuong = g.Count() })
                        .OrderByDescending(x => x.SoLuong)
                        .FirstOrDefault();

                    if (top2Lph != null && top2Lph.SoLuong > 0)
                        lblTop2.Text = $"{top2Lph.TenLph} ({top2Lph.SoLuong} lượt)";
                    else
                        lblTop2.Text = "Chưa có số liệu";

                    // Top 3: Dịch vụ doanh thu cao nhất
                    var top3Dv = allCtdv
                        .Where(dv => dv.MaDvNavigation != null)
                        .GroupBy(dv => dv.MaDvNavigation.TenDv)
                        .Select(g => new { TenDv = g.Key, TongTien = g.Sum(x => x.ThanhTien ?? (x.Sl * (x.DonGia ?? 0))) })
                        .OrderByDescending(x => x.TongTien)
                        .FirstOrDefault();

                    if (top3Dv != null && top3Dv.TongTien > 0)
                        lblTop3.Text = $"{top3Dv.TenDv} ({top3Dv.TongTien:N0} VND)";
                    else
                        lblTop3.Text = "Chưa có số liệu";

                    // Pie chart data: Dịch vụ sử dụng
                    Color[] chartColors = new Color[]
                    {
                        Color.FromArgb(52, 152, 219),
                        Color.FromArgb(231, 76, 60),
                        Color.FromArgb(241, 196, 15),
                        Color.FromArgb(46, 204, 113),
                        Color.FromArgb(155, 89, 182),
                        Color.FromArgb(230, 126, 34),
                        Color.FromArgb(26, 188, 156),
                        Color.FromArgb(52, 73, 94)
                    };

                    var dvGroups = allCtdv
                        .Where(dv => dv.MaDvNavigation != null)
                        .GroupBy(dv => dv.MaDvNavigation.TenDv)
                        .Select(g => new { Name = g.Key, Value = (decimal)g.Sum(x => x.Sl) })
                        .ToList();

                    decimal totalDvSl = dvGroups.Sum(x => x.Value);
                    dichVuPieData.Clear();
                    int cIdx = 0;
                    foreach (var g in dvGroups)
                    {
                        dichVuPieData.Add(new PieChartItem
                        {
                            Name = g.Name,
                            Value = g.Value,
                            Percentage = totalDvSl > 0 ? (float)(g.Value / totalDvSl * 100) : 0,
                            ItemColor = chartColors[cIdx % chartColors.Length]
                        });
                        cIdx++;
                    }

                    // Bar chart 1: Doanh thu theo loại phòng
                    var allLoaiPhong = context.LoaiPhongs.ToList();
                    doanhThuLphData = allLoaiPhong.Select(lp => new BarChartItem
                    {
                        Category = lp.TenLph,
                        Value = ctdpList.Where(c => c.MaPhNavigation?.MaLph == lp.MaLph).Sum(c => c.ThanhTien ?? 0)
                    }).ToList();

                    // Bar chart 2: Số phòng đặt theo loại phòng
                    soPhongLphData = allLoaiPhong.Select(lp => new BarChartItem
                    {
                        Category = lp.TenLph,
                        Value = ctdpList.Count(c => c.MaPhNavigation?.MaLph == lp.MaLph)
                    }).ToList();
                }

                pnlPieDichVu.Invalidate();
                pnlBarDoanhThu.Invalidate();
                pnlBarSoPhong.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pnlPieDichVu_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Title
            using (Font titleFont = new Font("Segoe UI", 11F, FontStyle.Bold))
            using (Brush titleBrush = new SolidBrush(Color.FromArgb(44, 62, 80)))
            {
                g.DrawString("TỶ LỆ SỬ DỤNG DỊCH VỤ", titleFont, titleBrush, new PointF(15, 12));
            }

            if (dichVuPieData.Count == 0)
            {
                using (Font emptyFont = new Font("Segoe UI", 10F, FontStyle.Italic))
                using (Brush emptyBrush = new SolidBrush(Color.Gray))
                {
                    g.DrawString("Không có số liệu dịch vụ trong khoảng thời gian này", emptyFont, emptyBrush, new PointF(30, 80));
                }
                return;
            }

            int panelW = pnlPieDichVu.Width;
            int panelH = pnlPieDichVu.Height;

            int diameter = Math.Min(panelW - 40, panelH - 120);
            if (diameter > 220) diameter = 220;
            if (diameter < 80) diameter = 80;

            Rectangle pieRect = new Rectangle(20, 45, diameter, diameter);

            float startAngle = 0;
            foreach (var item in dichVuPieData)
            {
                float sweepAngle = (item.Percentage / 100f) * 360f;
                if (sweepAngle <= 0) continue;

                using (Brush sliceBrush = new SolidBrush(item.ItemColor))
                {
                    g.FillPie(sliceBrush, pieRect, startAngle, sweepAngle);
                }
                using (Pen borderPen = new Pen(Color.White, 1.5f))
                {
                    g.DrawPie(borderPen, pieRect, startAngle, sweepAngle);
                }
                startAngle += sweepAngle;
            }

            // Legend on right or below
            int legendX = pieRect.Right + 15;
            int legendY = 45;
            using (Font legFont = new Font("Segoe UI", 9F))
            using (Brush textBrush = new SolidBrush(Color.FromArgb(50, 50, 50)))
            {
                foreach (var item in dichVuPieData)
                {
                    if (legendY + 20 > panelH) break;

                    using (Brush b = new SolidBrush(item.ItemColor))
                    {
                        g.FillRectangle(b, legendX, legendY, 12, 12);
                    }
                    g.DrawRectangle(Pens.Gray, legendX, legendY, 12, 12);

                    string legendText = $"{item.Name} ({item.Percentage:0.0}%)";
                    g.DrawString(legendText, legFont, textBrush, legendX + 16, legendY - 2);

                    legendY += 22;
                }
            }
        }

        private void pnlBarDoanhThu_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Title
            using (Font titleFont = new Font("Segoe UI", 11F, FontStyle.Bold))
            using (Brush titleBrush = new SolidBrush(Color.FromArgb(41, 128, 185)))
            {
                g.DrawString("DOANH THU THEO LOẠI PHÒNG (VND)", titleFont, titleBrush, new PointF(15, 12));
            }

            if (doanhThuLphData.Count == 0)
            {
                using (Font emptyFont = new Font("Segoe UI", 10F, FontStyle.Italic))
                using (Brush emptyBrush = new SolidBrush(Color.Gray))
                {
                    g.DrawString("Chưa có số liệu", emptyFont, emptyBrush, new PointF(30, 80));
                }
                return;
            }

            DrawBarChart(g, pnlBarDoanhThu.Width, pnlBarDoanhThu.Height, doanhThuLphData, isCurrency: true, Color.FromArgb(52, 152, 219));
        }

        private void pnlBarSoPhong_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Title
            using (Font titleFont = new Font("Segoe UI", 11F, FontStyle.Bold))
            using (Brush titleBrush = new SolidBrush(Color.FromArgb(230, 126, 34)))
            {
                g.DrawString("SỐ LƯỢT ĐẶT THEO LOẠI PHÒNG", titleFont, titleBrush, new PointF(15, 12));
            }

            if (soPhongLphData.Count == 0)
            {
                using (Font emptyFont = new Font("Segoe UI", 10F, FontStyle.Italic))
                using (Brush emptyBrush = new SolidBrush(Color.Gray))
                {
                    g.DrawString("Chưa có số liệu", emptyFont, emptyBrush, new PointF(30, 80));
                }
                return;
            }

            DrawBarChart(g, pnlBarSoPhong.Width, pnlBarSoPhong.Height, soPhongLphData, isCurrency: false, Color.FromArgb(243, 156, 18));
        }

        private void DrawBarChart(Graphics g, int width, int height, List<BarChartItem> items, bool isCurrency, Color barColor)
        {
            int top = 45;
            int bottom = height - 40;
            int left = 60;
            int right = width - 20;

            if (right <= left || bottom <= top) return;

            decimal maxVal = items.Max(x => x.Value);
            if (maxVal <= 0) maxVal = isCurrency ? 1000000 : 5;

            // Draw horizontal grid lines
            using (Pen gridPen = new Pen(Color.FromArgb(235, 235, 235), 1))
            using (Font axisFont = new Font("Segoe UI", 8F))
            using (Brush axisBrush = new SolidBrush(Color.Gray))
            {
                int steps = 4;
                for (int i = 0; i <= steps; i++)
                {
                    int y = bottom - (int)((bottom - top) * (i / (float)steps));
                    g.DrawLine(gridPen, left, y, right, y);

                    decimal stepVal = maxVal * i / steps;
                    string valStr = isCurrency ? string.Format("{0:N0}", stepVal) : stepVal.ToString("0");
                    g.DrawString(valStr, axisFont, axisBrush, 5, y - 8);
                }

                // X & Y axes
                g.DrawLine(Pens.Gray, left, top, left, bottom);
                g.DrawLine(Pens.Gray, left, bottom, right, bottom);
            }

            // Draw Bars
            int totalBars = items.Count;
            int availableWidth = right - left;
            int barWidth = Math.Min(60, (availableWidth / (totalBars * 2)));
            if (barWidth < 15) barWidth = 15;

            int spacing = availableWidth / totalBars;

            using (Brush barBrush = new SolidBrush(barColor))
            using (Font lblFont = new Font("Segoe UI", 8.5F))
            using (Font valFont = new Font("Segoe UI", 8F, FontStyle.Bold))
            using (Brush textBrush = new SolidBrush(Color.FromArgb(50, 50, 50)))
            using (Brush valBrush = new SolidBrush(Color.FromArgb(30, 30, 30)))
            {
                for (int i = 0; i < totalBars; i++)
                {
                    var item = items[i];
                    int barX = left + (i * spacing) + (spacing - barWidth) / 2;

                    float ratio = (float)(item.Value / maxVal);
                    if (ratio > 1f) ratio = 1f;

                    int barH = (int)((bottom - top) * ratio);
                    int barY = bottom - barH;

                    // Bar rect
                    g.FillRectangle(barBrush, barX, barY, barWidth, barH);
                    g.DrawRectangle(Pens.DimGray, barX, barY, barWidth, barH);

                    // Value label on top
                    string valText = isCurrency ? (item.Value > 0 ? $"{item.Value:N0}" : "0") : item.Value.ToString("0");
                    SizeF valSize = g.MeasureString(valText, valFont);
                    g.DrawString(valText, valFont, valBrush, barX + (barWidth - valSize.Width) / 2, barY - valSize.Height - 2);

                    // Category label at bottom
                    SizeF catSize = g.MeasureString(item.Category, lblFont);
                    g.DrawString(item.Category, lblFont, textBrush, barX + (barWidth - catSize.Width) / 2, bottom + 5);
                }
            }
        }
    }
}
