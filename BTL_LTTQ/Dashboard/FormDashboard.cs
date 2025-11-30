using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BTL_LTTQ.BUS;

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
        DashboardBUS db = new DashboardBUS();

        public void LoadDashboardData()
        {
            try
            {
                //tong so phong
                lbTotalRoomsValue.Text = db.LayGiaTri("SELECT COUNT(*) FROM Room").ToString();
                //so phong dang su dung
                lbUsingRoomsValue.Text = db.LayGiaTri("SELECT COUNT(*) FROM Room WHERE RoomStatus = 1").ToString();
                //tong khach
                lbStaffValue.Text = db.LayGiaTri("SELECT COUNT(*) FROM Guest").ToString();
                //tong doanh thu
                lbRevenueValue.Text = db.LayTongDoanhThu().ToString("N0");
                //lay doanh thu theo thang
                DataSet dsRevenue = db.LayDoanhThuTheoThang();
                chartRevenue.Series[0].Points.Clear();
                chartRevenue.ChartAreas[0].AxisX.Interval = 1;
                chartRevenue.ChartAreas[0].AxisX.IsLabelAutoFit = true;
                chartRevenue.ChartAreas[0].AxisX.LabelAutoFitStyle =
                    System.Windows.Forms.DataVisualization.Charting.LabelAutoFitStyles.DecreaseFont |
                    System.Windows.Forms.DataVisualization.Charting.LabelAutoFitStyles.WordWrap;
                chartRevenue.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Arial", 8);
                chartRevenue.Series[0].IsValueShownAsLabel = true;
                foreach (DataRow row in dsRevenue.Tables[0].Rows)
                {
                    chartRevenue.Series[0].Points.AddXY("Thang " + row["Thang"], row["DoanhThu"]);
                }
                //trang thai phong
                DataSet dsStatus = db.LayTrangThaiPhong();
                chartRoomStatus.Series[0].Points.Clear();
                chartRoomStatus.Series[0].IsValueShownAsLabel = true;
                foreach (DataRow row in dsStatus.Tables[0].Rows)
                {
                    chartRoomStatus.Series[0].Points.AddXY(row["TrangThai"], row["SoLuong"]);
                }
                //top 5 loai phong
                DataSet dsTopRoom = db.LayTop5LoaiPhong();
                chartTopRooms.Series[0].Points.Clear();
                chartTopRooms.ChartAreas[0].AxisX.Interval = 1;
                chartTopRooms.ChartAreas[0].AxisX.IsLabelAutoFit = true;
                chartTopRooms.ChartAreas[0].AxisX.LabelAutoFitStyle =
                    System.Windows.Forms.DataVisualization.Charting.LabelAutoFitStyles.DecreaseFont |
                    System.Windows.Forms.DataVisualization.Charting.LabelAutoFitStyles.WordWrap;
                chartTopRooms.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Arial", 8);
                chartTopRooms.Series[0].IsValueShownAsLabel = true;
                foreach (DataRow row in dsTopRoom.Tables[0].Rows)
                {
                    chartTopRooms.Series[0].Points.AddXY(row["TenLoai"], row["SoLanDat"]);
                }
                //top 5 dich vu
                DataSet dsTopService = db.LayTop5DichVu();
                chartTopServices.Series[0].Points.Clear();
                chartTopServices.Series[0].IsValueShownAsLabel = true;
                chartTopServices.ChartAreas[0].AxisX.IsLabelAutoFit = true;
                chartTopServices.ChartAreas[0].AxisX.LabelAutoFitStyle =
                    System.Windows.Forms.DataVisualization.Charting.LabelAutoFitStyles.DecreaseFont |
                    System.Windows.Forms.DataVisualization.Charting.LabelAutoFitStyles.WordWrap;
                chartTopServices.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Arial", 8);
                foreach (DataRow row in dsTopService.Tables[0].Rows)
                {
                    chartTopServices.Series[0].Points.AddXY(row["ServiceName"], row["SoLanDung"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi: " + ex.Message);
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
