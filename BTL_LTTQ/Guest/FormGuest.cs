using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BTL_LTTQ
{
    public partial class FormGuest : Form
    {
        public int AccountId { get; private set; }
        public FormGuest(int accountId)
        {
            InitializeComponent();
            this.AccountId = accountId;
        }

        private void FormGuest_Load(object sender, EventArgs e)
        {
            LoadRoomTypes();
            LoadEmptyRooms();
            foreach (Button btn in panelMenu.Controls.OfType<Button>())
            {
                btn.Tag = btn.Text;
            }
            foreach (Button btn in panelLogout.Controls.OfType<Button>())
            {
                btn.Tag = btn.Text;
            }
        }

        //load roomtype
        private void LoadRoomTypes()
        {
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT RoomTypeId, Name FROM RoomType", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                DataRow newRow = dt.NewRow();
                newRow["RoomTypeId"] = 0;
                newRow["Name"] = "Tất cả";
                dt.Rows.InsertAt(newRow, 0);
                cbRoomType.DataSource = dt;
                cbRoomType.DisplayMember = "Name";
                cbRoomType.ValueMember = "RoomTypeId";
                cbRoomType.SelectedIndexChanged += (s, ev) => LoadEmptyRooms();
            }
        }

        //load empty rooms
        private void LoadEmptyRooms()
        {
            flowPanel.Controls.Clear();
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();

                string query = @"
                SELECT r.RoomId, r.RoomNumber, r.RoomTypeId, rt.Name AS RoomType, rt.MaxGuest, rt.Price
                FROM Room r JOIN RoomType rt ON r.RoomTypeId = rt.RoomTypeId
                WHERE r.RoomStatus = 0";
                if (cbRoomType.SelectedValue != null && Convert.ToInt32(cbRoomType.SelectedValue) != 0)
                {
                    query += " AND r.RoomTypeId = @RoomTypeId";
                }
                SqlCommand cmd = new SqlCommand(query, con);
                if (cbRoomType.SelectedValue != null && Convert.ToInt32(cbRoomType.SelectedValue) != 0)
                {
                    cmd.Parameters.AddWithValue("@RoomTypeId", Convert.ToInt32(cbRoomType.SelectedValue));
                }
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    AddRoomItem(
                        Convert.ToInt32(reader["RoomId"]),
                        Convert.ToInt32(reader["RoomTypeId"]),
                        reader["RoomNumber"].ToString(),
                        reader["RoomType"].ToString(),
                        Convert.ToInt32(reader["MaxGuest"]),
                        Convert.ToDecimal(reader["Price"])
                    );
                }
            }
        }

        private void AddRoomItem(int roomId, int roomTypeId, string roomNumber, string roomType, int maxGuest, decimal price)
        {
            Panel item = new Panel();
            item.Width = flowPanel.ClientSize.Width - 40;
            item.Height = 130;
            item.Padding = new Padding(12);
            item.Margin = new Padding(10);
            item.BackColor = Color.White;
            item.BorderStyle = BorderStyle.FixedSingle;
            //them so phong
            Label lblRoom = new Label();
            lblRoom.Text = $"Phòng {roomNumber}";
            lblRoom.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblRoom.AutoSize = true;
            lblRoom.Location = new Point(10, 10);
            //them loai phong
            Label lblType = new Label();
            lblType.Text = $"Loại: {roomType}";
            lblType.Font = new Font("Segoe UI", 10);
            lblType.AutoSize = true;
            lblType.Location = new Point(10, 40);
            //them so khach toi da
            Label lblGuest = new Label();
            lblGuest.Text = $"Số khách tối đa: {maxGuest}";
            lblGuest.Font = new Font("Segoe UI", 10);
            lblGuest.AutoSize = true;
            lblGuest.Location = new Point(10, 65);
            //them gia
            Label lblPrice = new Label();
            lblPrice.Text = $"Giá: {price:N0} VNĐ";
            lblPrice.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblPrice.ForeColor = Color.DarkRed;
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(10, 90);
            //them nut dat phong
            Button btnBook = new Button();
            btnBook.Text = "Đặt phòng";
            btnBook.BackColor = Color.DarkCyan;
            btnBook.ForeColor = Color.White;
            btnBook.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnBook.Height = 32;
            btnBook.Width = 110;
            btnBook.Location = new Point(item.Width - 130, item.Height - 45);
            btnBook.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            btnBook.Tag = roomId;
            btnBook.AccessibleDescription = roomTypeId.ToString();
            btnBook.FlatStyle = FlatStyle.Flat;
            btnBook.FlatAppearance.BorderSize = 0;
            btnBook.Cursor = Cursors.Hand;
            btnBook.Click += BtnBook_Click;
            item.Controls.Add(lblRoom);
            item.Controls.Add(lblType);
            item.Controls.Add(lblGuest);
            item.Controls.Add(lblPrice);
            item.Controls.Add(btnBook);
            flowPanel.Controls.Add(item);
        }

        //them chuc nang nut dat phong
        private void BtnBook_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int roomId = Convert.ToInt32(btn.Tag);
            int roomTypeId = Convert.ToInt32(btn.AccessibleDescription);

            FormReservation frm = new FormReservation(this, AccountId, roomId, roomTypeId);
            panelMain.Controls.Clear();
            panelMain.Controls.Add(frm);
            frm.Show();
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

        public void ShowGuest()
        {
            panelMain.Controls.Clear();
            panelMain.Controls.Add(panelGuestView);

            LoadRoomTypes();
            LoadEmptyRooms();
        }

        //them chuc nang rooms
        private void btnRooms_Click(object sender, EventArgs e)
        {
            ShowGuest();
        }

        private void panelGuestView_Resize(object sender, EventArgs e)
        {
            LoadEmptyRooms();
        }

        //them chuc nang nut reservation
        private void btnReservation_Click(object sender, EventArgs e)
        {
            FormReservation f3 = new FormReservation(this, AccountId, 0, 0);
            panelMain.Controls.Clear();
            panelMain.Controls.Add(f3);
            f3.Show();
        }

        //them chuc nang nut service
        private void btnService_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            FormServiceGuest f4 = new FormServiceGuest(this, AccountId);
            panelMain.Controls.Add(f4);
            f4.Show();
        }

        //them chuc nang nut bill
        private void btnBill_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            FormInvoiceGuest f5 = new FormInvoiceGuest(this, AccountId);
            panelMain.Controls.Add(f5);
            f5.Show();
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
