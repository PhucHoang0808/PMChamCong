using DevExpress.XtraReports.UI;
using Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;

namespace Views.Reports
{
	public partial class rptBangLuong : DevExpress.XtraReports.UI.XtraReport
	{
		public rptBangLuong()
		{
			InitializeComponent();
		}

		List<BANGLUONG> _lst;
		int _namky;
		public rptBangLuong(List<BANGLUONG> lst, int namky)
		{
			InitializeComponent();
			this._namky = namky;
			this._lst = lst;
			this.DataSource = _lst;
			lblMakycong.Text = "Mã kỳ công: " + _namky;
			lblThangNam.Text = "Tháng " + _namky.ToString().Substring(4) + " năm " + _namky.ToString().Substring(0, 4);
			loadData();
		}

		void loadData()
		{
			lblManv.DataBindings.Add("Text", DataSource, "Manv");
			lbltennv.DataBindings.Add("Text", DataSource, "Tennv");
			lblTongcong.DataBindings.Add("Text", DataSource, "Ngaycongtrongthang");
			lblCong.DataBindings.Add("Text", DataSource, "Ngaythuong");
			lblPhep.DataBindings.Add("Text", DataSource, "Ngayphep");
			//lblKhongphep.DataBindings.Add("Text", DataSource, "Ngaykhongphep");
			lblle.DataBindings.Add("Text", DataSource, "Ngayle");
			lblCN.DataBindings.Add("Text", DataSource, "NgayCN");
			lbltangca.DataBindings.Add("Text", DataSource, "Tangca");
			lblPhucap.DataBindings.Add("Text", DataSource, "Phucap");
			lblUngluong.DataBindings.Add("Text", DataSource, "Ungluong");
			lblKhenthuong.DataBindings.Add("Text", DataSource, "Khenthuong");
			lblKyluat.DataBindings.Add("Text", DataSource, "Kyluat");
			lblThuclanh.DataBindings.Add("Text", DataSource, "Thuclanh");
		}

	}
}
