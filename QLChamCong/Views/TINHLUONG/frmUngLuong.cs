using Controllers;
using DevExpress.PivotGrid.PivotTable;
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
	public partial class frmUngLuong : DevExpress.XtraEditors.XtraForm
	{
		public frmUngLuong()
		{
			InitializeComponent();
		}

		UngLuongControllers _ul;
		NhanVienController _nv;
		bool _them;
		int _id;
		private void frmUngLuong_Load(object sender, EventArgs e)
		{
			_ul = new UngLuongControllers();
			_nv = new NhanVienController();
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
		

		public void showtitle(bool kt)
		{
			btn_Luu.Enabled = !kt;
			btn_Huy.Enabled = !kt;
			btn_Them.Enabled = kt;
			btn_Xoa.Enabled = kt;
			btn_Sua.Enabled = kt;
			btn_Dong.Enabled = kt;
			txtLydo.Enabled = !kt;
			txtSotien.Enabled = !kt;
			searchNhanVien.Enabled = !kt;
			
			dtpNgay.Enabled = !kt;
		}

		public void loadData()
		{
			gcDanhSach.DataSource = _ul.getdsFull();
			gvDanhSach.OptionsBehavior.Editable = false;

		}

		public void saveData()
		{
			if (_them)
			{
				UNGLUONG tc = new UNGLUONG();
				tc.Ngayung = dtpNgay.Value;
				tc.Nam = tc.Ngayung.Value.Year;
				tc.Thang = tc.Ngayung.Value.Month;
				tc.Ngay = tc.Ngayung.Value.Day;
				tc.Manv = int.Parse(searchNhanVien.EditValue.ToString());
				tc.Sotien = double.Parse(txtSotien.Text);
				tc.Lydo = txtLydo.Text;
				tc.Create_date = DateTime.Now;
				tc.Create_by = 2;
				_ul.Add(tc);

			}
			else
			{
				var tc = _ul.getItem(_id);
				tc.Ngayung = dtpNgay.Value;
				tc.Nam = tc.Ngayung.Value.Year;
				tc.Thang = tc.Ngayung.Value.Month;
				tc.Ngay = tc.Ngayung.Value.Day;
				tc.Manv = int.Parse(searchNhanVien.EditValue.ToString());
				tc.Sotien = double.Parse(txtSotien.Text);
				tc.Lydo = txtLydo.Text;
				tc.Create_date = DateTime.Now;
				tc.Create_by = 2;
				_ul.Update(tc);
			}
		}

		private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			showtitle(false);
			_them = true;
			txtLydo.Clear();
			txtSotien.Clear();
			dtpNgay.Value = DateTime.Now;
		}

		private void btn_Xoa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			if (MessageBox.Show("Bạn có chắc muốn xóa?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
			{
				_ul.Delete(_id);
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
				_id = int.Parse(gvDanhSach.GetFocusedRowCellValue("ID").ToString());
				txtSotien.Text = gvDanhSach.GetFocusedRowCellValue("Sotien").ToString();
				searchNhanVien.EditValue = gvDanhSach.GetFocusedRowCellValue("Manv").ToString();
				dtpNgay.Value = DateTime.Parse(gvDanhSach.GetFocusedRowCellValue("Ngayung").ToString());
				txtLydo.Text = gvDanhSach.GetFocusedRowCellValue("Lydo").ToString();
			}
		}

		private void gvDanhSach_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
		{
			//int rowIndex = gvDanhSach.FocusedRowHandle;
			//var column = gvDanhSach.FocusedColumn;

			//if (rowIndex >= 0 && column != null)
			//{
			//	var cellValue = gvDanhSach.GetRowCellValue(rowIndex, column);
			//	string cellValueString = cellValue != null ? cellValue.ToString() : "NULL";
			//	MessageBox.Show("Giá trị của ô được chọn: " + cellValueString);
			//}
		}

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
			using(frmLocUngLuong frm = new frmLocUngLuong())
			{
				if(frm.ShowDialog() == DialogResult.OK)
				{
					int thang = frm.thang;
					int nam = frm.nam;

					gcDanhSach.DataSource = _ul.getdsFullYear(thang, nam);
                    gvDanhSach.OptionsBehavior.Editable = false;
                }
			}
        }
    }
}