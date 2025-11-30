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
    public partial class FormEditService : Form
    {
        private int serviceId;
        public FormEditService(int id)
        {
            InitializeComponent();
            serviceId = id;
        }

        private void FormEditService_Load(object sender, EventArgs e)
        {
            txtPrice.KeyPress+=Class_QLKS.OnlyNum_KeyPress;
            using (SqlConnection con = Class_QLKS.KetNoi())
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT ServiceId, ServiceName, Price, Description, ImageURL FROM Service WHERE ServiceId = @ServiceId", con);
                    da.SelectCommand.Parameters.AddWithValue("@ServiceId", serviceId);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        DataRow row = dt.Rows[0];
                        txtServiceName.Text = row["ServiceName"].ToString();
                        txtPrice.Text = row["Price"].ToString();
                        txtDescription.Text = row["Description"].ToString();
                        txtImageURL.Text = row["ImageURL"].ToString();
                        //kiem tra anh
                        string fileName = row["ImageURL"].ToString();
                        string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "img", fileName);
                        if (File.Exists(imagePath))
                        {
                            pictureBoxServiceImage.Image = Image.FromFile(imagePath);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi " + ex.Message);
                }
            }
        }
        
        //them chuc nang nut save
        private void btnSave_Click(object sender, EventArgs e)
        {
            //check textbox
            if (string.IsNullOrWhiteSpace(txtServiceName.Text) || string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("phải nhập đầy đủ thông tin dịch vụ");
                return;
            }
            decimal price;
            decimal.TryParse(txtPrice.Text, out price);
            //check gia
            if (price<5000)
            {
                MessageBox.Show("giá phải lớn hơn 5000");
                return;
            }
            //check anh
            string projectFolder = AppDomain.CurrentDomain.BaseDirectory;
            string imgFolder = Path.Combine(projectFolder, "Resources", "img");
            string imagePath = Path.Combine(imgFolder, txtImageURL.Text);
            if (string.IsNullOrWhiteSpace(txtImageURL.Text) || !File.Exists(imagePath))
            {
                MessageBox.Show("Vui lòng chọn ảnh hợp lệ");
                return;
            }
            DialogResult result = MessageBox.Show("Xác nhận sửa dịch vụ đã chọn", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
            try
            {
                using (SqlConnection con = Class_QLKS.KetNoi()) 
                {
                    con.Open();
                    string query = @"UPDATE Service 
                    SET ServiceName = @ServiceName, Price = @Price, Description = @Description, ImageURL = @ImageURL 
                    WHERE ServiceId = @ServiceId";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ServiceName", txtServiceName.Text);
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@Description", txtDescription.Text);
                        cmd.Parameters.AddWithValue("@ImageURL", txtImageURL.Text);
                        cmd.Parameters.AddWithValue("@ServiceId", serviceId);  
                        cmd.ExecuteNonQuery();
                    }
                }
                this.Close(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}");
            }
        }

        //them chuc nang nut huy
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //them chuc nang nut chon anh
        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp;*.tiff";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (pictureBoxServiceImage.Image != null)
                {
                    pictureBoxServiceImage.Image.Dispose();
                    pictureBoxServiceImage.Image = null;
                }
                string selectedPath = openFileDialog.FileName;
                string projectFolder = AppDomain.CurrentDomain.BaseDirectory;
                string imgFolder = Path.Combine(projectFolder, "Resources", "img");
                if (!Directory.Exists(imgFolder))
                    Directory.CreateDirectory(imgFolder);
                string fileName = Path.GetFileName(selectedPath);
                string destPath = Path.Combine(imgFolder, fileName);
                if (File.Exists(destPath))
                    File.Delete(destPath);
                File.Copy(selectedPath, destPath);
                pictureBoxServiceImage.Image = LoadImage(destPath);
                txtImageURL.Text = fileName;
            }
        }

        private Image LoadImage(string path)
        {
            using (Image img = Image.FromFile(path))
            {
                return new Bitmap(img);
            }
        }

    }
}
