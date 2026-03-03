using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;

namespace Controllers
{
	public class ChucVuController
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public List<CHUCVU>getds()
		{
			return db.CHUCVUs.ToList();
		}

		public CHUCVU getChuCVU(string a)
		{
			return db.CHUCVUs.FirstOrDefault(x => x.Machucvu == a);
		}

		public CHUCVU themCV(CHUCVU a)
		{
			try
			{
				db.CHUCVUs.Add(a);
				db.SaveChanges();
				return a;
			}
			catch(Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public CHUCVU suaCV(CHUCVU a)
		{
			try
			{
				var b = db.CHUCVUs.FirstOrDefault(x => x.Machucvu == a.Machucvu);
				b.Tenchucvu = a.Tenchucvu;
				b.Captren = a.Captren;
				b.Ghichu = a.Ghichu;
				db.SaveChanges();
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public void xoaCV(string id)
		{
			try
			{
				CHUCVU a = db.CHUCVUs.Find(id);
				db.CHUCVUs.Remove(a);
				db.SaveChanges();
			}
			catch(Exception ex)
			{
				throw new Exception("Errors: " + ex.Message);
			}
		}
	}
}
