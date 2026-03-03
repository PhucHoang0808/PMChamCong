using Controllers;
using Controllers.DTO;
using DevExpress.XtraEditors;
using Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Views.Reports;
using DevExpress.XtraReports.UI;

namespace Views
{
	public partial class frmNhanVien : DevExpress.XtraEditors.XtraForm
	{
		NhanVienController a;
		ChucVuController _chucvu;
		TrinhDoController _trinhdo;
		PhongBan _phongban;
		bool _them;
		int _id;
		List<NhanVienDTO> _lstNVDTO;
		public frmNhanVien()
		{
			InitializeComponent();
		}

		private void frmNhanVien_Load(object sender, EventArgs e)
		{
			_them = false;
			a = new NhanVienController();
			_chucvu = new ChucVuController();
			_trinhdo = new TrinhDoController();
			_phongban = new PhongBan();
			cob_gioitinh.SelectedIndex = 0;
			splitContainer1.Panel1Collapsed = true;
			showtitle(true);
			loadcombo();
			loadData();
		}

		void loadcombo()
		{
			cob_Phongban.DataSource = _phongban.getDSPB();
			cob_Phongban.DisplayMember = "Tenpb";
			cob_Phongban.ValueMember = "Mapb";

			cob_Chucvu.DataSource = _chucvu.getds();
			cob_Chucvu.DisplayMember = "Tenchucvu";
			cob_Chucvu.ValueMember = "Machucvu";

			cob_Trinhdo.DataSource = _trinhdo.getds();
			cob_Trinhdo.DisplayMember = "Hocham";
			cob_Trinhdo.ValueMember = "ID";
		}
		public void loadData()
		{
			gcDanhSach.DataSource = a.getDSFull();
			gvDanhSach.OptionsBehavior.Editable = false;
			_lstNVDTO = a.getDSFull();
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
			txt_tennv.Enabled = !kt;
			txt_Diachi.Enabled = !kt;
			cob_gioitinh.Enabled = !kt;
			dtp_Ngaysinh.Enabled = !kt;
			txt_SDT.Enabled = !kt;
			txt_email.Enabled = !kt;
			txt_CCCD.Enabled = !kt;
			cob_Chucvu.Enabled = !kt;
			cob_Phongban.Enabled = !kt;
			cob_Trinhdo.Enabled = !kt;
			pic_Hinhanh.Enabled = !kt;
			btn_Chonhinh.Enabled = !kt;
			gcDanhSach.Enabled = kt;
		}

		private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			splitContainer1.Panel1Collapsed = false;
			showtitle(false);
			_them = true;
			
			txt_tennv.Clear();
			txt_SDT.Clear();
			txt_email.Clear();
			txt_Diachi.Clear();
			txt_CCCD.Clear();
			
			txt_tennv.Focus();
		}

