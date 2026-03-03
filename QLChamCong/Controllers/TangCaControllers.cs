using Controllers.DTO;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class TangCaControllers
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public TANGCA getItem(int id)
		{
			return db.TANGCAs.Find(id);
		}

		public List<TANGCA> getds()
		{
			return db.TANGCAs.ToList();
		}

		public List<TangCaDTO>getdsFull()
		{
			List<TANGCA> ds = db.TANGCAs.ToList();
			List<TangCaDTO> lstDTO = new List<TangCaDTO>();
			TangCaDTO tc;
			foreach(var item in ds)
			{
				tc = new TangCaDTO();
				tc.IDTangCa = item.IDTangCa;
				tc.Nam = item.Nam;
				tc.Thang = item.Thang;
				tc.Ngay = item.Ngay;
				tc.Ngaydk = item.Ngaydk;
				tc.Sogio = item.Sogio;
				tc.Manv = item.Manv;
				var nv = db.NHANVIENs.Find(item.Manv);
				tc.Tennv = nv.Tennv;
				tc.IDLTC = item.IDLTC;
				var lc = db.LOAICAs.Find(item.IDLTC);
				tc.TenLC = lc.TenLC;
				tc.Sotien = item.Sotien;
				tc.Ghichu = item.Ghichu;
				tc.Create_by = item.Create_by;
				tc.Create_date = item.Create_date;
				tc.Delete_by = item.Delete_by;
				tc.Delete_date = item.Delete_date;
				tc.Update_date = item.Update_date;
				tc.Update_by = item.Update_by;
				lstDTO.Add(tc);
			}
			return lstDTO;
		}

		public TANGCA Add(TANGCA item)
		{
			try
			{
				db.TANGCAs.Add(item);
				db.SaveChanges();
				return item;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public TANGCA Update(TANGCA item)
		{
			try
			{
				var tc = db.TANGCAs.Find(item.IDTangCa);
				tc.Nam = item.Nam;
				tc.Thang = item.Thang;
				tc.Ngay = item.Ngay;
				tc.Ngaydk = item.Ngaydk;
				tc.Sogio = item.Sogio;
				tc.Sotien = item.Sotien;
				tc.Manv = item.Manv;
				tc.IDLTC = item.IDLTC;
				tc.Ghichu = item.Ghichu;
				tc.Update_by = 2;
				tc.Update_date = DateTime.Now;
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
				var a = db.TANGCAs.Find(id);
				db.TANGCAs.Remove(a);
				db.SaveChanges();
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}
	}
}

