using Controllers;
using Controllers.DTO;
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

namespace Views
{
	public partial class frmKhenThuong : DevExpress.XtraEditors.XtraForm
	{
		bool _them;
		int _id;
		KhenThuongControllers _kt;
		NhanVienController _nv;
		List<KhenThuongDTO> _lstDTO;
		QLChamCongEntities db = new QLChamCongEntities();
		public frmKhenThuong()
		{
			InitializeComponent();
		}

		private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			lstNV.Enabled = true;
			splitContainer1.Panel1Collapsed = false;
			showtitle(false);
			_them = true;
		}

		private void btn_Sua_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			_them = false;
			lstNV.Enabled = false;
			showtitle(false);
			splitContainer1.Panel1Collapsed = false;
		}

		private void btn_Luu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			lstNV.Enabled = true;
			saveData();
			loadData();
			_them = false;
			showtitle(true);
			splitContainer1.Panel1Collapsed = true;
		}

		private void btn_Huy_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			lstNV.Enabled = true;
			_them = false;
			showtitle(true);
			splitContainer1.Panel1Collapsed = true;
		}

		private void btn_in_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			//_lstHDDTO = _hopdong.getItemFull(_id);
			//rptHDLD rpt = new rptHDLD(_lstHDDTO);
			//rpt.ShowRibbonPreview();
			_lstDTO = _kt.getItemFull(_id);
			rptKhenThuong RPT = new rptKhenThuong(_lstDTO);
			RPT.ShowRibbonPreview(); 
		}

		private void btn_Dong_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			this.Close();
		}

		private void frmKhenThuong_Load(object sender, EventArgs e)
		{
			
			_kt = new KhenThuongControllers();
			_nv = new NhanVienController();
			_them = false;
			txtSotien.Text = "0";
			dtpNgaykt.Value = DateTime.Now;
			cobHinhthuc.SelectedIndex = 0;
			showtitle(true);
			splitContainer1.Panel1Collapsed = true;
			loadData();
			//loadNhanVien();
			ColumnHeader columnHeaderMa = new ColumnHeader();
			columnHeaderMa.Text = "ID";
			columnHeaderMa.Width = 50;
			columnHeaderMa.TextAlign = HorizontalAlignment.Right;

			ColumnHeader columnHeaderTen = new ColumnHeader();
			columnHeaderTen.Text = "Tên Nhân Viên";
			columnHeaderTen.Width = 250;

			lstNV.Columns.Add(columnHeaderMa);
			lstNV.Columns.Add(columnHeaderTen);
			loadlstNV();
		}

		//void loadNhanVien()
		//{
		//	searchNhanVien.Properties.DataSource = _nv.getds();
		//	searchNhanVien.Properties.ValueMember = "Manv";
		//	searchNhanVien.Properties.DisplayMember = "Tennv";
		//}

		void loadlstNV()
		{
			var nvList = db.NHANVIENs.Where(x => x.Danghiviec == null).ToList();
			lstNV.Items.Clear();
			foreach (var nhanvien in nvList)
			{
				var item = new ListViewItem(nhanvien.Manv.ToString());
				item.SubItems.Add(nhanvien.Tennv);
				item.Tag = nhanvien; // Lưu trữ thông tin nhân viên trong Tag
				lstNV.Items.Add(item);
			}

			//QLChamCongEntities db = new QLChamCongEntities();
			//var nv = db.NHANVIENs.Where(x => x.Danghiviec == null).ToList();
			//foreach (var nhanvien in nv)
			//{
			//	var item = new ListViewItem(nhanvien.Manv.ToString());
			//	item.SubItems.Add(nhanvien.Tennv);
			//	lstNV.Items.Add(item);
			//}
			//lstNV.MultiSelect = true;
		}
		public void showtitle(bool kt)
		{
			btn_Luu.Enabled = !kt;
			btn_Huy.Enabled = !kt;
			btn_in.Enabled = !kt;
			btn_Them.Enabled = kt;
			btn_Sua.Enabled = kt;
			btn_in.Enabled = kt;
			btn_Dong.Enabled = kt;
			dtpNgaykt.Enabled = !kt;
			cobHinhthuc.Enabled = !kt;
			txtSotien.Enabled = !kt;
			txtGhichu.Enabled = !kt;
			txtLydo.Enabled = !kt;
			//searchNhanVien.Enabled = !kt;
			gcDanhSach.Enabled = kt;
		}

		public void reset()
		{
			dtpNgaykt.Value = DateTime.Now;
			cobHinhthuc.SelectedIndex = 0;
			txtSotien.Text = "0";
			txtGhichu.Clear();
			txtLydo.Clear();

		}

		public void loadData()
		{
			gcDS.DataSource = _kt.getDSFull();
			gvDS.OptionsBehavior.Editable = false;
			dtpNgaykt.Value = DateTime.Now;

		}

		public void saveData()
		{
			if (_them)
			{
				var nvSelect = lstNV.Items.Cast<ListViewItem>().Where(x => x.Checked).Select(x => new
				{
					ID = int.Parse(x.SubItems[0].Text),
					Ten = x.SubItems[1].Text,
				}).ToList();
				foreach(var item in nvSelect)
				{
					KHENTHUONG kt = new KHENTHUONG();
					kt.Ngaykhenthuong = dtpNgaykt.Value;
					kt.Noidung = txtLydo.Text;
					kt.Hinhthuc = cobHinhthuc.SelectedItem.ToString();
					kt.Sotien = double.Parse(txtSotien.Text);
					kt.Ghichu = txtGhichu.Text;
					//kt.Manv = int.Parse(searchNhanVien.EditValue.ToString());
					kt.Manv = item.ID;
					_kt.Add(kt);
				}
				
			}
			else
			{
				var kt = _kt.getItem(_id);
				kt.Ngaykhenthuong = dtpNgaykt.Value;
				kt.Noidung = txtLydo.Text;
				kt.Hinhthuc = cobHinhthuc.SelectedItem.ToString();
				kt.Sotien = double.Parse(txtSotien.Text);
				kt.Ghichu = txtGhichu.Text;
				//kt.Manv = int.Parse(searchNhanVien.EditValue.ToString());
				_kt.Update(kt);
			}
		}

		private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
		{

		}

		private void gvDS_Click(object sender, EventArgs e)
		{
			if (gvDS.RowCount > 0)
			{
				_id = int.Parse(gvDS.GetFocusedRowCellValue("Makhenthuong").ToString());
				var kt = _kt.getItem(_id);
				dtpNgaykt.Value = kt.Ngaykhenthuong.Value;
				cobHinhthuc.SelectedItem = kt.Hinhthuc;
				txtLydo.Text = kt.Noidung.ToString();
				txtSotien.Text = kt.Sotien.ToString();
				txtGhichu.Text = kt.Ghichu.ToString();
				//searchNhanVien.EditValue = kt.Manv;

				_lstDTO = _kt.getItemFull(_id);
			}
		}

		private void gcDS_Click(object sender, EventArgs e)
		{
			_id = int.Parse(gvDS.GetFocusedRowCellValue("Makhenthuong").ToString());
			var kt = _kt.getItem(_id);
			dtpNgaykt.Value = kt.Ngaykhenthuong.Value;
			txtLydo.Text = kt.Noidung;
			txtGhichu.Text = kt.Ghichu;
			cobHinhthuc.SelectedItem = kt.Hinhthuc;
			txtSotien.Text = kt.Sotien.ToString();
			//searchNhanVien.EditValue = kt.Manv;
		}

		private void BtnFind_Click(object sender, EventArgs e)
		{
			string searchText = txtID.Text.Trim().ToLower();

			foreach (ListViewItem item in lstNV.Items)
			{
				var nhanvien = (NHANVIEN)item.Tag;

				if (string.IsNullOrEmpty(searchText) || nhanvien.Tennv.ToLower().Contains(searchText))
				{
					item.BackColor = SystemColors.Window; // Hoặc màu mặc định của ListView
					item.ForeColor = SystemColors.WindowText; // Hoặc màu mặc định của văn bản
				}
				else
				{
					item.BackColor = SystemColors.Control; // Hoặc màu nền ẩn
					item.ForeColor = SystemColors.Control; // Hoặc màu văn bản ẩn
				}
			}

			//if (txtID.Text == "")
			//{
			//	loadlstNV();
			//}
			//else
			//{
			//	QLChamCongEntities db = new QLChamCongEntities();
			//	var nv = db.NHANVIENs.Where(x => x.Danghiviec == null && x.Tennv.Contains(txtID.Text)).ToList();
			//	foreach (var nhanvien in nv)
			//	{
			//		var item = new ListViewItem(nhanvien.Manv.ToString());
			//		item.SubItems.Add(nhanvien.Tennv);
			//		lstNV.Items.Add(item);
			//	}
			//	lstNV.MultiSelect = true;
			//}
		}
	}
}