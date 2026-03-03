using Controllers.DTO;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class HDLDControllers
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public HOPDONGLD getItem(int id)
		{
			return db.HOPDONGLDs.Find(id);
		}
		public HopDong_DTO getItemHS(int id)
		{
			List<HOPDONGLD> ds = db.HOPDONGLDs.Where(x => x.Sohd == id).ToList();
			HopDong_DTO hd = new HopDong_DTO(); ;
			foreach (var item in ds)
			{
				
				hd.Sohd = item.Sohd;
				hd.Ngaybatdau = item.Ngaybatdau.ToString("dd/MM/yyyy");
				hd.Ngaykt = item.Ngaykt.Value.ToString("dd/MM/yyyy");
				hd.Ngayky = item.Ngayky.Day.ToString() + " tháng " + item.Ngayky.Month.ToString() + " năm " + item.Ngayky.Year.ToString();
				hd.Thoihan = item.Thoihan;
				hd.Luongcoban = item.Luongcoban;
				//hd.Hesoluong = item.Hesoluong;
				hd.Noidung = item.Noidung;
				hd.Manv = item.Manv;
				var nv = db.NHANVIENs.Find(item.Manv);
				hd.Tennv = nv.Tennv.ToUpper();
				hd.Ngaysinh = nv.Ngaysinh.Value.ToString("dd/MM/yyyy");
				hd.SDT = nv.SDT;
				hd.Email = nv.Email;
				hd.Diachi = nv.Diachi;
				hd.CCCD = nv.CCCD;
				var pb = db.PHONGBANs.Find(nv.Mapb);
				hd.Tenpb = pb.Tenpb;
				var cv = db.CHUCVUs.Find(nv.Machucvu);
				hd.Tenchucvu = cv.Tenchucvu;
				var td = db.TRINHDOes.Find(nv.MaTD);
				hd.Hocham = td.Hocham;
				var bl = db.THAYDOIBACLUONGs.Find(item.Manv);
				hd.Mangach = bl.Mangach;
				var ngach = db.NGACHLUONGs.Find(bl.Mangach);
				hd.Tenngach = ngach.Tenngach;
				var bac = db.BACLUONGs.Find(bl.Mabac);
				hd.Tenbac = bac.Tenbac;
				hd.Heso = bac.Heso.ToString();
				hd.Create_by = item.Create_by;
				hd.Create_date = item.Create_date;
				hd.Update_date = item.Update_date;
				hd.Update_by = item.Update_by;
				hd.Delete_by = item.Delete_by;
				hd.Delete_date = item.Delete_date;
				
			}
			return hd;

		}
		public List<HopDong_DTO> getItemFull(int id)
		{
			List<HOPDONGLD> ds = db.HOPDONGLDs.Where(x=>x.Sohd == id).ToList();
			List<HopDong_DTO> lstDTO = new List<HopDong_DTO>();
			HopDong_DTO hd;
			foreach (var item in ds)
			{
				hd = new HopDong_DTO();
				hd.Sohd = item.Sohd;
				hd.Ngaybatdau = item.Ngaybatdau.ToString("dd/MM/yyyy");
				hd.Ngaykt = item.Ngaykt.Value.ToString("dd/MM/yyyy");
				hd.Ngayky =  item.Ngayky.Day.ToString() + " tháng " + item.Ngayky.Month.ToString() + " năm " + item.Ngayky.Year.ToString();
				hd.Thoihan = item.Thoihan;
				hd.Luongcoban = item.Luongcoban;
				//hd.Hesoluong = item.Hesoluong;
				hd.Noidung = item.Noidung;
				hd.Manv = item.Manv;
				var nv = db.NHANVIENs.Find(item.Manv);
				hd.Tennv = nv.Tennv.ToUpper();
				hd.Ngaysinh = nv.Ngaysinh.Value.ToString("dd/MM/yyyy");
				hd.SDT = nv.SDT;
				hd.Email = nv.Email;
				hd.Diachi = nv.Diachi;
				hd.CCCD = nv.CCCD;
				var pb = db.PHONGBANs.Find(nv.Mapb);
				hd.Tenpb = pb.Tenpb;
				var cv = db.CHUCVUs.Find(nv.Machucvu);
				hd.Tenchucvu = cv.Tenchucvu;
				var td = db.TRINHDOes.Find(nv.MaTD);
				hd.Hocham = td.Hocham;
				var bl = db.THAYDOIBACLUONGs.Find(item.Manv);
				hd.Mangach = bl.Mangach;
				var ngach = db.NGACHLUONGs.Find(bl.Mangach);
				hd.Tenngach = ngach.Tenngach;
				var bac = db.BACLUONGs.Find(bl.Mabac);
				hd.Tenbac = bac.Tenbac;
				var bacluong = db.BACLUONGs.FirstOrDefault(x => x.Tenbac == hd.Tenbac && x.Mangach == hd.Mangach);
				hd.Heso = bacluong.Heso.ToString();
				hd.Create_by = item.Create_by;
				hd.Create_date = item.Create_date;
				hd.Update_date = item.Update_date;
				hd.Update_by = item.Update_by;
				hd.Delete_by = item.Delete_by;
				hd.Delete_date = item.Delete_date;
				lstDTO.Add(hd);
			}
			return lstDTO;
			
		}

		public List<HOPDONGLD>getds()
		{
			return db.HOPDONGLDs.ToList();
		}

		public List<HopDong_DTO> getdsFull()
		{
			List<HOPDONGLD> ds = db.HOPDONGLDs.ToList();
			List<HopDong_DTO> lstDTO = new List<HopDong_DTO>();
			HopDong_DTO hd;
			foreach(var item in ds)
			{
				hd = new HopDong_DTO();
				hd.Sohd = item.Sohd;
				hd.Ngaybatdau = item.Ngaybatdau.ToString("dd/MM/yyyy");
				hd.Ngaykt = item.Ngaykt.Value.ToString("dd/MM/yyyy");
				hd.Ngayky = item.Ngayky.ToString("dd/MM/yyyy");
				hd.Thoihan = item.Thoihan;
				hd.Luongcoban = item.Luongcoban;
				//hd.Hesoluong = item.Hesoluong;
				hd.Noidung = item.Noidung;
				hd.Manv = item.Manv;
				var nv = db.NHANVIENs.Find(item.Manv);
				hd.Tennv = nv.Tennv;
				hd.Ngaysinh = nv.Ngaysinh.Value.ToString("dd/MM/yyyy");
				hd.SDT = nv.SDT;
				hd.Email = nv.Email;
				hd.Diachi = nv.Diachi;
				hd.CCCD = nv.CCCD;
				var bl = db.THAYDOIBACLUONGs.Find(item.Manv);
				hd.Mangach = bl.Mangach;
				var ngach = db.NGACHLUONGs.Find(bl.Mangach);
				hd.Tenngach = ngach.Tenngach;
				var bac = db.BACLUONGs.Find(bl.Mabac);
				hd.Tenbac = bac.Tenbac;
				var bacluong = db.BACLUONGs.FirstOrDefault(x => x.Tenbac == hd.Tenbac && x.Mangach == hd.Mangach);
				hd.Heso = bacluong.Heso.ToString();
				hd.Create_by = item.Create_by;
				hd.Create_date = item.Create_date;
				hd.Update_date = item.Update_date;
				hd.Update_by = item.Update_by;
				hd.Delete_by = item.Delete_by;
				hd.Delete_date = item.Delete_date;
				lstDTO.Add(hd);
			}
			return lstDTO;
		}

		public HOPDONGLD ADD(HOPDONGLD hd)
		{
			try
			{
				hd.Ngayky = DateTime.Now;
				db.HOPDONGLDs.Add(hd);
				db.SaveChanges();
				return hd;
			}
			catch (Exception e)
			{
				throw new Exception("Error: " + e.Message);
			}
		}

		public HOPDONGLD Update(HOPDONGLD a)
		{
			try
			{
				var b = db.HOPDONGLDs.Find(a.Sohd);
				b.Ngaybatdau = a.Ngaybatdau;
				b.Ngayky = DateTime.Now;
				b.Thoihan = a.Thoihan;
				b.Luongcoban = a.Luongcoban;
				//b.Hesoluong = a.Hesoluong;
				b.Manv = a.Manv;
				b.Update_by = a.Update_by;
				b.Update_date = a.Update_date;
				db.SaveChanges();
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public HopDong_DTO UpdateDTO(HopDong_DTO a)
		{
			try
			{
				var b = getItemHS(a.Sohd);
				b.Ngaybatdau = a.Ngaybatdau;
				b.Ngayky = a.Ngayky;
				b.Thoihan = a.Thoihan;
				b.Luongcoban = a.Luongcoban;
				b.Manv = a.Manv;
				b.Tennv = a.Tennv;
				b.SDT = a.SDT;
				b.Diachi = a.Diachi;
				b.Ngaysinh = a.Ngaysinh;
				b.Mangach = a.Mangach;
				b.Tenngach = a.Tenngach;
				b.Tenbac = a.Tenbac;
				b.Heso = a.Heso;
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public void Delete(int  id, int manv)
		{
			
			try
			{
				HOPDONGLD a = db.HOPDONGLDs.Find(id);
				a.Delete_by = manv;
				a.Delete_date = DateTime.Now;
				db.SaveChanges();
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public List<HopDong_DTO> getLenLuong()
		{
			List<HOPDONGLD> ds = db.HOPDONGLDs.Where(x => (x.Ngaybatdau.Month - DateTime.Now.Month) == 0 && (DateTime.Now.Year - x.Ngaybatdau.Year ) == 1).ToList();
			List<HopDong_DTO> lstDTO = new List<HopDong_DTO>();
			HopDong_DTO hd;
			foreach (var item in ds)
			{
				hd = new HopDong_DTO();
				hd.Sohd = item.Sohd;
				hd.Ngaybatdau = item.Ngaybatdau.ToString("dd/MM/yyyy");
				hd.Ngaykt = item.Ngaykt.Value.ToString("dd/MM/yyyy");
				hd.Ngayky = item.Ngayky.Day.ToString() + " tháng " + item.Ngayky.Month.ToString() + " năm " + item.Ngayky.Year.ToString();
				hd.Thoihan = item.Thoihan;
				hd.Luongcoban = item.Luongcoban;
				//hd.Hesoluong = item.Hesoluong;
				hd.Noidung = item.Noidung;
				hd.Manv = item.Manv;
				var nv = db.NHANVIENs.Find(item.Manv);
				hd.Tennv = nv.Tennv.ToUpper();
				hd.Ngaysinh = nv.Ngaysinh.Value.ToString("dd/MM/yyyy");
				hd.SDT = nv.SDT;
				hd.Email = nv.Email;
				hd.Diachi = nv.Diachi;
				hd.CCCD = nv.CCCD;
				var pb = db.PHONGBANs.Find(nv.Mapb);
				hd.Tenpb = pb.Tenpb;
				var cv = db.CHUCVUs.Find(nv.Machucvu);
				hd.Tenchucvu = cv.Tenchucvu;
				var td = db.TRINHDOes.Find(nv.MaTD);
				hd.Hocham = td.Hocham;
				var bl = db.THAYDOIBACLUONGs.Find(item.Manv);
				hd.Mangach = bl.Mangach;
				var ngach = db.NGACHLUONGs.Find(bl.Mangach);
				hd.Tenngach = ngach.Tenngach;
				var bac = db.BACLUONGs.Find(bl.Mabac);
				hd.Tenbac = bac.Tenbac;
				hd.Heso = bac.Heso.ToString();
				hd.Create_by = item.Create_by;
				hd.Create_date = item.Create_date;
				hd.Update_date = item.Update_date;
				hd.Update_by = item.Update_by;
				hd.Delete_by = item.Delete_by;
				hd.Delete_date = item.Delete_date;
				lstDTO.Add(hd);
			}
			return lstDTO;

		}

		public List<HopDong_DTO> getdsHetHan()
		{
			List<HOPDONGLD> ds = db.HOPDONGLDs.Where(x => x.Ngaykt.Value.Month == DateTime.Now.Month && x.Ngaykt.Value.Year == DateTime.Now.Year).ToList();
			List<HopDong_DTO> lstDTO = new List<HopDong_DTO>();
			HopDong_DTO hd;
			foreach (var item in ds)
			{
				hd = new HopDong_DTO();
				hd.Sohd = item.Sohd;
				hd.Ngaybatdau = item.Ngaybatdau.ToString("dd/MM/yyyy");
				hd.Ngaykt = item.Ngaykt.Value.ToString("dd/MM/yyyy");
				hd.Ngayky = item.Ngayky.ToString("dd/MM/yyyy");
				hd.Thoihan = item.Thoihan;
				hd.Luongcoban = item.Luongcoban;
				//hd.Hesoluong = item.Hesoluong;
				hd.Noidung = item.Noidung;
				hd.Manv = item.Manv;
				var nv = db.NHANVIENs.Find(item.Manv);
				hd.Tennv = nv.Tennv;
				hd.Ngaysinh = nv.Ngaysinh.Value.ToString("dd/MM/yyyy");
				hd.SDT = nv.SDT;
				hd.Email = nv.Email;
				hd.Diachi = nv.Diachi;
				hd.CCCD = nv.CCCD;
				hd.Create_by = item.Create_by;
				hd.Create_date = item.Create_date;
				hd.Update_date = item.Update_date;
				hd.Update_by = item.Update_by;
				hd.Delete_by = item.Delete_by;
				hd.Delete_date = item.Delete_date;
				lstDTO.Add(hd);
			}
			return lstDTO;
		}
	}
}
