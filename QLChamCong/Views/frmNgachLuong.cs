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
	public partial class frmNgachLuong : DevExpress.XtraEditors.XtraForm
	{
		public frmNgachLuong()
		{
			InitializeComponent();
		}
		NgachLuongControllers _nl;
		bool _them;
		string _ma;

		private void frmNgachLuong_Load(object sender, EventArgs e)
		{
			_them = false;
			_nl = new NgachLuongControllers();
			showtitle(true);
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
			txtMangach.Enabled = !kt;
			txtTenngach.Enabled = !kt;
		}

		public void loadData()
		{
			gcDanhSach.DataSource = _nl.getds();
			gvDanhSach.OptionsBehavior.Editable = false;
		}

		private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			showtitle(false);
			_them = true;
			txtTenngach.Clear();
			txtMangach.Clear();
			txtMangach.Focus();
		}

		private void btn_Xoa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			if (MessageBox.Show("Bạn có chắc muốn xóa?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
			{
				_nl.Delete(_ma);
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

		public void saveData()
		{
			if (_them)
			{
				NGACHLUONG nl = new NGACHLUONG();
				nl.Mangach = txtMangach.Text;
				nl.Tenngach = txtTenngach.Text;
				_nl.Add(nl);
			}
			else
			{
				var nl = _nl.getItem(_ma);
				nl.Tenngach = txtTenngach.Text;
				_nl.Update(nl);
			}
		}

		private void gcDanhSach_Click(object sender, EventArgs e)
		{
			_ma = gvDanhSach.GetFocusedRowCellValue("Mangach").ToString();
			txtTenngach.Text = gvDanhSach.GetFocusedRowCellValue("Tenngach").ToString();
			txtMangach.Text = gvDanhSach.GetFocusedRowCellValue("Mangach").ToString();
		}
	}
}