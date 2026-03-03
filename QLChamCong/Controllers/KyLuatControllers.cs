using Controllers.DTO;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class KyLuatControllers
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public KYLUAT getItem(int id)
		{
			return db.KYLUATs.Find(id);
		}

		public List<KyLuatDTO> getItemFull(int id)
		{
			List<KYLUAT> ds = db.KYLUATs.Where(t => t.Makyluat == id).ToList();
			List<KyLuatDTO> lstDTO = new List<KyLuatDTO>();
			KyLuatDTO kt;
			foreach (var item in ds)
			{
				kt = new KyLuatDTO();
				kt.Makyluat = item.Makyluat;
				kt.Ngayxayra = item.Ngayxayra.ToString("dd/MM/yyyy");
				kt.Ngaykyluat = "TPHCM, ngày " + item.Ngaykyluat.Day + " tháng " + item.Ngaykyluat.Month + " năm " + item.Ngaykyluat.Year;
				kt.Tenkyluat = item.Tenkyluat;
				kt.Hinhthuc = item.Hinhthuc;
				kt.Sotien = item.Sotien;
				kt.Ghichu = item.Ghichu;
				kt.Nguoiky = item.Nguoiky;
				kt.Chucvu = item.Chucvu;
				kt.Ngayky = item.Ngayky;
				kt.Manv = item.Manv;
				var nv = db.NHANVIENs.FirstOrDefault(t => t.Manv == item.Manv);
				kt.Tennv = nv.Tennv.ToUpper();
				lstDTO.Add(kt);
			}
			return lstDTO;
		}

		public List<KYLUAT> getDS()
		{
			return db.KYLUATs.ToList();
		}
		public List<KyLuatDTO> getDSFull()
		{
			List<KYLUAT> ds = db.KYLUATs.ToList();
			List<KyLuatDTO> lstDTO = new List<KyLuatDTO>();
			KyLuatDTO kt;
			foreach (var item in ds)
			{
				kt = new KyLuatDTO();
				kt.Makyluat = item.Makyluat;
				kt.Ngayxayra = item.Ngayxayra.ToString("dd/MM/yyyy");
				kt.Ngaykyluat = item.Ngaykyluat.ToString("dd/MM/yyyy");
				kt.Tenkyluat = item.Tenkyluat;
				kt.Hinhthuc = item.Hinhthuc;
				kt.Sotien = item.Sotien;
				kt.Ghichu = item.Ghichu;
				kt.Nguoiky = item.Nguoiky;
				kt.Chucvu = item.Chucvu;
				kt.Ngayky = item.Ngayky;
				kt.Manv = item.Manv;
				var nv = db.NHANVIENs.FirstOrDefault(t => t.Manv == item.Manv);
				kt.Tennv = nv.Tennv;
				lstDTO.Add(kt);
			}
			return lstDTO;
		}

		public KYLUAT Add(KYLUAT a)
		{
			try
			{
				db.KYLUATs.Add(a);
				db.SaveChanges();
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public KYLUAT Update(KYLUAT a)
		{
			try
			{
				var b = db.KYLUATs.Find(a.Makyluat);
				b.Tenkyluat = a.Tenkyluat;
				b.Ngayxayra = a.Ngayxayra;
				b.Ngaykyluat = a.Ngaykyluat;
				b.Hinhthuc = a.Hinhthuc;
				b.Sotien = a.Sotien;
				b.Ghichu = a.Ghichu;
				b.Nguoiky = a.Nguoiky;
				b.Chucvu = a.Chucvu;
				b.Ngayky = a.Ngayky;
				b.Manv = a.Manv;
				db.SaveChanges();
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}
	}
}
