using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTL_LTTQ
{
    public partial class FormServiceGuest : Form
    {
        FormGuest guestForm;
        int accountId;
        public FormServiceGuest(FormGuest parentForm, int accId)
        {
            InitializeComponent();
            guestForm = parentForm;
            accountId = accId;
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
        }

        private void FormServiceGuest_Load(object sender, EventArgs e)
        {
            LoadMyRooms();
            LoadServiceList();
        }

        private void LoadMyRooms()
        {
            cbRooms.Items.Clear();
            cbRooms.DataSource = null;

            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                string query = @"
                SELECT DISTINCT rm.RoomId, rm.RoomNumber
                FROM Reservation r
                JOIN Guest g ON r.GuestId = g.GuestId
                JOIN Room rm ON r.RoomId = rm.RoomId
                WHERE g.AccountId = @AccId AND r.Status = 0";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@AccId", accountId);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    cbRooms.Items.Clear();
                    cbRooms.Text = "chưa đặt phòng";
                    return;
                }
                cbRooms.DataSource = dt;
                cbRooms.DisplayMember = "RoomNumber";
                cbRooms.ValueMember = "RoomId";
            }
        }

        private void LoadServiceList()
        {
            flowPanel.Controls.Clear();

            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT ServiceId, ServiceName, Price, ImageURL, Description FROM Service", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    Panel item = new Panel();
                    item.Width = flowPanel.ClientSize.Width - 40;
                    item.Height = 95;
                    item.Padding = new Padding(10);
                    item.Margin = new Padding(10);
                    item.BackColor = Color.White;
                    item.BorderStyle = BorderStyle.FixedSingle;
                    item.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
                    //them anh
                    PictureBox img = new PictureBox
                    {
                        Width = 80,
                        Height = 60,
                        SizeMode = PictureBoxSizeMode.Zoom,
                        Location = new Point(10, 15)
                    };
                    string imagePath = row["ImageURL"].ToString();
                    if (!Path.IsPathRooted(imagePath))
                    {
                        string imgFolder = Path.Combine(Application.StartupPath, "Resources", "img");
                        imagePath = Path.Combine(imgFolder, imagePath);
                    }
                    if (File.Exists(imagePath))
                    {
                        img.Image = LoadImage(imagePath);
                    }
                    //them ten dich vu
                    Label lblName = new Label();
                    lblName.Text = row["ServiceName"].ToString();
                    lblName.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                    lblName.AutoSize = true;
                    lblName.Location = new Point(90, 10);
                    //them mo ta
                    Label lblDescription = new Label();
                    lblDescription.Text = row["Description"].ToString();
                    lblDescription.AutoSize = true;
                    lblDescription.Location = new Point(90, 45);
                    lblDescription.ForeColor = Color.Black;
                    lblDescription.MaximumSize = new Size(item.Width - 350, 50);
                    //them gia
                    Label lblPrice = new Label();
                    lblPrice.Text = Convert.ToDecimal(row["Price"]).ToString("N0") + " VNĐ";
                    lblPrice.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                    lblPrice.AutoSize = true;
                    lblPrice.Location = new Point(item.Width - 300, 33);
                    //them nut dat
                    Button btnOrder = new Button();
                    btnOrder.Text = "Đặt dịch vụ";
                    btnOrder.ForeColor = Color.White;
                    btnOrder.BackColor = Color.DarkCyan;
                    btnOrder.FlatStyle = FlatStyle.Flat;
                    btnOrder.Location = new Point(item.Width - 130, 30);
                    btnOrder.Size = new Size(110, 32);
                    btnOrder.Tag = row["ServiceId"];
                    btnOrder.Cursor = Cursors.Hand;
                    btnOrder.Click += BtnOrder_Click;
                    item.Controls.Add(img);
                    item.Controls.Add(lblName);
                    item.Controls.Add(lblDescription);
                    item.Controls.Add(lblPrice);
                    item.Controls.Add(btnOrder);
                    flowPanel.Controls.Add(item);
                }
            }
        }

        private Image LoadImage(string path)
        {
            if (File.Exists(path))
            {
                using (var img = Image.FromFile(path))
                {
                    return new Bitmap(img);
                }
            }
            return null;
        }

        //them chuc nang nut dat
        private void BtnOrder_Click(object sender, EventArgs e)
        {
            if (cbRooms.SelectedValue == null)
            {
                MessageBox.Show("chưa chọn phòng để đặt dịch vụ");
                return;
            }
            int roomId = Convert.ToInt32(cbRooms.SelectedValue);
            int serviceId = Convert.ToInt32(((Button)sender).Tag);
            int latestReservationId = 0;
            decimal servicePrice = 0;
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                string queryReservation = @"
                SELECT TOP 1 r.ReservationId
                FROM Reservation r
                JOIN Room rm ON r.RoomId = rm.RoomId
                WHERE rm.RoomId = @RoomId AND r.Status IN (0, 1)
                ORDER BY r.CheckIn DESC";
                SqlCommand cmd = new SqlCommand(queryReservation, con);
                cmd.Parameters.AddWithValue("@RoomId", roomId);
                con.Open();
                var result = cmd.ExecuteScalar();
                con.Close();
                if (result == null || result == DBNull.Value)
                {
                    MessageBox.Show("chưa đặt phòng này");
                    return;
                }
                latestReservationId = Convert.ToInt32(result);
            }
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                string queryPrice = "SELECT Price FROM Service WHERE ServiceId = @ServiceId";
                SqlCommand cmd = new SqlCommand(queryPrice, con);
                cmd.Parameters.AddWithValue("@ServiceId", serviceId);
                con.Open();
                servicePrice = Convert.ToDecimal(cmd.ExecuteScalar());
                con.Close();
            }
            //insert order
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                string queryInsertOrder = @"
                INSERT INTO [Order] (ServiceId, ReservationId, Quantity, OrderPrice)
                VALUES (@ServiceId, @ReservationId, @Quantity, @OrderPrice)";
                SqlCommand cmd = new SqlCommand(queryInsertOrder, con);
                cmd.Parameters.AddWithValue("@ServiceId", serviceId);
                cmd.Parameters.AddWithValue("@ReservationId", latestReservationId);
                cmd.Parameters.AddWithValue("@Quantity", 1);
                cmd.Parameters.AddWithValue("@OrderPrice", servicePrice);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            //update invoice
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                string queryUpdateInvoice = @"
                UPDATE Invoice
                SET ServiceCharge = (
                SELECT SUM(OrderPrice) FROM [Order] WHERE ReservationId = @ReservationId)
                WHERE ReservationId = @ReservationId";
                SqlCommand cmd = new SqlCommand(queryUpdateInvoice, con);
                cmd.Parameters.AddWithValue("@ReservationId", latestReservationId);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            MessageBox.Show("đặt dịch vụ thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FormServiceGuest_Resize(object sender, EventArgs e)
        {
            LoadServiceList();
        }
    }
}
