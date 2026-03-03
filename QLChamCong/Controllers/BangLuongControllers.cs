using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class BangLuongControllers
	{
		QLChamCongEntities db = new QLChamCongEntities();

		public BANGLUONG getItem(int makycong, int manv)
		{
			return db.BANGLUONGs.FirstOrDefault(x => x.Makycong == makycong && x.Manv == manv);
		}

		public List<BANGLUONG> getList(int makycong)
		{
			return db.BANGLUONGs.Where(x => x.Makycong == makycong).ToList();
		}

		public void TinhLuongNV(int makycong, int thang, int nam)
		{
			double luongngaythuong, luongphep, luongtangca, luongcn, luongle, phucap, ungluong, thuclanh, hesoluong, khenthuong, kyluat;
			var lstNV = db.NHANVIENs.Where(x => x.Danghiviec == null).ToList();	
			
			foreach(var item in lstNV)
			{
				var hd = db.HOPDONGLDs.FirstOrDefault(x => x.Manv == item.Manv && x.Delete_by == null);
				if (hd != null)
				{
					var bl = db.THAYDOIBACLUONGs.FirstOrDefault(x => x.Manv == item.Manv);
					var bac = db.BACLUONGs.FirstOrDefault(x => x.Mabac == bl.Mabac);
					var bacluong = db.BACLUONGs.FirstOrDefault(x => x.Tenbac == bac.Tenbac && x.Mangach == bl.Mangach);
					var kcct = db.KYCONGCHITIETs.FirstOrDefault(x => x.MAKYCONG == makycong && x.MANV == item.Manv);
					
					var nangluong = db.NHANVIEN_LENLUONG.OrderByDescending(x => x.Ngayky).FirstOrDefault(x => x.SoHD == hd.Sohd);
					hesoluong = Convert.ToDouble(bacluong.Heso);
					var luong1ngay = hd.Luongcoban * hesoluong / kcct.NGAYCONG;

					//Lương ngày thường
					luongngaythuong = Convert.ToDouble(kcct.TONGNGAYCONG * luong1ngay);
					luongphep = Convert.ToDouble(kcct.NGAYPHEP * luong1ngay);
					luongcn = Convert.ToDouble(kcct.CONGCHUNHAT * luong1ngay * 2);
					luongle = Convert.ToDouble(kcct.CONGNGAYLE * luong1ngay * 3);
					luongtangca = Convert.ToDouble(db.TANGCAs.Where(x => (x.Nam * 100 + x.Thang) == makycong && x.Manv == item.Manv).Sum(x => x.Sotien));
					var pc = db.CHITIETPHUCAPs.Where(x => x.Manv == item.Manv).Select(x => x.Maphucap).ToList();
					if (pc != null)
					{
						phucap = db.PHUCAPs.Where(p => pc.Contains(p.Maphucap)).Sum(p => (double?)p.Sotien) ?? 0;
					}
					else
					{
						phucap = 0;
					}
					ungluong = Convert.ToDouble(db.UNGLUONGs.Where(x => x.Manv == item.Manv && x.Ngayung.Value.Month == thang && x.Ngayung.Value.Year == nam && (x.Nam * 100 + x.Thang) == makycong ).Sum(x => x.Sotien));
					
					kyluat = Convert.ToDouble(db.KYLUATs.Where(x => x.Manv == item.Manv && x.Ngaykyluat.Month == thang && x.Ngaykyluat.Year == nam).Sum(x => (double ?)x.Sotien) ?? 0);
					khenthuong = Convert.ToDouble(db.KHENTHUONGs.Where(x => x.Manv == item.Manv && x.Ngaykhenthuong.Value.Month == thang && x.Ngaykhenthuong.Value.Year == nam).Sum(x => (double?)x.Sotien) ?? 0);

					thuclanh = luongngaythuong + luongphep + luongcn + luongle + luongtangca + phucap + khenthuong - kyluat - ungluong;
					if(thuclanh > 11000000)
					{
						thuclanh = thuclanh - (thuclanh * 0.1);
					}
					else
					{
						thuclanh = thuclanh + 0;
					}

					BANGLUONG _bl = new BANGLUONG();
					_bl.Makycong = makycong;
					_bl.Manv = item.Manv;
					_bl.Tennv = item.Tennv;
					_bl.Ngaycongtrongthang = int.Parse(kcct.NGAYCONG.ToString());
					_bl.Ngayphep = luongphep;
					_bl.NgayCN = luongcn;
					_bl.Ngayle = luongle;
					_bl.Ngaythuong = luongngaythuong;
					_bl.Phucap = phucap;
					_bl.Ungluong = ungluong;
					_bl.Tangca = luongtangca;
					_bl.Khenthuong = khenthuong;
					_bl.Kyluat = kyluat;
					_bl.Thuclanh = thuclanh;
					_bl.Create_by = 2;
					_bl.Create_date = DateTime.Now;


					
						Add(_bl);
					
					
				}
				
			}
		}

		public BANGLUONG Add(BANGLUONG a)
		{
			try
			{
				db.BANGLUONGs.Add(a);
				db.SaveChanges();
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public BANGLUONG Update(BANGLUONG a)
		{
			try
			{
				var bl = db.BANGLUONGs.FirstOrDefault(x => x.Makycong == a.Makycong && x.Manv == a.Manv);
				bl.Manv = a.Manv;
				bl.Makycong = a.Makycong;
				bl.Tennv = a.Tennv;
				bl.Ngayphep = a.Ngayphep;
				bl.Ngaykhongphep = a.Ngaykhongphep;
				bl.Ngayle = a.Ngayle;
				bl.NgayCN = a.NgayCN;
				bl.Ngaycongtrongthang = a.Ngaycongtrongthang;
				bl.Ngaythuong = a.Ngaythuong;
				bl.Tangca = a.Tangca;
				bl.Phucap = a.Phucap;
				bl.Ungluong = a.Ungluong;
				bl.Thuclanh = a.Thuclanh;
				db.SaveChanges();
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public void Delete(int makycong)
		{
			var bl = db.BANGLUONGs.Where(x => x.Makycong == makycong);
			foreach(var a in bl)
			{
				db.BANGLUONGs.Remove(a);
			}
		}
		
	}
}
