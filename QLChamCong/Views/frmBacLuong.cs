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

namespace Views
{
	public partial class frmBacLuong : DevExpress.XtraEditors.XtraForm
	{
		public frmBacLuong()
		{
			InitializeComponent();
		}

		BacLuongControllers _bl;
		NgachLuongControllers _nl;
		bool _them;
		int _ma;
		private void gcDanhSach_Click(object sender, EventArgs e)
		{
			_ma = int.Parse(gvDanhSach.GetFocusedRowCellValue("Mabac").ToString());
			txtTenbac.Text = gvDanhSach.GetFocusedRowCellValue("Tenbac").ToString();
			cobNgach.SelectedValue = gvDanhSach.GetFocusedRowCellValue("Mangach").ToString();
			spinHeso.EditValue = gvDanhSach.GetFocusedRowCellValue("Heso").ToString();
		}

		private void frmBacLuong_Load(object sender, EventArgs e)
		{
			_nl = new NgachLuongControllers();
			_bl = new BacLuongControllers();
			_them = false;
			showtitle(true);
			loadcombo();
			loadData();
		}

		public void showtitle(bool kt)
		{
			btn_Luu.Enabled = !kt;
			btn_Huy.Enabled = !kt;
			btn_Them.Enabled = kt;
			btn_Xoa.Enabled = kt;
			btn_Sua.Enabled = kt;
			btn_Dong.Enabled = kt;
			txtTenbac.Enabled = !kt;
			cobNgach.Enabled = !kt;
			spinHeso.Enabled = !kt;
		}

		public void loadData()
		{
			gcDanhSach.DataSource = _bl.getdsFull();
			gvDanhSach.OptionsBehavior.Editable = false;
		}

		public void loadcombo()
		{
			cobNgach.DataSource = _nl.getds();
			cobNgach.DisplayMember = "Tenngach";
			cobNgach.ValueMember = "Mangach";
		}
		private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			showtitle(false);
			_them = true;
			txtTenbac.Clear();
			spinHeso.Value = 0;
			txtTenbac.Focus();
		}

		private void btn_Xoa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			if (MessageBox.Show("Bạn có chắc muốn xóa?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
			{
				_bl.Delete(_ma);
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

		public void saveData()
		{
			if (_them)
			{
				BACLUONG bl = new BACLUONG();
				bl.Tenbac = txtTenbac.Text;
				bl.Mangach = cobNgach.SelectedValue.ToString();
				bl.Heso = double.Parse(spinHeso.EditValue.ToString());
				_bl.Add(bl);
			}
			else
			{
				var bl = _bl.getItem(_ma);
				bl.Tenbac = txtTenbac.Text;
				bl.Mangach = cobNgach.SelectedValue.ToString();
				bl.Heso = double.Parse(spinHeso.EditValue.ToString());
				_bl.Update(bl);
			}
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
	}
}