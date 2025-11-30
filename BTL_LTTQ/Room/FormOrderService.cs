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
    public partial class FormOrderService : Form
    {
        private int roomId;
        private decimal totalCost = 0;
        private int reservationId;

        public class ListBoxItemEx
        {
            public string Text { get; set; }
            public object Tag { get; set; }
            public override string ToString()
            {
                return Text;
            }
        }

        public FormOrderService(int roomId, int reservationId)
        {
            InitializeComponent();
            this.roomId = roomId;
            this.reservationId = reservationId;
            LoadServices();
        }

        //them service vao listbox
        private void LoadServices()
        {
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                string query = "SELECT ServiceId, ServiceName, Price FROM Service";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                lstBoxServices.Items.Clear();

                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["ServiceId"]);
                    string name = reader["ServiceName"].ToString();
                    decimal price = Convert.ToDecimal(reader["Price"]);
                    //them vao listbox
                    lstBoxServices.Items.Add(new ListBoxItemEx
                    {
                        Text = $"{name} - {price.ToString("N0")} VND",
                        Tag = new { ServiceId = id, Price = price } 
                    });
                }
                reader.Close();
            }
        }

        //them chuc nang nut dat dich vu
        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (lstBoxServices.SelectedItems.Count == 0)
            {
                MessageBox.Show("chưa chọn dịch vụ");
                return;
            }
            int latestReservationId = 0;
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                string queryReservation = @"
                    SELECT TOP 1 r.ReservationId
                    FROM Reservation r
                    JOIN Room rm ON r.RoomId = rm.RoomId
                    WHERE rm.RoomId = @RoomId AND r.Status IN (0, 1)
                    ORDER BY r.CheckIn DESC";
                using (SqlCommand cmd = new SqlCommand(queryReservation, con))
                {
                    cmd.Parameters.AddWithValue("@RoomId", roomId);
                    con.Open();

                    var result = cmd.ExecuteScalar();
                    if (result != DBNull.Value && result != null)
                        latestReservationId = Convert.ToInt32(result);

                    con.Close();
                }
            }

            if (latestReservationId == 0)
            {
                MessageBox.Show("Không tìm thấy đơn đặt phòng cho phòng này");
                return;
            }

            //them dich vu vao order
            foreach (var selected in lstBoxServices.SelectedItems)
            {
                ListBoxItemEx item = (ListBoxItemEx)selected;
                dynamic data = item.Tag;

                int serviceId = data.ServiceId;
                decimal price = data.Price;
                int quantity = 1;
                //insert order
                using (SqlConnection con = Class_QLKS.KetNoi())
                {
                    string query = "INSERT INTO [Order] (ServiceId, ReservationId, Quantity, OrderPrice) " +
                                   "VALUES (@ServiceId, @ReservationId, @Quantity, @OrderPrice)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ServiceId", serviceId);
                        cmd.Parameters.AddWithValue("@ReservationId", latestReservationId);
                        cmd.Parameters.AddWithValue("@Quantity", quantity);
                        cmd.Parameters.AddWithValue("@OrderPrice", price * quantity);

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    //update invoice
                    string queryInvoiceUpdate = @"
                        UPDATE Invoice
                        SET ServiceCharge = 
                        (SELECT SUM(OrderPrice) FROM [Order] WHERE ReservationId = @ReservationId)
                        WHERE ReservationId = @ReservationId";
                    using (SqlCommand cmdInvoice = new SqlCommand(queryInvoiceUpdate, con))
                    {
                        cmdInvoice.Parameters.AddWithValue("@ReservationId", latestReservationId);
                        con.Open();
                        cmdInvoice.ExecuteNonQuery();
                        con.Close();
                    }
                }
            }
            MessageBox.Show("đã đặt dịch vụ");
            lblTotal.Text = "Tổng cộng: " + totalCost.ToString("N0") + " VNĐ";
            this.Close();
        }

        private void lstBoxServices_DoubleClick(object sender, EventArgs e)
        {
            if (lstBoxServices.SelectedItem is ListBoxItemEx item)
            {
                dynamic data = item.Tag;
                decimal price = data.Price;

                totalCost = price;
                lblTotal.Text = "Tổng cộng: " + totalCost.ToString("N0") + " VNĐ";
            }
        }

        //them chuc nang nut huy
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