		private void btn_Xoa_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			try
			{
                if (MessageBox.Show("Bạn có chắc muốn xóa?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    a.DELETE(_id);
                    loadData();
                }
            }
			catch(Exception)
			{
				MessageBox.Show("Không thể xóa vì còn ràng buộc khóa ngoại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			
		}

		private void btn_Sua_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			_them = false;

			showtitle(false);
			splitContainer1.Panel1Collapsed = false;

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

		private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			rptDanhSachNV rpt = new rptDanhSachNV(_lstNVDTO);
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
				
				NHANVIEN nv = new NHANVIEN();
				nv.Tennv = txt_tennv.Text;
				if(cob_gioitinh.SelectedIndex == 0)
				{
					nv.Gioitinh = true;
				}
				if(cob_gioitinh.SelectedIndex == 1)
				{
					nv.Gioitinh = false;
				}
				nv.Ngaysinh = dtp_Ngaysinh.Value;
				nv.SDT = txt_SDT.Text;
				nv.Email = txt_email.Text;
				nv.CCCD = txt_CCCD.Text;
				nv.Diachi = txt_Diachi.Text;
				nv.Hinhanh = ImageToBase64(pic_Hinhanh.Image, pic_Hinhanh.Image.RawFormat);
				nv.Machucvu = cob_Chucvu.SelectedValue.ToString();
				nv.Mapb = cob_Phongban.SelectedValue.ToString();
				nv.MaTD = int.Parse(cob_Trinhdo.SelectedValue.ToString());
				if (db.NHANVIENs.FirstOrDefault(x => x.CCCD == nv.CCCD) == null) 
				{
                    a.ADD(nv);
                }
				else
				{
					MessageBox.Show("Số CCCD bị trùng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}
			}
			else
			{
				var nv = a.getNHANVIEN(_id);
				nv.Tennv = txt_tennv.Text;
				if (cob_gioitinh.SelectedIndex == 0)
				{
					nv.Gioitinh = true;
				}
				if (cob_gioitinh.SelectedIndex == 1)
				{
					nv.Gioitinh = false;
				}
				nv.Ngaysinh = dtp_Ngaysinh.Value;
				nv.SDT = txt_SDT.Text;
				nv.Email = txt_email.Text;
				//nv.CCCD = txt_CCCD.Text;
				nv.Diachi = txt_Diachi.Text;
				nv.Hinhanh = ImageToBase64(pic_Hinhanh.Image, pic_Hinhanh.Image.RawFormat);
				nv.Machucvu = cob_Chucvu.SelectedValue.ToString();
				nv.Mapb = cob_Phongban.SelectedValue.ToString();
				nv.MaTD = int.Parse(cob_Trinhdo.SelectedValue.ToString());
               
                a.UPDATE(nv);
                
                
			}
		}

		private void gcDanhSach_Click(object sender, EventArgs e)
		{
			_id = int.Parse(gvDanhSach.GetFocusedRowCellValue("Manv").ToString());
			var nv = a.getNHANVIEN(_id);
			txt_tennv.Text = nv.Tennv;
			cob_gioitinh.SelectedItem = nv.Gioitinh;
			dtp_Ngaysinh.Value = nv.Ngaysinh.Value;
			txt_SDT.Text = nv.SDT;
			txt_email.Text = nv.Email;
			txt_CCCD.Text = nv.CCCD;
			txt_Diachi.Text = nv.Diachi;
			pic_Hinhanh.Image = Base64ToImage(nv.Hinhanh);
			cob_Chucvu.SelectedValue = nv.Machucvu;
			cob_Phongban.SelectedValue = nv.Mapb;
			cob_Trinhdo.SelectedValue = nv.MaTD;
		}

		public byte[] ImageToBase64(Image image, System.Drawing.Imaging.ImageFormat format)
		{
			using (MemoryStream ms = new MemoryStream())
			{
				image.Save(ms, format);
				byte[] imageBytes = ms.ToArray();
				return imageBytes;
			}
		}

		public Image Base64ToImage(byte[] imageBytes)
		{
			MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
			ms.Write(imageBytes, 0, imageBytes.Length);
			Image image = Image.FromStream(ms, true);
			return image;
		}

		private void btn_Chonhinh_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFile = new OpenFileDialog();
			openFile.Filter = "Picture file (.png, .jpg)|*.png; *.jpg";
			openFile.Title = "Chọn hình ảnh";
			if(openFile.ShowDialog() == DialogResult.OK)
			{
				pic_Hinhanh.Image = Image.FromFile(openFile.FileName);
				pic_Hinhanh.SizeMode = PictureBoxSizeMode.StretchImage;
			}
		}

		private void gvDanhSach_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
		{
			
			//if (e.Column.FieldName == "Gioitinh")
			//{
			//	// Giả sử giá trị là boolean
			//	bool gioiTinhValue = (bool)e.Value;
			//	e.DisplayText = gioiTinhValue ? "Nam" : "Nữ";
			//}
		}

		private void dtp_Ngaysinh_ValueChanged(object sender, EventArgs e)
		{

		}
	}
}