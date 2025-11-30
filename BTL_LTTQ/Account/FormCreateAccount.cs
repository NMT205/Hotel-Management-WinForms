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
    public partial class FormCreateAccount : Form
    {
        public FormCreateAccount()
        {
            InitializeComponent();
            btnCreateAccount.Click += BtnCreateAccount_Click;
        }

        //them chuc nang nut tao
        private void BtnCreateAccount_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPass.Text.Trim();
            string repass = txtRePass.Text.Trim();
            if (username == "" || password == "" || repass == "")
            {
                MessageBox.Show("phải nhập đầy đủ thông tin");
                return;
            }
            if (username.Length<6)
            {
                MessageBox.Show("tên đăng nhập tối thiểu 6 ký tự");
                return;
            }
            if (password != repass)
            {
                MessageBox.Show("mật khẩu nhập lại không khớp");
                return;
            }
            if (!rdoStaff.Checked && !rdoGuest.Checked)
            {
                MessageBox.Show("phải chọn quyền tài khoản");
                return;
            }
            int role = rdoStaff.Checked ? 1 : 0; // 1 = staff, 0 = guest
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                //check username
                string checkUser = "SELECT COUNT(*) FROM Account WHERE Username = @Username";
                SqlCommand cmdCheck = new SqlCommand(checkUser, con);
                cmdCheck.Parameters.AddWithValue("@Username", username);
                int exists = (int)cmdCheck.ExecuteScalar();
                if (exists > 0)
                {
                    MessageBox.Show("tên đăng nhập đã tồn tại");
                    return;
                }
                //insert account
                string insertQuery = @"
                    INSERT INTO Account (Username, Password, Role, Status)
                    VALUES (@Username, @Password, @Role, 1)";
                SqlCommand cmd = new SqlCommand(insertQuery, con);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);
                cmd.Parameters.AddWithValue("@Role", role);
                cmd.ExecuteNonQuery();
                MessageBox.Show("tạo tài khoản thành công");
                this.Close();
            }
        }
    }
}