using Controllers;
using DevExpress.CodeParser;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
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
using Views.Reports;

namespace Views.TINHLUONG
{
	public partial class frmBangLuong : DevExpress.XtraEditors.XtraForm
	{
		public frmBangLuong()
		{
			InitializeComponent();
		}

		KyCongControllers _kc;
		BangLuongControllers _bl;
		List<BANGLUONG> _lst = new List<BANGLUONG>();
		int _namky;

		private void frmBangLuong_Load(object sender, EventArgs e)
		{
			_bl = new BangLuongControllers();
			_kc = new KyCongControllers();
			loadCombo();
			
		}

		public void loadData()
		{
			gcDanhSach.DataSource = _bl.getList(int.Parse(cobNam.SelectedValue.ToString()) * 100 + int.Parse(cobThang.SelectedValue.ToString()));
			gvDanhSach.OptionsBehavior.Editable = false;
			_lst = _bl.getList(int.Parse(cobNam.SelectedValue.ToString()) * 100 + int.Parse(cobThang.SelectedValue.ToString()));
			_namky = int.Parse(cobNam.SelectedValue.ToString()) * 100 + int.Parse(cobThang.SelectedValue.ToString());

		}
		public void loadCombo()
		{
			cobNam.DataSource = _kc.getds();
			cobNam.DisplayMember = "NAM";
			cobNam.ValueMember = "NAM";

			cobThang.DataSource = _kc.getds();
			cobThang.DisplayMember = "THANG";
			cobThang.ValueMember = "THANG";
		}
		private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			QLChamCongEntities db = new QLChamCongEntities();
			
			int makycong = int.Parse(cobNam.SelectedValue.ToString()) * 100 + int.Parse(cobThang.SelectedValue.ToString());
			var kcct = db.KYCONGCHITIETs.FirstOrDefault(x => x.MAKYCONG == makycong);
			if(kcct != null)
			{
				_bl.Delete(makycong);
				_bl.TinhLuongNV(makycong, int.Parse(cobThang.SelectedValue.ToString()), int.Parse(cobNam.SelectedValue.ToString()));
				loadData();
			}
			else
			{
				MessageBox.Show("Bạn chưa phát sinh kỳ công chi tiết!", "Notifications", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btn_In_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			int makycong = int.Parse(cobNam.SelectedValue.ToString()) * 100 + int.Parse(cobThang.SelectedValue.ToString());
			_lst = _bl.getList(makycong);
			_namky = int.Parse(cobNam.SelectedValue.ToString()) * 100 + int.Parse(cobThang.SelectedValue.ToString());
			rptBangLuong rpt = new rptBangLuong(_lst, _namky);
			rpt.ShowRibbonPreview(); 
		}

		private void btn_Dong_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			this.Close();
		}

		private void gcDanhSach_Click(object sender, EventArgs e)
		{

		}

        private void btnXemBang_Click(object sender, EventArgs e)
        {
			int makc = int.Parse(cobNam.SelectedValue.ToString()) * 100 + int.Parse(cobThang.SelectedValue.ToString());
			gcDanhSach.DataSource = _bl.getList(makc);
            gvDanhSach.OptionsBehavior.Editable = false;
        }
    }
}