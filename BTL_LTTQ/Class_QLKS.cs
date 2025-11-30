using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace BTL_LTTQ
{
    internal class Class_QLKS
    {
        //chuoi ket noi
        private static readonly string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;
            AttachDbFilename=" + AppDomain.CurrentDomain.BaseDirectory + @"QLKS.mdf;
            Integrated Security=True; ConnectRetryCount=3; ConnectRetryInterval=2; Connect Timeout=30;";

        //tao ket noi
        public static SqlConnection KetNoi()
        {
            return new SqlConnection(connectionString);
        }

        //mo ket noi
        public static SqlConnection MoKetNoi()
        {
            SqlConnection con = KetNoi();
            con.Open();
            return con;
        }

        //load data
        public static DataSet LoadDuLieu(string sql)
        {
            using (SqlConnection con = MoKetNoi())
            {
                DataSet ds = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                da.Fill(ds);
                return ds;
            }
        }

        //lay gia tri
        public static object LayGiaTri(string sql)
        {
            using (SqlConnection con = MoKetNoi())
            {
                SqlCommand cmd = new SqlCommand(sql, con);
                return cmd.ExecuteScalar();
            }
        }

        //chi nhan phim so
        public static void OnlyNum_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
