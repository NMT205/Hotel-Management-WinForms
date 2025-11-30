using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace BTL_LTTQ
{
    public partial class FormDashboard : Form
    {
        public FormDashboard()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
            foreach (Button btn in panelMenu.Controls.OfType<Button>())
            {
                btn.Tag = btn.Text;
            }
            foreach (Button btn in panelLogout.Controls.OfType<Button>())
            {
                btn.Tag = btn.Text;
            }
        }

        SqlConnection con = Class_QLKS.MoKetNoi();

        public void LoadDashboardData()
        {
            try
            {
                //tong doanh thu
                lbTotalRoomsValue.Text = Class_QLKS.LayGiaTri("SELECT COUNT(*) FROM Room").ToString();
                lbUsingRoomsValue.Text = Class_QLKS.LayGiaTri("SELECT COUNT(*) FROM Room WHERE RoomStatus = 1").ToString();
                lbStaffValue.Text = Class_QLKS.LayGiaTri("SELECT COUNT(*) FROM Guest").ToString();
                object doanhThu = Class_QLKS.LayGiaTri("SELECT SUM(RoomCharge + ServiceCharge) FROM Invoice");
                lbRevenueValue.Text = doanhThu != DBNull.Value ? Convert.ToDecimal(doanhThu).ToString("N0") : "0";
                DataSet dsRevenue = Class_QLKS.LoadDuLieu(@"
                SELECT MONTH(r.CheckIn) AS Thang, 
                SUM(i.RoomCharge + i.ServiceCharge) AS DoanhThu
                FROM Invoice i
                JOIN Reservation r ON i.ReservationId = r.ReservationId
                GROUP BY MONTH(r.CheckIn)");
                //so do doanh thu theo thang
                chartRevenue.Series[0].Points.Clear();
                chartRevenue.ChartAreas[0].AxisX.LabelStyle.Enabled = true;
                chartRevenue.ChartAreas[0].AxisX.LabelStyle.Angle = 0;
                chartRevenue.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Arial", 9);
                chartRevenue.Series[0].IsValueShownAsLabel = true;
                foreach (DataRow row in dsRevenue.Tables[0].Rows)
                chartRevenue.Series[0].Points.AddXY("Tháng " + row["Thang"], row["DoanhThu"]);
                //so do trang thai phong
                DataSet dsStatus = Class_QLKS.LoadDuLieu(@"
                SELECT CASE RoomStatus 
                WHEN 0 THEN N'Trống' 
                WHEN 1 THEN N'Đang sử dụng' 
                WHEN 2 THEN N'Đang dọn dẹp' 
                END AS TrangThai,
                COUNT(*) AS SoLuong 
                FROM Room GROUP BY RoomStatus");
                chartRoomStatus.Series[0].Points.Clear();
                chartRoomStatus.ChartAreas[0].AxisX.LabelStyle.Enabled = false;
                chartRoomStatus.Series[0].IsValueShownAsLabel = true;
                foreach (DataRow row in dsStatus.Tables[0].Rows)
                chartRoomStatus.Series[0].Points.AddXY(row["TrangThai"], row["SoLuong"]);
                //so do top 5 loai phong duoc dat nhieu nhat
                DataSet dsTopRoom = Class_QLKS.LoadDuLieu(@"
                SELECT TOP 5 rt.Name AS TenLoai, COUNT(*) AS SoLanDat
                FROM Reservation rs
                JOIN Room r ON rs.RoomId = r.RoomId
                JOIN RoomType rt ON r.RoomTypeId = rt.RoomTypeId
                GROUP BY rt.Name ORDER BY SoLanDat DESC");
                chartTopRooms.Series[0].Points.Clear();
                chartTopRooms.ChartAreas[0].AxisX.LabelStyle.Enabled = true;
                chartTopRooms.ChartAreas[0].AxisX.LabelStyle.Angle = 0;
                chartTopRooms.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Arial", 9);
                chartTopRooms.Series[0].IsValueShownAsLabel = true;
                foreach (DataRow row in dsTopRoom.Tables[0].Rows)
                    chartTopRooms.Series[0].Points.AddXY(row["TenLoai"], row["SoLanDat"]);
                DataSet dsTopService = Class_QLKS.LoadDuLieu(@"
                SELECT TOP 5 s.ServiceName, COUNT(*) AS SoLanDung
                FROM [Order] o
                JOIN Service s ON o.ServiceId = s.ServiceId
                GROUP BY s.ServiceName ORDER BY SoLanDung DESC");
                chartTopServices.Series[0].Points.Clear();
                chartTopServices.ChartAreas[0].AxisX.LabelStyle.Enabled = false;
                chartTopServices.Series[0].IsValueShownAsLabel = true;
                foreach (DataRow row in dsTopService.Tables[0].Rows)
                chartTopServices.Series[0].Points.AddXY(row["ServiceName"], row["SoLanDung"]);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        bool isCollapsed = false;
        //them chuc nang nut menu
        private void btnMenu_Click(object sender, EventArgs e)
        {
            timerMenu.Start();
        }

        //them thoi gian
        private void timerMenu_Tick(object sender, EventArgs e)
        {
            int step = 15;
            int minWidth = 60;
            int maxWidth = 150;
            if (isCollapsed)
            {
                //mo rong menu
                panelMenu.Width += step;
                if (panelMenu.Width >= maxWidth)
                {
                    timerMenu.Stop();
                    isCollapsed = false;
                    btnMenu.Left = panelMenu.Width - btnMenu.Width;
                    foreach (Button btn in panelMenu.Controls.OfType<Button>())
                    {
                        if (btn != btnMenu && btn.Tag != null)
                            btn.Text = btn.Tag.ToString();
                    }
                    foreach (Button btn in panelLogout.Controls.OfType<Button>())
                    {
                        if (btn.Tag != null)
                            btn.Text = btn.Tag.ToString();
                    }
                }
            }
            else
            {
                //thu gon menu
                panelMenu.Width -= step;
                if (panelMenu.Width <= maxWidth - 40)
                {
                    foreach (Button btn in panelMenu.Controls.OfType<Button>())
                    {
                        if (btn != btnMenu)
                            btn.Text = "";
                    }
                    foreach (Button btn in panelLogout.Controls.OfType<Button>())
                    {
                        btn.Text = "";
                    }
                }
                if (panelMenu.Width <= minWidth)
                {
                    timerMenu.Stop();
                    isCollapsed = true;
                    btnMenu.Left = 5;
                }
            }
        }

        public void ShowDashboard()
        {
            panelMain.Controls.Clear();
            panelMain.Controls.Add(tableDashboard);
            LoadDashboardData();
        }

        //them chuc nang nut dashboard
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowDashboard();
        }

        //them chuc nang nut rooms
        private void btnRooms_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            FormRooms f2 = new FormRooms(this);  
            panelMain.Controls.Add(f2);
            f2.Show();
        }

        //them chuc nang nut reservation
        private void btnReservation_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            FormReservation f3 = new FormReservation(this);
            panelMain.Controls.Add(f3);
            f3.Show();
        }

        //them chuc nang nut service
        private void btnService_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            FormService f4 = new FormService(this);
            panelMain.Controls.Add(f4);
            f4.Show();
        }

        //them chuc nang nut room type
        private void btnRoomType_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            FormRoomType f5 = new FormRoomType(this);
            panelMain.Controls.Add(f5);
            f5.Show();
        }

        //them chuc nang nut bill
        private void btnBill_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            FormInvoice f6 = new FormInvoice(this);
            panelMain.Controls.Add(f6);
            f6.Show();
        }

        //them chuc nang nut import export
        private void btnImEX_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            FormImEx f7 = new FormImEx(this);
            panelMain.Controls.Add(f7);
            f7.Show();
        }

        //them chuc nang nut account
        private void btnAccount_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            FormAccount f8 = new FormAccount(this);
            panelMain.Controls.Add(f8);
            f8.Show();
        }

        //them chuc nang nut logout
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormLogin f = new FormLogin();
            f.ShowDialog();
            this.Close();
        }
    }
}
