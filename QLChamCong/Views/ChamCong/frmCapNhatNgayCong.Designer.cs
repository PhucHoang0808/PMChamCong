namespace Views.ChamCong
{
	partial class frmCapNhatNgayCong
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
			this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
			this.groupControl2 = new DevExpress.XtraEditors.GroupControl();
			this.groupControl3 = new DevExpress.XtraEditors.GroupControl();
			this.button1 = new System.Windows.Forms.Button();
			this.btnCapNhat = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.lblID = new System.Windows.Forms.Label();
			this.lblTennv = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.lblPhongban = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.rdgChamCong = new DevExpress.XtraEditors.RadioGroup();
			this.rdgNgaynghi = new DevExpress.XtraEditors.RadioGroup();
			((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
			this.groupControl1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.groupControl2)).BeginInit();
			this.groupControl2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.groupControl3)).BeginInit();
			this.groupControl3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.rdgChamCong.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.rdgNgaynghi.Properties)).BeginInit();
			this.SuspendLayout();
			// 
			// cal
			// 
			this.cal.Location = new System.Drawing.Point(8, 1);
			this.cal.Name = "cal";
			this.cal.TabIndex = 1;
			this.cal.DateSelected += new System.Windows.Forms.DateRangeEventHandler(this.cal_DateSelected);
			// 
			// groupControl1
			// 
			this.groupControl1.Controls.Add(this.rdgChamCong);
			this.groupControl1.Location = new System.Drawing.Point(351, 1);
			this.groupControl1.Name = "groupControl1";
			this.groupControl1.Size = new System.Drawing.Size(286, 251);
			this.groupControl1.TabIndex = 2;
			this.groupControl1.Text = "Chấm công";
			// 
			// groupControl2
			// 
			this.groupControl2.Controls.Add(this.rdgNgaynghi);
			this.groupControl2.Location = new System.Drawing.Point(351, 280);
			this.groupControl2.Name = "groupControl2";
			this.groupControl2.Size = new System.Drawing.Size(286, 134);
			this.groupControl2.TabIndex = 3;
			this.groupControl2.Text = "Thời gian nghỉ";
			// 
			// groupControl3
			// 
			this.groupControl3.Controls.Add(this.lblPhongban);
			this.groupControl3.Controls.Add(this.label4);
			this.groupControl3.Controls.Add(this.lblTennv);
			this.groupControl3.Controls.Add(this.label3);
			this.groupControl3.Controls.Add(this.lblID);
			this.groupControl3.Controls.Add(this.label1);
			this.groupControl3.Location = new System.Drawing.Point(12, 280);
			this.groupControl3.Name = "groupControl3";
			this.groupControl3.Size = new System.Drawing.Size(308, 197);
			this.groupControl3.TabIndex = 5;
			this.groupControl3.Text = "Thông tin nhân viên";
			// 
			// button1
			// 
			this.button1.Image = global::Views.Properties.Resources.exit;
			this.button1.Location = new System.Drawing.Point(504, 420);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(133, 57);
			this.button1.TabIndex = 4;
			this.button1.Text = "Thoát";
			this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			// 
			// btnCapNhat
			// 
			this.btnCapNhat.Image = global::Views.Properties.Resources.save30;
			this.btnCapNhat.Location = new System.Drawing.Point(351, 420);
			this.btnCapNhat.Name = "btnCapNhat";
			this.btnCapNhat.Size = new System.Drawing.Size(133, 57);
			this.btnCapNhat.TabIndex = 0;
			this.btnCapNhat.Text = "Cập nhật";
			this.btnCapNhat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.btnCapNhat.UseVisualStyleBackColor = true;
			this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.label1.ForeColor = System.Drawing.Color.Blue;
			this.label1.Location = new System.Drawing.Point(15, 51);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(39, 19);
			this.label1.TabIndex = 0;
			this.label1.Text = "ID: ";
			// 
			// lblID
			// 
			this.lblID.AutoSize = true;
			this.lblID.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.lblID.ForeColor = System.Drawing.Color.Blue;
			this.lblID.Location = new System.Drawing.Point(90, 51);
			this.lblID.Name = "lblID";
			this.lblID.Size = new System.Drawing.Size(39, 19);
			this.lblID.TabIndex = 1;
			this.lblID.Text = "ID: ";
			// 
			// lblTennv
			// 
			this.lblTennv.AutoSize = true;
			this.lblTennv.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.lblTennv.ForeColor = System.Drawing.Color.Blue;
			this.lblTennv.Location = new System.Drawing.Point(90, 89);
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
			this.label3.Location = new System.Drawing.Point(15, 89);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(74, 19);
			this.label3.TabIndex = 2;
			this.label3.Text = "Họ tên: ";
			// 
			// lblPhongban
			// 
			this.lblPhongban.AutoSize = true;
			this.lblPhongban.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.lblPhongban.ForeColor = System.Drawing.Color.Blue;
			this.lblPhongban.Location = new System.Drawing.Point(122, 125);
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
			this.label4.Location = new System.Drawing.Point(15, 125);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(101, 19);
			this.label4.TabIndex = 4;
			this.label4.Text = "Phòng ban:";
			// 
			// rdgChamCong
			// 
			this.rdgChamCong.Dock = System.Windows.Forms.DockStyle.Fill;
			this.rdgChamCong.Location = new System.Drawing.Point(2, 34);
			this.rdgChamCong.Name = "rdgChamCong";
			this.rdgChamCong.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem("P", "Nghỉ phép"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem("V", "Vắng"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem("VR", "Việc riêng"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem("CT", "Công tác")});
			this.rdgChamCong.Size = new System.Drawing.Size(282, 215);
			this.rdgChamCong.TabIndex = 0;
			// 
			// rdgNgaynghi
			// 
			this.rdgNgaynghi.Dock = System.Windows.Forms.DockStyle.Fill;
			this.rdgNgaynghi.Location = new System.Drawing.Point(2, 34);
			this.rdgNgaynghi.Name = "rdgNgaynghi";
			this.rdgNgaynghi.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem("S", "Sáng"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem("C", "Chiều"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem("NN", "Nguyên ngày")});
			this.rdgNgaynghi.Size = new System.Drawing.Size(282, 98);
			this.rdgNgaynghi.TabIndex = 0;
			// 
			// frmCapNhatNgayCong
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(707, 489);
			this.Controls.Add(this.groupControl3);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.groupControl2);
			this.Controls.Add(this.groupControl1);
			this.Controls.Add(this.cal);
			this.Controls.Add(this.btnCapNhat);
			this.Name = "frmCapNhatNgayCong";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Cập nhật ngày công";
			this.Load += new System.EventHandler(this.frmCapNhatNgayCong_Load);
			((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
			this.groupControl1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.groupControl2)).EndInit();
			this.groupControl2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.groupControl3)).EndInit();
			this.groupControl3.ResumeLayout(false);
			this.groupControl3.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.rdgChamCong.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.rdgNgaynghi.Properties)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button btnCapNhat;
		private System.Windows.Forms.MonthCalendar cal;
		private DevExpress.XtraEditors.GroupControl groupControl1;
		private DevExpress.XtraEditors.GroupControl groupControl2;
		private System.Windows.Forms.Button button1;
		private DevExpress.XtraEditors.GroupControl groupControl3;
		private System.Windows.Forms.Label lblID;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label lblTennv;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label lblPhongban;
		private System.Windows.Forms.Label label4;
		private DevExpress.XtraEditors.RadioGroup rdgChamCong;
		private DevExpress.XtraEditors.RadioGroup rdgNgaynghi;
	}
}