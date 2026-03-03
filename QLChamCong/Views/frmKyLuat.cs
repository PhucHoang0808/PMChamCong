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
	public partial class frmKyLuat : DevExpress.XtraEditors.XtraForm
	{
		public frmKyLuat()
		{
			InitializeComponent();
		}

		private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
		{

		}

		private void frmKyLuat_Load(object sender, EventArgs e)
		{
			ColumnHeader columnHeaderMa = new ColumnHeader();
			columnHeaderMa.Text = "ID";
			columnHeaderMa.Width = 50;
			columnHeaderMa.TextAlign = HorizontalAlignment.Right;

			ColumnHeader columnHeaderTen = new ColumnHeader();
			columnHeaderTen.Text = "Tên Nhân Viên";
			columnHeaderTen.Width = 250;
			lstNV.Columns.Add(columnHeaderMa);
			lstNV.Columns.Add(columnHeaderTen);

			_them = false;
			_nv = new NhanVienController();
			_kl = new KyLuatControllers();
			_lstDTO = new List<KyLuatDTO>();
			txtSotien.Text = "0";
			dtpNgayKL.Value = DateTime.Now;
			dtpNgayxayra.Value = DateTime.Now;
			cobHinhthuc.SelectedIndex = 0;
			showtitle(true);
			splitContainer1.Panel1Collapsed = true;
			loadData();
			//loadNhanVien();
			loadlstNV();
		}

		bool _them;
		int _id;
		NhanVienController _nv;
		KyLuatControllers _kl;
		List<KyLuatDTO> _lstDTO;
		QLChamCongEntities db = new QLChamCongEntities();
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
			//lstNV.Columns.Add(columnHeaderMa);
			//lstNV.Columns.Add(columnHeaderTen);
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
			dtpNgayKL.Enabled = !kt;
			dtpNgayxayra.Enabled = !kt;
			cobHinhthuc.Enabled = !kt;
			txtSotien.Enabled = !kt;
			txtGhichu.Enabled = !kt;
			txtLydo.Enabled = !kt;
			//searchNhanVien.Enabled = !kt;
			gcDanhSach.Enabled = kt;
		}

		public void reset()
		{
			dtpNgayxayra.Value = DateTime.Now;
			dtpNgayKL.Value = DateTime.Now;
			cobHinhthuc.SelectedIndex = 0;
			txtSotien.Text = "0";
			txtGhichu.Clear();
			txtLydo.Clear();

		}

		public void loadData()
		{
			gcDS.DataSource = _kl.getDSFull();
			gvDS.OptionsBehavior.Editable = false;
			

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
				foreach (var item in nvSelect)
				{
					KYLUAT kt = new KYLUAT();
					kt.Ngayxayra = dtpNgayxayra.Value;
					kt.Ngaykyluat = dtpNgayKL.Value;
					kt.Tenkyluat = txtLydo.Text;
					kt.Hinhthuc = cobHinhthuc.SelectedItem.ToString();
					kt.Sotien = double.Parse(txtSotien.Text);
					kt.Ghichu = txtGhichu.Text;
					//kt.Manv = int.Parse(searchNhanVien.EditValue.ToString());
					kt.Manv = item.ID;
					_kl.Add(kt);
				}
				
			}
			else
			{
				var kt = _kl.getItem(_id);
				kt.Ngayxayra = dtpNgayxayra.Value;
				kt.Ngaykyluat = dtpNgayKL.Value;
				kt.Tenkyluat = txtLydo.Text;
				kt.Hinhthuc = cobHinhthuc.SelectedItem.ToString();
				kt.Sotien = double.Parse(txtSotien.Text);
				kt.Ghichu = txtGhichu.Text;
				//kt.Manv = int.Parse(searchNhanVien.EditValue.ToString());
				_kl.Update(kt);
			}
		}

		private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			lstNV.Enabled = true;
			//loadlstNV();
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
			lstNV.Enabled= true;
			_them = false;
			showtitle(true);
			splitContainer1.Panel1Collapsed = true;
		}

		private void btn_in_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			_lstDTO = _kl.getItemFull(_id);
			rptKyLuat RPT = new rptKyLuat(_lstDTO);
			RPT.ShowRibbonPreview();
		}

		private void btn_Dong_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			this.Close();
		}

		private void gvDS_Click(object sender, EventArgs e)
		{
			if (gvDS.RowCount > 0)
			{
				_id = int.Parse(gvDS.GetFocusedRowCellValue("Makyluat").ToString());
				var kl = _kl.getItem(_id);
				dtpNgayKL.Value = kl.Ngaykyluat;
				dtpNgayxayra.Value = kl.Ngayxayra;
				cobHinhthuc.SelectedItem = kl.Hinhthuc;
				txtLydo.Text = kl.Tenkyluat.ToString();
				txtSotien.Text = kl.Sotien.ToString();
				txtGhichu.Text = kl.Ghichu.ToString();
				//searchNhanVien.EditValue = kl.Manv;

				_lstDTO = _kl.getItemFull(_id);
			}
		}

		private void lstNV_SelectedIndexChanged(object sender, EventArgs e)
		{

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
		}
	}
}