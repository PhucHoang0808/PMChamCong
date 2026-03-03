using Controllers.DTO;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class NhanVien_NghiViec_Controllers
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public NHANVIEN_THOIVIEC getItem(string SoQD)
		{
			return db.NHANVIEN_THOIVIEC.FirstOrDefault(x => x.SoQD == SoQD);
		}

		public List<NHANVIEN_THOIVIEC> getds()
		{
			return db.NHANVIEN_THOIVIEC.ToList();
		}

		public List<NVTV_DTO> getIemFull(int manv)
		{
			List<NHANVIEN_THOIVIEC> ds = db.NHANVIEN_THOIVIEC.Where(x => x.Manv == manv).ToList();
			List<NVTV_DTO> lstDTO = new List<NVTV_DTO>();
			//NHANVIEN_THOIVIEC nv = db.NHANVIEN_THOIVIEC.FirstOrDefault(x=>x.Manv ==  manv);
			NVTV_DTO b = new NVTV_DTO();
			foreach(var item in ds)
			{
				var hd = db.HOPDONGLDs.Where(x => x.Manv == item.Manv).OrderByDescending(x => x.Ngaybatdau).FirstOrDefault();
				b.ngaykyhd = hd.Ngaybatdau.ToString("dd/MM/yyyy");
				var _nv = db.NHANVIENs.FirstOrDefault(x => x.Manv == item.Manv);
				b.Tennv = _nv.Tennv;
				var chucvu = db.CHUCVUs.FirstOrDefault(x => x.Machucvu == _nv.Machucvu);
				var pb = db.PHONGBANs.FirstOrDefault(x => x.Mapb == _nv.Mapb);
				b.chucvu = chucvu.Tenchucvu + " " + pb.Tenpb;
				b.Ngaynghi = item.Ngaynghi.Value.ToString("dd/MM/yyyy");

				lstDTO.Add(b);
			}

			return lstDTO;
		}
		public List<NVTV_DTO> getdsFull()
		{
			List<NHANVIEN_THOIVIEC> lst = db.NHANVIEN_THOIVIEC.ToList();
			List<NVTV_DTO> lstDTO = new List<NVTV_DTO>();
			NVTV_DTO a;
			foreach(var item in lst)
			{
				a = new NVTV_DTO();
				a.SoQD = item.SoQD;
				a.Manv = item.Manv;
				var nv = db.NHANVIENs.Find(item.Manv);
				a.Tennv = nv.Tennv;
				a.Ngaynopdon = item.Ngaynopdon;
				a.Ngaynghi = item.Ngaynghi.Value.ToString("dd/MM/yyyy");
				a.Lydo = item.Lydo;
				a.Ghichu = item.Ghichu;
				a.CreateBy = item.CreateBy;
				a.CreateDate = item.CreateDate;
				a.DeleteBy = item.DeleteBy;
				a.DeleteDate = item.DeleteDate;
				a.UpdateDate = item.UpdateDate;
				a.UpdateBy = item.UpdateBy;

				lstDTO.Add(a);
			}
			return lstDTO;
		}

		public NHANVIEN_THOIVIEC Add(NHANVIEN_THOIVIEC a)
		{
			try
			{
				db.NHANVIEN_THOIVIEC.Add(a);
				db.SaveChanges();
				return a;
			}
			catch(Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public NHANVIEN_THOIVIEC Update(NHANVIEN_THOIVIEC a)
		{
			try
			{
				var tv = db.NHANVIEN_THOIVIEC.FirstOrDefault(x => x.SoQD == a.SoQD);
				tv.Manv = a.Manv;
				tv.Ngaynopdon = a.Ngaynopdon;
				tv.Ngaynghi = a.Ngaynghi;
				tv.Lydo = a.Lydo;
				tv.Ghichu = a.Ghichu;
				tv.UpdateBy = a.UpdateBy;
				tv.UpdateDate = a.UpdateDate;
				db.SaveChanges();
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public void Delete(string SoQD, int iduser)
		{
			try
			{
				var tv = db.NHANVIEN_THOIVIEC.FirstOrDefault(x=>x.SoQD == SoQD);
				tv.DeleteDate = DateTime.Now;
				tv.DeleteBy = iduser;
				db.SaveChanges();
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public string MaxSoQD()
		{
			var _so = db.NHANVIEN_THOIVIEC.OrderByDescending(x => x.CreateDate).FirstOrDefault();
			if (_so != null)
			{
				return _so.SoQD;	
			}
			else
			{
				return "00000";
			}
		}
	}
}
