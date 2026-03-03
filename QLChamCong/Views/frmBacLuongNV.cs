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
using Controllers.DTO;
using Models;

namespace Views
{
	public partial class frmBacLuongNV : DevExpress.XtraEditors.XtraForm
	{
		public frmBacLuongNV()
		{
			InitializeComponent();
		}

		NhanVienController _nv;
		BacNhanVienControllers _bnv;
		bool _them;
		private void frmBacLuongNV_Load(object sender, EventArgs e)
		{
			_bnv = new BacNhanVienControllers();
			_nv = new NhanVienController();
			_them = false;
			showtitle(true);
			splitContainer1.Panel1Collapsed = true;
			loadNhanVien();
			loadData();
		}

		public void loadData()
		{
			gcDanhSach.DataSource = _bnv.getdsFull();
			gvDanhSach.OptionsBehavior.Editable = false;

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
			searchNhanVien.Enabled = !kt;
			gcDanhSach.Enabled = kt;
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
		}

		private void btn_Luu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			saveData();
			loadData();
			_them = false;
			showtitle(true);
			splitContainer1.Panel1Collapsed = true;
		}

		private void btn_Huy_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			_them = false;
			showtitle(true);
			splitContainer1.Panel1Collapsed = true;
		}

		private void btn_Dong_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			this.Close();
		}

		public void saveData()
		{
			if (_them)
			{
				THAYDOIBACLUONG bnv = new THAYDOIBACLUONG();
				
				bnv.Manv = int.Parse(searchNhanVien.EditValue.ToString());
				bnv.Mabac = 1;
				bnv.Mangach = "A1";
				bnv.Ngayky = DateTime.Now;
				QLChamCongEntities db = new QLChamCongEntities();
				var nv = db.THAYDOIBACLUONGs.FirstOrDefault(x => x.Manv == bnv.Manv);
                if (nv == null)
				{
                    _bnv.Add(bnv);
                }
				else
				{
					MessageBox.Show("Nhân viên đã có hệ số lương", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}
			}
		}
	}
}