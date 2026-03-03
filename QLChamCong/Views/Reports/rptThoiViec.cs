using Controllers;
using Controllers.DTO;
using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;

namespace Views.Reports
{
	public partial class rptThoiViec : DevExpress.XtraReports.UI.XtraReport
	{
		public rptThoiViec()
		{
			InitializeComponent();
		}


		List<NVTV_DTO> _nv;
		public rptThoiViec(List<NVTV_DTO> nv)
		{
			InitializeComponent();
			this._nv = nv;
			this.DataSource = this._nv;
		}

	}
}
