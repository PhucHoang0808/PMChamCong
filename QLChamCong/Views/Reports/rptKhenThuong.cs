using Controllers.DTO;
using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;

namespace Views.Reports
{
	public partial class rptKhenThuong : DevExpress.XtraReports.UI.XtraReport
	{
		public rptKhenThuong()
		{
			InitializeComponent();
		}
		List<KhenThuongDTO> _lstDTO;
		public rptKhenThuong(List<KhenThuongDTO> lstDTO)
		{
			InitializeComponent();
			this._lstDTO = lstDTO;
			this.DataSource = _lstDTO;
			loadData();
		}

		void loadData()
		{
			txtMakhenthuong.DataBindings.Add("Text", _lstDTO, "Makhenthuong");
			lblNgay.DataBindings.Add("Text", _lstDTO, "Ngaykhenthuong");
		}
	}
}
