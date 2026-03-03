using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;

namespace Controllers
{
	public class PhongBan
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public List<PHONGBAN>getDSPB()
		{
			return db.PHONGBANs.ToList();
		}

		public PHONGBAN getPhongBan(string id)
		{
			return db.PHONGBANs.FirstOrDefault(x => x.Mapb == id);
		}
		public PHONGBAN themPB(PHONGBAN a)
		{
			
			try
			{
				db.PHONGBANs.Add(a);
				db.SaveChanges();
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Error: " + e.Message);
			}
		}

		public PHONGBAN SuaPB(PHONGBAN a)
		{

			try
			{
				var b = db.PHONGBANs.FirstOrDefault(x => x.Mapb == a.Mapb);
				b.Tenpb = a.Tenpb;
				b.Soluongnv = a.Soluongnv;
				b.SDT = a.SDT;
				db.SaveChanges();
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Error: " + e.Message);
			}
		}

		public void xoaPB(string id)
		{
			try
			{
				PHONGBAN a = db.PHONGBANs.Find(id);
				db.PHONGBANs.Remove(a);
				db.SaveChanges();
			}
			catch(Exception e)
			{
				throw new Exception("Error: " + e.Message);
			}
		}
	}
}
