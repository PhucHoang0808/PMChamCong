using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers.DTO
{
	public class BaoHiemDTO
	{
		public int Sobh { get; set; }
		public System.DateTime Ngaycap { get; set; }
		public string Noicap { get; set; }
		public string Noikhambenh { get; set; }
		public Nullable<int> Manv { get; set; }
		public string Tennv {  get; set; }
	}
}
