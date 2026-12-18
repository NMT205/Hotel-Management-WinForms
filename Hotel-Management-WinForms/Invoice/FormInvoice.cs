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

namespace BTL_LTTQ
{
    public partial class FormInvoice : Form
    {
        FormDashboard mainForm;
        public FormInvoice(FormDashboard parentForm)
        {
            InitializeComponent();
            mainForm = parentForm;
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
        }

        private void FormInvoice_Load(object sender, EventArgs e)
        {
            LoadInvoice();
        }

        private void LoadInvoice()
        {
            flowPanel.Controls.Clear();

            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                string query = @"
                    SELECT i.InvoiceId, r.ReservationId, rm.RoomNumber,
                    g.FirstName + ' ' + g.LastName AS GuestName,
                    r.CheckIn, r.CheckOut,
                    (i.RoomCharge + i.ServiceCharge) AS TotalAmount,
                    r.Status AS ReservationStatus, rm.RoomStatus AS RoomStatus,
                    CASE 
                        WHEN rm.RoomStatus = 1 AND r.Status = 0 THEN N'Đang ở'
                        WHEN rm.RoomStatus = 2 AND r.Status = 1 THEN N'Đã trả phòng'
                        ELSE N'Đã trả phòng'
                    END AS StatusText
                    FROM Invoice i
                    JOIN Reservation r ON i.ReservationId = r.ReservationId
                    JOIN Guest g ON r.GuestId = g.GuestId
                    JOIN Room rm ON r.RoomId = rm.RoomId
                    WHERE (g.FirstName + ' ' + g.LastName LIKE @keyword
                    OR CAST(rm.RoomNumber AS NVARCHAR) LIKE @keyword)
                    ORDER BY r.CheckIn DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@keyword", "%" + txtSearch.Text.Trim() + "%");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    //check trang thai phong va khach
                    if (Convert.ToInt32(row["RoomStatus"]) == 2 && Convert.ToInt32(row["ReservationStatus"]) == 0)  // Phòng đang dọn dẹp và khách đang ở
                    {
                        UpdateReservationStatus(Convert.ToInt32(row["ReservationId"]), 1);
                    }
                    Panel item = new Panel();
                    item.Width = flowPanel.ClientSize.Width - 40;
                    item.Height = 100;
                    item.Padding = new Padding(10);
                    item.Margin = new Padding(10);
                    item.BackColor = Color.White;
                    item.BorderStyle = BorderStyle.FixedSingle;
                    item.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
                    //so phong
                    Label lblRoom = new Label();
                    lblRoom.Text = "Phòng: " + row["RoomNumber"].ToString();
                    lblRoom.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                    lblRoom.Location = new Point(10, 10);
                    lblRoom.AutoSize = true;
                    //ten khach
                    Label lblGuest = new Label();
                    lblGuest.Text = "Khách: " + row["GuestName"].ToString();
                    lblGuest.Font = new Font("Segoe UI", 10);
                    lblGuest.Location = new Point(10, 30);
                    lblGuest.AutoSize = true;
                    lblGuest.TextAlign = ContentAlignment.TopLeft;
                    lblGuest.MaximumSize = new Size(item.Width - 350, 0);
                    //thoi gian
                    Label lblTime = new Label();
                    lblTime.Text = $"Từ: {Convert.ToDateTime(row["CheckIn"]).ToString("dd/MM/yyyy HH:mm")}  →  " +
                    $"Đến: {Convert.ToDateTime(row["CheckOut"]).ToString("dd/MM/yyyy HH:mm")}";
                    lblTime.Location = new Point(10, 70);
                    lblTime.AutoSize = true;
                    lblTime.TextAlign = ContentAlignment.TopLeft;
                    lblTime.MaximumSize = new Size(item.Width - 310, 50);
                    //tong tien
                    Label lblTotal = new Label();
                    lblTotal.Text = "Tổng tiền: " + Convert.ToDecimal(row["TotalAmount"]).ToString("N0") + " VND";
                    lblTotal.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    lblTotal.Location = new Point(item.Width - 300, 35);
                    lblTotal.AutoSize = true;
                    //trang thai
                    Label lblStatus = new Label();
                    lblStatus.Text = row["StatusText"].ToString();
                    lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Italic);
                    lblStatus.ForeColor = row["StatusText"].ToString() == "Đang ở" ? Color.Green : Color.Gray;
                    lblStatus.Location = new Point(item.Width - 300, 65);
                    lblStatus.AutoSize = true;
                    //btnView
                    Button btnView = new Button();
                    btnView.Text = "Xem";
                    btnView.BackColor = Color.LightSkyBlue;
                    btnView.FlatStyle = FlatStyle.Flat;
                    btnView.Size = new Size(80, 30);
                    btnView.Location = new Point(item.Width - 100, 35);
                    btnView.Tag = row["ReservationId"];
                    btnView.Click += BtnView_Click;
                    item.Controls.Add(lblRoom);
                    item.Controls.Add(lblGuest);
                    item.Controls.Add(lblTime);
                    item.Controls.Add(lblTotal);
                    item.Controls.Add(lblStatus);
                    item.Controls.Add(btnView);
                    flowPanel.Controls.Add(item);
                }
            }
        }

        //cap nhat trang thai dat phong
        private void UpdateReservationStatus(int reservationId, int status)
        {
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                string updateQuery = "UPDATE Reservation SET Status = @Status WHERE ReservationId = @ReservationId";
                SqlCommand cmd = new SqlCommand(updateQuery, con);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@ReservationId", reservationId);
                cmd.ExecuteNonQuery();
            }
        }

        //chuc nang nut xem
        private void BtnView_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn?.Tag == null)
            {
                MessageBox.Show("Không tìm thấy thông tin đặt phòng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int reservationId = Convert.ToInt32(btn.Tag);
            FormInvoiceDetail formDetail = new FormInvoiceDetail(reservationId); formDetail.ShowDialog();
        }

        private void form_Resize(object sender, EventArgs e)
        {
            LoadInvoice();
        }

        //chuc nang tim kiem
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadInvoice();
        }

        //them chuc nang xoa tim kiem
        private void btnDelete_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadInvoice();
        }
    }
}
