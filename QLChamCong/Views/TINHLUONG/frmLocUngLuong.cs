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

namespace Views.TINHLUONG
{
    public partial class frmLocUngLuong : DevExpress.XtraEditors.XtraForm
    {
        public frmLocUngLuong()
        {
            InitializeComponent();
        }
        public int thang;
        public int nam;
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

       

        private void btnIn_Click(object sender, EventArgs e)
        {
            thang = int.Parse(cobThang.Text);
            nam = int.Parse(cobNam.Text);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void frmLocUngLuong_Load(object sender, EventArgs e)
        {
            cobThang.Text = DateTime.Now.Month.ToString();
            cobNam.Text = DateTime.Now.Year.ToString();
        }
    }
}