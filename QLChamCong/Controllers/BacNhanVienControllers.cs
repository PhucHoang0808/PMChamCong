using Controllers.DTO;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Controllers
{
	public class BacNhanVienControllers
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public List<THAYDOIBACLUONG> getds()
		{
			return db.THAYDOIBACLUONGs.ToList();
		}

		public BacNhanVienDTO getItemFull(int id)
		{
			THAYDOIBACLUONG item = db.THAYDOIBACLUONGs.Find(id);
			BacNhanVienDTO nv;
			
				nv = new BacNhanVienDTO();
				nv.Manv = item.Manv;
				var nhanvien = db.NHANVIENs.Find(item.Manv);
				nv.Tennv = nhanvien.Tennv;
				nv.Mabac = item.Mabac;
				var bac = db.BACLUONGs.Find(item.Mabac);
				nv.Tenbac = bac.Tenbac;
				nv.Mangach = bac.Mangach;
				nv.Heso = bac.Heso.ToString();
				var ngach = db.NGACHLUONGs.Find(bac.Mangach);
				nv.Tenngach = ngach.Tenngach;
				nv.Nguoiky = item.Nguoiky;
				nv.Ngayky = item.Ngayky;
				nv.Chucvu = item.Chucvu;
				
			
			return nv;
		}
		public List<BacNhanVienDTO> getdsFull()
		{
			List<THAYDOIBACLUONG> a = db.THAYDOIBACLUONGs.ToList();
			List<BacNhanVienDTO> b = new List<BacNhanVienDTO>();
			BacNhanVienDTO nv;
			foreach(var item in a)
			{
				nv = new BacNhanVienDTO();
				nv.Manv = item.Manv;
				var nhanvien = db.NHANVIENs.Find(item.Manv);
				nv.Tennv = nhanvien.Tennv;
				nv.Mabac = item.Mabac;
				nv.Mangach = item.Mangach;
				
				var bacluong = db.BACLUONGs.Find(item.Mabac);
				nv.Tenbac = bacluong.Tenbac;
				var bac = db.BACLUONGs.FirstOrDefault(x => x.Tenbac == nv.Tenbac && x.Mangach == item.Mangach);
				nv.Heso = bac.Heso.ToString();
				var ngach = db.NGACHLUONGs.Find(nv.Mangach);
				nv.Tenngach = ngach.Tenngach;
				nv.Nguoiky = item.Nguoiky;
				nv.Ngayky = item.Ngayky;
				nv.Chucvu = item.Chucvu;
				b.Add(nv);
			}
			return b;
		}

		public THAYDOIBACLUONG Add(THAYDOIBACLUONG a)
		{
			try
			{
				db.THAYDOIBACLUONGs.Add(a);
				db.SaveChanges();
				return a;
			}
			catch(Exception ex)
			{
				throw new Exception("Errors: " + ex.Message);
			}
		}

		public THAYDOIBACLUONG Update(THAYDOIBACLUONG a)
		{
			try
			{
				var bl = db.THAYDOIBACLUONGs.Find(a.Manv);
				bl.Mabac = a.Mabac;
				bl.Mangach = a.Mangach;
				db.SaveChanges();
				return a;
			}
			catch (Exception ex)
			{
				throw new Exception("Errors: " + ex.Message);
			}
		}
	}
}
