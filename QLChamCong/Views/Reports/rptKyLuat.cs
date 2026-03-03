using Controllers.DTO;
using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;

namespace Views.Reports
{
	public partial class rptKyLuat : DevExpress.XtraReports.UI.XtraReport
	{
		public rptKyLuat()
		{
			InitializeComponent();
		}

		List<KyLuatDTO> _lstDTO;
		public rptKyLuat(List<KyLuatDTO> lstDTO)
		{
			InitializeComponent();
			this._lstDTO = lstDTO;
			this.DataSource = _lstDTO;
			loadData();
		}

		void loadData()
		{
			lblMakyluat.DataBindings.Add("Text", _lstDTO, "Makyluat");
			lblNgay.DataBindings.Add("Text", _lstDTO, "Ngaykyluat");
		}
	}
}
