using Controllers.DTO;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class ChiTietPhuCapControllers
	{

		QLChamCongEntities db = new QLChamCongEntities();
		public CHITIETPHUCAP getItem(int id)
		{
			return db.CHITIETPHUCAPs.Find(id);
		}

		public List<CHITIETPHUCAP> getds()
		{
			return db.CHITIETPHUCAPs.ToList();
		}

		public PHUCAP getItemPC(int id)
		{
			return db.PHUCAPs.Find(id);
		}

		public List<ChiTietPhuCapDTO>getdsFull()
		{
			List<CHITIETPHUCAP> ds = db.CHITIETPHUCAPs.ToList();
			List<ChiTietPhuCapDTO> lstDTO = new List<ChiTietPhuCapDTO>();
			ChiTietPhuCapDTO ct;
			foreach(var item in ds)
			{
				ct = new ChiTietPhuCapDTO();
				ct.Maphucap = item.Maphucap;
				var pc = db.PHUCAPs.Find(item.Maphucap);
				ct.Tenphucap = pc.Tenphucap;
				ct.Sotien = pc.Sotien;
				ct.Manv = item.Manv;
				var nv = db.NHANVIENs.Find(item.Manv);
				ct.Tennv = nv.Tennv;
				ct.Noidung = item.Noidung;
				ct.Create_by = item.Create_by;
				ct.Create_date = item.Create_date;
				ct.Delete_by = item.Delete_by;
				ct.Delete_date = item.Delete_date;
				ct.Update_date = item.Update_date;
				ct.Update_by = item.Update_by;
				lstDTO.Add(ct);
			}
			return lstDTO;
		}

		public CHITIETPHUCAP Add(CHITIETPHUCAP item)
		{
			try
			{
				db.CHITIETPHUCAPs.Add(item);
				db.SaveChanges();
				return item;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public CHITIETPHUCAP Update(CHITIETPHUCAP item)
		{
			try
			{
				var pc = db.CHITIETPHUCAPs.Find(item.Maphucap);
				pc.Manv = item.Manv;
				pc.Ngay = DateTime.Now;
				pc.Noidung = item.Noidung;
				pc.Update_by = item.Update_by;
				pc.Update_date = item.Update_date;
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
				var a = db.CHITIETPHUCAPs.Find(id);
				db.CHITIETPHUCAPs.Remove(a);
				db.SaveChanges();
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}
	}
}

