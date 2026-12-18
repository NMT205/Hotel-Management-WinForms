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
    public partial class FormReservation : Form
    {
        FormDashboard mainForm;
        FormGuest guestForm;
        private int RoomId;
        private int RoomTypeId;
        private int AccountId;
        public FormReservation(FormDashboard parentForm)
        {
            InitializeComponent();
            mainForm = parentForm;
            this.AccountId = 0;
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
        }

        public FormReservation(FormGuest parentForm, int accountId, int roomId, int roomTypeId)
        {
            InitializeComponent();
            guestForm = parentForm;
            this.AccountId = accountId; 
            this.RoomId = roomId;
            this.RoomTypeId = roomTypeId;
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            cbRoomType.SelectedIndexChanged -= cbRoomType_SelectedIndexChanged;
            LoadRoomTypes();
            cbRoomType.SelectedIndexChanged += cbRoomType_SelectedIndexChanged; 
            cbRooms.DataSource = null;
            cbGender.Items.Clear();
            cbGender.Items.Add("Nam");
            cbGender.Items.Add("Nữ");
            cbGender.SelectedIndex = 0;
            txtCC.MaxLength = 12;
            txtCC.KeyPress+=Class_QLKS.OnlyNum_KeyPress;
            txtSDT.MaxLength = 10;
            txtSDT.KeyPress += Class_QLKS.OnlyNum_KeyPress;
            if (RoomId > 0)
            {
                cbRoomType.SelectedValue = RoomTypeId;
                LoadRoomsForSelectedType();
                cbRooms.SelectedValue = RoomId;
            }
            LoadGuestInfo();
        }

        //load roomtype vo cbb 
        private void LoadRoomTypes()
        {
            using (SqlConnection con = Class_QLKS.MoKetNoi())
            {
                SqlCommand cmd = new SqlCommand(@"
                SELECT RoomTypeId, Name 
                FROM RoomType", con);

                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                DataRow blankRow = dt.NewRow();
                blankRow["RoomTypeId"] = 0; 
                blankRow["Name"] = "-- Chọn loại phòng --";
                dt.Rows.InsertAt(blankRow, 0);
                cbRoomType.DisplayMember = "Name";
                cbRoomType.ValueMember = "RoomTypeId";
                cbRoomType.DataSource = dt;
            }

            cbRoomType.SelectedIndex = 0; 
        }

        //load room vo cbb khi chon loai phong
        private void cbRoomType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbRoomType.SelectedValue == null || Convert.ToInt32(cbRoomType.SelectedValue) == 0)
            {
                cbRooms.DataSource = null;
                cbRooms.Items.Clear();
                cbRooms.Text = "";
                return;
            }
            using (SqlConnection con = Class_QLKS.MoKetNoi())
            {
                SqlCommand cmd = new SqlCommand(@"
                SELECT RoomId, RoomNumber
                FROM Room
                WHERE RoomStatus = 0 AND RoomTypeId = @RoomTypeId
                ORDER BY RoomNumber ASC", con);
                cmd.Parameters.AddWithValue("@RoomTypeId", cbRoomType.SelectedValue);
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                if (dt.Rows.Count > 0)
                {
                    cbRooms.DataSource = dt;
                    cbRooms.DisplayMember = "RoomNumber";
                    cbRooms.ValueMember = "RoomId";
                }
                else
                {
                    cbRooms.DataSource = null;
                    cbRooms.Items.Clear();
                    cbRooms.Text = "";
                }
            }
            errorProvider1.SetError((Control)sender, "");
        }

        private void LoadRoomsForSelectedType()
        {
            if (cbRoomType.SelectedValue == null || Convert.ToInt32(cbRoomType.SelectedValue) == 0)
            {
                cbRooms.DataSource = null;
                return;
            }

            using (SqlConnection con = Class_QLKS.MoKetNoi())
            {
                SqlCommand cmd = new SqlCommand(@"
                    SELECT RoomId, RoomNumber
                    FROM Room
                    WHERE RoomStatus = 0 AND RoomTypeId = @RoomTypeId
                    ORDER BY RoomNumber ASC", con);
                cmd.Parameters.AddWithValue("@RoomTypeId", cbRoomType.SelectedValue);
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                cbRooms.DataSource = dt;
                cbRooms.DisplayMember = "RoomNumber";
                cbRooms.ValueMember = "RoomId";
            }
        }

        private void LoadGuestInfo()
        {
            if (this.AccountId == 0) return; 
            using (SqlConnection con = Class_QLKS.MoKetNoi())
            {
                SqlCommand cmd = new SqlCommand(@"
                SELECT FirstName, LastName, NationalID, Gender, PhoneNumber, Email, Address
                FROM Guest
                WHERE AccountId = @AccountId", con);
                cmd.Parameters.AddWithValue("@AccountId", this.AccountId);
                SqlDataReader rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    txtHo.Text = rd["FirstName"].ToString();
                    tctTen.Text = rd["LastName"].ToString();
                    txtCC.Text = rd["NationalID"].ToString();
                    cbGender.SelectedIndex = (Convert.ToInt32(rd["Gender"]) == 1 ? 0 : 1);
                    txtSDT.Text = rd["PhoneNumber"].ToString();
                    txtEmail.Text = rd["Email"].ToString();
                    txtDC.Text = rd["Address"].ToString();
                    txtHo.Enabled = false;
                    tctTen.Enabled = false;
                    txtCC.Enabled = false;
                    txtSDT.Enabled = false;
                    txtEmail.Enabled = false;
                    txtDC.Enabled = false;
                    cbGender.Enabled = false;
                }
                rd.Close();
            }
        }

        //them chuc nang nut save
        private void btnSave_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool hasError = false;

            //check roomtype
            if (cbRoomType.SelectedIndex == 0 || cbRoomType.SelectedIndex == -1)
            {
                errorProvider1.SetError(cbRoomType, "Vui lòng chọn loại phòng");
                hasError = true;
            }
            //check room
            if (cbRooms.SelectedIndex == -1)
            {
                errorProvider1.SetError(cbRooms, "Không có phòng");
                hasError = true;
            }
            //check ho ten
            if (string.IsNullOrWhiteSpace(txtHo.Text))
            {
                errorProvider1.SetError(txtHo, "Họ không được để trống");
                hasError = true;
            }
            if (string.IsNullOrWhiteSpace(tctTen.Text))
            {
                errorProvider1.SetError(tctTen, "Tên không được để trống");
                hasError = true;
            }
            //check cccd
            if (string.IsNullOrWhiteSpace(txtCC.Text))
            {
                errorProvider1.SetError(txtCC, "CCCD không được để trống");
                hasError = true;
            }
            else if (txtCC.Text.Length != 12)
            {
                errorProvider1.SetError(txtCC, "CCCD phải đủ 12 số");
                hasError = true;
            }
            //check sdt
            if (string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                errorProvider1.SetError(txtSDT, "SĐT không được để trống");
                hasError = true;
            }
            else if (txtSDT.Text.Length != 10)
            {
                errorProvider1.SetError(txtSDT, "SĐT phải đủ 10 số");
                hasError = true;
            }
            else if (!txtSDT.Text.StartsWith("0"))
            {
                errorProvider1.SetError(txtSDT, "SĐT phải bắt đầu bằng số 0");
                hasError = true;
            }
            //check email
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                errorProvider1.SetError(txtEmail, "Email không được để trống");
                hasError = true;
            }
            else if (!txtEmail.Text.Contains("@") || !txtEmail.Text.EndsWith(".com"))
            {
                errorProvider1.SetError(txtEmail, "Sai định dạng email");
                hasError = true;
            }
            //check dia chi
            if (string.IsNullOrWhiteSpace(txtDC.Text))
            {
                errorProvider1.SetError(txtDC, "Địa chỉ không được để trống");
                hasError = true;
            }
            else if (txtDC.Text.Length < 5)
            {
                errorProvider1.SetError(txtDC, "Địa chỉ phải nhiều hơn 5 ký tự");
                hasError = true;
            }
            //check date
            if (dtCheckIn.Value.Date < DateTime.Today)
            {
                errorProvider1.SetError(dtCheckIn, "Ngày nhận phòng phải từ "+ DateTime.Today + " trở đi");
                hasError = true;
            }
            if ((dtCheckOut.Value - dtCheckIn.Value).TotalDays < 1)
            {
                errorProvider1.SetError(dtCheckOut, "Số ngày ở phải ít nhất 1 ngày");
                hasError = true;
            }

            if (hasError) return;
            //check cccd co ton tai khong
            using (SqlConnection con = Class_QLKS.MoKetNoi())
            {
                string queryCCCD = "SELECT FirstName, LastName FROM Guest WHERE NationalID = @NationalID";
                SqlCommand cmdCheckCCCD = new SqlCommand(queryCCCD, con);
                cmdCheckCCCD.Parameters.AddWithValue("@NationalID", txtCC.Text.Trim());
                SqlDataReader reader = cmdCheckCCCD.ExecuteReader();

                if (reader.Read())
                {
                    string dbFirstName = reader["FirstName"].ToString().Trim();
                    string dbLastName = reader["LastName"].ToString().Trim();

                    if (!string.Equals(dbFirstName, txtHo.Text.Trim(), StringComparison.OrdinalIgnoreCase) ||
                        !string.Equals(dbLastName, tctTen.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        reader.Close();
                        MessageBox.Show("CCCD này đã tồn tại nhưng tên không khớp với dữ liệu trước đó",
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                reader.Close();
            }
            DialogResult result = MessageBox.Show("Xác nhận đặt phòng", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
            try
            {
                using (SqlConnection con = Class_QLKS.MoKetNoi())
                {
                    SqlTransaction trans = con.BeginTransaction();

                    int newGuestId = 0;
                    //che do admin
                    if (this.AccountId == 0)
                    {
                        SqlCommand cmdGuest = new SqlCommand(@"
                        INSERT INTO Guest (FirstName, LastName, NationalID, Gender, PhoneNumber, Email, Address)
                        OUTPUT INSERTED.GuestId
                        VALUES (@FirstName, @LastName, @NationalID, @Gender, @Phone, @Email, @Address)", con, trans);
                        cmdGuest.Parameters.AddWithValue("@FirstName", txtHo.Text.Trim());
                        cmdGuest.Parameters.AddWithValue("@LastName", tctTen.Text.Trim());
                        cmdGuest.Parameters.AddWithValue("@NationalID", txtCC.Text.Trim());
                        cmdGuest.Parameters.AddWithValue("@Gender", cbGender.Text == "Nam" ? 1 : 0);
                        cmdGuest.Parameters.AddWithValue("@Phone", txtSDT.Text.Trim());
                        cmdGuest.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        cmdGuest.Parameters.AddWithValue("@Address", txtDC.Text.Trim());
                        newGuestId = (int)cmdGuest.ExecuteScalar();
                    }
                    else
                    {
                        //che do kkach
                        SqlCommand findGuest = new SqlCommand(
                            "SELECT GuestId FROM Guest WHERE AccountId = @AccountId", con, trans);
                        findGuest.Parameters.AddWithValue("@AccountId", this.AccountId);
                        object existGuest = findGuest.ExecuteScalar();

                        if (existGuest != null)
                        {
                            newGuestId = Convert.ToInt32(existGuest);
                        }
                        else
                        {
                            SqlCommand cmdGuest = new SqlCommand(@"
                            INSERT INTO Guest (FirstName, LastName, NationalID, Gender, PhoneNumber, Email, Address, AccountId)
                            OUTPUT INSERTED.GuestId
                            VALUES (@FirstName, @LastName, @NationalID, @Gender, @Phone, @Email, @Address, @AccountId)", con, trans);
                            cmdGuest.Parameters.AddWithValue("@FirstName", txtHo.Text.Trim());
                            cmdGuest.Parameters.AddWithValue("@LastName", tctTen.Text.Trim());
                            cmdGuest.Parameters.AddWithValue("@NationalID", txtCC.Text.Trim());
                            cmdGuest.Parameters.AddWithValue("@Gender", cbGender.Text == "Nam" ? 1 : 0);
                            cmdGuest.Parameters.AddWithValue("@Phone", txtSDT.Text.Trim());
                            cmdGuest.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                            cmdGuest.Parameters.AddWithValue("@Address", txtDC.Text.Trim());
                            cmdGuest.Parameters.AddWithValue("@AccountId", this.AccountId);
                            newGuestId = (int)cmdGuest.ExecuteScalar();
                        }
                    }

                    //insert reservation
                    SqlCommand cmdReservation = new SqlCommand(@"
                        INSERT INTO Reservation (GuestId, RoomId, CheckIn, CheckOut, Status)
                        OUTPUT INSERTED.ReservationId
                        VALUES (@GuestId, @RoomId, @CheckIn, @CheckOut, 0)", con, trans);
                    cmdReservation.Parameters.AddWithValue("@GuestId", newGuestId);
                    cmdReservation.Parameters.AddWithValue("@RoomId", cbRooms.SelectedValue);
                    cmdReservation.Parameters.AddWithValue("@CheckIn", dtCheckIn.Value);
                    cmdReservation.Parameters.AddWithValue("@CheckOut", dtCheckOut.Value);
                    int newReservationId = (int)cmdReservation.ExecuteScalar();

                    //update room status
                    SqlCommand cmdRoom = new SqlCommand(
                        "UPDATE Room SET RoomStatus = 1 WHERE RoomId = @RoomId", con, trans);
                    cmdRoom.Parameters.AddWithValue("@RoomId", cbRooms.SelectedValue);
                    cmdRoom.ExecuteNonQuery();

                    //select room price
                    SqlCommand cmdRoomPrice = new SqlCommand(
                        "SELECT Price FROM RoomType WHERE RoomTypeId = @RoomTypeId", con, trans);
                    cmdRoomPrice.Parameters.AddWithValue("@RoomTypeId", cbRoomType.SelectedValue);
                    decimal roomPrice = Convert.ToDecimal(cmdRoomPrice.ExecuteScalar());

                    //room charge
                    int numberOfNights = (dtCheckOut.Value - dtCheckIn.Value).Days;
                    decimal roomCharge = roomPrice * numberOfNights;

                    //insert invoice
                    SqlCommand cmdInvoice = new SqlCommand(@"
                        INSERT INTO Invoice (ReservationId, RoomCharge, ServiceCharge)
                        VALUES (@ReservationId, @RoomCharge, @ServiceCharge)", con, trans);
                    cmdInvoice.Parameters.AddWithValue("@ReservationId", newReservationId);
                    cmdInvoice.Parameters.AddWithValue("@RoomCharge", roomCharge);
                    cmdInvoice.Parameters.AddWithValue("@ServiceCharge", 0);
                    cmdInvoice.ExecuteNonQuery();

                    trans.Commit();
                    MessageBox.Show("đặt phòng và tạo hóa đơn thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cbRoomType.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void Error_ClearError(object sender, EventArgs e)
        {
            errorProvider1.SetError((Control)sender, "");
        }
    }
}
