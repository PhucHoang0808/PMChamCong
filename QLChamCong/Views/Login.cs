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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Controllers;

namespace Views
{
	public partial class Login : DevExpress.XtraEditors.XtraForm
	{
		private LoginController xuly = new LoginController();
		public Login()
		{
			InitializeComponent();
		}

		private void btn_login_Click(object sender, EventArgs e)
		{
			string user = txt_user.Text;
			string pass = txt_pass.Text;
			if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass.ToString()))
			{
				MessageBox.Show("Username or Password is empty.", "Login Errors", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}
			bool isSuccess = xuly.validateLogin(user, int.Parse(pass));
			if(isSuccess == true)
			{
				this.Hide();
				MainForm a = new MainForm();
				a.ShowDialog();
				this.Close();
			}
			else
			{
				MessageBox.Show("Username or Password incorrect!.", "Login Errors", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}