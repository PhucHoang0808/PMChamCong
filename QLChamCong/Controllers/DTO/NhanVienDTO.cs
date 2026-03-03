using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;

namespace Controllers.DTO
{
	public class NhanVienDTO
	{
		public int Manv { get; set; }
		public string Tennv { get; set; }
		public string Gioitinh { get; set; }
		public string Ngaysinh { get; set; }
		public string SDT { get; set; }
		public bool? Dathoiviec { get; set; }
		public string Email { get; set; }
		public string Diachi { get; set; }
		public string Machucvu { get; set; }
		public string Tenchucvu { get; set; }
		public string Mapb { get; set; }
		public string Tenpb {  get; set; }
		public Nullable<int> MaTD { get; set; }
		public string Tentrinhdo {  get; set; }
		public byte[] Hinhanh { get; set; }
		public string CCCD { get; set; }
	}
}
