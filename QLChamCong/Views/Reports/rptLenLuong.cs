using Controllers.DTO;
using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;

namespace Views.Reports
{
	public partial class rptLenLuong : DevExpress.XtraReports.UI.XtraReport
	{
		public rptLenLuong()
		{
			InitializeComponent();
		}
		List<NV_LL_DTO> _lsDTO;
		public rptLenLuong(List<NV_LL_DTO> lsDTO)
		{
			InitializeComponent();
			this._lsDTO = lsDTO;
			this.DataSource = _lsDTO;
			lblNgay.Text = "TPHCM, ngày " + DateTime.Now.Day + " tháng " + DateTime.Now.Month + " năm " + DateTime.Now.Year;
		}

	}
}
