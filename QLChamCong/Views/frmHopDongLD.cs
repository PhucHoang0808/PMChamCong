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
using Views.Reports;
using DevExpress.XtraReports.UI;
using Models;

namespace Views
{
	public partial class frmHopDongLD : DevExpress.XtraEditors.XtraForm
	{
	
		HDLDControllers _hopdong;
		NhanVienController _nv;
		bool _them;
		int _id;
		List<HopDong_DTO> _lstHDDTO;
		public frmHopDongLD()
		{
			InitializeComponent();
		}

		public void loadData()
		{
			gcDanhSach.DataSource = _hopdong.getdsFull();
			gvDanhSach.OptionsBehavior.Editable = false;
			dtpNgayBD.Value = DateTime.Now;
			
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
			dtpNgayBD.Enabled = !kt;
			spinThoihan.Enabled = !kt;
			txtLuongCB.Enabled = !kt;
			searchNhanVien.Enabled = !kt;
			gcDanhSach.Enabled = kt;
		}

		public void reset()
		{
			dtpNgayBD.Value = DateTime.Now;
			spinThoihan.Text = "0";
			txtLuongCB.Clear();

		}
		private void label2_Click(object sender, EventArgs e)
		{

		}

		private void spinEdit1_EditValueChanged(object sender, EventArgs e)
		{

		}

		private void label6_Click(object sender, EventArgs e)
		{

		}

		private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			searchNhanVien.ReadOnly = false;
			splitContainer1.Panel1Collapsed = false;
			reset();
			showtitle(false);
			_them = true;
		}

		void loadNhanVien()
		{
			searchNhanVien.Properties.DataSource = _nv.getdsNV();
			searchNhanVien.Properties.ValueMember = "Manv";
			searchNhanVien.Properties.DisplayMember = "Tennv";
		}
		private void frmHopDongLD_Load(object sender, EventArgs e)
		{
			searchNhanVien.ReadOnly = false;
			_hopdong = new HDLDControllers();
			_nv = new NhanVienController();
			_them = false;
			showtitle(true);
			splitContainer1.Panel1Collapsed = true;
			loadNhanVien();
			loadData();

		}

		private void btn_Xoa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			if (MessageBox.Show("Bạn có chắc muốn xóa?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
			{
				_hopdong.Delete(_id,2);
				loadData();
			}
		}

		private void btn_Sua_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			_them = false;
			searchNhanVien.ReadOnly = true;
			
			showtitle(false);
			splitContainer1.Panel1Collapsed = false;
		}

		private void btn_Luu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			saveData();
			loadData();
			_them = false;
			reset();
			showtitle(true);
			splitContainer1.Panel1Collapsed = true;
		}

		private void btn_Huy_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			_them = false;
			reset();
			showtitle(true);
			splitContainer1.Panel1Collapsed = true;
		}

		private void btn_in_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			_lstHDDTO = _hopdong.getItemFull(_id);
			rptHDLD rpt = new rptHDLD(_lstHDDTO);
			rpt.ShowRibbonPreview();
		}

		private void btn_Dong_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			this.Close();
		}

		public void saveData()
		{
			QLChamCongEntities db = new QLChamCongEntities();
			if (_them)
			{
				
				HOPDONGLD hd = new HOPDONGLD();
				hd.Ngaybatdau = dtpNgayBD.Value;
				hd.Thoihan = int.Parse(spinThoihan.EditValue.ToString());
				hd.Ngaykt = hd.Ngaybatdau.AddMonths(hd.Thoihan.Value);
				hd.Luongcoban = double.Parse(txtLuongCB.Text);
				//hd.Hesoluong = double.Parse(spinHeso.EditValue.ToString());
				hd.Manv = int.Parse(searchNhanVien.EditValue.ToString());
				
				hd.Create_date = DateTime.Now;
				hd.Create_by = 2;
				var nv = db.HOPDONGLDs.Where(x => x.Manv == hd.Manv).OrderByDescending(x => x.Ngayky).FirstOrDefault();
				if (nv == null || nv.Delete_by != null )
				{
					_hopdong.ADD(hd);
				}
				else
				{
					MessageBox.Show("Hợp đồng đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				
			}
			else
			{
				var hd = _hopdong.getItem(_id);
				hd.Ngaybatdau = dtpNgayBD.Value;
				hd.Thoihan = int.Parse(spinThoihan.EditValue.ToString());
				hd.Ngaykt = hd.Ngaybatdau.AddMonths(hd.Thoihan.Value);
				hd.Luongcoban = double.Parse(txtLuongCB.Text);
				//hd.Hesoluong = double.Parse(spinHeso.EditValue.ToString());
				//hd.Manv = int.Parse(searchNhanVien.EditValue.ToString());
				
				hd.Update_date = DateTime.Now;
				hd.Update_by = 2;
				_hopdong.Update(hd);
			}
		}

		private void gcDanhSach_Click(object sender, EventArgs e)
		{
			_id = int.Parse(gvDanhSach.GetFocusedRowCellValue("Sohd").ToString());
			var hd = _hopdong.getItem(_id);
			dtpNgayBD.Value = hd.Ngaybatdau ;
			spinThoihan.EditValue = hd.Thoihan ;
			txtLuongCB.Text = hd.Luongcoban.ToString();
			//spinHeso.EditValue = hd.Hesoluong ;
			searchNhanVien.EditValue = hd.Manv;
			
		}

		private void gvDanhSach_Click(object sender, EventArgs e)
		{
			if(gvDanhSach.RowCount > 0)
			{
				_id = int.Parse(gvDanhSach.GetFocusedRowCellValue("Sohd").ToString());
				var hd = _hopdong.getItem(_id);
				dtpNgayBD.Value = hd.Ngaybatdau;
				spinThoihan.Text = hd.Thoihan.ToString();
				txtLuongCB.Text = hd.Luongcoban.ToString() ;
				//spinHeso.Text = hd.Hesoluong.ToString();
				searchNhanVien.EditValue = hd.Manv;
				
				_lstHDDTO = _hopdong.getItemFull(_id);
			}
		}

		private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
		{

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
	}
}