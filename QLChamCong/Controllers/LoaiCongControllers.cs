using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class LoaiCongControllers
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public LOAICONG getItem(int id)
		{
			return db.LOAICONGs.Find(id);
		}

		public List<LOAICONG> getds()
		{
			return db.LOAICONGs.ToList();
		}

		public LOAICONG Add(LOAICONG item)
		{
			try
			{
				db.LOAICONGs.Add(item);
				db.SaveChanges();
				return item;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public LOAICONG Update(LOAICONG item)
		{
			try
			{
				var lc = db.LOAICONGs.Find(item.IDLC);
				lc.TenLC = item.TenLC;
				lc.Heso = item.Heso;
				db.SaveChanges();
				return item;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public void Delete(int id)
		{
			try
			{
				var a = db.LOAICONGs.Find(id);
				db.LOAICONGs.Remove(a);
				db.SaveChanges();
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}
	}
}
