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
	public partial class frmPhanCa : DevExpress.XtraEditors.XtraForm
	{
		public frmPhanCa()
		{
			InitializeComponent();
		}

		PhanCaControllers _pc;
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
		}

		public void loadData()
		{
			gcDanhSach.DataSource = _pc.getds();
			gvDanhSach.OptionsBehavior.Editable = false;

		}

		private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
		{

		}

		private void frmPhanCa_Load(object sender, EventArgs e)
		{
			_them = false;
			_pc = new PhanCaControllers();
			showtitle(true);
			loadData();
			cobNam.Text = DateTime.Now.Year.ToString();
			cobThang.Text = DateTime.Now.Month.ToString();
			ckStatus.Checked = false;
		}

		private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			showtitle(false);
			_them = true;
			cobNam.Text = DateTime.Now.Year.ToString();
			cobThang.Text = DateTime.Now.Month.ToString();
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
				PHANCA pc = new PHANCA();
				pc.MAPHANCA = int.Parse(cobNam.Text) * 100 + int.Parse(cobThang.Text);
				int thang = int.Parse(cobThang.Text);
				int nam = int.Parse(cobNam.Text);
				var phanca = db.PHANCAs.FirstOrDefault(x => x.MAPHANCA == pc.MAPHANCA);
				
				if (phanca != null)
				{
					MessageBox.Show("Bảng phân ca đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					return;
				}
				else
				{
					pc.NAM = int.Parse(cobNam.Text);
					pc.THANG = int.Parse(cobThang.Text);
					pc.TRANGTHAI = ckStatus.Checked;
					_pc.Add(pc);
				}

				//kc.NAM = int.Parse(cobNam.Text);
				//kc.THANG = int.Parse(cobThang.Text);
				
			}
			else
			{
				var pc = _pc.getItem(_id);
				
				pc.TRANGTHAI = ckStatus.Checked;
				_pc.Update(pc);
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

		private void btnView_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			frmPhanCongChiTiet frm = new frmPhanCongChiTiet();
			frm._maphancog = _id;
			frm._thang = int.Parse(cobThang.Text);
			frm._nam = int.Parse(cobNam.Text);
			frm.ShowDialog();
		}

		private void btn_Dong_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			this.Close();
		}

		private void gvDanhSach_Click(object sender, EventArgs e)
		{
			if (gvDanhSach.RowCount > 0)
			{
				_id = int.Parse(gvDanhSach.GetFocusedRowCellValue("MAPHANCA").ToString());
				cobNam.Text = gvDanhSach.GetFocusedRowCellValue("NAM").ToString();
				cobThang.Text = gvDanhSach.GetFocusedRowCellValue("THANG").ToString();
				ckStatus.Checked = bool.Parse(gvDanhSach.GetFocusedRowCellValue("TRANGTHAI").ToString());
			}
		}
	}
}