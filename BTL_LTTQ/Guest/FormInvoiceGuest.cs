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
    public partial class FormInvoiceGuest : Form
    {
        FormGuest guestForm;
        int accountId;
        public FormInvoiceGuest(FormGuest parentForm, int accId)
        {
            InitializeComponent();
            guestForm = parentForm;
            accountId = accId;
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
        }

        private void FormInvoiceGuest_Load(object sender, EventArgs e)
        {
            LoadInvoices();
            btnSearch.Click += BtnSearch_Click;
            txtSearch.KeyPress+=Class_QLKS.OnlyNum_KeyPress;
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            LoadInvoices();
        }
        
        private void LoadInvoices()
        {
            flowPanel.Controls.Clear();

            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                string query = @"
                SELECT i.InvoiceId, r.ReservationId, rm.RoomNumber,
                g.FirstName + ' ' + g.LastName AS GuestName,
                r.CheckIn, r.CheckOut, i.RoomCharge, i.ServiceCharge,
                (i.RoomCharge + i.ServiceCharge) AS TotalAmount,
                r.Status AS ReservationStatus
                FROM Invoice i JOIN Reservation r ON i.ReservationId = r.ReservationId
                JOIN Guest g ON r.GuestId = g.GuestId
                JOIN Room rm ON r.RoomId = rm.RoomId
                WHERE g.AccountId = @AccountId AND CAST(rm.RoomNumber AS NVARCHAR) LIKE @keyword
                ORDER BY r.CheckIn DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@keyword", "%" + txtSearch.Text.Trim() + "%");
                cmd.Parameters.AddWithValue("@AccountId", accountId);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    AddInvoiceItem(reader);
                }
            }
        }

        private void AddInvoiceItem(SqlDataReader reader)
        {
            Panel item = new Panel();
            item.Width = flowPanel.ClientSize.Width - 40;
            item.Height = 135;
            item.Margin = new Padding(10);
            item.BackColor = Color.White;
            item.BorderStyle = BorderStyle.FixedSingle;
            string guest = reader["GuestName"].ToString();
            string room = "Phòng " + reader["RoomNumber"].ToString();
            DateTime checkIn = Convert.ToDateTime(reader["CheckIn"]);
            DateTime checkOut = Convert.ToDateTime(reader["CheckOut"]);
            decimal roomCharge = Convert.ToDecimal(reader["RoomCharge"]);
            decimal svcCharge = Convert.ToDecimal(reader["ServiceCharge"]);
            decimal total = Convert.ToDecimal(reader["TotalAmount"]);
            int resStatus = Convert.ToInt32(reader["ReservationStatus"]);
            string statusText =
                (resStatus == 0) ? "Đang ở" :
                (resStatus == 1) ? "Đã trả phòng" : "Không xác định";
            Color statusColor =
                (resStatus == 0) ? Color.Orange :
                (resStatus == 1) ? Color.LightGreen : Color.LightGray;
            //them ten va phong
            Label lblTitle = new Label();
            lblTitle.Text = guest + " - " + room;
            lblTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTitle.Location = new Point(10, 10);
            lblTitle.AutoSize = true;
            //them thoi gian checkin checkout
            Label lblDate = new Label();
            lblDate.Text = $"Check-in: {checkIn:dd/MM/yyyy}   |   Check-out: {checkOut:dd/MM/yyyy}";
            lblDate.Font = new Font("Segoe UI", 10);
            lblDate.Location = new Point(10, 45);
            lblDate.AutoSize = true;
            //them tong tien
            Label lblMoney = new Label();
            lblMoney.Text =
                $"Tiền phòng: {roomCharge:N0} VNĐ\n" +
                $"Dịch vụ: {svcCharge:N0} VNĐ\n" +
                $"Tổng cộng: {total:N0} VNĐ";
            lblMoney.Font = new Font("Segoe UI", 10);
            lblMoney.Location = new Point(10, 75);
            lblMoney.AutoSize = true;
            //them trang thai
            Label lblStatus = new Label();
            lblStatus.Text = statusText;
            lblStatus.BackColor = statusColor;
            lblStatus.ForeColor = Color.Black;
            lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblStatus.AutoSize = true;
            lblStatus.Padding = new Padding(5);
            lblStatus.Location = new Point(item.Width - 120, 10);
            item.Controls.Add(lblTitle);
            item.Controls.Add(lblDate);
            item.Controls.Add(lblMoney);
            item.Controls.Add(lblStatus);
            flowPanel.Controls.Add(item);
        }

        //them chuc nang nut xoa
        private void btnDelete_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadInvoices();
        }

        private void FormInvoiceGuest_Resize(object sender, EventArgs e)
        {
            LoadInvoices();
        }
    }
}
