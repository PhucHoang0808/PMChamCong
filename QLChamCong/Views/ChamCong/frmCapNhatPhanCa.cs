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
	public partial class frmCapNhatPhanCa : DevExpress.XtraEditors.XtraForm
	{
		public frmCapNhatPhanCa()
		{
			InitializeComponent();
		}
		LoaiCaControllers _lc;
		public int _manv;
		public string _tennv;
		public int _maphanca;
		public string _ngay;
		public string _tenpb;
		public int _cngay;
		ChiTietPhanCaControllers _ctpc;
		PhanCa_NV_CT_Controllers _bpcct;
		frmPhanCongChiTiet frmPCCT =(frmPhanCongChiTiet) Application.OpenForms["frmPhanCongChiTiet"];
		private void frmCapNhatPhanCa_Load(object sender, EventArgs e)
		{
			_lc = new LoaiCaControllers();
			_ctpc = new ChiTietPhanCaControllers();
			_bpcct = new PhanCa_NV_CT_Controllers();
			lblID.Text = _manv.ToString();
			lblTennv.Text = _tennv;
			lblPhongban.Text = _tenpb;
			string nam = _maphanca.ToString().Substring(0, 4);
			string thang = _maphanca.ToString().Substring(4);
			string ngay = _ngay.Substring(1);
			DateTime d = DateTime.Parse(nam + "-" + thang + "-" + ngay);
			cal.SetDate(d);
			loadCombo();
		}

		public void loadCombo()
		{
			cobCa.DataSource = _lc.getds();
			cobCa.DisplayMember = "TenLC";
			cobCa.ValueMember = "TenLC";
		}

		private void button1_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void btnCapNhat_Click(object sender, EventArgs e)
		{
			try
			{
                string nam = _maphanca.ToString().Substring(0, 4);
                string thang = _maphanca.ToString().Substring(4);
                string cngay = _ngay.Substring(1);
                DateTime d = DateTime.Parse(nam + "-" + thang + "-" + cngay);
                if (cobCa.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui lòng không để trống chấm công và thời gian nghỉ!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                int ngay = cal.SelectionStart.Day;
                string _value = cobCa.SelectedValue.ToString();
                string fieldname = "D" + ngay.ToString();
                var pcct = _ctpc.getItem(_maphanca, _manv);
                if (cal.SelectionRange.Start.Year * 100 + cal.SelectionRange.Start.Month != _maphanca)
                {
                    MessageBox.Show("Vui lòng thực hiện đúng kỳ công!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                ChamCongFunc.execQuery("UPDATE CHITIETPHANCA SET " + fieldname + " = '" + _value + "' WHERE MAPHANCA=" + _maphanca + " AND MANV = " + _manv);
                
                PHANCA_NHANVIEN_CHITIET bcctnv = _bpcct.getItem(_maphanca, _manv, ngay);
                bcctnv.KYHIEU = _value;

                _bpcct.Update(bcctnv);
                _ctpc.Update(pcct);
                frmPCCT.loadBangCong();
            }
			catch(Exception)
			{
                MessageBox.Show("Vui lòng chọn ngày muốn cập nhật!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
            
		}

		private void cal_DateSelected(object sender, DateRangeEventArgs e)
		{
			_cngay = cal.SelectionRange.Start.Day;
		}
	}
}