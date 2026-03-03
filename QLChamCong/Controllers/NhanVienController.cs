using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Controllers.DTO;
using Controllers.Func;
using Models;

namespace Controllers
{
	public class NhanVienController
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public List<NHANVIEN> getds()
		{
			return db.NHANVIENs.ToList();
		}
		public List<NHANVIEN> getdsNV()
		{
			return db.NHANVIENs.Where(x => x.Danghiviec == null).ToList();
		}

		public List<NhanVienDTO> getDSFull()
		{
			var ds = db.NHANVIENs.Where(x => x.Danghiviec == null).ToList();
			List<NhanVienDTO>lstDTO = new List<NhanVienDTO>();
			NhanVienDTO a;
			foreach(var item in ds)
			{
				a = new NhanVienDTO();
				a.Manv = item.Manv;
				a.Tennv = item.Tennv;
				if(item.Gioitinh == true)
				{
					a.Gioitinh = "Nam";
				}
				else
				{
					a.Gioitinh = "Nữ";
				}
				a.Ngaysinh = item.Ngaysinh.Value.ToString("dd/MM/yyyy");
				a.SDT = item.SDT;
				a.Email = item.Email;
				a.Diachi = item.Diachi;
				a.Machucvu = item.Machucvu;
				var cv = db.CHUCVUs.Find(item.Machucvu);
				a.Tenchucvu = cv.Tenchucvu;
				a.Mapb = item.Mapb;
				var pb = db.PHONGBANs.Find(item.Mapb);
				a.Tenpb = pb.Tenpb;
				a.MaTD = item.MaTD;
				var td = db.TRINHDOes.Find(item.MaTD);
				a.Tentrinhdo = td.Hocham;
				a.CCCD = item.CCCD;
				a.Hinhanh = item.Hinhanh;
				a.Dathoiviec = item.Danghiviec;

				lstDTO.Add(a);
			}
			return lstDTO;
		}
		public NHANVIEN getNHANVIEN(int id)
		{
			return db.NHANVIENs.FirstOrDefault(x => x.Manv == id);
		}

		public NHANVIEN ADD(NHANVIEN a)
		{
			try
			{
				db.NHANVIENs.Add(a);
				db.SaveChanges();
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public NHANVIEN UPDATE(NHANVIEN a)
		{
			try
			{
				var b = db.NHANVIENs.FirstOrDefault(x => x.Manv == a.Manv);
				b.Tennv = a.Tennv;
				b.Gioitinh = a.Gioitinh;
				b.Ngaysinh = a.Ngaysinh;
				b.SDT = a.SDT;
				b.Email = a.Email;
				b.Diachi = a.Diachi;
				b.Machucvu = a.Machucvu;
				b.Mapb = a.Mapb;
				b.MaTD = a.MaTD;
				b.Hinhanh = a.Hinhanh;
				b.CCCD = a.CCCD;
				b.Danghiviec = a.Danghiviec;
				db.SaveChanges();
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public void DELETE(int id)
		{
			try
			{
				NHANVIEN a = db.NHANVIENs.Find(id);
				db.NHANVIENs.Remove(a);
				db.SaveChanges();
			}
			catch (Exception ex)
			{
				throw new Exception("Errors: " + ex.Message);
			}
		}

		public List<NhanVienDTO> getBirthday()
		{
			//return db.NHANVIENs.Where(x => x.Ngaysinh.Value.Month == DateTime.Now.Month).ToList();
			var ds = db.NHANVIENs.Where(x => x.Ngaysinh.Value.Month == DateTime.Now.Month).ToList();
			List<NhanVienDTO> lstDTO = new List<NhanVienDTO>();
			NhanVienDTO a;
			foreach (var item in ds)
			{
				a = new NhanVienDTO();
				a.Manv = item.Manv;
				a.Tennv = item.Tennv;
                if (item.Gioitinh == true)
                {
                    a.Gioitinh = "Nam";
                }
                else
                {
                    a.Gioitinh = "Nữ";
                }
                a.Ngaysinh = item.Ngaysinh.Value.ToString("dd/MM/yyyy");
				a.SDT = item.SDT;
				a.Email = item.Email;
				a.Diachi = item.Diachi;
				a.Machucvu = item.Machucvu;
				var cv = db.CHUCVUs.Find(item.Machucvu);
				a.Tenchucvu = cv.Tenchucvu;
				a.Mapb = item.Mapb;
				var pb = db.PHONGBANs.Find(item.Mapb);
				a.Tenpb = pb.Tenpb;
				a.MaTD = item.MaTD;
				var td = db.TRINHDOes.Find(item.MaTD);
				a.Tentrinhdo = td.Hocham;
				a.CCCD = item.CCCD;
				a.Hinhanh = item.Hinhanh;

				lstDTO.Add(a);
			}
			return lstDTO;
		}
	}
}
