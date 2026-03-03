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
	public partial class frmChucVu : DevExpress.XtraEditors.XtraForm
	{
		ChucVuController a;
		bool _them;
		
		public frmChucVu()
		{
			InitializeComponent();
		}

		public void loadData()
		{
			gcDanhSach.DataSource = a.getds();
			gvDanhSach.OptionsBehavior.Editable = false;
		}

		public void showtitle(bool kt)
		{
			btn_Luu.Enabled = !kt;
			btn_Huy.Enabled = !kt;
			btn_Them.Enabled = kt;
			btn_Xoa.Enabled = kt;
			btn_Sua.Enabled = kt;
			btn_Dong.Enabled = kt;
			txt_Machucvu.Enabled = !kt;
			txt_TenCV.Enabled = !kt;
			txt_Captren.Enabled = !kt;
			txt_Ghichu.Enabled = !kt;
		}

		private void frmChucVu_Load(object sender, EventArgs e)
		{
			_them = false;
			a = new ChucVuController();
			showtitle(true);
			loadData();
		}

		public void saveData()
		{
			if (_them)
			{
				CHUCVU pb = new CHUCVU();
				pb.Machucvu = txt_Machucvu.Text;
				pb.Tenchucvu = txt_TenCV.Text;
				pb.Captren = txt_Captren.Text;
				pb.Ghichu = txt_Ghichu.Text;
				a.themCV(pb);

			}
			else
			{
				var pb = a.getChuCVU(txt_Machucvu.Text);
				pb.Tenchucvu = txt_TenCV.Text;
				pb.Captren = txt_Captren.Text;
				pb.Ghichu = txt_Ghichu.Text;
				a.suaCV(pb);
			}
		}

		private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			showtitle(false);
			_them = true;
			txt_Machucvu.Clear();
			txt_TenCV.Clear();
			txt_Captren.Clear();
			txt_Ghichu.Clear();
			txt_Machucvu.Focus();
		}

		private void btn_Xoa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			if (MessageBox.Show("Bạn có chắc muốn xóa?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
			{
				a.xoaCV(txt_Machucvu.Text);
				loadData();
			}
		}

		private void btn_Sua_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			_them = false;

			showtitle(false);
			txt_Machucvu.Enabled = false;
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

		private void gcDanhSach_Click(object sender, EventArgs e)
		{
			txt_Machucvu.Text = gvDanhSach.GetFocusedRowCellValue("Machucvu").ToString();
			txt_TenCV.Text = gvDanhSach.GetFocusedRowCellValue("Tenchucvu").ToString();
			txt_Captren.Text = gvDanhSach.GetFocusedRowCellValue("Captren").ToString();
			txt_Ghichu.Text = gvDanhSach.GetFocusedRowCellValue("Ghichu").ToString();
		}
	}
}