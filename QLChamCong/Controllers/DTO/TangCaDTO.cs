using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers.DTO
{
	public class TangCaDTO
	{
		public int IDTangCa { get; set; }
		public Nullable<int> Nam { get; set; }
		public Nullable<int> Thang { get; set; }
		public Nullable<int> Ngay { get; set; }
		public Nullable<System.DateTime> Ngaydk { get; set; }
		public Nullable<double> Sogio { get; set; }
		public Nullable<double> Sotien { get; set; }
		public Nullable<int> Manv { get; set; }
		public string Tennv {  get; set; }
		public Nullable<int> IDLTC { get; set; }
		public string TenLC { get; set; }
		public string Ghichu { get; set; }
		public Nullable<int> Create_by { get; set; }
		public Nullable<System.DateTime> Create_date { get; set; }
		public Nullable<int> Delete_by { get; set; }
		public Nullable<System.DateTime> Delete_date { get; set; }
		public Nullable<int> Update_by { get; set; }
		public Nullable<System.DateTime> Update_date { get; set; }
	}
}
