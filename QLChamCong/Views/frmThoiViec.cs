using Controllers.DTO;
using Controllers;
using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Models;
using Views.Reports;
using DevExpress.XtraReports.UI;

namespace Views
{
	public partial class frmThoiViec : DevExpress.XtraEditors.XtraForm
	{
		public frmThoiViec()
		{
			InitializeComponent();
		}
		NhanVien_NghiViec_Controllers _nvtv;
		NhanVienController _nv;
		List<NVTV_DTO> lstDTO;
		bool _them;
		string _So;

		private void frmThoiViec_Load(object sender, EventArgs e)
		{
			_nvtv = new NhanVien_NghiViec_Controllers();
			_nv = new NhanVienController();
			_them = false;
			dtpNgaynghi.Enabled = false;
			splitContainer1.Panel1Collapsed = true;
			showtitle(true);
			loadNhanVien();
			loadData();
			
		}

		public void loadData()
		{
			gcDanhSach.DataSource = _nvtv.getdsFull();
			gvDanhSach.OptionsBehavior.Editable = false;
			dtpNgaynop.Value = DateTime.Now;
			dtpNgaynghi.Value = dtpNgaynop.Value.AddDays(30);

		}
		public void showtitle(bool kt)
		{
			btn_Luu.Enabled = !kt;
			btn_Huy.Enabled = !kt;
			btn_in.Enabled = !kt;
			btn_Them.Enabled = kt;
			btn_Xoa.Enabled = kt;
			btn_Sua.Enabled = kt;
			btn_in.Enabled = kt;
			btn_Dong.Enabled = kt;
			dtpNgaynghi.Enabled = !kt;
			dtpNgaynop.Enabled = !kt;
			txtGhichu.Enabled = !kt;
			txtLydo.Enabled = !kt;
			txtSoQD.Enabled = !kt;
			searchNhanVien.Enabled = !kt;
			gcDanhSach.Enabled = kt;
		}

		public void reset()
		{
			dtpNgaynop.Value = DateTime.Now;
			dtpNgaynghi.Value = dtpNgaynop.Value.AddDays(30);
			txtSoQD.Clear();
			txtLydo.Clear();
			txtGhichu.Clear();

		}
		void loadNhanVien()
		{
			searchNhanVien.Properties.DataSource = _nv.getdsNV();
			searchNhanVien.Properties.ValueMember = "Manv";
			searchNhanVien.Properties.DisplayMember = "Tennv";
		}
		private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			splitContainer1.Panel1Collapsed = false;
			showtitle(false);
			_them = true;
			clear();
		}

		private void btn_Xoa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			if (MessageBox.Show("Bạn có chắc muốn xóa?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
			{
				_nvtv.Delete(_So, 2);
				loadData();
			}
		}

		private void btn_Sua_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			_them = false;

			showtitle(false);
			splitContainer1.Panel1Collapsed = false;
		}
		void clear()
		{
			dtpNgaynop.Value = DateTime.Now;
			txtLydo.Clear();
			txtGhichu.Clear();
			searchNhanVien.EditValue = null;
		}
		private void btn_Luu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			saveData();
			loadData();
			clear();
			_them = false;
			showtitle(true);
			splitContainer1.Panel1Collapsed = true;
		}

		public void saveData()
		{
			NHANVIEN_THOIVIEC tv;
			if (_them)
			{
				var maxSoQD = _nvtv.MaxSoQD();
				int so = int.Parse(maxSoQD.Substring(0, 5)) + 1;

				tv = new NHANVIEN_THOIVIEC();
				tv.SoQD = so.ToString("00000") + @"/" + DateTime.Now.Year.ToString() + @"/QĐTV";
				tv.Manv = int.Parse(searchNhanVien.EditValue.ToString());
				tv.Ngaynopdon = dtpNgaynop.Value;
				tv.Ngaynghi = dtpNgaynghi.Value;
				tv.Lydo = txtLydo.Text;
				tv.Ghichu = txtGhichu.Text;
				tv.CreateDate = DateTime.Now;
				tv.CreateBy = 2;
				_nvtv.Add(tv);
			}
			else
			{
				tv = _nvtv.getItem(_So);
				tv.Manv = int.Parse(searchNhanVien.EditValue.ToString());
				tv.Ngaynopdon = dtpNgaynop.Value;
				tv.Ngaynghi = dtpNgaynghi.Value;
				tv.Lydo = txtLydo.Text;
				tv.Ghichu = txtGhichu.Text;
				tv.UpdateDate = DateTime.Now;
				tv.UpdateBy = 2;
				_nvtv.Update(tv);
			}
			var nv = _nv.getNHANVIEN(tv.Manv);
			nv.Danghiviec = true;
			_nv.UPDATE(nv);
		}

		private void btn_Huy_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			_them = false;
			showtitle(true);
			splitContainer1.Panel1Collapsed = true;
		}

		private void btn_in_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			var nv = _nvtv.getItem(_So);
			int ma = nv.Manv;
			lstDTO = _nvtv.getIemFull(ma);
			rptThoiViec rpt = new rptThoiViec(lstDTO);
			rpt.ShowRibbonPreview();
		}

		private void btn_Dong_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			this.Close();
		}

		private void gvDanhSach_Click(object sender, EventArgs e)
		{
			if (gvDanhSach.RowCount > 0)
			{
				_So = gvDanhSach.GetFocusedRowCellValue("SoQD").ToString();
				var tv = _nvtv.getItem(_So);
				dtpNgaynop.Value = tv.Ngaynopdon.Value;
				dtpNgaynghi.Value = tv.Ngaynghi.Value;
				txtLydo.Text = tv.Lydo;
				txtGhichu.Text = tv.Ghichu;
				searchNhanVien.EditValue = tv.Manv;

			
			}
		}

		private void gvDanhSach_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
		{
			if (e.Column.Name == "Delete_by" && e.CellValue != null)
			{
				Image img = Properties.Resources.iconcancle;
				e.Graphics.DrawImage(img, e.Bounds.X, e.Bounds.Y);
				e.Handled = true;
			}
		}

		private void dtpNgaynop_ValueChanged(object sender, EventArgs e)
		{
			dtpNgaynghi.Value = dtpNgaynop.Value.AddDays(30);
		}
	}
}