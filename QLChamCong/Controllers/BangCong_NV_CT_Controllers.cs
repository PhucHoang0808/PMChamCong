using Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Controllers
{
	public class BangCong_NV_CT_Controllers
	{
		QLChamCongEntities db = new QLChamCongEntities();

		public BANGCONG_NHANVIEN_CHITIET getItem(int makycong, int manv, int ngay)
		{
			return db.BANGCONG_NHANVIEN_CHITIET.FirstOrDefault(x => x.MAKYCONG == makycong && x.MANV == manv && x.NGAY.Value.Day == ngay);
		}

		public List<BANGCONG_NHANVIEN_CHITIET>getAllItems(int makycong)
		{
			return db.BANGCONG_NHANVIEN_CHITIET.Where(x => x.MAKYCONG == makycong).ToList();
		}
        public int GetCIDung()
        {
            int count = 0;
            DateTime today = DateTime.Today; // Lấy ngày hiện tại mà không có thời gian
            var nv = db.BANGCONG_NHANVIEN_CHITIET.Where(x => x.NGAY == today && x.KYHIEU == "X").ToList();

            foreach (var item in nv)
            {
                // Lấy loại ca dựa trên KYHIEU của nhân viên trong ngày đó
                var lcc = db.LOAICAs.FirstOrDefault(x => x.TenLC == item.KYHIEU);

                // Kiểm tra xem lcc có tồn tại và GIOVAO có hợp lệ hay không
                if (lcc != null && TimeSpan.TryParse(item.GIOVAO, out TimeSpan giovaoBcct))
                {
                    // Đảm bảo rằng lcc.Giovao và lcc.Giora có giá trị
                    if (lcc.Giovao.HasValue && lcc.Giora.HasValue)
                    {
                        TimeSpan giovao = lcc.Giovao.Value.TimeOfDay;
                        TimeSpan giora = lcc.Giora.Value.TimeOfDay;

                        // Kiểm tra điều kiện giờ vào
                        bool condition1 = giovaoBcct >= giovao.Add(TimeSpan.FromMinutes(-60)) && giovaoBcct <= giovao;
                        if (condition1)
                        {
                            count++;
                        }
                    }
                }
                // Nếu không cần kiểm tra điều kiện giờ vào, chỉ cần tăng count lên 1 khi KYHIEU = "X"
                else if (item.KYHIEU == "X")
                {
                    count++;
                }
            }
            return count;
        }

        public int GetCITre()
        {
            int count = 0;
            DateTime today = DateTime.Today; // Lấy ngày hiện tại mà không có thời gian
            var nv = db.BANGCONG_NHANVIEN_CHITIET.Where(x => x.NGAY == today && x.KYHIEU == "T").ToList();

            foreach (var item in nv)
            {
                // Lấy loại ca dựa trên KYHIEU của nhân viên trong ngày đó
                var lcc = db.LOAICAs.FirstOrDefault(x => x.TenLC == item.KYHIEU);

                // Kiểm tra xem lcc có tồn tại và GIOVAO có hợp lệ hay không
                if (lcc != null && TimeSpan.TryParse(item.GIOVAO, out TimeSpan giovaoBcct))
                {
                    // Đảm bảo rằng lcc.Giovao có giá trị
                    if (lcc.Giovao.HasValue)
                    {
                        TimeSpan giovao = lcc.Giovao.Value.TimeOfDay;

                        // Kiểm tra điều kiện giờ vào trễ
                        bool isLate = giovaoBcct > giovao;
                        if (isLate)
                        {
                            count++;
                        }
                    }
                }
                // Nếu không cần kiểm tra điều kiện giờ vào, chỉ cần tăng count lên 1 khi KYHIEU = "T"
                else if (item.KYHIEU == "T")
                {
                    count++;
                }
            }
            return count;
        }

        public int GetCIQuen()
		{
			DateTime ngay = DateTime.Today.Date; // Lấy ngày hiện tại, không tính thời gian

			// Lọc và đếm số lượng bản ghi có giờ vào là null hoặc rỗng và ngày bằng ngày hiện tại
			return db.BANGCONG_NHANVIEN_CHITIET
					 .Where(x => string.IsNullOrEmpty(x.GIOVAO) && x.NGAY.HasValue && x.NGAY.Value.Year == ngay.Year && x.NGAY.Value.Month == ngay.Month && x.NGAY.Value.Day == ngay.Day)
					 .Count();
		}

        public int GetCODung()
        {
            int count = 0;
            DateTime today = DateTime.Today; // Lấy ngày hiện tại mà không có thời gian
            var nv = db.BANGCONG_NHANVIEN_CHITIET.Where(x => x.NGAY == today && x.KYHIEU == "T").ToList();

            foreach (var item in nv)
            {
                // Lấy loại ca dựa trên KYHIEU của nhân viên trong ngày đó
                var lcc = db.LOAICAs.FirstOrDefault(x => x.TenLC == item.KYHIEU);

                // Kiểm tra xem lcc có tồn tại và GIORA có hợp lệ hay không
                if (lcc != null && TimeSpan.TryParse(item.GIORA, out TimeSpan gioraBcct))
                {
                    // Đảm bảo rằng lcc.Giora có giá trị
                    if (lcc.Giora.HasValue)
                    {
                        TimeSpan giora = lcc.Giora.Value.TimeOfDay;

                        // Kiểm tra điều kiện giờ ra trễ nhưng trong khoảng cho phép
                        bool isLateLeave = gioraBcct >= giora && gioraBcct <= giora.Add(TimeSpan.FromMinutes(60));
                        if (isLateLeave)
                        {
                            count++;
                        }
                    }
                }
                // Nếu không cần kiểm tra điều kiện giờ ra, chỉ cần tăng count lên 1 khi KYHIEU = "T"
                else if (item.KYHIEU == "T")
                {
                    count++;
                }
            }
            return count;
        }

        public int GetCOSom()
        {
            int count = 0;
            var nv = db.BANGCONG_NHANVIEN_CHITIET.Where(x => x.NGAY == DateTime.Now);
            foreach (var item in nv)
            {
                var lc = db.BANGCONG_NHANVIEN_CHITIET.FirstOrDefault(x => x.NGAY == item.NGAY && x.MANV == item.MANV);
                var lcc = db.LOAICAs.FirstOrDefault(x => x.TenLC == lc.KYHIEU);
                if (TimeSpan.TryParse(item.GIORA, out TimeSpan gioraBcct))
                {

                    TimeSpan giora = lcc.Giora.Value.TimeOfDay;
                    bool condition1 = gioraBcct <= giora.Add(TimeSpan.FromMinutes(60)) && gioraBcct >= giora;
                    if (condition1 == false)
                    {
                        count++;
                    }
                }

            }
            return count;
        }

        public int GetCOQuen()
        {
            DateTime ngay = DateTime.Today.Date; // Lấy ngày hiện tại, không tính thời gian

            // Lọc và đếm số lượng bản ghi có giờ vào là null hoặc rỗng và ngày bằng ngày hiện tại
            return db.BANGCONG_NHANVIEN_CHITIET
                     .Where(x => string.IsNullOrEmpty(x.GIORA) && x.NGAY.HasValue && x.NGAY.Value.Year == ngay.Year && x.NGAY.Value.Month == ngay.Month && x.NGAY.Value.Day == ngay.Day)
                     .Count();
        }

		public int getPhep()
		{
			int count = 0;
			return db.BANGCONG_NHANVIEN_CHITIET.Where(x => x.NGAY == DateTime.Now && x.KYHIEU == "P").ToList().Count();
		}

        public int getKOPhep()
        {
            int count = 0;
            return db.BANGCONG_NHANVIEN_CHITIET.Where(x => x.NGAY == DateTime.Now && x.KYHIEU == "V" || x.KYHIEU == "VR").ToList().Count();
        }

        public int getCT()
        {
            int count = 0;
            return db.BANGCONG_NHANVIEN_CHITIET.Where(x => x.NGAY == DateTime.Now && x.KYHIEU == "CT").ToList().Count();
        }
        public List<BANGCONG_NHANVIEN_CHITIET> getDetails(int makycong, int manv)
		{
			return db.BANGCONG_NHANVIEN_CHITIET.Where(x => x.MAKYCONG == makycong && x.MANV == manv ).ToList();
		}
		public BANGCONG_NHANVIEN_CHITIET Add(BANGCONG_NHANVIEN_CHITIET a)
		{
			try
			{
				db.BANGCONG_NHANVIEN_CHITIET.Add(a);
				db.SaveChanges();
				return a;
			}
			catch(Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}

		public BANGCONG_NHANVIEN_CHITIET Update(BANGCONG_NHANVIEN_CHITIET a)
		{
			try
			{
				var bcnv = db.BANGCONG_NHANVIEN_CHITIET.FirstOrDefault(x => x.MAKYCONG == a.MAKYCONG && x.MANV == a.MANV && x.NGAY == a.NGAY);
				bcnv.KYHIEU = a.KYHIEU;
				bcnv.GIOVAO = a.GIOVAO;
				bcnv.GIORA = a.GIORA;
				bcnv.NGAYPHEP = a.NGAYPHEP;
				bcnv.GHICHU = a.GHICHU;
				bcnv.CONGCHUNHAT = a.CONGCHUNHAT;
				bcnv.CONNGAYLE = a.CONNGAYLE;
				bcnv.NGAYCONG = a.NGAYCONG;
				bcnv.NGAYKHONGPHEP = a.NGAYKHONGPHEP;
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

		public double tongNgayPhep(int makycong, int manv)
		{
			return db.BANGCONG_NHANVIEN_CHITIET
			 .Where(x => x.MAKYCONG == makycong && x.MANV == manv && x.NGAYCONG.HasValue)
			 .Sum(p => (double?)p.NGAYPHEP) ?? 0.0;
		}
		public double tongNgayKhongPhep(int makycong, int manv)
		{
			return db.BANGCONG_NHANVIEN_CHITIET
			 .Where(x => x.MAKYCONG == makycong && x.MANV == manv && x.NGAYKHONGPHEP.HasValue)
			 .Sum(p => (double?)p.NGAYKHONGPHEP) ?? 0.0;
		}

		public double tongCongLe(int makycong, int manv)
		{
			return db.BANGCONG_NHANVIEN_CHITIET
			 .Where(x => x.MAKYCONG == makycong && x.MANV == manv && x.CONNGAYLE.HasValue)
			 .Sum(p => (double?)p.CONNGAYLE) ?? 0.0;
		}

		public double tongCongCN(int makycong, int manv)
		{
			return db.BANGCONG_NHANVIEN_CHITIET
			 .Where(x => x.MAKYCONG == makycong && x.MANV == manv && x.CONGCHUNHAT.HasValue)
			 .Sum(p => (double?)p.CONGCHUNHAT) ?? 0.0;
		}

		public double tongNgayCong(int makycong, int manv)
		{
			return db.BANGCONG_NHANVIEN_CHITIET
				.Where(x => x.MAKYCONG == makycong && x.MANV == manv && x.NGAYCONG.HasValue)
				.Sum(p => (double?)p.NGAYCONG) ?? 0.0;
		}
		//public double tongNgayKhongPhep(int makycong, int manv)
		//{
		//	return db.BANGCONG_NHANVIEN_CHITIET.Where(x => x.MAKYCONG == makycong && x.MANV == manv).ToList().Sum(p => p.NGAYKHONGPHEP.Value);
		//}
		//public double tongCongLe(int makycong, int manv)
		//{
		//	return db.BANGCONG_NHANVIEN_CHITIET.Where(x => x.MAKYCONG == makycong && x.MANV == manv).ToList().Sum(p => p.CONNGAYLE.Value);
		//}
		//public double tongCongCN(int makycong, int manv)
		//{
		//	return db.BANGCONG_NHANVIEN_CHITIET.Where(x => x.MAKYCONG == makycong && x.MANV == manv).ToList().Sum(p => p.CONGCHUNHAT.Value);
		//}
	}
}
