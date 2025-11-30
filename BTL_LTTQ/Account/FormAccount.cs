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
    public partial class FormAccount : Form
    {
        FormDashboard mainForm;
        public FormAccount(FormDashboard parentForm)
        {
            InitializeComponent();
            mainForm = parentForm;
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
        }

        private void FormAccount_Load(object sender, EventArgs e)
        {
            LoadAccounts();
        }

        private void LoadAccounts(string keyword = "")
        {
            flowPanel.Controls.Clear();
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                string query = @"
                    SELECT AccountId, Username, Role, Status, CreatedAt
                    FROM Account
                    WHERE Username LIKE @keyword
                    ORDER BY CreatedAt DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    Panel card = CreateAccountCard(
                        rd.GetInt32(0),
                        rd.GetString(1),
                        rd.GetInt32(2),
                        rd.GetInt32(3),
                        rd.GetDateTime(4)
                    );
                    flowPanel.Controls.Add(card);
                }
                rd.Close();
            }
        }

        private Panel CreateAccountCard(int id, string username, int role, int status, DateTime createdAt)
        {
            Panel item = new Panel();
            item.Width = flowPanel.ClientSize.Width - 40;  
            item.Height = 95;
            item.Padding = new Padding(10);
            item.Margin = new Padding(10);
            item.BackColor = Color.White;
            item.BorderStyle = BorderStyle.FixedSingle;
            item.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;

            //them ten dn
            Label lblUser = new Label();
            lblUser.Text = "Username: " + username;
            lblUser.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblUser.Location = new Point(10, 10);
            lblUser.AutoSize = true;
            //them vai tro
            Label lblRole = new Label();
            lblRole.Text = "Vai trò: " + (role == 1 ? "Nhân viên" : "Khách");
            lblRole.Location = new Point(10, 45);
            lblRole.AutoSize = true;
            //them trang thai
            Label lblStatus = new Label();
            lblStatus.Text = "Trạng thái: " + (status == 1 ? "Hoạt động" : "Khóa");
            lblStatus.Location = new Point(120, 45);
            lblStatus.AutoSize = true;
            //them nut sua
            Button btnEdit = new Button();
            btnEdit.Text = "Sửa";
            btnEdit.BackColor = Color.Gold;
            btnEdit.FlatStyle= FlatStyle.Flat;
            btnEdit.Size = new Size(80, 30);
            btnEdit.Location = new Point(item.Width - 180, 30);
            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEdit.Tag = id;
            btnEdit.Click += BtnEdit_Click;
            //them nut xoa
            Button btnDelete = new Button();
            btnDelete.Text = "Xóa";
            btnDelete.BackColor = Color.LightCoral;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Location = new Point(item.Width - 90, 30);
            btnDelete.Size = new Size(80, 30);
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.Tag = id;
            btnDelete.Click += BtnDelete_Click;
            item.Controls.Add(lblUser);
            item.Controls.Add(lblRole);
            item.Controls.Add(lblStatus);
            item.Controls.Add(btnEdit);
            item.Controls.Add(btnDelete);
            return item;
        }

        //them chuc nang nut tim
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadAccounts(txtSearch.Text.Trim());
        }

        //them chuc nang nut tao
        private void btnCreate_Click(object sender, EventArgs e)
        {
            FormCreateAccount f = new FormCreateAccount();
            f.ShowDialog();
            LoadAccounts();
        }

        //them chuc nang nut sua
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            FormEditAccount f = new FormEditAccount(id);
            f.ShowDialog();
            LoadAccounts();
        }

        //them chuc nang nut xoa
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            int id = (int)((Button)sender).Tag;

            if (MessageBox.Show("Xóa tài khoản này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Account WHERE AccountId = @id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            LoadAccounts();
        }

        private void FormAccount_Resize(object sender, EventArgs e)
        {
            LoadAccounts();
        }
    }
}
