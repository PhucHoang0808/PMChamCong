using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers.DTO
{
	public class NV_LL_DTO
	{
		public string SoQD { get; set; }
		public Nullable<int> SoHD { get; set; }
		public Nullable<double> Hesohientai { get; set; }
		public string Mangachcu {  get; set; }
		public string Tenngachcu {  get; set; }
		public string Baccu {  get; set; }
		public Nullable<double> Hesomoi { get; set; }
		public string Mangachmoi { get; set; }
		public string Tenngachmoi { get; set; }
		public string Bacmoi { get; set; }
		public string Ngaylenluong { get; set; }
		public Nullable<System.DateTime> Ngayky { get; set; }
		public Nullable<int> Create_by { get; set; }
		public Nullable<System.DateTime> Create_date { get; set; }
		public Nullable<int> Delete_by { get; set; }
		public Nullable<System.DateTime> Delete_date { get; set; }
		public Nullable<int> Update_by { get; set; }
		public Nullable<System.DateTime> Update_date { get; set; }
		public Nullable<int> Manv { get; set; }
		public string Tennv {  get; set; }
		public string Ghichu { get; set; }
	}
}
