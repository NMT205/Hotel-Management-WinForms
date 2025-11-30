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
using System.IO;

namespace BTL_LTTQ
{
    public partial class FormRoomType : Form
    {
        FormDashboard mainForm;
        public FormRoomType(FormDashboard parentForm)
        {
            InitializeComponent();
            mainForm = parentForm;
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
        }

        //load danh sach roomtype
        private void LoadRoomTypeList()
        {
            flowPanel.Controls.Clear();

            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                "SELECT RoomTypeId, Name, Price, MaxGuest FROM RoomType", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    Panel item = new Panel();
                    item.Width = flowPanel.ClientSize.Width - 40;
                    item.Height = 80;
                    item.Padding = new Padding(10);
                    item.Margin = new Padding(10);
                    item.BackColor = Color.White;
                    item.BorderStyle = BorderStyle.FixedSingle;
                    item.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
                    //ten roomtype
                    Label lblName = new Label();
                    lblName.Text = row["Name"].ToString();
                    lblName.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                    lblName.AutoSize = true;
                    lblName.Location = new Point(20, 10);
                    //mo ta so khach va gia
                    Label lblDescription = new Label();
                    lblDescription.Text = $"Max Guest: {row["MaxGuest"]} | Price: {Convert.ToDecimal(row["Price"]).ToString("N0")} VND";
                    lblDescription.AutoSize = true;
                    lblDescription.Location = new Point(20, 45);
                    lblDescription.ForeColor = Color.Black;
                    lblDescription.TextAlign = ContentAlignment.TopLeft;
                    lblDescription.MaximumSize = new Size(item.Width - 200, 50);
                    //them nut sua
                    Button btnEdit = new Button();
                    btnEdit.Text = "Sửa";
                    btnEdit.BackColor = Color.Gold;
                    btnEdit.FlatStyle = FlatStyle.Flat;
                    btnEdit.Location = new Point(item.Width - 170, 30);
                    btnEdit.Size = new Size(70, 28);
                    btnEdit.Tag = row["RoomTypeId"];
                    btnEdit.Click += BtnEdit_Click;
                    //them nut xoa
                    Button btnDelete = new Button();
                    btnDelete.Text = "Xóa";
                    btnDelete.BackColor = Color.LightCoral;
                    btnDelete.FlatStyle = FlatStyle.Flat;
                    btnDelete.Location = new Point(item.Width - 90, 30);
                    btnDelete.Size = new Size(70, 28);
                    btnDelete.Tag = row["RoomTypeId"];
                    btnDelete.Click += BtnDelete_Click;
                    //them vao panel
                    item.Controls.Add(lblName);
                    item.Controls.Add(lblDescription);
                    item.Controls.Add(btnEdit);
                    item.Controls.Add(btnDelete);
                    //them vao flowpanel
                    flowPanel.Controls.Add(item);
                }
            }
        }

        private void FormRoomType_Load(object sender, EventArgs e)
        {
            LoadRoomTypeList();
        }

        //them chuc nang nut them
        private void btnInsert_Click(object sender, EventArgs e)
        {
            FormAddRoomType formAddRoomType = new FormAddRoomType();
            formAddRoomType.ShowDialog();
            LoadRoomTypeList();
        }

        //them chuc nang nut sua
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            int roomTypeId = Convert.ToInt32(btn.Tag);
            FormEditRoomType formEdit = new FormEditRoomType(roomTypeId);
            formEdit.ShowDialog();
            LoadRoomTypeList();
        }

        //them chuc nang nut xoa
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            int roomTypeId = Convert.ToInt32(btn.Tag);
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                string checkQuery = @"
                SELECT COUNT(*) 
                FROM Room 
                WHERE RoomTypeId = @RoomTypeId AND RoomStatus IN (1, 2)";
                SqlCommand cmdCheck = new SqlCommand(checkQuery, con);
                cmdCheck.Parameters.AddWithValue("@RoomTypeId", roomTypeId);
                int count = (int)cmdCheck.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("Không thể xóa loại phòng này vì có phòng đang sử dụng hoặc đang dọn dẹp và chỉ có thể xóa loại phòng mới", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa loại phòng này và tất cả các phòng có loại phòng này không", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                    return;
                SqlTransaction transaction = con.BeginTransaction();
                SqlCommand cmd = new SqlCommand
                {
                    Connection = con,
                    Transaction = transaction
                };
                try
                {
                    //xoa room
                    cmd.CommandText = "DELETE FROM Room WHERE RoomTypeId = @RoomTypeId";
                    cmd.Parameters.AddWithValue("@RoomTypeId", roomTypeId);
                    cmd.ExecuteNonQuery();
                    //xoa roomtype
                    cmd.CommandText = "DELETE FROM RoomType WHERE RoomTypeId = @RoomTypeId";
                    cmd.ExecuteNonQuery();
                    transaction.Commit();
                    MessageBox.Show("Loại phòng và các phòng có loại phòng này đã được xóa thành công");
                    LoadRoomTypeList();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void FormRoomType_Resize(object sender, EventArgs e)
        {
            LoadRoomTypeList();
        }
    }
}
