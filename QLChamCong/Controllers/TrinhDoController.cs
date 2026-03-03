using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;

namespace Controllers
{
	public class TrinhDoController
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public List<TRINHDO> getds()
		{
			return db.TRINHDOes.ToList();
		}
		public TRINHDO getTrinhDo(int id)
		{
			return db.TRINHDOes.FirstOrDefault(x => x.ID == id);
		}
		public TRINHDO themTD(TRINHDO a)
		{

			try
			{
				db.TRINHDOes.Add(a);
				db.SaveChanges();
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Error: " + e.Message);
			}
		}

		public TRINHDO SuaTD(TRINHDO a)
		{

			try
			{
				var b = db.TRINHDOes.FirstOrDefault(x => x.ID == a.ID);
				b.Hocham = a.Hocham;
				db.SaveChanges();
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Error: " + e.Message);
			}
		}

		public void xoaTD(int id)
		{
			try
			{
				TRINHDO a = db.TRINHDOes.Find(id);
				db.TRINHDOes.Remove(a);
				db.SaveChanges();
			}
			catch (Exception e)
			{
				throw new Exception("Error: " + e.Message);
			}
		}

	}
}

