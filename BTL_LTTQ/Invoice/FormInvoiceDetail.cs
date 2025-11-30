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
    public partial class FormInvoiceDetail : Form
    {
        private int invoiceId;

        public FormInvoiceDetail(int invoiceId)
        {
            InitializeComponent();
            this.invoiceId = invoiceId;
        }

        private void FormInvoiceDetail_Load(object sender, EventArgs e)
        {
            LoadInvoiceDetail();
        }

        private void LoadInvoiceDetail()
        {
            using (SqlConnection conn = Class_QLKS.KetNoi())
            {
                string query = @"
                SELECT i.InvoiceId, r.ReservationId, rm.RoomNumber,
                CONCAT(g.FirstName, ' ', g.LastName) AS GuestName,
                r.CheckIn,
                r.CheckOut,
                CASE r.Status 
                    WHEN 0 THEN N'Đang ở'
                    WHEN 1 THEN N'Đã trả phòng'
                END AS StatusText,
                i.RoomCharge, i.ServiceCharge,
                (i.RoomCharge + i.ServiceCharge) AS Total, i.PaidAmount
                FROM Invoice i
                JOIN Reservation r ON i.ReservationId = r.ReservationId
                JOIN Room rm ON r.RoomId = rm.RoomId
                JOIN Guest g ON r.GuestId = g.GuestId
                WHERE i.InvoiceId = @InvoiceId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblRoomNumber.Text = reader["RoomNumber"].ToString();
                        lblGuestName.Text = reader["GuestName"].ToString();
                        lblCheckIn.Text = Convert.ToDateTime(reader["CheckIn"]).ToString("dd/MM/yyyy");
                        lblCheckOut.Text = Convert.ToDateTime(reader["CheckOut"]).ToString("dd/MM/yyyy");
                        lblStatus.Text = reader["StatusText"].ToString();
                        lblRoomCharge.Text = $"{reader["RoomCharge"]:N0} VND";
                        lblServiceCharge.Text = $"{reader["ServiceCharge"]:N0} VND";
                        lblTotal.Text = $"{reader["Total"]:N0} VND";
                        lblPaid.Text = $"{reader["PaidAmount"]:N0} VND";
                    }
                }
            }
        }

        //them chuc nang thanh toan
        private void btnDTT_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Class_QLKS.KetNoi())
            {
                string query = @"
                UPDATE Invoice 
                SET PaidAmount = (RoomCharge + ServiceCharge)
                WHERE InvoiceId = @InvoiceId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Đã thanh toán thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadInvoiceDetail();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy hóa đơn cần cập nhật", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}