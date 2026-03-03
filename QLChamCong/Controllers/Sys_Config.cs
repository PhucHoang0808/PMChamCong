using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controllers
{
	public class Sys_Config
	{
		QLChamCongEntities db = new QLChamCongEntities();
		public CONFIG getItem(string name)
		{
			return db.CONFIGs.FirstOrDefault(x => x.Name == name);
		}

	}
}
