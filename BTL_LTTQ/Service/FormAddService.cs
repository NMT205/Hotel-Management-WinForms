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
    public partial class FormAddService : Form
    {
        public FormAddService(FormService form4)
        {
            InitializeComponent();
        }

        private void FormAddService_Load(object sender, EventArgs e)
        {
            txtPrice.KeyPress+=Class_QLKS.OnlyNum_KeyPress;
        }

        //them chuc nang nut save
        private void btnSave_Click(object sender, EventArgs e)
        {
            //check ten va gia
            if (string.IsNullOrWhiteSpace(txtServiceName.Text) || string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("phải nhập đầy đủ thông tin dịch vụ");
                return;
            }
            decimal price;
            decimal.TryParse(txtPrice.Text, out price);
            //check gia
            if (price < 5000)
            {
                MessageBox.Show("giá phải lớn hơn 5000");
                return;
            }
            //kiem tra anh
            string projectFolder = AppDomain.CurrentDomain.BaseDirectory;
            string imgFolder = Path.Combine(projectFolder, "Resources", "img");
            string imagePath = Path.Combine(imgFolder, txtImageURL.Text);
            if (string.IsNullOrWhiteSpace(txtImageURL.Text) || !File.Exists(imagePath))
            {
                MessageBox.Show("Vui lòng chọn ảnh hợp lệ");
                return;
            }
            DialogResult result = MessageBox.Show("Xác nhận thêm dịch vụ này", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;
            try
            {
                using (SqlConnection con = Class_QLKS.KetNoi())
                {
                    con.Open();
                    string query = @"INSERT INTO Service (ServiceName, Price, Description, ImageURL) 
                                     VALUES (@ServiceName, @Price, @Description, @ImageURL)";
                    using (SqlCommand cmd = new SqlCommand(query, con)) 
                    {
                        cmd.Parameters.AddWithValue("@ServiceName", txtServiceName.Text);
                        cmd.Parameters.AddWithValue("@Price", Convert.ToDecimal(txtPrice.Text));
                        cmd.Parameters.AddWithValue("@Description", txtDescription.Text);
                        cmd.Parameters.AddWithValue("@ImageURL", txtImageURL.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Đã thêm dịch vụ");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}");
            }
        }

        //them chuc nang nut chon anh
        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp;*.tiff";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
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

        //them chuc nang nut huy
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}