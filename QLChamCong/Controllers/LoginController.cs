using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;

namespace Controllers
{
	public class LoginController
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public bool validateLogin(string username, int password)
		{
				foreach(NHANVIEN a in db.NHANVIENs.ToList())
				{
					if(a.Email == "nguyenphuchoang090@gmail.com")
					{
						username = a.Email;
						if(password == a.Manv)
						{
							return true;
						}
					}
				}
				
			return false;
		}
	}
}
