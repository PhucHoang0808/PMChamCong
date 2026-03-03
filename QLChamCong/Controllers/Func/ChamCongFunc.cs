using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers.Func
{
	public class ChamCongFunc
	{
		public static int demSoNgayLamViecTrongThang(int thang, int nam)
		{
			int dem = 0;
			DateTime f = new DateTime(nam, thang, 1);
			int soNgayTrongThang = DateTime.DaysInMonth(nam, thang);

			for (int i = 0; i < soNgayTrongThang; i++)
			{
				if (f.DayOfWeek != DayOfWeek.Sunday)
				{
					dem++;
				}
				f = f.AddDays(1);
			}

			return dem;
		}

		public static int laySoNgayCuaThang(int thang, int nam)
		{
			return DateTime.DaysInMonth(nam, thang);
		}

		public int GetDayNumber(int thang, int nam)
		{
			int dayNumber = 0;
			switch (thang)
			{
				case 2:
					dayNumber = (nam % 4 == 0 && nam % 100 != 0) || nam % 400 == 0 ? 29 : 28;
					break;

				case 4:
				case 6:
				case 9:
				case 11:
					dayNumber = 30;
					break;

				case 1:
				case 3:
				case 5:
				case 7:
				case 8:
				case 10:
				case 12:
					dayNumber = 31;
					break;
			}

			return dayNumber;
		}

		public static string layThuTrongTuan(int nam, int thang, int ngay)
		{
			string thu = "";
			DateTime newDate = new DateTime(nam, thang, ngay);
			switch(newDate.DayOfWeek.ToString())
			{
				case "Monday":
					thu = "Thứ 2";
					break;
				case "Tuesday":
					thu = "Thứ 3";
					break;
				case "Wednesday":
					thu = "Thứ 4";
					break;
				case "Thursday":
					thu = "Thứ 5";
					break;
				case "Friday":
					thu = "Thứ 6";
					break;
				case "Saturday":
					thu = "Thứ 7";
					break;
				case "Sunday":
					thu = "Chủ nhật";
					break;
			}
			return thu;
		}

		static SqlConnection con = new SqlConnection();
		//Hàm tạo kết nối
		public static void taoKetNoi()
		{
			con.ConnectionString = "Data Source= DESKTOP-LV1H8SC\\LOCALHOST;Initial Catalog=QLChamCong; Integrated Security=True";
			try
			{
				con.Open();
			}
			catch (Exception ex)
			{
				throw;
			}
		}

		//Hàm đóng kết nối
		public static void dongKetNoi()
		{
			con.Close();
		}

		//Hàm đổ dữ liệu vào DB
		public static DataTable getData(string query)
		{
			taoKetNoi();
			DataTable tb = new DataTable();
			SqlDataAdapter da = new SqlDataAdapter(query, con);
			da.Fill(tb);
			dongKetNoi();
			return tb;
		}

		//Hàm lấy dữ liệu bằng Dataset 
		public static DataSet getDataSet(string query)
		{
			taoKetNoi();
			SqlDataAdapter da = new SqlDataAdapter(query, con);
			SqlCommandBuilder commandBuilder = new SqlCommandBuilder(da);
			DataSet ds = new DataSet();
			da.Fill(ds);
			return ds;
		}

		//Hàm insert/update dữ liệu
		public static void execQuery(string query)
		{
			taoKetNoi();
			SqlCommand cmd = new SqlCommand(query, con);
			cmd.CommandType = CommandType.Text;
			cmd.ExecuteNonQuery();
			dongKetNoi();
		}
	}
}
