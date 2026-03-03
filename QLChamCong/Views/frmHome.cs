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
using Controllers;

namespace Views
{
	public partial class frmHome : DevExpress.XtraEditors.XtraForm
	{
		public frmHome()
		{
			InitializeComponent();
		}
		BangCong_NV_CT_Controllers _bctt;
		private void frmHome_Load(object sender, EventArgs e)
		{
			_bctt = new BangCong_NV_CT_Controllers();
			DateTime ngay = DateTime.Now;
			lbl_CIDung.Text = _bctt.GetCIDung().ToString();
			lbl_CITre.Text = _bctt.GetCITre().ToString();
			lbl_CIQuen.Text = _bctt.GetCIQuen().ToString();
			lbl_CODung.Text = _bctt.GetCODung().ToString();
			lbl_COTre.Text = _bctt.GetCOSom().ToString();
			lbl_COQuen.Text = _bctt.GetCOQuen().ToString();

            lblVaoCa.Text = _bctt.GetCIDung().ToString();
            lblDimuon.Text = _bctt.GetCITre().ToString();
            lblChuavao.Text = _bctt.GetCIQuen().ToString();
            lblPhep.Text = _bctt.getPhep().ToString();
            lblKPhep.Text = _bctt.getKOPhep().ToString();
            lblCT.Text = _bctt.getCT().ToString();
        }
	}
}