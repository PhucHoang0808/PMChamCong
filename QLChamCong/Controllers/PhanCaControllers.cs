using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class PhanCaControllers
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public PHANCA getItem(int id)
		{
			return db.PHANCAs.Find(id);
		}

		public List<PHANCA> getds()
		{
			return db.PHANCAs.ToList();
		}

		public PHANCA Add(PHANCA item)
		{
			try
			{
				db.PHANCAs.Add(item);
				db.SaveChanges();
				return item;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public PHANCA Update(PHANCA item)
		{
			try
			{
				var _kc = db.PHANCAs.Find(item.MAPHANCA);
				_kc.MAPHANCA = item.MAPHANCA;
				_kc.THANG = item.THANG;
				_kc.NAM = item.NAM;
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
			var kc = db.PHANCAs.Find(makc);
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
