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
	public partial class frmBaoHiem : DevExpress.XtraEditors.XtraForm
	{
		public frmBaoHiem()
		{
			InitializeComponent();
		}

		bool _them;
		int _id;
		BaoHiemController _bh;
		NhanVienController _nv;
		private void frmBaoHiem_Load(object sender, EventArgs e)
		{
			_bh = new BaoHiemController();
			_nv = new NhanVienController();
			_them = false;
			showtitle(true);
			loadNhanVien();
			loadData();
		}
		void loadNhanVien()
		{
			searchNhanVien.Properties.DataSource = _nv.getdsNV();
			searchNhanVien.Properties.ValueMember = "Manv";
			searchNhanVien.Properties.DisplayMember = "Tennv";
		}

		public void showtitle(bool kt)
		{
			btn_Luu.Enabled = !kt;
			btn_Huy.Enabled = !kt;
			btn_Them.Enabled = kt;
			btn_Xoa.Enabled = kt;
			btn_Sua.Enabled = kt;
			btn_Dong.Enabled = kt;
			dtpNgaycap.Enabled = !kt;
			cobNoicap.Enabled = !kt;
			txtNoikham.Enabled = !kt;
			searchNhanVien.Enabled = !kt;
		}

		public void loadData()
		{
			gcDanhSach.DataSource = _bh.getdsFull();
			gvDanhSach.OptionsBehavior.Editable = false;
			dtpNgaycap.Value = DateTime.Now;
		}
		private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			showtitle(false);
			_them = true;
			txtNoikham.Clear();
			cobNoicap.SelectedIndex = 0;
			
		}

		private void btn_Xoa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			if (MessageBox.Show("Bạn có chắc muốn xóa?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
			{
				_bh.Delete(_id);
				loadData();
			}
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
				BAOHIEM bh = new BAOHIEM();
				Random rd = new Random();
				HashSet<int> trung = new HashSet<int>();
				bh.Sobh = GenerateUniqueRandomNumber(rd, trung, 1, 999999);
				bh.Ngaycap = dtpNgaycap.Value;
				bh.Noicap = cobNoicap.SelectedItem.ToString();
				bh.Noikhambenh = txtNoikham.Text;
				bh.Manv = int.Parse(searchNhanVien.EditValue.ToString());
				_bh.Add(bh);
			}
			else
			{
				var bh = _bh.getItem(_id);
				bh.Ngaycap = dtpNgaycap.Value;
				bh.Noicap = cobNoicap.SelectedItem.ToString() ;
				bh.Noikhambenh= txtNoikham.Text;
				bh.Manv = int.Parse(searchNhanVien.EditValue.ToString()) ;
				_bh.Update(bh);
			}
		}

		public int GenerateUniqueRandomNumber(Random random, HashSet<int> usedNumbers, int minValue, int maxValue)
		{
			int number;
			do
			{
				number = random.Next(minValue, maxValue + 1);
			} while (usedNumbers.Contains(number));

			usedNumbers.Add(number);
			return number;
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

		private void gcDanhSach_Click(object sender, EventArgs e)
		{
			_id = int.Parse(gvDanhSach.GetFocusedRowCellValue("Sobh").ToString());
			var bh = _bh.getItem(_id);
			dtpNgaycap.Value = bh.Ngaycap;
			cobNoicap.SelectedItem = bh.Noicap;
			txtNoikham.Text = bh.Noikhambenh;
			searchNhanVien.EditValue = bh.Manv;
		}
	}
}