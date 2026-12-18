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
    public partial class FormAddRoom : Form
    {
        FormRooms parentForm;
        public FormAddRoom(FormRooms form)
        {
            InitializeComponent();
            parentForm = form;  
            LoadRoomType();
            LoadStatus();
        }

        SqlConnection con = Class_QLKS.KetNoi();

        private void Form_AddRoom_Load(object sender, EventArgs e)
        {
            txtRoomNumber.KeyPress += Class_QLKS.OnlyNum_KeyPress;
        }

        //load roomtype vao cbb
        private void LoadRoomType()
        {
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter("SELECT RoomTypeId, Name FROM RoomType", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();
            cbRoomType.DataSource = dt;
            cbRoomType.DisplayMember = "Name";
            cbRoomType.ValueMember = "RoomTypeId";
        }

        //load status vao cbb
        private void LoadStatus()
        {
            cbStatus.Items.Add("Trống");    // 0
            cbStatus.Items.Add("Đang sử dụng"); // 1
            cbStatus.Items.Add("Đang dọn dẹp"); // 2
            cbStatus.SelectedIndex = 0;
        }

        //them chuc nang nut save
        private void btnSave_Click(object sender, EventArgs e)
        {
            int roomNumber;
            int.TryParse(txtRoomNumber.Text, out roomNumber);
            if (roomNumber < 1 || roomNumber > 999)
            {
                MessageBox.Show("Số phòng phải nằm trong khoảng từ 1 đến 999", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DialogResult result = MessageBox.Show("xác nhận thêm phòng này này", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
            string query = "INSERT INTO Room (RoomNumber, RoomStatus, RoomTypeId) VALUES (@RoomNumber, @RoomStatus, @RoomTypeId)";
            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@RoomNumber", roomNumber);
            cmd.Parameters.AddWithValue("@RoomStatus", cbStatus.SelectedIndex);
            cmd.Parameters.AddWithValue("@RoomTypeId", cbRoomType.SelectedValue);
            cmd.ExecuteNonQuery();
            con.Close();
            parentForm.LoadRooms();
            MessageBox.Show("Thêm phòng thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        //them chuc nang nut huy
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
