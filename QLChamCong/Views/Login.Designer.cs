namespace Views
{
	partial class Login
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
			this.txt_pass = new System.Windows.Forms.TextBox();
			this.txt_user = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.btn_login = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// txt_pass
			// 
			this.txt_pass.Location = new System.Drawing.Point(203, 181);
			this.txt_pass.Name = "txt_pass";
			this.txt_pass.PasswordChar = '*';
			this.txt_pass.Size = new System.Drawing.Size(345, 27);
			this.txt_pass.TabIndex = 9;
			// 
			// txt_user
			// 
			this.txt_user.Location = new System.Drawing.Point(203, 132);
			this.txt_user.Name = "txt_user";
			this.txt_user.Size = new System.Drawing.Size(345, 27);
			this.txt_user.TabIndex = 8;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(64, 189);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(87, 19);
			this.label3.TabIndex = 7;
			this.label3.Text = "Password: ";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(64, 135);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(91, 19);
			this.label2.TabIndex = 6;
			this.label2.Text = "Username: ";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(107, 32);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(494, 48);
			this.label1.TabIndex = 5;
			this.label1.Text = "ĐĂNG NHẬP HỆ THỐNG";
			// 
			// btn_login
			// 
			this.btn_login.Location = new System.Drawing.Point(281, 250);
			this.btn_login.Name = "btn_login";
			this.btn_login.Size = new System.Drawing.Size(125, 37);
			this.btn_login.TabIndex = 10;
			this.btn_login.Text = "Login";
			this.btn_login.UseVisualStyleBackColor = true;
			this.btn_login.Click += new System.EventHandler(this.btn_login_Click);
			// 
			// Login
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(738, 334);
			this.Controls.Add(this.btn_login);
			this.Controls.Add(this.txt_pass);
			this.Controls.Add(this.txt_user);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.IconOptions.Image = ((System.Drawing.Image)(resources.GetObject("Login.IconOptions.Image")));
			this.Name = "Login";
			this.Text = "Login";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TextBox txt_pass;
		private System.Windows.Forms.TextBox txt_user;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btn_login;
	}
}