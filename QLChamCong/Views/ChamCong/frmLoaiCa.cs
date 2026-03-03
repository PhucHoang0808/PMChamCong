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

namespace Views.ChamCong
{
	public partial class frmLoaiCa : DevExpress.XtraEditors.XtraForm
	{
		public frmLoaiCa()
		{
			InitializeComponent();
		}

		LoaiCaControllers _lc;
		bool _them;
		int _id;
		private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			showtitle(false);
			_them = true;
			txtTenLC.Clear();
			spinHeso.Clear();
			txtTenLC.Focus();
		}

		private void btn_Xoa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			if (MessageBox.Show("Bạn có chắc muốn xóa?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
			{
				_lc.Delete(_id);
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
				LOAICA lc = new LOAICA();
				lc.TenLC = txtTenLC.Text;
				lc.Giovao = Convert.ToDateTime(TimeVao.EditValue);
				lc.Giora = Convert.ToDateTime(TimeRa.EditValue);
				lc.Heso = double.Parse(spinHeso.EditValue.ToString());
				_lc.Add(lc);
			}
			else
			{
				var lc = _lc.getItem(_id);
				lc.TenLC = txtTenLC.Text;
				lc.Giovao = Convert.ToDateTime(TimeVao.EditValue);
				lc.Giora = Convert.ToDateTime(TimeRa.EditValue);
				lc.Heso = double.Parse(spinHeso.EditValue.ToString());
				_lc.Update(lc);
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

		private void frmLoaiCa_Load(object sender, EventArgs e)
		{
			_them = false;
			_lc = new LoaiCaControllers();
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
			txtTenLC.Enabled = !kt;
			spinHeso.Enabled = !kt;
			TimeRa.Enabled = !kt;
			TimeVao.Enabled = !kt;
		}

		public void loadData()
		{
			gcDanhSach.DataSource = _lc.getds();
			gvDanhSach.OptionsBehavior.Editable = false;
			
		}

		private void gcDanhSach_Click(object sender, EventArgs e)
		{
			_id = int.Parse(gvDanhSach.GetFocusedRowCellValue("IDLC").ToString());
			txtTenLC.Text = gvDanhSach.GetFocusedRowCellValue("TenLC").ToString();
			spinHeso.EditValue = gvDanhSach.GetFocusedRowCellValue("Heso").ToString();
			TimeVao.EditValue = gvDanhSach.GetFocusedRowCellValue("Giovao").ToString();
			TimeRa.EditValue = gvDanhSach.GetFocusedRowCellValue("Giora").ToString();
		}
	}
}