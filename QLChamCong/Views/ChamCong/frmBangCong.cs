using Controllers;
using Controllers.Func;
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
	public partial class frmBangCong : DevExpress.XtraEditors.XtraForm
	{
		public frmBangCong()
		{
			InitializeComponent();
		}

		private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
		{

		}
		public bool k;
		KyCongControllers _kc;
		bool _them;
		int _id;

		public void showtitle(bool kt)
		{
			btn_Luu.Enabled = !kt;
			btn_Huy.Enabled = !kt;
			btn_Them.Enabled = kt;
			btn_Xoa.Enabled = kt;
			btn_Sua.Enabled = kt;
			btn_Dong.Enabled = kt;
			cobNam.Enabled = !kt;
			cobThang.Enabled = !kt;
			CKKhoa.Enabled = !kt;
		}

		public void loadData()
		{
			gcDanhSach.DataSource = _kc.getds();
			gvDanhSach.OptionsBehavior.Editable = false;

		}
		private void frmBangCong_Load(object sender, EventArgs e)
		{
			_them = false;
			_kc = new KyCongControllers();
			showtitle(true);
			loadData();
			cobNam.Text = DateTime.Now.Year.ToString();
			cobThang.Text = DateTime.Now.Month.ToString();
			CKKhoa.Checked = false;
			ckStatus.Checked = k;
		}

		private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			showtitle(false);
			_them = true;
			cobNam.Text = DateTime.Now.Year.ToString();
			cobThang.Text = DateTime.Now.Month.ToString();
			CKKhoa.Checked = false;
			ckStatus.Checked = false;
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
			QLChamCongEntities db = new QLChamCongEntities();
			
			if (_them)
			{
				KYCONG kc = new KYCONG();
				kc.MAKYCONG = int.Parse(cobNam.Text) * 100 + int.Parse(cobThang.Text);
				int thang = int.Parse(cobThang.Text);
				int nam = int.Parse(cobNam.Text);
				var kycong = db.KYCONGs.FirstOrDefault(x => x.MAKYCONG == kc.MAKYCONG);
				if (kycong != null)
				{
					MessageBox.Show("Kỳ công đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					return;
				}
				else
				{
					kc.NAM = int.Parse(cobNam.Text);
					kc.THANG = int.Parse(cobThang.Text);
					kc.KHOA = CKKhoa.Checked;
					kc.TRANGTHAI = ckStatus.Checked;
					kc.NGAYCONGTRONGTHANG = ChamCongFunc.demSoNgayLamViecTrongThang(int.Parse(cobThang.Text), int.Parse(cobNam.Text));
					kc.NGAYTINHCONG = DateTime.Now;
					_kc.Add(kc);
				}
				
				
				//kc.NAM = int.Parse(cobNam.Text);
				//kc.THANG = int.Parse(cobThang.Text);
				
			}
			else
			{
				var kc = _kc.getItem(_id);
				kc.NAM = int.Parse(cobNam.Text);
				kc.THANG = int.Parse(cobThang.Text);
				kc.KHOA = CKKhoa.Checked;
				kc.TRANGTHAI = ckStatus.Checked;
				kc.NGAYCONGTRONGTHANG = ChamCongFunc.demSoNgayLamViecTrongThang( int.Parse(cobThang.Text), int.Parse(cobNam.Text));
				kc.NGAYTINHCONG = DateTime.Now;
				_kc.Update(kc);
			}
		}

		private void btn_Huy_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			_them = false;
			showtitle(true);
		}

		private void btnIn_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{

		}

		private void btn_Dong_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			this.Close();
		}

		private void gcDanhSach_Click(object sender, EventArgs e)
		{
			_id = int.Parse(gvDanhSach.GetFocusedRowCellValue("MAKYCONG").ToString());
			cobNam.Text = gvDanhSach.GetFocusedRowCellValue("NAM").ToString();
			cobThang.Text = gvDanhSach.GetFocusedRowCellValue("THANG").ToString();
			CKKhoa.Checked= bool.Parse(gvDanhSach.GetFocusedRowCellValue("KHOA").ToString());
			ckStatus.Checked= bool.Parse(gvDanhSach.GetFocusedRowCellValue("TRANGTHAI").ToString());
		}

		private void btnView_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			frmBangCongChiTiet frm = new frmBangCongChiTiet();
			frm._makycong = _id;
			frm._thang = int.Parse(cobThang.Text);
			frm._nam = int.Parse(cobNam.Text);
			frm.ShowDialog();
		}

		private void gvDanhSach_Click(object sender, EventArgs e)
		{
			if(gvDanhSach.RowCount > 0)
			{
				_id = int.Parse(gvDanhSach.GetFocusedRowCellValue("MAKYCONG").ToString());
				cobNam.Text = gvDanhSach.GetFocusedRowCellValue("NAM").ToString();
				cobThang.Text = gvDanhSach.GetFocusedRowCellValue("THANG").ToString();
				CKKhoa.Checked = bool.Parse(gvDanhSach.GetFocusedRowCellValue("KHOA").ToString());
				ckStatus.Checked = bool.Parse(gvDanhSach.GetFocusedRowCellValue("TRANGTHAI").ToString());
			}
		}
	}
}