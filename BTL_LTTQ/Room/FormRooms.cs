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
    public partial class FormRooms : Form
    {
        FormDashboard mainForm;

        public FormRooms(FormDashboard parentForm)
        {
            InitializeComponent();
            mainForm = parentForm;
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadRoomType();
            LoadRoomStatus();
            cbRoomType.SelectedIndexChanged += ComboBoxFilterChanged;
            cbStatus.SelectedIndexChanged += ComboBoxFilterChanged;
            LoadRooms();
        }

        //load roomtype vao cbb
        private void LoadRoomType()
        {
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT RoomTypeId, Name FROM RoomType", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                DataRow newRow = dt.NewRow();
                newRow["RoomTypeId"] = 0;
                newRow["Name"] = "Tất cả";
                dt.Rows.InsertAt(newRow, 0);

                cbRoomType.DataSource = dt;
                cbRoomType.DisplayMember = "Name";
                cbRoomType.ValueMember = "RoomTypeId";
            }
        }

        //load roomstatus vao cbb
        private void LoadRoomStatus()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Value");
            dt.Columns.Add("Text");
            dt.Rows.Add(0, "Tất cả");
            dt.Rows.Add(1, "Trống");
            dt.Rows.Add(2, "Đang sử dụng");
            dt.Rows.Add(3, "Đang dọn dẹp");

            cbStatus.DataSource = dt;
            cbStatus.DisplayMember = "Text";
            cbStatus.ValueMember = "Value";
        }

        //them chuc nang loc phong
        private void ComboBoxFilterChanged(object sender, EventArgs e)
        {
            LoadRooms();
        }

        public void LoadRooms()
        {
            flowRooms.Controls.Clear();
            if (cbRoomType.SelectedValue == null || cbStatus.SelectedValue == null)
                return;
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                string query = @"SELECT Room.RoomId, Room.RoomNumber, Room.RoomStatus, RoomType.Name, RoomType.Price
                                FROM Room 
                                JOIN RoomType ON Room.RoomTypeId = RoomType.RoomTypeId 
                                WHERE 1 = 1";

                int selectedRoomType = Convert.ToInt32(cbRoomType.SelectedValue);
                if (selectedRoomType != 0) //0 la tat ca loai phong
                    query += " AND Room.RoomTypeId = @RoomTypeId";

                int selectedStatus = Convert.ToInt32(cbStatus.SelectedValue);
                if (selectedStatus != 0) //0 la tat ca trang thai
                    query += " AND Room.RoomStatus = @RoomStatus";
                query += " ORDER BY Room.RoomNumber ASC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    if (selectedRoomType != 0)
                        cmd.Parameters.AddWithValue("@RoomTypeId", selectedRoomType);
                    if (selectedStatus != 0)
                        cmd.Parameters.AddWithValue("@RoomStatus", selectedStatus - 1);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        //tao btn phong
                        while (reader.Read())
                        {
                            Button btn = new Button();
                            btn.Width = 120;
                            btn.Height = 90;
                            btn.Font = new Font("Microsoft Sans Serif", 12, FontStyle.Bold);
                            btn.Text = "Phòng " + reader["RoomNumber"].ToString();
                            btn.Tag = new
                            {
                                RoomId = reader["RoomId"],
                                RoomNumber = reader["RoomNumber"],
                                RoomType = reader["Name"],
                                RoomStatus = reader["RoomStatus"],
                                Price = reader["Price"]
                            };
                            int status = (int)reader["RoomStatus"];
                            //set mau theo trang thai
                            btn.BackColor = (status == 0) ? Color.LightGreen :
                                            (status == 1) ? Color.OrangeRed : Color.LightYellow;
                            btn.Click += BtnRoom_Click;
                            flowRooms.Controls.Add(btn);
                        }
                    }
                }
            }
        }

        //lay reservationId tu roomId
        private int GetReservationId(int roomId)
        {
            int reservationId = 0;
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                string query = "SELECT ReservationId FROM Reservation WHERE RoomId = @RoomId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@RoomId", roomId);
                    con.Open();
                    reservationId = Convert.ToInt32(cmd.ExecuteScalar());
                    con.Close();
                }
            }
            return reservationId;
        }

        //lay dich vu da dat cho phong
        private string GetServicesForRoom(int roomId)
        {
            StringBuilder servicesInfo = new StringBuilder();

            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                string reservationQuery = @"
                SELECT TOP 1 r.ReservationId
                FROM Reservation r
                JOIN Room rm ON r.RoomId = rm.RoomId
                WHERE rm.RoomId = @RoomId AND r.Status IN (0, 1)
                ORDER BY r.CheckIn DESC";

                SqlCommand cmdReservation = new SqlCommand(reservationQuery, con);
                cmdReservation.Parameters.AddWithValue("@RoomId", roomId);
                int reservationId = 0;
                var result = cmdReservation.ExecuteScalar();
                if (result != DBNull.Value)
                {
                    reservationId = Convert.ToInt32(result);
                }

                if (reservationId == 0)
                {
                    servicesInfo.AppendLine("Phòng này chưa có đặt phòng.");
                    return servicesInfo.ToString();
                }
                string query = @"
                SELECT s.ServiceName
                FROM [Order] o
                JOIN Service s ON o.ServiceId = s.ServiceId
                WHERE o.ReservationId = @ReservationId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ReservationId", reservationId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.HasRows)
                    {
                        servicesInfo.AppendLine("khách chưa đặt dịch vụ");
                    }
                    else
                    {
                        while (reader.Read())
                        {
                            servicesInfo.AppendLine(reader["ServiceName"].ToString());
                        }
                    }
                }
            }

            return servicesInfo.ToString();
        }

        //kiem tra da thanh toan het chua
        private bool IsPaymentCompleted(int roomId)
        {
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                string query = @"
                SELECT TOP 1 
                i.PaidAmount, 
                (i.RoomCharge + i.ServiceCharge) AS TotalAmount
                FROM Invoice i
                JOIN Reservation r ON i.ReservationId = r.ReservationId
                WHERE r.RoomId = @RoomId
                ORDER BY r.CheckIn DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@RoomId", roomId);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    decimal paidAmount = reader.GetDecimal(0);
                    decimal totalAmount = reader.GetDecimal(1);
                    return paidAmount >= totalAmount;
                }
            }
            return false;
        }

        //them chuc nang nut room
        private void BtnRoom_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            dynamic roomData = clickedButton.Tag;
            ContextMenuStrip menu = new ContextMenuStrip();

            //them vao menu
            menu.Items.Add("Xem thông tin", null, (s, ev) =>
            {
                string info =
                    "Phòng số: " + roomData.RoomNumber + "\n" +
                    "Loại phòng: " + roomData.RoomType + "\n" +
                    "Giá: " + Convert.ToDecimal(roomData.Price).ToString("N0") + " VNĐ\n" +
                    "Trạng thái: " +
                    (roomData.RoomStatus == 0 ? "Trống" :
                     roomData.RoomStatus == 1 ? "Đang sử dụng" : "Đang dọn dẹp");

                //neu phong dang su dung thi hien dich vu da dat
                if (roomData.RoomStatus == 1)
                {
                    int roomId = Convert.ToInt32(roomData.RoomId);
                    string services = GetServicesForRoom(roomId);
                    info += "\n\nDịch vụ đã đặt:\n" + services;
                }
                MessageBox.Show(info, "Thông tin phòng", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });

            //neu phong dang su dung thi them chuc nang dat dich vu
            if (roomData.RoomStatus == 1)
            {
                menu.Items.Add("Đặt dịch vụ", null, (s, ev) =>
                {
                    int reservationId = GetReservationId(Convert.ToInt32(roomData.RoomId));
                    FormOrderService orderServiceForm = new FormOrderService(Convert.ToInt32(roomData.RoomId), reservationId);
                    orderServiceForm.ShowDialog();
                });

                menu.Items.Add("Đã trả phòng", null, (s, ev) =>
                {
                    int roomId = Convert.ToInt32(roomData.RoomId);
                    bool isPaid = IsPaymentCompleted(roomId);
                    if (isPaid)
                    {
                        int latestReservationId = 0;
                        using (SqlConnection con = Class_QLKS.KetNoi())
                        {
                            con.Open();
                            string queryReservation = @"
                            SELECT TOP 1 ReservationId
                            FROM Reservation
                            WHERE RoomId = @RoomId
                            ORDER BY CheckIn DESC";
                            SqlCommand cmd = new SqlCommand(queryReservation, con);
                            cmd.Parameters.AddWithValue("@RoomId", roomId);
                            var result = cmd.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                                latestReservationId = Convert.ToInt32(result);
                        }
                        using (SqlConnection con = Class_QLKS.KetNoi())
                        {
                            con.Open();
                            string queryUpdate = "UPDATE Reservation SET Status = 1 WHERE ReservationId = @ReservationId";
                            SqlCommand cmdUpdate = new SqlCommand(queryUpdate, con);
                            cmdUpdate.Parameters.AddWithValue("@ReservationId", latestReservationId);
                            cmdUpdate.ExecuteNonQuery();
                        }
                        UpdateRoomStatus(roomId, 2);
                        MessageBox.Show("Phòng đã được trả và chuyển sang 'Đang dọn dẹp'","", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadRooms();
                    }
                    else
                    {
                        MessageBox.Show("Khách chưa thanh toán đủ. Không thể trả phòng",
                            "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                });
            }

            //neu la phong dang don dep thi them chuc nang don dep xong
            else if (roomData.RoomStatus == 2)
            {
                menu.Items.Add("Dọn dẹp xong", null, (s, ev) =>
                {
                    UpdateRoomStatus(Convert.ToInt32(roomData.RoomId), 0);
                    MessageBox.Show("Phòng đã được dọn dẹp xong và chuyển sang trạng thái 'Trống'", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRooms();
                });
            }

            menu.Items.Add("Xóa phòng", null, (s, ev) =>
            {
                DeleteRoom(Convert.ToInt32(roomData.RoomId));
            });

            menu.Show(Cursor.Position);
        }

        private void UpdateRoomStatus(int roomId, int newStatus)
        {
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                string query = "UPDATE Room SET RoomStatus = @RoomStatus WHERE RoomId = @RoomId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@RoomStatus", newStatus);
                    cmd.Parameters.AddWithValue("@RoomId", roomId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
        }

        //them chuc nang xoa phong
        private void DeleteRoom(int roomId)
        {
            DialogResult confirm = MessageBox.Show(
                "bạn có chắc muốn xóa phòng này", "", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.No) return;
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                string checkQuery = "SELECT COUNT(*) FROM Reservation WHERE RoomId = @RoomId";
                SqlCommand cmdCheck = new SqlCommand(checkQuery, con);
                cmdCheck.Parameters.AddWithValue("@RoomId", roomId);

                int count = (int)cmdCheck.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("chỉ có thể xóa phòng mới", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string deleteQuery = "DELETE FROM Room WHERE RoomId = @RoomId";
                SqlCommand cmdDelete = new SqlCommand(deleteQuery, con);
                cmdDelete.Parameters.AddWithValue("@RoomId", roomId);
                cmdDelete.ExecuteNonQuery();

                MessageBox.Show("đã xóa phòng", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            LoadRooms();
        }

        //them chuc nang nut them phong
        private void btnNewRoom_Click(object sender, EventArgs e)
        {
            FormAddRoom addRoom = new FormAddRoom(this);
            addRoom.ShowDialog();
            LoadRooms();
        }
    }
}
