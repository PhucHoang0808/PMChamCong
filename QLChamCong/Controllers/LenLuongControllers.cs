using Controllers.DTO;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class LenLuongControllers
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public List<NHANVIEN_LENLUONG>getds()
		{
			return db.NHANVIEN_LENLUONG.ToList();
		}

		public List<NV_LL_DTO> getdsFull()
		{
			//return db.NHANVIEN_LENLUONG.ToList();
			var ds = db.NHANVIEN_LENLUONG.ToList();
			List<NV_LL_DTO> lstDTO = new List<NV_LL_DTO>();
			NV_LL_DTO a;
			foreach (var item in ds)
			{
				a = new NV_LL_DTO();
				a.SoQD = item.SoQD;
				a.SoHD = item.SoHD;
				a.Hesohientai = item.Hesohientai;
				var bacluong = db.BACLUONGs.FirstOrDefault(x => x.Heso == item.Hesohientai);
				a.Baccu = bacluong.Tenbac;
				a.Mangachcu = bacluong.Mangach;
				var ngachcu = db.NGACHLUONGs.FirstOrDefault(x => x.Mangach == bacluong.Mangach);
				a.Tenngachcu = ngachcu.Tenngach;
				a.Hesomoi = item.Hesomoi;
				var bacmoi = db.BACLUONGs.FirstOrDefault(x => x.Heso == item.Hesomoi);
				a.Bacmoi = bacmoi.Tenbac;
				a.Mangachmoi = bacmoi.Mangach;
				var ngachmoi = db.NGACHLUONGs.FirstOrDefault(x => x.Mangach == bacmoi.Mangach);
				a.Tenngachmoi = ngachmoi.Tenngach;
				a.Ngaylenluong = item.Ngaylenluong.Value.ToString("dd/MM/yyyy");
				a.Ngayky = item.Ngayky;
				a.Create_by = item.Create_by;
				a.Create_date = item.Create_date;
				a.Delete_by = item.Delete_by;
				a.Delete_date = item.Delete_date;
				a.Update_by = item.Update_by;
				a.Update_date = item.Update_date;
				a.Manv = item.Manv;
				var nv = db.NHANVIENs.Find(item.Manv);
				a.Tennv = nv.Tennv;
				a.Ghichu = item.Ghichu;

				lstDTO.Add(a);
			}
			return lstDTO;
		}

		public List<NV_LL_DTO> getItemFull(int manv)
		{
			//return db.NHANVIEN_LENLUONG.ToList();
			var ds = db.NHANVIEN_LENLUONG.Where(x=>x.Manv == manv).ToList();
			List<NV_LL_DTO> lstDTO = new List<NV_LL_DTO>();
			NV_LL_DTO a;
			foreach (var item in ds)
			{
				a = new NV_LL_DTO();
				a.SoQD = item.SoQD;
				a.SoHD = item.SoHD;
				a.Hesohientai = item.Hesohientai;
				var bacluong = db.BACLUONGs.FirstOrDefault(x => x.Heso == item.Hesohientai);
				a.Baccu = bacluong.Tenbac;
				a.Mangachcu = bacluong.Mangach;
				var ngachcu = db.NGACHLUONGs.FirstOrDefault(x => x.Mangach == bacluong.Mangach);
				a.Tenngachcu = ngachcu.Tenngach;
				a.Hesomoi = item.Hesomoi;
				var bacmoi = db.BACLUONGs.FirstOrDefault(x => x.Heso == item.Hesomoi);
				a.Bacmoi = bacmoi.Tenbac;
				a.Mangachmoi = bacmoi.Mangach;
				var ngachmoi = db.NGACHLUONGs.FirstOrDefault(x => x.Mangach == bacmoi.Mangach);
				a.Tenngachmoi = ngachmoi.Tenngach;
				a.Ngaylenluong = item.Ngaylenluong.Value.ToString("dd/MM/yyyy");
				a.Ngayky = item.Ngayky;
				a.Create_by = item.Create_by;
				a.Create_date = item.Create_date;
				a.Delete_by = item.Delete_by;
				a.Delete_date = item.Delete_date;
				a.Update_by = item.Update_by;
				a.Update_date = item.Update_date;
				a.Manv = item.Manv;
				var nv = db.NHANVIENs.Find(item.Manv);
				a.Tennv = nv.Tennv;

				lstDTO.Add(a);
			}
			return lstDTO;
		}

		public NHANVIEN_LENLUONG getItem(string so)
		{
			return db.NHANVIEN_LENLUONG.Find(so);
		}

		public NHANVIEN_LENLUONG Add(NHANVIEN_LENLUONG a)
		{
			try
			{
				db.NHANVIEN_LENLUONG.Add(a);
				db.SaveChanges();
				return a;
			}
			catch(Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public NHANVIEN_LENLUONG Update(NHANVIEN_LENLUONG a)
		{
			try
			{
				var nl = db.NHANVIEN_LENLUONG.Find(a.SoQD);
				nl.SoHD = a.SoHD;
				nl.Ngayky = a.Ngayky;
				nl.Ngaylenluong = a.Ngaylenluong;
				nl.Hesohientai = a.Hesohientai;
				nl.Hesomoi = a.Hesomoi;
				nl.Manv = a.Manv;
				nl.Ghichu = a.Ghichu;
				nl.Update_date = a.Update_date;
				nl.Update_by = a.Update_by;
				db.SaveChanges();
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public string MaxSoQuyetDinh()
		{
			var _a = db.NHANVIEN_LENLUONG.OrderByDescending(x=>x.Create_date).FirstOrDefault();
			if(_a != null)
			{
				return _a.SoQD;
			}
			else
			{
				return "00000";
			}
		}

		public List<NHANVIEN_LENLUONG> getLenLuong()
		{
			return db.NHANVIEN_LENLUONG.Where(x=>x.Ngaylenluong.Value.Month == DateTime.Now.Month).ToList();
		}
	}
}
