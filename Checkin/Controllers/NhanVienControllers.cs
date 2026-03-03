using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class NhanVienControllers
	{
		QLChamCongEntities db =new QLChamCongEntities();
		public NHANVIEN getItem(int id)
		{
			return db.NHANVIENs.Find(id);
		}
	}
}
