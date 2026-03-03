using Controllers.Func;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class ChiTietPhanCaControllers
	{
		QLChamCongEntities db = new QLChamCongEntities();

		public List<CHITIETPHANCA> getds(int maphanca)
		{
			return db.CHITIETPHANCAs.Where(x => x.MaPhanCa == maphanca).ToList();
		}

		public CHITIETPHANCA getItem(int maphanca, int manv)
		{
			return db.CHITIETPHANCAs.FirstOrDefault(x => x.MaPhanCa == maphanca && x.Manv == manv);
		}

		public void phatSinhCHITIETPHANCA(int thang, int nam)
		{
			var lstNV = db.NHANVIENs.ToList();
			if (lstNV.Count == 0) return;
			foreach (var item in lstNV)
			{
				List<string> listDay = new List<string>();
				for (int i = 1; i <= GetDayNumber(thang, nam); i++)
				{
					DateTime newDate = new DateTime(nam, thang, i);
					switch (newDate.DayOfWeek.ToString())
					{
						case "Sunday":
							listDay.Add("CN");
							break;

						default:
							listDay.Add("_");
							break;
					}
				}
				switch (listDay.Count)
				{
					case 28:
						listDay.Add("");
						listDay.Add("");
						listDay.Add("");
						break;
					case 29:
						listDay.Add("");
						listDay.Add("");
						break;
					case 30:
						listDay.Add("");
						break;
				}

				CHITIETPHANCA chitiet = new CHITIETPHANCA();
				chitiet.MaPhanCa = nam * 100 + thang;
				chitiet.Manv = item.Manv;
				chitiet.Tennv = item.Tennv;
				chitiet.D1 = listDay[0];
				chitiet.D2 = listDay[1];
				chitiet.D3 = listDay[2];
				chitiet.D4 = listDay[3];
				chitiet.D5 = listDay[4];
				chitiet.D6 = listDay[5];
				chitiet.D7 = listDay[6];
				chitiet.D8 = listDay[7];
				chitiet.D9 = listDay[8];
				chitiet.D10 = listDay[9];
				chitiet.D11 = listDay[10];
				chitiet.D12 = listDay[11];
				chitiet.D13 = listDay[12];
				chitiet.D14 = listDay[13];
				chitiet.D15 = listDay[14];
				chitiet.D16 = listDay[15];
				chitiet.D17 = listDay[16];
				chitiet.D18 = listDay[17];
				chitiet.D19 = listDay[18];
				chitiet.D20 = listDay[19];
				chitiet.D21 = listDay[20];
				chitiet.D22 = listDay[21];
				chitiet.D23 = listDay[22];
				chitiet.D24 = listDay[23];
				chitiet.D25 = listDay[24];
				chitiet.D26 = listDay[25];
				chitiet.D27 = listDay[26];
				chitiet.D28 = listDay[27];
				chitiet.D29 = listDay[28];
				chitiet.D30 = listDay[29];
				chitiet.D31 = listDay[30];

				db.CHITIETPHANCAs.Add(chitiet);
				db.SaveChanges();
			}
		}

		public CHITIETPHANCA Update(CHITIETPHANCA item)
		{
			var chitiet = db.CHITIETPHANCAs.FirstOrDefault(x => x.MaPhanCa == item.MaPhanCa && x.Manv == item.Manv);
			chitiet.D1 = item.D1;
			chitiet.D2 = item.D2;
			chitiet.D3 = item.D3;
			chitiet.D4 = item.D4;
			chitiet.D5 = item.D5;
			chitiet.D6 = item.D6;
			chitiet.D7 = item.D7;
			chitiet.D8 = item.D8;
			chitiet.D9 = item.D9;
			chitiet.D10 = item.D10;
			chitiet.D11 = item.D11;
			chitiet.D12 = item.D12;
			chitiet.D13 = item.D13;
			chitiet.D14 = item.D14;
			chitiet.D15 = item.D15;
			chitiet.D16 = item.D16;
			chitiet.D17 = item.D17;
			chitiet.D18 = item.D18;
			chitiet.D19 = item.D19;
			chitiet.D20 = item.D20;
			chitiet.D21 = item.D21;
			chitiet.D22 = item.D22;
			chitiet.D23 = item.D23;
			chitiet.D24 = item.D24;
			chitiet.D25 = item.D25;
			chitiet.D26 = item.D26;
			chitiet.D27 = item.D27;
			chitiet.D28 = item.D28;
			chitiet.D29 = item.D29;
			chitiet.D30 = item.D30;
			chitiet.D31 = item.D31;
			db.SaveChanges();
			return chitiet;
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
	}
}
