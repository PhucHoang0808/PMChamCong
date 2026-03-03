using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class LoaiCaControllers
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public LOAICA getItem(int id)
		{
			return db.LOAICAs.Find(id);
		}

		public List<LOAICA> getds()
		{
			return db.LOAICAs.ToList();
		}

		public LOAICA Add(LOAICA item)
		{
			try
			{
				db.LOAICAs.Add(item);
				db.SaveChanges();
				return item;
			}
			catch(Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public LOAICA Update(LOAICA item)
		{
			try
			{
				var lc = db.LOAICAs.Find(item.IDLC);
				lc.TenLC = item.TenLC;
				lc.Giovao = item.Giovao;
				lc.Giora = item.Giora;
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
				var a = db.LOAICAs.Find(id);
				db.LOAICAs.Remove(a);
				db.SaveChanges();
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}
	}
}
