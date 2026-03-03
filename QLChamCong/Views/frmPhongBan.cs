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
	public partial class frmPhongBan : DevExpress.XtraEditors.XtraForm
	{
		PhongBan a;
		bool _them;
		public frmPhongBan()
		{
			InitializeComponent();
		}

		public void loadData()
		{
			gcDanhSach.DataSource = a.getDSPB();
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
			txt_mapb.Enabled = !kt;
			txt_Tenpb.Enabled = !kt;
			
			txt_SDT.Enabled = !kt;
		}
		private void btn_Dong_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			this.Close();
		}

		private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			showtitle(false);
			_them = true;
			txt_mapb.Clear();
			txt_Tenpb.Clear();
			txt_SDT.Clear();
			txt_mapb.Focus();
		}

		private void btn_Xoa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			if(MessageBox.Show("Bạn có chắc muốn xóa?", "Thông báo", MessageBoxButtons.YesNo,MessageBoxIcon.Warning)==DialogResult.Yes)
			{
				a.xoaPB(txt_mapb.Text);
				loadData();
			}
			
		}

		private void btn_Sua_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			_them = false;
			
			showtitle(false );
			txt_mapb.Enabled = false;
		}

		private void btn_Luu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			saveData();
			loadData();
			_them = false;
			showtitle(true );
		}

		private void btn_Huy_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			_them = false;
			showtitle(true);
		}

		private void frmPhongBan_Load(object sender, EventArgs e)
		{
			_them = false;
			a = new PhongBan();
			showtitle(true);
			loadData();
			
		}

		public void saveData()
		{
			if(_them)
			{
				PHONGBAN pb = new PHONGBAN();
				pb.Mapb = txt_mapb.Text;
				pb.Tenpb = txt_Tenpb.Text;
				pb.SDT = txt_SDT.Text;
				a.themPB(pb);

			}
			else
			{
				var pb = a.getPhongBan(txt_mapb.Text);
				pb.Tenpb = txt_Tenpb.Text;
				pb.SDT = txt_SDT.Text;
				a.SuaPB(pb);
			}
		}

		private void gvDanhSach_Click(object sender, EventArgs e)
		{
			txt_mapb.Text = gvDanhSach.GetFocusedRowCellValue("Mapb").ToString(); 
			txt_Tenpb.Text = gvDanhSach.GetFocusedRowCellValue("Tenpb").ToString();
			txt_SDT.Text = gvDanhSach.GetFocusedRowCellValue("SDT").ToString();
		}
	}
}