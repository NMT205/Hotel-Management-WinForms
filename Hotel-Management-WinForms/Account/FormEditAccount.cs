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
    public partial class FormEditAccount : Form
    {
        int accountId;
        public FormEditAccount(int accId)
        {
            InitializeComponent();
            accountId = accId;
        }

        private void FormEditAccount_Load(object sender, EventArgs e)
        {
            LoadAccountInfo();
        }

        private void LoadAccountInfo()
        {
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();

                string query = @"SELECT Username, Password, Role
                FROM Account
                WHERE AccountId = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", accountId);
                SqlDataReader rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    txtUsername.Text = rd["Username"].ToString();
                    txtPass.Text = rd["Password"].ToString();
                    txtRePass.Text = rd["Password"].ToString();
                    int role = Convert.ToInt32(rd["Role"]);
                    rdoStaff.Checked = (role == 1);
                    rdoGuest.Checked = (role == 0);
                }
            }
        }

        //them chuc nang nut sua tai khoan
        private void BtnSave_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string pass = txtPass.Text.Trim();
            string repass = txtRePass.Text.Trim();
            if (username == "" || pass == "" || repass == "")
            {
                MessageBox.Show("phải nhập đầy đủ thông tin");
                return;
            }
            if (username.Length < 6)
            {
                MessageBox.Show("tên đang nhập tối thiểu 6 ký tự");
                return;
            }
            if (pass != repass)
            {
                MessageBox.Show("mật khẩu nhập lại không khớp");
                return;
            }
            DialogResult result = MessageBox.Show("Xác nhận sửa tài khoản đã chọn", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
            int role = rdoStaff.Checked ? 1 : 0;
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                string query = @"
                UPDATE Account
                SET Username = @Username,
                    Password = @Password,
                    Role = @Role
                WHERE AccountId = @Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", pass);
                cmd.Parameters.AddWithValue("@Role", role);
                cmd.Parameters.AddWithValue("@Id", accountId);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("đã cập nhật tài khoản");
            this.Close();  
        }
    }
}
