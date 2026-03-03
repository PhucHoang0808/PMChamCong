using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class NgachLuongControllers
	{
		QLChamCongEntities db = new QLChamCongEntities();	
		public List<NGACHLUONG>getds()
		{
			return db.NGACHLUONGs.ToList();
		}

		public NGACHLUONG getItem(string ma)
		{
			return db.NGACHLUONGs.Find(ma);
		}

		public NGACHLUONG Add(NGACHLUONG a)
		{
			try
			{
				db.NGACHLUONGs.Add(a);
				db.SaveChanges();
				return a;
			}
			catch(Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public NGACHLUONG Update(NGACHLUONG a)
		{
			try
			{
				var b = db.NGACHLUONGs.Find(a.Mangach);
				b.Tenngach = a.Tenngach;
				b.Ghichu = a.Ghichu;
				db.SaveChanges();
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public void Delete(string ma)
		{
			try
			{
				NGACHLUONG a = db.NGACHLUONGs.Find(ma);
				db.NGACHLUONGs.Remove(a);
				db.SaveChanges();
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}
	}
}
