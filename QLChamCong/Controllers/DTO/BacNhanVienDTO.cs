using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers.DTO
{
	public class BacNhanVienDTO
	{
		public Nullable<System.DateTime> Ngayky { get; set; }
		public string Chucvu { get; set; }
		public string Nguoiky { get; set; }
		public int Mabac { get; set; }
		public string Tenbac {  get; set; }
		public string Heso {  get; set; }	
		public int Manv { get; set; }
		public string Tennv {  get; set; }
		public string Mangach { get; set; }
		public string Tenngach {  get; set; }
	}
}
