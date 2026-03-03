using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class KyCongControllers
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public KYCONG getItem(int id)
		{
			return db.KYCONGs.Find(id);
		}

		public List<KYCONG>getds()
		{
			return db.KYCONGs.ToList();
		}

		public KYCONG Add(KYCONG item)
		{
			try
			{
				db.KYCONGs.Add(item);
				db.SaveChanges();
				return item;
			}
			catch(Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public KYCONG Update(KYCONG item)
		{
			try
			{
				var _kc = db.KYCONGs.Find(item.MAKYCONG);
				_kc.MAKYCONG = item.MAKYCONG;
				_kc.THANG = item.THANG;
				_kc.NAM = item.NAM;
				_kc.KHOA = item.KHOA;
				_kc.NGAYTINHCONG = item.NGAYTINHCONG;
				_kc.NGAYCONGTRONGTHANG = item.NGAYCONGTRONGTHANG;
				_kc.TRANGTHAI = item.TRANGTHAI;
				db.SaveChanges();
				return item;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public bool CheckPhatSinh(int makc)
		{
			var kc = db.KYCONGs.Find(makc);
			if (kc == null)
			{
				return false;
			}
			else
			{
				if (kc.TRANGTHAI == true)
				{
					return true;
				}
				else
				{
					return false;
				}
			}
			
		}
	}
}
