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
    public partial class FormCAGuest : Form
    {
        public FormCAGuest()
        {
            InitializeComponent();
        }

        //them chuc nang nut tao
        private void btnCAGuest_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPass.Text.Trim();
            string repass = txtRePass.Text.Trim();
            if (username == "" || password == "" || repass == "")
            {
                MessageBox.Show("phải nhập đầy đủ thông tin", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (username.Length < 6)
            {
                MessageBox.Show("tên đăng nhập tối thiểu 6 ký tự", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (password != repass)
            {
                MessageBox.Show("mật khẩu nhập lại không khớp", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int role = 0;   
            int status = 1;  
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                //check username
                string checkQuery = "SELECT COUNT(*) FROM Account WHERE Username = @Username";
                using (SqlCommand cmdCheck = new SqlCommand(checkQuery, con))
                {
                    cmdCheck.Parameters.AddWithValue("@Username", username);
                    int exists = (int)cmdCheck.ExecuteScalar();
                    if (exists > 0)
                    {
                        MessageBox.Show("tên đăng nhập đã tồn tại", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                //insert account
                string insertQuery = @"
                    INSERT INTO Account (Username, Password, Role, Status)
                    VALUES (@Username, @Password, @Role, @Status)";
                using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@Role", role);
                    cmd.Parameters.AddWithValue("@Status", status);

                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("tạo tài khoản khách hàng thành công", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}