using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers.DTO
{
	public class KhenThuongDTO
	{
		public int Makhenthuong { get; set; }
		public string Noidung { get; set; }
		public string Ngaykhenthuong { get; set; }
		public string Hinhthuc { get; set; }
		public Nullable<double> Sotien { get; set; }
		public string Ghichu { get; set; }
		public string Nguoiky { get; set; }
		public string Chucvu { get; set; }
		public Nullable<System.DateTime> Ngayky { get; set; }
		public Nullable<int> Manv { get; set; }
		public string Tennv { get; set; }
	}
}
