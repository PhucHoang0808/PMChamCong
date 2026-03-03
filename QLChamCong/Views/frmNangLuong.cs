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
	public partial class frmNangLuong : DevExpress.XtraEditors.XtraForm
	{
		public string ngach;
		public string bac;
		public NGACHLUONG tenbac;
		public BACLUONG selectBac;
		public frmNangLuong()
		{
			InitializeComponent();
		}
		QLChamCongEntities db = new QLChamCongEntities();
		LenLuongControllers _tl;
		NhanVienController _nv;
		HDLDControllers _hopdong;
		NHANVIEN_LENLUONG tv;
		BacNhanVienControllers _blnv;
		BacLuongControllers _bl;
		NgachLuongControllers _ngl;
		bool _them;
		string _soQD;
		List<NV_LL_DTO> lsDTO;

		private void label1_Click(object sender, EventArgs e)
		{

		}

		private void dtpNgayBD_ValueChanged(object sender, EventArgs e)
		{

		}

		private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			//splitContainer1.Panel1Collapsed = false;
			txtNgachcu.Clear();
			txtBaccu.Clear();
			spinHSCu.Clear();
			spinHSMoi.Clear();
			
			txtNhanVien.Clear();
			txtGhichu.Clear();
			dtpNgayky.Value = DateTime.Now;
			dtpNgaylen.Value = DateTime.Now;
			showtitle(false);
			_them = true;
		}

		private void btn_Xoa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{

		}

		private void frmNangLuong_Load(object sender, EventArgs e)
		{
			_tl = new LenLuongControllers();
			_nv = new NhanVienController();
			_hopdong = new HDLDControllers();
			_blnv = new BacNhanVienControllers();
			_bl = new BacLuongControllers();
			_ngl = new NgachLuongControllers();
			_them = false;
			showtitle(true);
			//splitContainer1.Panel1Collapsed = true;
			dtpNgayky.Value = DateTime.Now;
			dtpNgaylen.Value = DateTime.Now;
			SetDefaultValues();
			loadcombo();
			loadHopDong();
			loadData();
		}

		void loadcombo()
		{
			cobNgachmoi.DataSource = _ngl.getds();
			cobNgachmoi.DisplayMember = "Tenngach";
			cobNgachmoi.ValueMember = "Mangach";

			//cobBacmoi.DataSource = _bl.getBac(cobNgachmoi.SelectedValue.ToString());
			//cobBacmoi.DisplayMember = "Tenbac";
			//cobBacmoi.ValueMember = "Mabac";
		}

		public void loadData()
		{
			gcDanhSach.DataSource = _tl.getdsFull();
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
			txtSoQD.Enabled = kt;
			dtpNgayky.Enabled = !kt;
			dtpNgaylen.Enabled = !kt;
			spinHSCu.Enabled = !kt;
			spinHSMoi.Enabled = !kt;
			txtNhanVien.Enabled = !kt;
			txtGhichu.Enabled = !kt;
			searchHopDong.Enabled = !kt;
			gcDanhSach.Enabled = kt;
			cobBacmoi.Enabled = !kt;
			cobNgachmoi.Enabled = !kt;
		}

		public void reset()
		{
			dtpNgaylen.Value = DateTime.Now;
			dtpNgayky.Value = DateTime.Now;
			txtSoQD.Clear();
			txtNhanVien.Clear();
			txtGhichu.Clear();
			spinHSCu.EditValue = 0;
			spinHSMoi.EditValue = 0;
			txtSoQD.Focus();

		}

		void loadHopDong()
		{
			searchHopDong.Properties.DataSource = _hopdong.getdsFull();
			searchHopDong.Properties.ValueMember = "Sohd";
			searchHopDong.Properties.DisplayMember = "Sohd";
		}

		private void btn_Sua_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			_them = false;
			searchHopDong.ReadOnly = true;
			showtitle(false);
			//splitContainer1.Panel1Collapsed = false;
		}

		private void btn_Luu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			saveData();
			loadData();
			searchHopDong.ReadOnly = false;
			_them = false;
			showtitle(true);
            txtNgachcu.Clear();
            txtBaccu.Clear();
            spinHSCu.Clear();
            spinHSMoi.Clear();

            txtNhanVien.Clear();
            txtGhichu.Clear();
            dtpNgayky.Value = DateTime.Now;
            dtpNgaylen.Value = DateTime.Now;
            //splitContainer1.Panel1Collapsed = true;
        }

		public void saveData()
		{
			if (_them)
			{
				var maxSoQD = _tl.MaxSoQuyetDinh();
				int so = int.Parse(maxSoQD.Substring(0, 5)) + 1;

				tv = new NHANVIEN_LENLUONG();
				tv.SoQD = so.ToString("00000") + @"/" + DateTime.Now.Year.ToString() + @"/QĐNL";
				tv.SoHD = int.Parse(searchHopDong.EditValue.ToString());
				tv.Ngaylenluong = dtpNgaylen.Value;
				tv.Ngayky = dtpNgayky.Value;
				tv.Hesohientai = double.Parse(_hopdong.getItemHS(int.Parse(searchHopDong.EditValue.ToString())).Heso);
				tv.Hesomoi = double.Parse(spinHSMoi.EditValue.ToString());
				tv.Ghichu = txtGhichu.Text;
				tv.Manv = _hopdong.getItem(int.Parse(searchHopDong.EditValue.ToString())).Manv;
				tv.Create_date = DateTime.Now;
				tv.Create_by = 2;
				if(tv.Hesohientai >= tv.Hesomoi)
				{
					MessageBox.Show("Bậc mới phải lớn hơn bậc cũ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
				if (db.NHANVIEN_LENLUONG.FirstOrDefault(x => x.Manv == tv.Manv) != null)
				{
					MessageBox.Show("Nhân viên đã đã có trong danh sách lên lương!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
				else
				{
					
					
                        _tl.Add(tv);

                        var bl = db.THAYDOIBACLUONGs.Find(tv.Manv);
                        string c = cobBacmoi.SelectedValue.ToString();
                        var bac = db.BACLUONGs.First(x => x.Tenbac == c);
                        bl.Mabac = bac.Mabac;
                        bl.Mangach = cobNgachmoi.SelectedValue.ToString();
                        _blnv.Update(bl);
                    
                    
                }
				
			}
			else
			{
				tv = _tl.getItem(_soQD);
				tv.Ngaylenluong = dtpNgaylen.Value;
				tv.Ngayky = dtpNgayky.Value;
				tv.Hesohientai = double.Parse(_hopdong.getItemHS(int.Parse(searchHopDong.EditValue.ToString())).Heso);
				tv.Hesomoi = double.Parse(spinHSMoi.EditValue.ToString());
				tv.Ghichu = txtGhichu.Text;
				tv.Manv = _hopdong.getItem(int.Parse(searchHopDong.EditValue.ToString())).Manv;
				tv.Update_date = DateTime.Now;
				tv.Update_by = 2;
                if (tv.Hesohientai >= tv.Hesomoi)
                {
                    MessageBox.Show("Bậc mới phải lớn hơn bậc cũ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
				else
                {
                    
                    
                        _tl.Update(tv);

                        var bl = db.THAYDOIBACLUONGs.Find(tv.Manv);
                        string c = cobBacmoi.SelectedValue.ToString();
                        var bac = db.BACLUONGs.First(x => x.Tenbac == c);
                        bl.Mabac = bac.Mabac;
                        bl.Mangach = cobNgachmoi.SelectedValue.ToString();
                        _blnv.Update(bl);
                    
                    
                }
                

			}
		}
		private void btn_Huy_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			_them = false;
			showtitle(true);
			//splitContainer1.Panel1Collapsed = true;
		}

		private void btn_in_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			string ten = txtNhanVien.Text;
			var nv = db.NHANVIENs.FirstOrDefault(x=>x.Tennv == ten);
			lsDTO = _tl.getItemFull(nv.Manv);
			rptLenLuong rpt = new rptLenLuong(lsDTO);
			rpt.ShowRibbonPreview();
		}

		private void btn_Dong_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			this.Close();
		}

		private void gvDanhSach_Click(object sender, EventArgs e)
		{
			if (gvDanhSach.RowCount > 0)
			{
				_soQD = gvDanhSach.GetFocusedRowCellValue("SoQD").ToString();
				var qd = _tl.getItem(_soQD);
				txtSoQD.Text = qd.SoQD.ToString();
				dtpNgayky.Value = qd.Ngayky.Value;
				dtpNgaylen.Value = qd.Ngaylenluong.Value;
				spinHSCu.EditValue = qd.Hesohientai;
				spinHSMoi.EditValue = qd.Hesomoi;
				searchHopDong.EditValue = qd.SoHD;
				var nv = db.NHANVIENs.FirstOrDefault(x=>x.Manv ==  qd.Manv);
				txtNhanVien.Text = nv.Tennv;
				txtGhichu.Text = qd.Ghichu.ToString();

				//_lstHDDTO = _hopdong.getItemFull(_id);
			}
		}

		private void searchHopDong_EditValueChanged(object sender, EventArgs e)
		{
			var hd = _hopdong.getItemFull(int.Parse(searchHopDong.EditValue.ToString()));
			if (hd.Count != 0)
			{
				txtNhanVien.Text = hd[0].Tennv;
				spinHSCu.Text = hd[0].Heso.ToString();
				txtNgachcu.Text = hd[0].Tenngach.ToString();
				txtBaccu.Text = hd[0].Tenbac.ToString();
			}
		}

		private void SetDefaultValues()
		{
			if (cobNgachmoi.Items.Count > 0)
			{
				cobNgachmoi.SelectedIndex = 0; // Chọn mục đầu tiên trong cobNgachmoi
			}

			if (cobBacmoi.Items.Count > 0)
			{
				cobBacmoi.SelectedIndex = 0; // Chọn mục đầu tiên trong cobBacmoi
			}
		}
		private void cobNgachmoi_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cobNgachmoi.SelectedValue != null)
			{
				string selectedNgach = cobNgachmoi.SelectedValue.ToString();

				// Tải dữ liệu vào cobBacmoi dựa trên giá trị đã chọn của cobNgachmoi
				cobBacmoi.DataSource = GetBacListByNgach(selectedNgach);
				cobBacmoi.DisplayMember = "Tenbac";
				cobBacmoi.ValueMember = "Tenbac";
			}
		}

		private List<BACLUONG> GetBacListByNgach(string mangach)
		{
			// Giả sử bạn có phương thức để lấy danh sách bậc dựa trên mã ngạch
			return db.BACLUONGs.Where(b => b.Mangach == mangach).ToList();
		}

		private void cobBacmoi_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cobNgachmoi.SelectedValue != null && cobBacmoi.SelectedValue != null)
			{
				string ngach = cobNgachmoi.SelectedValue.ToString();
				string bac = cobBacmoi.SelectedValue.ToString();

				// Tìm kiếm selectBac và kiểm tra xem nó có null không
				var selectBac = db.BACLUONGs.FirstOrDefault(b => b.Tenbac == bac && b.Mangach == ngach);
				if (selectBac != null)
				{
					// Thiết lập giá trị cho spinHSMoi
					spinHSMoi.Text = selectBac.Heso.ToString();
				}
			}
		}
	}
}