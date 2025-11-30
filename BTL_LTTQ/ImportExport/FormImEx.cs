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
using Excel = Microsoft.Office.Interop.Excel;

namespace BTL_LTTQ
{
    public partial class FormImEx : Form
    {
        FormDashboard mainForm;
        public FormImEx(FormDashboard parentForm)
        {
            InitializeComponent();
            mainForm = parentForm;
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
        }

        private void FormImEx_Load(object sender, EventArgs e)
        {

        }

        //them chuc nang nut import
        private void btnImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Excel Files|*.xls;*.xlsx";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                Excel.Application excelApp = null;
                Excel.Workbook workbook = null;
                try
                {
                    excelApp = new Excel.Application();
                    workbook = excelApp.Workbooks.Open(filePath);

                    using (SqlConnection con = Class_QLKS.KetNoi())
                    {
                        con.Open();
                        //xoa du lieu trong sql
                        string[] tables = { "Account", "Invoice", "[Order]", "Service", "Reservation", "Room", "RoomType", "Guest" };
                        foreach (string t in tables)
                        {
                            SqlCommand del = new SqlCommand($"DELETE FROM {t}", con);
                            del.ExecuteNonQuery();
                        }
                        //import sheet
                        ImportFromExcelSheet(workbook.Sheets["Guest"], "Guest", con);
                        ImportFromExcelSheet(workbook.Sheets["RoomType"], "RoomType", con);
                        ImportFromExcelSheet(workbook.Sheets["Room"], "Room", con);
                        ImportFromExcelSheet(workbook.Sheets["Reservation"], "Reservation", con);
                        ImportFromExcelSheet(workbook.Sheets["Service"], "Service", con);
                        //identity order
                        Excel.Worksheet orderSheet = workbook.Sheets["Order"];
                        if (orderSheet != null)
                        {
                            try
                            {
                                SqlCommand cmdOn = new SqlCommand("SET IDENTITY_INSERT [Order] ON;", con);
                                cmdOn.ExecuteNonQuery();
                                ImportFromExcelSheet(orderSheet, "[Order]", con);
                                SqlCommand cmdOff = new SqlCommand("SET IDENTITY_INSERT [Order] OFF;", con);
                                cmdOff.ExecuteNonQuery();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Lỗi Order: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        ImportFromExcelSheet(workbook.Sheets["Invoice"], "Invoice", con);
                        ImportFromExcelSheet(workbook.Sheets["Account"], "Account", con);
                        MessageBox.Show("Nhập dữ liệu thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (workbook != null)
                    {
                        workbook.Close(false);
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
                    }
                    if (excelApp != null)
                    {
                        excelApp.Quit();
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);
                    }
                }
            }
        }

        private void ImportFromExcelSheet(Excel.Worksheet worksheet, string tableName, SqlConnection con)
        {
            if (worksheet == null)
            {
                MessageBox.Show($"không co '{tableName}'");
                return;
            }
            int rowCount = worksheet.UsedRange.Rows.Count;
            int colCount = worksheet.UsedRange.Columns.Count;
            if (rowCount < 2 || colCount < 1)
            {
                MessageBox.Show($"sheet '{tableName}' không có đủ dữ liệu", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            List<string> columns = new List<string>();
            for (int colIndex = 1; colIndex <= colCount; colIndex++)
            {
                string columnName = worksheet.Cells[1, colIndex]?.Value?.ToString();
                if (!string.IsNullOrEmpty(columnName))
                    columns.Add(columnName);
            }
            if (columns.Count == 0)
            {
                MessageBox.Show($"Sheet '{tableName}' không có tên cột hợp lệ", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //indentity cac table khac
            bool hasIdentity = false;
            string identityCheck = $@"
            SELECT COUNT(*) 
            FROM sys.identity_columns 
            WHERE OBJECT_NAME(object_id) = '{tableName}'";
            using (SqlCommand cmdCheck = new SqlCommand(identityCheck, con))
            {
                hasIdentity = (int)cmdCheck.ExecuteScalar() > 0;
            }
            if (hasIdentity)
            {
                try
                {
                    using (SqlCommand cmdOn = new SqlCommand($"SET IDENTITY_INSERT {tableName} ON;", con))
                        cmdOn.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Không thể bật IDENTITY_INSERT cho bảng {tableName}: {ex.Message}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            //import du lieu vao sql
            for (int rowIndex = 2; rowIndex <= rowCount; rowIndex++)
            {
                List<string> values = new List<string>();
                for (int colIndex = 1; colIndex <= colCount; colIndex++)
                {
                    object cellValue = worksheet.Cells[rowIndex, colIndex]?.Value;
                    if (cellValue == null)
                    {
                        values.Add("NULL");
                        continue;
                    }
                    string cellText = cellValue.ToString().Trim();
                    cellText = NormalizeVietnameseText(cellText);   //sua font
                    if (columns[colIndex - 1].ToLower() == "phonenumber")   //sua phone number
                    {
                        if (long.TryParse(cellText, out long result))
                        {
                            cellText = result.ToString().PadLeft(10, '0');
                        }
                        values.Add($"N'{cellText}'");
                    }
                    else if (columns[colIndex - 1].ToLower() == "nationalid")   //sua cccd
                    {
                        if (long.TryParse(cellText, out long result))
                        {
                            cellText = result.ToString().PadLeft(12, '0');
                        }
                        else
                        {
                            cellText = cellText.PadLeft(12, '0');
                        }
                        values.Add($"N'{cellText}'");
                    }

                    else if (cellValue is bool)
                    {
                        values.Add((bool)cellValue ? "1" : "0");
                    }
                    else if (cellValue is DateTime)
                    {
                        values.Add($"'{((DateTime)cellValue):yyyy-MM-dd HH:mm:ss}'");
                    }
                    else
                    {
                        values.Add($"N'{cellText.Replace("'", "''")}'");
                    }
                }
                string insertSql = $"INSERT INTO {tableName} ({string.Join(", ", columns)}) VALUES ({string.Join(", ", values)});";
                using (SqlCommand cmd = new SqlCommand(insertSql, con))
                {
                    try
                    {
                        cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi chèn dữ liệu vào bảng {tableName}, dòng {rowIndex}: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            //sua lai identity
            if (hasIdentity)
            {
                try
                {
                    using (SqlCommand cmdOff = new SqlCommand($"SET IDENTITY_INSERT {tableName} OFF;", con))
                        cmdOff.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Không thể tắt IDENTITY_INSERT cho bảng {tableName}: {ex.Message}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        //chuyen font tieng viet
        private string NormalizeVietnameseText(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;
            if (input.Contains("đ") || input.Contains("Đ") || input.Contains("ă") || input.Contains("ê"))
                return input;
            Dictionary<string, string> mapping = new Dictionary<string, string>()
            {
                { "¸", "á" }, { "µ", "à" }, { "¶", "ả" }, { "·", "ã" }, { "¹", "ạ" },
                { "¨", "ă" }, { "¾", "â" }, { "©", "đ" }, { "Ê", "ê" }, { "Ô", "ô" },
                { "Ö", "ơ" }, { "Û", "ư" }, { "Ý", "ý" }
            };
            foreach (var kv in mapping)
                input = input.Replace(kv.Key, kv.Value);
            return input;
        }

        //them chuc nang nut export 
        private void btnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel Files|*.xlsx";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = saveFileDialog.FileName;
                Excel.Application excelApp = null;
                Excel.Workbook workbook = null;
                try
                {
                    excelApp = new Excel.Application();
                    excelApp.Visible = false;
                    workbook = excelApp.Workbooks.Add();
                    using (SqlConnection con = Class_QLKS.KetNoi())
                    {
                        con.Open();
                        var tables = new string[] { "Guest", "RoomType", "Room", "Reservation", "Service", "[Order]", "Invoice", "Account" };
                        foreach (var table in tables)
                        {
                            string query = $"SELECT * FROM {table}";
                            SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            ExportToExcel(workbook, table.Replace("[", "").Replace("]", ""), dt);
                        }
                    }
                    workbook.SaveAs(filePath);
                    workbook.Close();
                    excelApp.Quit();
                    MessageBox.Show("xuất file Excel thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("lỗi: " + ex.Message, "lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (workbook != null)
                    {
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
                    }
                    if (excelApp != null)
                    {
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);
                    }
                }
            }
        }

        //xuat du lieu ra excel
        private void ExportToExcel(Excel.Workbook workbook, string sheetName, DataTable dataTable)
        {
            Excel.Worksheet worksheet = workbook.Sheets.Add();
            worksheet.Name = sheetName;
            //chinh font chu
            worksheet.Cells.Font.Name = "Segoe UI";
            worksheet.Cells.Font.Size = 11;
            for (int i = 0; i < dataTable.Columns.Count; i++)
            {
                worksheet.Cells[1, i + 1] = dataTable.Columns[i].ColumnName;
            }
            for (int rowIndex = 0; rowIndex < dataTable.Rows.Count; rowIndex++)
            {
                for (int colIndex = 0; colIndex < dataTable.Columns.Count; colIndex++)
                {
                    worksheet.Cells[rowIndex + 2, colIndex + 1] = dataTable.Rows[rowIndex][colIndex]?.ToString();
                }
            }
            Excel.Range headerRange = worksheet.Range[
                worksheet.Cells[1, 1],
                worksheet.Cells[1, dataTable.Columns.Count]
            ];
            headerRange.Font.Bold = true;
            headerRange.Font.Size = 12;
            headerRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);
            headerRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
            worksheet.Columns.AutoFit();
            Excel.Range usedRange = worksheet.UsedRange;
            usedRange.Font.Name = "Segoe UI";
            usedRange.Font.Size = 11;
        }
    }
}
