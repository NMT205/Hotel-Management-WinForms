using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_LTTQ.DAL
{
    public class DashboardDAL
    {
        public object LayGiaTri(string query)
        {
            return Class_QLKS.LayGiaTri(query);
        }

        public DataSet LayDuLieu(string query)
        {
            return Class_QLKS.LoadDuLieu(query);
        }
    }
}
