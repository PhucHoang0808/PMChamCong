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
	public partial class frmTrinhDo : DevExpress.XtraEditors.XtraForm
	{
		TrinhDoController a;
		bool _them;
		int _id;
		public frmTrinhDo()
		{
			InitializeComponent();
		}

		private void frmTrinhDo_Load(object sender, EventArgs e)
		{
			_them = false;
			a = new TrinhDoController();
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
			txt_Hocham.Enabled = !kt;
		}

		public void loadData()
		{
			gcDanhSach.DataSource = a.getds();
			gvDanhSach.OptionsBehavior.Editable = false;
		}

		private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			showtitle(false);
			_them = true;
			txt_Hocham.Clear();
			txt_Hocham.Focus();
		}

		private void btn_Xoa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			if (MessageBox.Show("Bạn có chắc muốn xóa?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
			{
				a.xoaTD(_id);
				loadData();
			}
		}

		private void gcDanhSach_Click(object sender, EventArgs e)
		{
			_id = int.Parse(gvDanhSach.GetFocusedRowCellValue("ID").ToString());
			txt_Hocham.Text=gvDanhSach.GetFocusedRowCellValue("Hocham").ToString();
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
				TRINHDO pb = new TRINHDO();
				pb.Hocham = txt_Hocham.Text;
				a.themTD(pb);
			}
			else
			{
				var pb = a.getTrinhDo(_id);
				pb.Hocham = txt_Hocham.Text;
				a.SuaTD(pb);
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