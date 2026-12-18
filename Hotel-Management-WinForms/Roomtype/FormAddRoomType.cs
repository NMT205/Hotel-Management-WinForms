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
    public partial class FormAddRoomType : Form
    {
        public FormAddRoomType()
        {
            InitializeComponent();
        }

        private void FormAddRoomType_Load(object sender, EventArgs e)
        {
            txtMaxGuest.KeyPress+=Class_QLKS.OnlyNum_KeyPress;
            txtPrice.KeyPress += Class_QLKS.OnlyNum_KeyPress;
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
            if (!decimal.TryParse(txtPrice.Text, out price) || price<100000)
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
            DialogResult result = MessageBox.Show("Xác nhận thêm loại phòng", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                string checkQuery = "SELECT COUNT(*) FROM RoomType WHERE Name = @Name";
                SqlCommand cmdCheck = new SqlCommand(checkQuery, con);
                cmdCheck.Parameters.AddWithValue("@Name", txtNameRoomType.Text);
                int count = (int)cmdCheck.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("Loại phòng này đã tồn tại");
                    return;
                }
                string query = @"INSERT INTO RoomType (Name, Price, MaxGuest) 
                                VALUES (@Name, @Price, @MaxGuest)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", txtNameRoomType.Text);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@MaxGuest", maxGuest);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Đã thêm loại phòng mới");
            this.Close(); 
        }

        //them chuc nang nut huy
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }
    }
}
