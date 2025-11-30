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
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            txtPass.PasswordChar = '●'; 
        }

        //them chuc nang nut dang nhap
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPass.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("phải nhập đầy đủ tên đăng nhập và mật khẩu");
                return;
            }
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                string query = @"
                    SELECT AccountId, Username, Password, Role, Status
                    FROM Account
                    WHERE Username = @Username AND Password = @Password";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);
                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        int accountId = Convert.ToInt32(reader["AccountId"]);
                        int role = Convert.ToInt32(reader["Role"]);
                        int status = Convert.ToInt32(reader["Status"]);


                        if (status == 0)
                        {
                            MessageBox.Show("tài khoản đã bị khóa");
                            return;
                        }

                        if (role == 1) //staff
                        {
                            this.Hide();
                            FormDashboard frm = new FormDashboard();
                            frm.ShowDialog();
                            this.Close();
                        }

                        if (role == 0) //guest
                        {
                            this.Hide();
                            FormGuest frm = new FormGuest(accountId);
                            frm.ShowDialog();
                            this.Close();
                        }
                    }
                    else
                    {
                        MessageBox.Show("tên đăng nhập hoặc mật khẩu không đúng");
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        //them chuc nang nut tao tai khoan
        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            this.Hide();  
            FormCAGuest f = new FormCAGuest();
            f.ShowDialog(); 
            this.Show();
        }
    }
}
