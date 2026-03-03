namespace CheckInNhanVien
{
	partial class Form1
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
			this.picCam = new System.Windows.Forms.PictureBox();
			this.btnCheckIn = new System.Windows.Forms.Button();
			this.btnCheckOut = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.picCam)).BeginInit();
			this.SuspendLayout();
			// 
			// picCam
			// 
			this.picCam.Location = new System.Drawing.Point(12, 12);
			this.picCam.Name = "picCam";
			this.picCam.Size = new System.Drawing.Size(801, 516);
			this.picCam.TabIndex = 0;
			this.picCam.TabStop = false;
			// 
			// btnCheckIn
			// 
			this.btnCheckIn.Location = new System.Drawing.Point(93, 568);
			this.btnCheckIn.Name = "btnCheckIn";
			this.btnCheckIn.Size = new System.Drawing.Size(215, 57);
			this.btnCheckIn.TabIndex = 1;
			this.btnCheckIn.Text = "Vào làm";
			this.btnCheckIn.UseVisualStyleBackColor = true;
			this.btnCheckIn.Click += new System.EventHandler(this.btnCheckIn_Click);
			// 
			// btnCheckOut
			// 
			this.btnCheckOut.Location = new System.Drawing.Point(488, 568);
			this.btnCheckOut.Name = "btnCheckOut";
			this.btnCheckOut.Size = new System.Drawing.Size(215, 57);
			this.btnCheckOut.TabIndex = 2;
			this.btnCheckOut.Text = "Ra về";
			this.btnCheckOut.UseVisualStyleBackColor = true;
			this.btnCheckOut.Click += new System.EventHandler(this.btnCheckOut_Click);
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(830, 641);
			this.Controls.Add(this.btnCheckOut);
			this.Controls.Add(this.btnCheckIn);
			this.Controls.Add(this.picCam);
			this.Name = "Form1";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "CHẤM CÔNG NHÂN VIÊN";
			this.Load += new System.EventHandler(this.Form1_Load);
			((System.ComponentModel.ISupportInitialize)(this.picCam)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.PictureBox picCam;
		private System.Windows.Forms.Button btnCheckIn;
		private System.Windows.Forms.Button btnCheckOut;
	}
}

