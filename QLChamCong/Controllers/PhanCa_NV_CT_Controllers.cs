using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class PhanCa_NV_CT_Controllers
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public PHANCA_NHANVIEN_CHITIET getItem(int maphanca, int manv, int ngay)
		{
			return db.PHANCA_NHANVIEN_CHITIET.FirstOrDefault(x => x.MAPHANCA == maphanca && x.MANV == manv && x.NGAY.Value.Day == ngay);
		}
		public PHANCA_NHANVIEN_CHITIET Add(PHANCA_NHANVIEN_CHITIET a)
		{
			try
			{
				db.PHANCA_NHANVIEN_CHITIET.Add(a);
				db.SaveChanges();
				return a;
			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public PHANCA_NHANVIEN_CHITIET Update(PHANCA_NHANVIEN_CHITIET a)
		{
			try
			{
				var bcnv = db.PHANCA_NHANVIEN_CHITIET.FirstOrDefault(x => x.MAPHANCA == a.MAPHANCA && x.MANV == a.MANV && x.NGAY == a.NGAY);
				bcnv.IDLC = a.IDLC;
				bcnv.GHICHU = a.GHICHU;
				bcnv.TENLC = a.TENLC;
				bcnv.KYHIEU = a.KYHIEU;
				bcnv.UPDATE_BY = 2;
				bcnv.UPDATE_DATE = DateTime.Now;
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
