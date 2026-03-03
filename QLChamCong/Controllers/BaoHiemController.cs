using Controllers.DTO;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class BaoHiemController
	{
		QLChamCongEntities db = new QLChamCongEntities();	
		public List<BAOHIEM>getds()
		{
			return db.BAOHIEMs.ToList();
		}

		public BAOHIEM getItem(int id)
		{
			return db.BAOHIEMs.Find(id);
		}

		public List<BaoHiemDTO> getdsFull()
		{
			List<BAOHIEM> ds = db.BAOHIEMs.ToList();
			List<BaoHiemDTO> lstDTO = new List<BaoHiemDTO>();
			BaoHiemDTO bh;
			foreach(var item in ds)
			{
				bh = new BaoHiemDTO();
				bh.Sobh = item.Sobh;
				bh.Ngaycap = item.Ngaycap;
				bh.Noikhambenh = item.Noikhambenh;
				bh.Noicap = item.Noicap;
				bh.Manv = item.Manv;
				var nv = db.NHANVIENs.Find(item.Manv);
				bh.Tennv = nv.Tennv;
				lstDTO.Add(bh);
			}
			return lstDTO;
		}

		public BAOHIEM Add(BAOHIEM a)
		{
			try
			{
				db.BAOHIEMs.Add(a);
				db.SaveChanges();
				return a;
			}
			catch(Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public BAOHIEM Update(BAOHIEM a)
		{
			try
			{
				var bh = db.BAOHIEMs.Find(a.Sobh);
				bh.Noikhambenh = a.Noikhambenh;
				bh.Noicap = a.Noicap;
				bh.Ngaycap = a.Ngaycap;
				bh.Manv = a.Manv;
				db.SaveChanges();
				return a;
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
				BAOHIEM a = db.BAOHIEMs.Find(id);
				db.BAOHIEMs.Remove(a);
				db.SaveChanges();
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}
	}
}
