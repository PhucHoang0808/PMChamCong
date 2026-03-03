using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers.DTO
{
	public class HopDong_DTO
	{
		public int Sohd { get; set; }
		public string Ngaybatdau { get; set; }
		public string Ngayky { get; set; }
		public Nullable<int> Thoihan { get; set; }
		public Nullable<double> Luongcoban { get; set; }
		public Nullable<int> Manv { get; set; }
		public string Tennv { get; set; }
		public string SDT { get; set; }
		public string Diachi {  get; set; }	
		public string Ngaysinh { get; set; }
		public string Email {  get; set; }
		public string CCCD { get; set; }
		public string Hocham {  get; set; }
		public string Tenpb {  get; set; }
		public string Tenchucvu {  get; set; }

		public string Mangach {  get; set; }
		public string Tenngach {  get; set; }	
		public string Tenbac {  get; set; }	
		public string Heso {  get; set; }	
		public Nullable<int> Create_by { get; set; }
		public Nullable<System.DateTime> Create_date { get; set; }
		public Nullable<int> Update_by { get; set; }
		public Nullable<System.DateTime> Update_date { get; set; }
		public Nullable<int> Delete_by { get; set; }
		public Nullable<System.DateTime> Delete_date { get; set; }
		public Nullable<double> Hesoluong { get; set; }
		public string Noidung { get; set; }
		public string Ngaykt { get; set; }
	}
}
