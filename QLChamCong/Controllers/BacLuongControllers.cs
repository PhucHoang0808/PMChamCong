using Controllers.DTO;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class BacLuongControllers
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public List<BACLUONG> getds()
		{
			return db.BACLUONGs.ToList();
		}

		public List<BacLuongDTO> getdsFull()
		{
			List<BACLUONG> ds = db.BACLUONGs.ToList();
			List<BacLuongDTO> lstDTO = new List<BacLuongDTO>();
			BacLuongDTO bl;
			foreach (var item in ds)
			{
				bl = new BacLuongDTO();
				bl.Mabac = item.Mabac;
				bl.Tenbac = item.Tenbac;
				bl.Mangach = item.Mangach;
				var ngach = db.NGACHLUONGs.Find(item.Mangach);
				bl.Tenngach = ngach.Tenngach;
				bl.Heso = item.Heso;
				lstDTO.Add(bl);
			}
			return lstDTO;
		}
		public BACLUONG getItem(int ma)
		{
			return db.BACLUONGs.Find(ma);
		}

		public List<BACLUONG> getBac(string ma)
		{
			return db.BACLUONGs.Where(x=>x.Mangach == ma).ToList();
		}

		public BACLUONG Add(BACLUONG a)
		{
			try
			{
				db.BACLUONGs.Add(a);
				db.SaveChanges();
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public BACLUONG Update(BACLUONG a)
		{
			try
			{
				var b = db.BACLUONGs.Find(a.Mangach);
				b.Mangach = a.Mangach;
				b.Tenbac = a.Tenbac;
				b.Heso = a.Heso;
				b.Ghichu = a.Ghichu;
				db.SaveChanges();
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public void Delete(int ma)
		{
			try
			{
				BACLUONG a = db.BACLUONGs.Find(ma);
				db.BACLUONGs.Remove(a);
				db.SaveChanges();
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}
	}
}
