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
    public partial class FormEditRoomType : Form
    {
        private int roomTypeId;
        public FormEditRoomType(int id)
        {
            InitializeComponent();
            roomTypeId = id;
        }


        //tai thong tin loai phong 
        private void FormEditRoomType_Load(object sender, EventArgs e)
        {
            txtMaxGuest.KeyPress+=Class_QLKS.OnlyNum_KeyPress;
            txtPrice.KeyPress += Class_QLKS.OnlyNum_KeyPress;
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT RoomTypeId, Name, Price, MaxGuest FROM RoomType WHERE RoomTypeId = @RoomTypeId",
                    con);
                da.SelectCommand.Parameters.AddWithValue("@RoomTypeId", roomTypeId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtNameRoomType.Text = row["Name"].ToString();
                    txtPrice.Text = row["Price"].ToString();
                    txtMaxGuest.Text = row["MaxGuest"].ToString();
                }
            }
        }

        //them chuc nang nut save
        private void btnSave_Click(object sender, EventArgs e)
        {
            //check textbox
            if (string.IsNullOrWhiteSpace(txtNameRoomType.Text) || string.IsNullOrWhiteSpace(txtPrice.Text) || string.IsNullOrWhiteSpace(txtMaxGuest.Text))
            {
                MessageBox.Show("phải nhập đầy đủ thông tin loại phòng");
                return;
            }
            decimal price;
            int maxGuest;
            //check gia
            if (!decimal.TryParse(txtPrice.Text, out price) || price < 100000)
            {
                MessageBox.Show("giá phải lớn hơn 100000");
                return;
            }
            //check guest
            if (!int.TryParse(txtMaxGuest.Text, out maxGuest) || maxGuest <= 0 || maxGuest > 20)
            {
                MessageBox.Show("Số khách không được lớn hơn 0 và không vượt quá 20");
                return;
            }
            DialogResult result = MessageBox.Show("Xác nhận sửa loại phòng đã chọn", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                string query = @"UPDATE RoomType 
                SET Name = @Name, Price = @Price, MaxGuest = @MaxGuest 
                WHERE RoomTypeId = @RoomTypeId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", txtNameRoomType.Text);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@MaxGuest", maxGuest);
                cmd.Parameters.AddWithValue("@RoomTypeId", roomTypeId);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Đã sửa loại phòng");
            this.Close(); 
        }

        //them chuc nang nut huy
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
