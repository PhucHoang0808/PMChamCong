using Controllers.DTO;
using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;

namespace Views.Reports
{
	public partial class rptHDLD : DevExpress.XtraReports.UI.XtraReport
	{
		public rptHDLD()
		{
			InitializeComponent();
		}
		List<HopDong_DTO> _lstHD;

		public rptHDLD(List<HopDong_DTO> lstHD)
		{
			InitializeComponent();
			this._lstHD = lstHD;
			this.DataSource = _lstHD;
			loadData();
		}

		void loadData()
		{
			txtSoHD.DataBindings.Add("Text", _lstHD, "Sohd");
		}

	}
}
