using Controllers.DTO;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class KhenThuongControllers
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public KHENTHUONG getItem(int id)
		{
			return db.KHENTHUONGs.Find(id);
		}

		public List<KhenThuongDTO> getItemFull(int id)
		{
			List<KHENTHUONG> ds = db.KHENTHUONGs.Where(t => t.Makhenthuong == id).ToList();
			List<KhenThuongDTO> lstDTO = new List<KhenThuongDTO>();
			KhenThuongDTO kt;
			foreach (var item in ds)
			{
				kt = new KhenThuongDTO();
				kt.Makhenthuong = item.Makhenthuong;
				//kt.Ngaykhenthuong = item.Ngaykhenthuong.Value.ToString("dd/MM/yyyy");
				kt.Ngaykhenthuong = "TPHCM, ngày " + item.Ngaykhenthuong.Value.Day + " tháng " + item.Ngaykhenthuong.Value.Month + " năm " + item.Ngaykhenthuong.Value.Year;
				kt.Noidung = item.Noidung;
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

		public List<KHENTHUONG> getDS()
		{
			return db.KHENTHUONGs.ToList();
		}

		public List<KhenThuongDTO> getDSFull()
		{
			List<KHENTHUONG> ds = db.KHENTHUONGs.ToList();
			List<KhenThuongDTO> lstDTO = new List<KhenThuongDTO>();
			KhenThuongDTO kt;
			foreach(var item in ds)
			{
				kt = new KhenThuongDTO();
				kt.Makhenthuong = item.Makhenthuong;
				kt.Ngaykhenthuong = item.Ngaykhenthuong.Value.ToString("dd/MM/yyyy");
				kt.Noidung = item.Noidung;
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

		public KHENTHUONG Add(KHENTHUONG a)
		{
			try
			{
				db.KHENTHUONGs.Add(a);
				db.SaveChanges();
				return a;
			}
			catch(Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public KHENTHUONG Update(KHENTHUONG a)
		{
			try
			{
				var b = db.KHENTHUONGs.Find(a.Makhenthuong);
				b.Noidung = a.Noidung;
				b.Ngaykhenthuong = a.Ngaykhenthuong;
				b.Hinhthuc = a.Hinhthuc;
				b.Sotien = a.Sotien;
				b.Ghichu = a.Ghichu;
				b.Nguoiky = a.Nguoiky;
				b.Chucvu = a.Chucvu;
				b.Ngayky = a.Ngayky;
				b.Manv = a.Manv;
				db.SaveChanges() ;
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}
	}
}
