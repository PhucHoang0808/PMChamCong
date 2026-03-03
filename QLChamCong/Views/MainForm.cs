using DevExpress.XtraBars;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Controllers;
using DevExpress.XtraEditors;
using Views.ChamCong;
using Views.TINHLUONG;

namespace Views
{
	public partial class MainForm : DevExpress.XtraBars.Ribbon.RibbonForm
	{
		public MainForm()
		{
			InitializeComponent();
		}

		void openForm(Type typeForm)
		{
			foreach(var frm in MdiChildren)
			{
				if (frm.GetType() == typeForm)
				{
					frm.Activate();
					return;
				}
			}
			Form f = (Form) Activator.CreateInstance(typeForm);
			f.MdiParent = this;
			f.Show();
		}

		private void ribbon_Click(object sender, EventArgs e)
		{

		}

		NhanVienController _nv;
		HDLDControllers _hopdong;
		private void MainForm_Load(object sender, EventArgs e)
		{
			_nv = new NhanVienController();
			_hopdong = new HDLDControllers();
			openForm(typeof(frmHome));
			loadBirthday();
			loadLenLuong();
			loadhethan();
		}

		void loadBirthday()
		{
			lstSinhnhat.DataSource = _nv.getBirthday();
			lstSinhnhat.DisplayMember = "Tennv";
			lstSinhnhat.ValueMember = "Manv";
		}

		void loadLenLuong()
		{
			lstNangluong.DataSource = _hopdong.getLenLuong();
			lstNangluong.DisplayMember = "Sohd";
			lstNangluong.ValueMember = "Sohd";
		}

		void loadhethan()
		{
			lstHethan.DataSource = _hopdong.getdsHetHan();
			lstHethan.DisplayMember = "Tennv";
			lstHethan.ValueMember = "Sohd";
		}

		private void label7_Click(object sender, EventArgs e)
		{

		}

		private void label22_Click(object sender, EventArgs e)
		{

		}

		private void btn_Bangcong_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmBangCong));
		}

		private void btn_Phongban_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmPhongBan));
		}

		private void btn_Trinhdo_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmTrinhDo));
		}

		private void btn_Home_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof (frmHome));
		}

		private void btn_Chucvu_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmChucVu));
		}

		private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmNhanVien));
		}

		private void btn_HD_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmHopDongLD));
		}

		private void btn_khen_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmKhenThuong));
		}

		private void btn_kyluat_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmKyLuat));
		}

		private void barButtonItem2_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmNangLuong));
		}

		private void barButtonItem3_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmNgachLuong));
		}

		private void barButtonItem4_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmBacLuong));
		}

		private void barButtonItem5_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmBacLuongNV));
		}

		private void btn_Baohiem_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmBaoHiem));
		}

		private void lstSinhnhat_CustomizeItem(object sender, DevExpress.XtraEditors.CustomizeTemplatedItemEventArgs e)
		{
			if (e.TemplatedItem.Elements[1].Text.Substring(0,2) == DateTime.Now.Day.ToString())
			{
				e.TemplatedItem.AppearanceItem.Normal.ForeColor = Color.Blue;
			}
		}

		private void lstSinhnhat_DrawItem(object sender, DevExpress.XtraEditors.ListBoxDrawItemEventArgs e)
		{
			
		}

		private void lstNangluong_CustomizeItem(object sender, CustomizeTemplatedItemEventArgs e)
		{
			
		}

		private void lstNangluong_CustomizeItem_1(object sender, CustomizeTemplatedItemEventArgs e)
		{
			if (e.TemplatedItem.Elements[1].Text.Substring(0, 2) == DateTime.Now.Day.ToString())
			{
				e.TemplatedItem.AppearanceItem.Normal.ForeColor = Color.Blue;
			}
		}

		private void lstHethan_CustomizeItem(object sender, CustomizeTemplatedItemEventArgs e)
		{
			if (e.TemplatedItem.Elements[2].Text.Substring(0, 2) == DateTime.Now.Day.ToString())
			{
				e.TemplatedItem.AppearanceItem.Normal.ForeColor = Color.Blue;
			}
		}

		private void btn_Loaica_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmLoaiCa));
		}

		private void btn_Loaicong_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmLoaiCong));
		}

		private void btn_Phucap_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmPhuCap));
		}

		private void btn_Tangca_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmTangCa));
		}

		private void btnUngLuong_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmUngLuong));
		}

		private void btnPhanca_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmPhanCa));
		}

		private void btnBangCongCT_ItemClick(object sender, ItemClickEventArgs e)
		{
			frmBangCongCT frm = new frmBangCongCT();
			frm.ShowDialog();
		}

		private void btn_Bangluong_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmBangLuong));
		}

		private void barButtonItem6_ItemClick(object sender, ItemClickEventArgs e)
		{
			openForm(typeof(frmThoiViec));
		}
	}
}