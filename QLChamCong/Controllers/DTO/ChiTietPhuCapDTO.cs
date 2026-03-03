using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers.DTO
{
	public class ChiTietPhuCapDTO
	{
		public int Manv { get; set; }
		public string Tennv {  get; set; }
		public int Maphucap { get; set; }
		public string Tenphucap { get; set; }
		public double Sotien {  get; set; }
		public Nullable<System.DateTime> Ngay { get; set; }
		public string Noidung { get; set; }
		public Nullable<int> Create_by { get; set; }
		public Nullable<System.DateTime> Create_date { get; set; }
		public Nullable<int> Delete_by { get; set; }
		public Nullable<System.DateTime> Delete_date { get; set; }
		public Nullable<int> Update_by { get; set; }
		public Nullable<System.DateTime> Update_date { get; set; }
	}
}
