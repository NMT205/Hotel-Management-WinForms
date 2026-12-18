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
    public partial class FormService : Form
    {
        FormDashboard mainForm;
        public FormService(FormDashboard parentForm)
        {
            InitializeComponent();
            mainForm = parentForm;
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            LoadServiceList();
        }

        private void LoadServiceList()
        {
            flowPanel.Controls.Clear();

            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT ServiceId, ServiceName, Price, ImageURL, Description FROM Service",con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    Panel item = new Panel();
                    item.Width = flowPanel.ClientSize.Width - 40;
                    item.Height = 95;
                    item.Padding = new Padding(10);
                    item.Margin = new Padding(10);
                    item.BackColor = Color.White;
                    item.BorderStyle = BorderStyle.FixedSingle;
                    item.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
                    //them anh
                    PictureBox img = new PictureBox
                    {
                        Width = 80,
                        Height = 60,
                        SizeMode = PictureBoxSizeMode.Zoom,
                        Location = new Point(10, 15)
                    };
                    string imagePath = row["ImageURL"].ToString();
                    if (!Path.IsPathRooted(imagePath))
                    {
                        string imgFolder = Path.Combine(Application.StartupPath, "Resources", "img");
                        imagePath = Path.Combine(imgFolder, imagePath);
                    }
                    if (File.Exists(imagePath))
                    {
                        img.Image = LoadImage(imagePath);
                    }
                    //them ten
                    Label lblName = new Label();
                    lblName.Text = row["ServiceName"].ToString();
                    lblName.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                    lblName.AutoSize = true;
                    lblName.Location = new Point(90, 10);
                    //them mo ta
                    Label lblDescription = new Label();
                    lblDescription.Text = row["Description"].ToString();
                    lblDescription.AutoSize = true;
                    lblDescription.Location = new Point(90, 45);
                    lblDescription.ForeColor = Color.Black;
                    lblDescription.TextAlign = ContentAlignment.TopLeft;
                    lblDescription.MaximumSize = new Size(item.Width - 400, 50);
                    //them gia
                    Label lblPrice = new Label();
                    lblPrice.Text = Convert.ToDecimal(row["Price"]).ToString("N0") + " VND";
                    lblPrice.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                    lblPrice.AutoSize = true;
                    lblPrice.Location = new Point(item.Width - 300, 33);
                    //them nut sua
                    Button btnEdit = new Button();
                    btnEdit.Text = "Sửa";
                    btnEdit.BackColor = Color.Gold;
                    btnEdit.FlatStyle = FlatStyle.Flat;
                    btnEdit.Location = new Point(item.Width - 170, 30);
                    btnEdit.Size = new Size(70, 28);
                    btnEdit.Tag = row["ServiceId"];
                    btnEdit.Click += BtnEdit_Click;
                    //them nut xoa
                    Button btnDelete = new Button();
                    btnDelete.Text = "Xóa";
                    btnDelete.BackColor = Color.LightCoral;
                    btnDelete.FlatStyle = FlatStyle.Flat;
                    btnDelete.Location = new Point(item.Width - 90, 30);
                    btnDelete.Size = new Size(70, 28);
                    btnDelete.Tag = row["ServiceId"];
                    btnDelete.Click += BtnDelete_Click;
                    item.Controls.Add(img);
                    item.Controls.Add(lblName);
                    item.Controls.Add(lblDescription);
                    item.Controls.Add(lblPrice);
                    item.Controls.Add(btnEdit);
                    item.Controls.Add(btnDelete);
                    flowPanel.Controls.Add(item);
                }
            }
        }

        private Image LoadImage(string path)
        {
            if (File.Exists(path))
            {
                using (var img = Image.FromFile(path))
                {
                    return new Bitmap(img); 
                }
            }
            return null; 
        }

        //them chuc nang nut sua
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            int serviceId = Convert.ToInt32(btn.Tag);
            FormEditService formEdit = new FormEditService(serviceId);
            formEdit.ShowDialog(); 
            LoadServiceList();
        }

        //them chuc nang nut xoa
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            int serviceId = Convert.ToInt32(btn.Tag);

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa dịch vụ?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                con.Open();
                SqlCommand updateOrdersCmd = new SqlCommand("UPDATE [Order] SET ServiceId = NULL WHERE ServiceId = @id", con);
                updateOrdersCmd.Parameters.AddWithValue("@id", serviceId);
                updateOrdersCmd.ExecuteNonQuery();
                SqlCommand deleteServiceCmd = new SqlCommand("DELETE FROM Service WHERE ServiceId = @id", con);
                deleteServiceCmd.Parameters.AddWithValue("@id", serviceId);
                deleteServiceCmd.ExecuteNonQuery();
            }

            MessageBox.Show("Dịch vụ đã được xóa thành công.");
            LoadServiceList();
        }

        //them chuc nang nut them
        private void btnInsert_Click(object sender, EventArgs e)
        {
            FormAddService formAddService = new FormAddService(this);
            formAddService.ShowDialog();
            LoadServiceList();
        }

        private void Form4_Resize(object sender, EventArgs e)
        {
            LoadServiceList();
        }
    }
}
