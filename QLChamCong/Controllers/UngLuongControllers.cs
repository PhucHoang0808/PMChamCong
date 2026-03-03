using Controllers.DTO;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class UngLuongControllers
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public UNGLUONG getItem(int id)
		{
			return db.UNGLUONGs.Find(id);
		}
		public List<UNGLUONG>getds()
		{
			return db.UNGLUONGs.ToList();
		}

        public List<UngLuongDTO> getdsFullYear(int thang, int nam)
        {
            List<UNGLUONG> ds = db.UNGLUONGs.Where(x=>x.Thang == thang && x.Nam == nam).ToList();
            List<UngLuongDTO> lstDTO = new List<UngLuongDTO>();
            UngLuongDTO a;
            foreach (var item in ds)
            {
                a = new UngLuongDTO();
                a.ID = item.ID;
                a.Nam = item.Nam;
                a.Thang = item.Thang;
                a.Ngay = item.Ngay;
                a.Ngayung = item.Ngayung;
                a.Sotien = item.Sotien;
                a.Lydo = item.Lydo;
                a.Manv = item.Manv;
                var nv = db.NHANVIENs.Find(item.Manv);
                a.Tennv = nv.Tennv;
                a.Create_by = item.Create_by;
                a.Create_date = item.Create_date;
                a.Delete_by = item.Delete_by;
                a.Delete_date = item.Delete_date;
                a.Update_date = item.Update_date;
                a.Update_by = item.Update_by;
                lstDTO.Add(a);
            }
            return lstDTO;
        }
        public List<UngLuongDTO>getdsFull()
		{
			List<UNGLUONG> ds = db.UNGLUONGs.ToList();
			List<UngLuongDTO> lstDTO = new List<UngLuongDTO>();
			UngLuongDTO a;
			foreach(var item in ds)
			{
				a = new UngLuongDTO();
				a.ID = item.ID;
				a.Nam = item.Nam;
				a.Thang = item.Thang;
				a.Ngay = item.Ngay;
				a.Ngayung = item.Ngayung;
				a.Sotien = item.Sotien;
				a.Lydo = item.Lydo;
				a.Manv = item.Manv;
				var nv = db.NHANVIENs.Find(item.Manv);
				a.Tennv = nv.Tennv;
				a.Create_by = item.Create_by;
				a.Create_date = item.Create_date;
				a.Delete_by = item.Delete_by;
				a.Delete_date = item.Delete_date;
				a.Update_date = item.Update_date;
				a.Update_by = item.Update_by;
				lstDTO.Add(a);
			}
			return lstDTO;
		}

		public UNGLUONG Add(UNGLUONG a)
		{
			try
			{
				db.UNGLUONGs.Add(a);
				db.SaveChanges();
				return a;
			}
			catch(Exception ex)
			{
				throw new Exception("Errors: " + ex.Message);
			}
		}

		public UNGLUONG Update(UNGLUONG a)
		{
			try
			{
				var item = db.UNGLUONGs.Find(a.ID);
				item.Nam = a.Nam;
				item.Thang = a.Thang;
				item.Ngay = a.Ngay;
				item.Ngayung = a.Ngayung;
				item.Sotien = a.Sotien;
				item.Lydo = a.Lydo;
				item.Manv = a.Manv;
				item.Update_date = DateTime.Now;
				item.Update_by = 2;
				
				db.SaveChanges();
				return a;
			}
			catch (Exception ex)
			{
				throw new Exception("Errors: " + ex.Message);
			}
		}

		public void Delete(int id)
		{
			try
			{
				UNGLUONG a = db.UNGLUONGs.Find(id);
				db.UNGLUONGs.Remove(a);
				db.SaveChanges();
			}
			catch(Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}
	}
}
