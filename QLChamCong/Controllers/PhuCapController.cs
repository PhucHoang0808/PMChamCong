using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class PhuCapController
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public List<PHUCAP> getds()
		{
			return db.PHUCAPs.ToList();
		}
	}
}
