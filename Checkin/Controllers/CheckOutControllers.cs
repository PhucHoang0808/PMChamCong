using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class CheckOutControllers
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public CHECKOUT Add(CHECKOUT a)
		{
			try
			{
				db.CHECKOUTs.Add(a);
				db.SaveChanges();
				return a;

			}
			catch (Exception e)
			{
				throw new Exception("Errors: " + e.Message);
			}
		}
	}
}
