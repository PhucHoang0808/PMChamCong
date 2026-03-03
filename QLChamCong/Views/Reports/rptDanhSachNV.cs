using Controllers.DTO;
using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;

namespace Views.Reports
{
	public partial class rptDanhSachNV : DevExpress.XtraReports.UI.XtraReport
	{
		public rptDanhSachNV()
		{
			InitializeComponent();
		}
		List<NhanVienDTO> _lstNV;
		public rptDanhSachNV(List<NhanVienDTO> lstNV)
		{
			InitializeComponent();
			this._lstNV = lstNV;
			this.DataSource = _lstNV;
			loaddata();
		}

		void loaddata()
		{
			lblID.DataBindings.Add("Text", _lstNV, "Manv");
			lblTennv.DataBindings.Add("Text", _lstNV, "Tennv");
			lblGioiTinh.DataBindings.Add("Text", _lstNV, "Gioitinh");
			lblNgaysinh.DataBindings.Add("Text", _lstNV, "Ngaysinh");
			lblCCCD.DataBindings.Add("Text", _lstNV, "CCCD");
			lblEmail.DataBindings.Add("Text", _lstNV, "Email");
			lblSDT.DataBindings.Add("Text", _lstNV, "SDT");
			lblDiaChi.DataBindings.Add("Text", _lstNV, "Diachi");
			lblTrinhDo.DataBindings.Add("Text", _lstNV, "Tentrinhdo");
			lblChucVu.DataBindings.Add("Text", _lstNV, "Tenchucvu");
			lblPhongBan.DataBindings.Add("Text", _lstNV, "Tenpb");
		}
	}
}
