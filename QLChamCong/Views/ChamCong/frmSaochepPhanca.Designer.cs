namespace Views.ChamCong
{
    partial class frmSaochepPhanca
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
            this.label5 = new System.Windows.Forms.Label();
            this.BtnFind = new System.Windows.Forms.Button();
            this.lstNV = new System.Windows.Forms.ListView();
            this.cal = new System.Windows.Forms.MonthCalendar();
            this.txtID = new DevExpress.XtraEditors.TextEdit();
            this.button1 = new System.Windows.Forms.Button();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.numWeeksToCopy = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.txtID.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWeeksToCopy)).BeginInit();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(349, 6);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(91, 19);
            this.label5.TabIndex = 30;
            this.label5.Text = "Nhân viên: ";
            // 
            // BtnFind
            // 
            this.BtnFind.Location = new System.Drawing.Point(688, 3);
            this.BtnFind.Name = "BtnFind";
            this.BtnFind.Size = new System.Drawing.Size(75, 26);
            this.BtnFind.TabIndex = 29;
            this.BtnFind.Text = "Tìm";
            this.BtnFind.UseVisualStyleBackColor = true;
            // 
            // lstNV
            // 
            this.lstNV.CheckBoxes = true;
            this.lstNV.FullRowSelect = true;
            this.lstNV.GridLines = true;
            this.lstNV.HideSelection = false;
            this.lstNV.Location = new System.Drawing.Point(437, 29);
            this.lstNV.Name = "lstNV";
            this.lstNV.Size = new System.Drawing.Size(326, 230);
            this.lstNV.TabIndex = 27;
            this.lstNV.UseCompatibleStateImageBehavior = false;
            this.lstNV.View = System.Windows.Forms.View.Details;
            // 
            // cal
            // 
            this.cal.Location = new System.Drawing.Point(24, 6);
            this.cal.Name = "cal";
            this.cal.TabIndex = 24;
            // 
            // txtID
            // 
            this.txtID.EditValue = "Tìm....";
            this.txtID.Location = new System.Drawing.Point(437, 3);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(255, 26);
            this.txtID.TabIndex = 28;
            // 
            // button1
            // 
            this.button1.Image = global::Views.Properties.Resources.exit;
            this.button1.Location = new System.Drawing.Point(405, 325);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(133, 57);
            this.button1.TabIndex = 25;
            this.button1.Text = "Thoát";
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Image = global::Views.Properties.Resources.save30;
            this.btnCapNhat.Location = new System.Drawing.Point(237, 325);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(133, 57);
            this.btnCapNhat.TabIndex = 23;
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCapNhat.UseVisualStyleBackColor = true;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // numWeeksToCopy
            // 
            this.numWeeksToCopy.Location = new System.Drawing.Point(360, 281);
            this.numWeeksToCopy.Name = "numWeeksToCopy";
            this.numWeeksToCopy.Size = new System.Drawing.Size(120, 27);
            this.numWeeksToCopy.TabIndex = 32;
            this.numWeeksToCopy.ValueChanged += new System.EventHandler(this.numWeeksToCopy_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(280, 283);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 19);
            this.label1.TabIndex = 33;
            this.label1.Text = "Số tuần: ";
            // 
            // frmSaochepPhanca
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(776, 394);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numWeeksToCopy);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.BtnFind);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.lstNV);
            this.Controls.Add(this.cal);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnCapNhat);
            this.Name = "frmSaochepPhanca";
            this.Text = "frmSaochepPhanca";
            this.Load += new System.EventHandler(this.frmSaochepPhanca_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txtID.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWeeksToCopy)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button BtnFind;
        private DevExpress.XtraEditors.TextEdit txtID;
        private System.Windows.Forms.ListView lstNV;
        private System.Windows.Forms.MonthCalendar cal;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.NumericUpDown numWeeksToCopy;
        private System.Windows.Forms.Label label1;
    }
}