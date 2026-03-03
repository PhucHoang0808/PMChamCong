using Controllers;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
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

namespace Views.ChamCong
{
	public partial class frmBangCongCT : DevExpress.XtraEditors.XtraForm
	{
		public frmBangCongCT()
		{
			InitializeComponent();
		}
		KyCongControllers _kc;
		NhanVienController _nv;
		BangCong_NV_CT_Controllers _bctt;
		private void btnClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}
		void loadCombo()
		{
			cobKyCong.DataSource = _kc.getds();
			cobKyCong.DisplayMember = "Makycong";
			cobKyCong.ValueMember = "Makycong";
		}
		void loadNhanVien()
		{
			searchNhanVien.Properties.DataSource = _nv.getds();
			searchNhanVien.Properties.ValueMember = "Manv";
			searchNhanVien.Properties.DisplayMember = "Tennv";
		}
		private void frmBangCongCT_Load(object sender, EventArgs e)
		{
			_kc = new KyCongControllers();
			_nv = new NhanVienController();
			_bctt = new BangCong_NV_CT_Controllers();
			loadCombo();
			loadNhanVien();
		}

		private void btnIn_Click(object sender, EventArgs e)
		{
			var lst = _bctt.getDetails(int.Parse(cobKyCong.SelectedValue.ToString()), int.Parse(searchNhanVien.EditValue.ToString()));
			rptBangCongCT rpt = new rptBangCongCT(lst);
			rpt.ShowRibbonPreview();
		}
	}
}