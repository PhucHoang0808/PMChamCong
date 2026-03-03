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
	public partial class frmCapNhatNgayCong : DevExpress.XtraEditors.XtraForm
	{
		public frmCapNhatNgayCong()
		{
			InitializeComponent();
		}
		
		public int _manv;
		public string _tennv;
		public int _makycong;
		public string _ngay;
		public string _tenpb;
		public int _cNgay;
		KyCongChiTietControllers _kcct;
		BangCong_NV_CT_Controllers _bcct_nv;
		frmBangCongChiTiet frmBCCT = (frmBangCongChiTiet)Application.OpenForms["frmBangCongChiTiet"];
		private void frmCapNhatNgayCong_Load(object sender, EventArgs e)
		{
			_bcct_nv = new BangCong_NV_CT_Controllers();
			_kcct = new KyCongChiTietControllers();
			lblID.Text = _manv.ToString();
			lblTennv.Text = _tennv;
			lblPhongban.Text = _tenpb;
			string nam = _makycong.ToString().Substring(0, 4);
			string thang = _makycong.ToString().Substring(4);
			string ngay = _ngay.Substring(1);
			DateTime d = DateTime.Parse(nam + "-" + thang + "-" + ngay);
			cal.SetDate(d);
		}

		private void btnCapNhat_Click(object sender, EventArgs e)
		{

			string nam = _makycong.ToString().Substring(0, 4);
			string thang = _makycong.ToString().Substring(4);
			string cngay = _ngay.Substring(1);
			DateTime d = DateTime.Parse(nam + "-" + thang + "-" + cngay);

			if (rdgChamCong.SelectedIndex == -1 || rdgNgaynghi.SelectedIndex == -1)
			{
				MessageBox.Show("Vui lòng không để trống chấm công và thời gian nghỉ!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			//MessageBox.Show(_manv.ToString() + " - " + _tennv + " - " + _makycong.ToString() + " - " + _ngay);
			string _valueChamCong = rdgChamCong.Properties.Items[rdgChamCong.SelectedIndex].Value.ToString();
			string _valueNgaynghi = rdgNgaynghi.Properties.Items[rdgNgaynghi.SelectedIndex].Value.ToString();
			string fieldname = "D" + d.Day;
			var kcct = _kcct.getItem(_makycong, _manv);
			//double? tongngaycong = kcct.TONGNGAYCONG;
			//double? tongngayphep = kcct.NGAYPHEP;
			//double? tongngaykhongphep = kcct.NGHIKHONGPHEP;
			//double? tongcongle = kcct.CONGNGAYLE;
			//double? tongcongCN = kcct.CONGCHUNHAT;

			if (cal.SelectionRange.Start.Year * 100 + cal.SelectionRange.Start.Month != _makycong)
			{
				MessageBox.Show("Vui lòng thực hiện đúng kỳ công!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			if(cal.SelectionRange.Start == null)
			{
				MessageBox.Show("Vui lòng chọn ngày muốn cập nhật!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}

			
			int ngay = cal.SelectionStart.Day;
			BANGCONG_NHANVIEN_CHITIET bcctnv = _bcct_nv.getItem(_makycong, _manv, ngay);
			bcctnv.KYHIEU = _valueChamCong;
			
			//double tongKhongngayphep = _bcct_nv.tongNgayKhongPhep(_makycong, _manv);

			if (cal.SelectionStart.DayOfWeek == DayOfWeek.Sunday)
			{
				if(_valueNgaynghi == "NN")
				{
					bcctnv.CONGCHUNHAT = 1;
					bcctnv.NGAYCONG = 0;
				}
				else
				{
					bcctnv.CONGCHUNHAT = 0.5;
					bcctnv.NGAYCONG = 0;
				}
			}
			else
			{
				bcctnv.KYHIEU = _valueChamCong;
				switch (_valueChamCong)
				{
					case "P":
						if (_valueNgaynghi == "NN")
						{
							bcctnv.NGAYPHEP = 1;
							bcctnv.NGAYCONG = 0;

						}
						else
						{
							bcctnv.NGAYPHEP = 0.5;
							bcctnv.NGAYCONG = 0.5;

						}



						break;
					case "CT":
						if (_valueNgaynghi == "NN")
						{
							bcctnv.NGAYCONG = 1;
						}
						else
						{
							bcctnv.NGAYPHEP = 0.5;
							bcctnv.NGAYCONG = 0.5;
						}
						break;
					case "VR":
						if (_valueNgaynghi == "NN")
						{
							bcctnv.NGAYKHONGPHEP = 1;
							bcctnv.NGAYCONG = 0;
						}
						else
						{
							bcctnv.NGAYKHONGPHEP = 0.5;
							bcctnv.NGAYCONG = 0.5;
						}
						break;
					case "V":
						if (_valueNgaynghi == "NN")
						{
							bcctnv.NGAYKHONGPHEP = 1;
							bcctnv.NGAYCONG = 0;
						}
						else
						{
							bcctnv.NGAYKHONGPHEP = 0.5;
							bcctnv.NGAYCONG = 0.5;
						}
						break;
					default:
						break;
				}
			}
			

			_bcct_nv.Update(bcctnv);
			ChamCongFunc.execQuery("UPDATE KYCONGCHITIET SET " + fieldname + " = '" + bcctnv.KYHIEU + "' WHERE MAKYCONG=" + _makycong + " AND MANV = " + _manv);

			//double tongNgayCong = _bcct_nv.tongNgayCong(_makycong, _manv);
			//double tongngayphep = _bcct_nv.tongNgayPhep(_makycong, _manv);
			//double tongngaykhongphep = _bcct_nv.tongNgayKhongPhep(_makycong, _manv);
			//double tongCongLe = _bcct_nv.tongCongLe(_makycong, _manv);
			//double tongCongCN = _bcct_nv.tongCongCN(_makycong, _manv);
			//if (tongngayphep > 12)
			//{
			//	MessageBox.Show("Vượt quá số ngày nghỉ phép được nhận!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
			//	return;
			//}
			//kcct.TONGNGAYCONG = tongNgayCong;
			//kcct.NGAYPHEP = tongngayphep;
			//kcct.NGHIKHONGPHEP = tongngaykhongphep;
			//kcct.CONGCHUNHAT = tongCongCN;
			//kcct.CONGNGAYLE = tongCongLe;
			//_kcct.Update(kcct);
			//frmBCCT.loadBangCong();
			this.Close();
		}

		private void button1_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void cal_DateSelected(object sender, DateRangeEventArgs e)
		{
			_cNgay = cal.SelectionRange.Start.Day;
		}
	}
}