using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BTL_LTTQ.DAL;

namespace BTL_LTTQ.BUS
{
    public class DashboardBUS
    {
        DashboardDAL dal = new DashboardDAL();

        public object LayGiaTri(string query)
        {
            return dal.LayGiaTri(query);
        }

        public decimal LayTongDoanhThu()
        {
            object result = dal.LayGiaTri("SELECT SUM(RoomCharge + ServiceCharge) FROM Invoice");
            if (result == null || result == DBNull.Value)
                return 0;
            return Convert.ToDecimal(result);
        }

        public DataSet LayDoanhThuTheoThang()
        {
            string query = @"
            SELECT MONTH(r.CheckIn) AS Thang, 
            SUM(i.RoomCharge + i.ServiceCharge) AS DoanhThu
            FROM Invoice i
            JOIN Reservation r ON i.ReservationId = r.ReservationId
            GROUP BY MONTH(r.CheckIn)
            ORDER BY Thang ASC";
            return dal.LayDuLieu(query);
        }

        public DataSet LayTrangThaiPhong()
        {
            string query = @"
            SELECT CASE RoomStatus 
            WHEN 0 THEN N'Trống' 
            WHEN 1 THEN N'Đang sử dụng' 
            WHEN 2 THEN N'Đang dọn dẹp' END AS TrangThai,
            COUNT(*) AS SoLuong 
            FROM Room 
            GROUP BY RoomStatus";
            return dal.LayDuLieu(query);
        }

        public DataSet LayTop5LoaiPhong()
        {
            string query = @"
            SELECT TOP 5 rt.Name AS TenLoai, COUNT(*) AS SoLanDat
            FROM Reservation rs
            JOIN Room r ON rs.RoomId = r.RoomId
            JOIN RoomType rt ON r.RoomTypeId = rt.RoomTypeId
            GROUP BY rt.Name 
            ORDER BY SoLanDat DESC";
            return dal.LayDuLieu(query);
        }

        public DataSet LayTop5DichVu()
        {
            string query = @"
            SELECT TOP 5 s.ServiceName, COUNT(*) AS SoLanDung
            FROM [Order] o
            JOIN Service s ON o.ServiceId = s.ServiceId
            GROUP BY s.ServiceName 
            ORDER BY SoLanDung DESC";
            return dal.LayDuLieu(query);
        }
    }
}
