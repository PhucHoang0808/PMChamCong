namespace Views.ChamCong
{
	partial class frmCapNhatPhanCa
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
			this.cal = new System.Windows.Forms.MonthCalendar();
			this.groupControl3 = new DevExpress.XtraEditors.GroupControl();
			this.lblPhongban = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.lblTennv = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.lblID = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.btnCapNhat = new System.Windows.Forms.Button();
			this.cobCa = new System.Windows.Forms.ComboBox();
			((System.ComponentModel.ISupportInitialize)(this.groupControl3)).BeginInit();
			this.groupControl3.SuspendLayout();
			this.SuspendLayout();
			// 
			// cal
			// 
			this.cal.Location = new System.Drawing.Point(18, 5);
			this.cal.Name = "cal";
			this.cal.TabIndex = 7;
			this.cal.DateSelected += new System.Windows.Forms.DateRangeEventHandler(this.cal_DateSelected);
			// 
			// groupControl3
			// 
			this.groupControl3.Controls.Add(this.lblPhongban);
			this.groupControl3.Controls.Add(this.label4);
			this.groupControl3.Controls.Add(this.lblTennv);
			this.groupControl3.Controls.Add(this.label3);
			this.groupControl3.Controls.Add(this.lblID);
			this.groupControl3.Controls.Add(this.label1);
			this.groupControl3.Location = new System.Drawing.Point(342, 5);
			this.groupControl3.Name = "groupControl3";
			this.groupControl3.Size = new System.Drawing.Size(284, 143);
			this.groupControl3.TabIndex = 11;
			this.groupControl3.Text = "Thông tin nhân viên";
			// 
			// lblPhongban
			// 
			this.lblPhongban.AutoSize = true;
			this.lblPhongban.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.lblPhongban.ForeColor = System.Drawing.Color.Blue;
			this.lblPhongban.Location = new System.Drawing.Point(122, 104);
			this.lblPhongban.Name = "lblPhongban";
			this.lblPhongban.Size = new System.Drawing.Size(60, 19);
			this.lblPhongban.TabIndex = 5;
			this.lblPhongban.Text = "Tenpb";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.label4.ForeColor = System.Drawing.Color.Blue;
			this.label4.Location = new System.Drawing.Point(15, 104);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(101, 19);
			this.label4.TabIndex = 4;
			this.label4.Text = "Phòng ban:";
			// 
			// lblTennv
			// 
			this.lblTennv.AutoSize = true;
			this.lblTennv.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.lblTennv.ForeColor = System.Drawing.Color.Blue;
			this.lblTennv.Location = new System.Drawing.Point(90, 73);
			this.lblTennv.Name = "lblTennv";
			this.lblTennv.Size = new System.Drawing.Size(59, 19);
			this.lblTennv.TabIndex = 3;
			this.lblTennv.Text = "Tennv";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.label3.ForeColor = System.Drawing.Color.Blue;
			this.label3.Location = new System.Drawing.Point(15, 73);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(74, 19);
			this.label3.TabIndex = 2;
			this.label3.Text = "Họ tên: ";
			// 
			// lblID
			// 
			this.lblID.AutoSize = true;
			this.lblID.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.lblID.ForeColor = System.Drawing.Color.Blue;
			this.lblID.Location = new System.Drawing.Point(90, 44);
			this.lblID.Name = "lblID";
			this.lblID.Size = new System.Drawing.Size(39, 19);
			this.lblID.TabIndex = 1;
			this.lblID.Text = "ID: ";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.label1.ForeColor = System.Drawing.Color.Blue;
			this.label1.Location = new System.Drawing.Point(15, 44);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(39, 19);
			this.label1.TabIndex = 0;
			this.label1.Text = "ID: ";
			// 
			// button1
			// 
			this.button1.Image = global::Views.Properties.Resources.exit;
			this.button1.Location = new System.Drawing.Point(493, 201);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(133, 57);
			this.button1.TabIndex = 10;
			this.button1.Text = "Thoát";
			this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			// 
			// btnCapNhat
			// 
			this.btnCapNhat.Image = global::Views.Properties.Resources.save30;
			this.btnCapNhat.Location = new System.Drawing.Point(340, 201);
			this.btnCapNhat.Name = "btnCapNhat";
			this.btnCapNhat.Size = new System.Drawing.Size(133, 57);
			this.btnCapNhat.TabIndex = 6;
			this.btnCapNhat.Text = "Cập nhật";
			this.btnCapNhat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.btnCapNhat.UseVisualStyleBackColor = true;
			this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
			// 
			// cobCa
			// 
			this.cobCa.FormattingEnabled = true;
			this.cobCa.Location = new System.Drawing.Point(342, 168);
			this.cobCa.Name = "cobCa";
			this.cobCa.Size = new System.Drawing.Size(284, 27);
			this.cobCa.TabIndex = 12;
			// 
			// frmCapNhatPhanCa
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(655, 284);
			this.Controls.Add(this.cobCa);
			this.Controls.Add(this.cal);
			this.Controls.Add(this.groupControl3);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.btnCapNhat);
			this.MinimizeBox = false;
			this.Name = "frmCapNhatPhanCa";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Phân ca nhân viên";
			this.Load += new System.EventHandler(this.frmCapNhatPhanCa_Load);
			((System.ComponentModel.ISupportInitialize)(this.groupControl3)).EndInit();
			this.groupControl3.ResumeLayout(false);
			this.groupControl3.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.MonthCalendar cal;
		private DevExpress.XtraEditors.GroupControl groupControl3;
		private System.Windows.Forms.Label lblPhongban;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label lblTennv;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label lblID;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Button btnCapNhat;
		private System.Windows.Forms.ComboBox cobCa;
	}
}