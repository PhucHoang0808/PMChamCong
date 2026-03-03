using Controllers;
using DevExpress.XtraEditors;
using Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Views.TINHLUONG
{
	public partial class frmTangCa : DevExpress.XtraEditors.XtraForm
	{
		public frmTangCa()
		{
			InitializeComponent();
		}

		NhanVienController _nv;
		TangCaControllers _tc;
		LoaiCaControllers _lc;
		Sys_Config _config;
		bool _them;
		int _id;

		private void frmTangCa_Load(object sender, EventArgs e)
		{
			_tc = new TangCaControllers();
			_nv = new NhanVienController();
			_lc = new LoaiCaControllers();
			_config = new Sys_Config();
			loadcombo();
			loadNhanVien();
			showtitle(true);
			loadData();
		}

		void loadNhanVien()
		{
			searchNhanVien.Properties.DataSource = _nv.getdsNV();
			searchNhanVien.Properties.ValueMember = "Manv";
			searchNhanVien.Properties.DisplayMember = "Tennv";
		}
		void loadcombo()
		{
			cobLoaiCa.DataSource = _lc.getds();
			cobLoaiCa.ValueMember = "IDLC";
			cobLoaiCa.DisplayMember = "TenLC";
		}

		public void showtitle(bool kt)
		{
			btn_Luu.Enabled = !kt;
			btn_Huy.Enabled = !kt;
			btn_Them.Enabled = kt;
			btn_Xoa.Enabled = kt;
			btn_Sua.Enabled = kt;
			btn_Dong.Enabled = kt;
			txtGhichu.Enabled = !kt;
			spinSogio.Enabled = !kt;
			searchNhanVien.Enabled = !kt;
			cobLoaiCa.Enabled = !kt;
			dtpNgay.Enabled = !kt;
		}

		public void loadData()
		{
			gcDanhSach.DataSource = _tc.getdsFull();
			gvDanhSach.OptionsBehavior.Editable = false;

		}

		public void saveData()
		{
			if (_them)
			{
				TANGCA tc = new TANGCA();
				tc.Ngaydk = dtpNgay.Value;
				tc.Nam = tc.Ngaydk.Value.Year;
				tc.Thang = tc.Ngaydk.Value.Month;
				tc.Ngay = tc.Ngaydk.Value.Day;
				tc.Manv = int.Parse(searchNhanVien.EditValue.ToString());
				tc.Sogio = double.Parse(spinSogio.EditValue.ToString());
				tc.IDLTC = int.Parse(cobLoaiCa.SelectedValue.ToString());
				tc.Ghichu = txtGhichu.Text;
				var lc = _lc.getItem(int.Parse(cobLoaiCa.SelectedValue.ToString()));
				var cf = _config.getItem("Tăng ca giờ");
				tc.Sotien = tc.Sogio * lc.Heso * double.Parse(cf.Value);
				tc.Create_date = DateTime.Now;
				tc.Create_by = 2;
				_tc.Add(tc);

			}
			else
			{
				var tc = _tc.getItem(_id);
				tc.Ngaydk = dtpNgay.Value;
				tc.Manv = int.Parse(searchNhanVien.EditValue.ToString());
				tc.Sogio = int.Parse(spinSogio.EditValue.ToString());
				tc.IDLTC = int.Parse(cobLoaiCa.SelectedValue.ToString());
				tc.Ghichu = txtGhichu.Text;
				var lc = _lc.getItem(int.Parse(cobLoaiCa.SelectedValue.ToString()));
				var cf = _config.getItem("Tăng ca giờ");
				tc.Sotien = tc.Sogio * lc.Heso * double.Parse(cf.Value);
				tc.Create_date = DateTime.Now;
				tc.Create_by = 2;
				_tc.Update(tc);
			}
		}
		private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			showtitle(false);
			_them = true;
			txtGhichu.Clear();
			spinSogio.Clear();
			dtpNgay.Value = DateTime.Now;
		}

		private void btn_Xoa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			if (MessageBox.Show("Bạn có chắc muốn xóa?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
			{
				_tc.Delete(_id);
				loadData();
			}
		}

		private void btn_Sua_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			_them = false;

			showtitle(false);
		}

		private void btn_Luu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			saveData();
			loadData();
			_them = false;
			showtitle(true);
		}

		private void btn_Huy_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			_them = false;
			showtitle(true);
		}

		private void btn_Dong_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			this.Close();
		}

		private void gvDanhSach_Click(object sender, EventArgs e)
		{
			if (gvDanhSach.RowCount > 0)
			{
				_id = int.Parse(gvDanhSach.GetFocusedRowCellValue("IDTangCa").ToString());
				cobLoaiCa.SelectedValue = gvDanhSach.GetFocusedRowCellValue("IDLTC").ToString();
				searchNhanVien.EditValue = gvDanhSach.GetFocusedRowCellValue("Manv").ToString();
				spinSogio.EditValue = gvDanhSach.GetFocusedRowCellValue("Sogio").ToString();
				txtGhichu.Text = gvDanhSach.GetFocusedRowCellValue("Ghichu").ToString();
			}
		}
	}
}