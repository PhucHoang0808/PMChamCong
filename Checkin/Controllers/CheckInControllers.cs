using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class CheckInControllers
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public CHECKIN Add(CHECKIN a)
		{
			try
			{
				db.CHECKINs.Add(a);
				db.SaveChanges();
				return a;
				
			}
			catch(Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}
	}
}
