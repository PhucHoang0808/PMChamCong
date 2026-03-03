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
	public partial class frmPhuCap : DevExpress.XtraEditors.XtraForm
	{
		public frmPhuCap()
		{
			InitializeComponent();
		}

		NhanVienController _nv;
		ChiTietPhuCapControllers _phucap;
		PhuCapController _pc;
		bool _them;
		int _id;
		private void frmPhuCap_Load(object sender, EventArgs e)
		{
			_pc = new PhuCapController();
			_phucap = new ChiTietPhuCapControllers();
			_nv = new NhanVienController();
			loadcombo();
			loadNhanVien();
			showtitle(true);
			loadData();
			cobPhuCap.SelectedIndexChanged += cobPhuCap_SelectedIndexChanged;
		}
		void loadNhanVien()
		{
			searchNhanVien.Properties.DataSource = _nv.getdsNV();
			searchNhanVien.Properties.ValueMember = "Manv";
			searchNhanVien.Properties.DisplayMember = "Tennv";
		}
		void loadcombo()
		{
			cobPhuCap.DataSource = _pc.getds();
			cobPhuCap.ValueMember = "Maphucap";
			cobPhuCap.DisplayMember = "Tenphucap";
		}

		private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			showtitle(false);
			_them = true;
			txtGhichu.Clear();
			spinSotien.Clear();
			
		}

		private void btn_Xoa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			if (MessageBox.Show("Bạn có chắc muốn xóa?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
			{
				_phucap.Delete(_id);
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
				CHITIETPHUCAP pc = new CHITIETPHUCAP();
				pc.Manv = int.Parse(searchNhanVien.EditValue.ToString());
				pc.Maphucap = int.Parse(cobPhuCap.SelectedValue.ToString());
				pc.Ngay = DateTime.Now;
				pc.Noidung = txtGhichu.Text;
				pc.Create_date = DateTime.Now;
				pc.Create_by = 2;
				_phucap.Add(pc);

			}
			else
			{
				var pc = _phucap.getItem(_id);
				pc.Manv = int.Parse(searchNhanVien.EditValue.ToString());
				pc.Maphucap = int.Parse(cobPhuCap.SelectedValue.ToString());
				pc.Ngay = DateTime.Now;
				pc.Noidung = txtGhichu.Text;
				pc.Update_date = DateTime.Now;
				pc.Update_by = 2;
				_phucap.Update(pc);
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

		public void showtitle(bool kt)
		{
			btn_Luu.Enabled = !kt;
			btn_Huy.Enabled = !kt;
			btn_Them.Enabled = kt;
			btn_Xoa.Enabled = kt;
			btn_Sua.Enabled = kt;
			btn_Dong.Enabled = kt;
			txtGhichu.Enabled = !kt;
			spinSotien.Enabled = !kt;
			searchNhanVien.Enabled = !kt;
			cobPhuCap.Enabled = !kt;
		}

		public void loadData()
		{
			gcDanhSach.DataSource = _phucap.getdsFull();
			gvDanhSach.OptionsBehavior.Editable = false;

		}

		private void gvDanhSach_Click(object sender, EventArgs e)
		{
			if (gvDanhSach.RowCount > 0) 
			{
				_id = int.Parse(gvDanhSach.GetFocusedRowCellValue("Maphucap").ToString());
				cobPhuCap.SelectedValue = gvDanhSach.GetFocusedRowCellValue("Maphucap").ToString();
				searchNhanVien.EditValue = gvDanhSach.GetFocusedRowCellValue("Manv").ToString();
				spinSotien.EditValue = gvDanhSach.GetFocusedRowCellValue("Sotien").ToString();
				txtGhichu.Text = gvDanhSach.GetFocusedRowCellValue("Noidung").ToString();
			}
		}

		private void cobPhuCap_SelectedValueChanged(object sender, EventArgs e)
		{

		}

		private void cobPhuCap_SelectedIndexChanged(object sender, EventArgs e)
		{
			var select = _phucap.getItemPC(int.Parse(cobPhuCap.SelectedIndex.ToString()) + 1);
				if (select != null)
				{
					spinSotien.EditValue = select.Sotien.ToString();
				}
			
		}

		private void gcDanhSach_Click(object sender, EventArgs e)
		{

		}
	}
}