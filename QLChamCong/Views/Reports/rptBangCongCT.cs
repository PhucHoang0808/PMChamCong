using DevExpress.XtraReports.UI;
using Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;

namespace Views.Reports
{
	public partial class rptBangCongCT : DevExpress.XtraReports.UI.XtraReport
	{
		public rptBangCongCT()
		{
			InitializeComponent();
		}
		public List<BANGCONG_NHANVIEN_CHITIET> _bcct;
		public rptBangCongCT(List<BANGCONG_NHANVIEN_CHITIET> bcct)
		{
			InitializeComponent();
			this._bcct = bcct;
			this.DataSource = this._bcct;
			BidingData();
		}

		void BidingData()
		{
			//lblManv.DataBindings.Add("Text", DataSource, "MANV");
			//lblTennv.DataBindings.Add("Text", DataSource, "HOTEN");
			lblNgay.DataBindings.Add("Text", DataSource, "NGAY");
			lblThu.DataBindings.Add("Text", DataSource, "THU");
			lblGiovao.DataBindings.Add("Text", DataSource, "GIOVAO");
			lblGiora.DataBindings.Add("Text", DataSource, "GIORA");
			lblPhep.DataBindings.Add("Text", DataSource, "NGAYPHEP");
			lblKhongPhep.DataBindings.Add("Text", DataSource, "NGAYKHONGPHEP");
			lblLe.DataBindings.Add("Text", DataSource, "CONGNGAYLE");
			lblCN.DataBindings.Add("Text", DataSource, "CONGCHUNHAT");
			lblCong.DataBindings.Add("Text", DataSource, "NGAYCONG");
			lblKyhieu.DataBindings.Add("Text", DataSource, "KYHIEU");
			lblGhichu.DataBindings.Add("Text", DataSource, "GHICHU");
		}
	}
}
