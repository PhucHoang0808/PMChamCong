namespace Views.ChamCong
{
	partial class frmPhanCa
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
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPhanCa));
			this.barDockControl7 = new DevExpress.XtraBars.BarDockControl();
			this.cobThang = new System.Windows.Forms.ComboBox();
			this.cobNam = new System.Windows.Forms.ComboBox();
			this.label2 = new System.Windows.Forms.Label();
			this.gcDanhSach = new DevExpress.XtraGrid.GridControl();
			this.gvDanhSach = new DevExpress.XtraGrid.Views.Grid.GridView();
			this.MAPHANCA = new DevExpress.XtraGrid.Columns.GridColumn();
			this.THANG = new DevExpress.XtraGrid.Columns.GridColumn();
			this.NAM = new DevExpress.XtraGrid.Columns.GridColumn();
			this.TRANGTHAI = new DevExpress.XtraGrid.Columns.GridColumn();
			this.ckStatus = new System.Windows.Forms.CheckBox();
			this.bar5 = new DevExpress.XtraBars.Bar();
			this.barDockControl1 = new DevExpress.XtraBars.BarDockControl();
			this.barDockControl6 = new DevExpress.XtraBars.BarDockControl();
			this.splitContainer1 = new System.Windows.Forms.SplitContainer();
			this.label1 = new System.Windows.Forms.Label();
			this.barDockControl8 = new DevExpress.XtraBars.BarDockControl();
			this.bar6 = new DevExpress.XtraBars.Bar();
			this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
			this.bar3 = new DevExpress.XtraBars.Bar();
			this.btn_Them = new DevExpress.XtraBars.BarButtonItem();
			this.btn_Sua = new DevExpress.XtraBars.BarButtonItem();
			this.btn_Luu = new DevExpress.XtraBars.BarButtonItem();
			this.btn_Huy = new DevExpress.XtraBars.BarButtonItem();
			this.btnIn = new DevExpress.XtraBars.BarButtonItem();
			this.btnView = new DevExpress.XtraBars.BarButtonItem();
			this.btn_Dong = new DevExpress.XtraBars.BarButtonItem();
			this.bar4 = new DevExpress.XtraBars.Bar();
			this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
			this.barButtonItem1 = new DevExpress.XtraBars.BarButtonItem();
			this.btn_Xoa = new DevExpress.XtraBars.BarButtonItem();
			((System.ComponentModel.ISupportInitialize)(this.gcDanhSach)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.gvDanhSach)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
			this.SuspendLayout();
			// 
			// barDockControl7
			// 
			this.barDockControl7.CausesValidation = false;
			this.barDockControl7.Dock = System.Windows.Forms.DockStyle.Top;
			this.barDockControl7.Location = new System.Drawing.Point(0, 34);
			this.barDockControl7.Manager = null;
			this.barDockControl7.Size = new System.Drawing.Size(950, 0);
			// 
			// cobThang
			// 
			this.cobThang.FormattingEnabled = true;
			this.cobThang.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12"});
			this.cobThang.Location = new System.Drawing.Point(361, 20);
			this.cobThang.Name = "cobThang";
			this.cobThang.Size = new System.Drawing.Size(153, 27);
			this.cobThang.TabIndex = 7;
			// 
			// cobNam
			// 
			this.cobNam.FormattingEnabled = true;
			this.cobNam.Items.AddRange(new object[] {
            "2024",
            "2025",
            "2026",
            "2027",
            "2028",
            "2029",
            "2030",
            "2031",
            "2032",
            "2033",
            "2034"});
			this.cobNam.Location = new System.Drawing.Point(90, 20);
			this.cobNam.Name = "cobNam";
			this.cobNam.Size = new System.Drawing.Size(153, 27);
			this.cobNam.TabIndex = 6;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(31, 24);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(53, 19);
			this.label2.TabIndex = 2;
			this.label2.Text = "Năm: ";
			// 
			// gcDanhSach
			// 
			this.gcDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
			this.gcDanhSach.Location = new System.Drawing.Point(0, 0);
			this.gcDanhSach.MainView = this.gvDanhSach;
			this.gcDanhSach.Name = "gcDanhSach";
			this.gcDanhSach.Size = new System.Drawing.Size(950, 368);
			this.gcDanhSach.TabIndex = 0;
			this.gcDanhSach.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvDanhSach});
			// 
			// gvDanhSach
			// 
			this.gvDanhSach.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.MAPHANCA,
            this.THANG,
            this.NAM,
            this.TRANGTHAI});
			this.gvDanhSach.GridControl = this.gcDanhSach;
			this.gvDanhSach.Name = "gvDanhSach";
			this.gvDanhSach.OptionsView.ShowGroupPanel = false;
			this.gvDanhSach.Click += new System.EventHandler(this.gvDanhSach_Click);
			// 
			// MAPHANCA
			// 
			this.MAPHANCA.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.MAPHANCA.AppearanceCell.Options.UseFont = true;
			this.MAPHANCA.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.MAPHANCA.AppearanceHeader.Options.UseFont = true;
			this.MAPHANCA.Caption = "Mã phân ca";
			this.MAPHANCA.FieldName = "MAPHANCA";
			this.MAPHANCA.MinWidth = 30;
			this.MAPHANCA.Name = "MAPHANCA";
			this.MAPHANCA.Visible = true;
			this.MAPHANCA.VisibleIndex = 0;
			this.MAPHANCA.Width = 108;
			// 
			// THANG
			// 
			this.THANG.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.THANG.AppearanceHeader.Options.UseFont = true;
			this.THANG.Caption = "Tháng";
			this.THANG.FieldName = "THANG";
			this.THANG.MinWidth = 30;
			this.THANG.Name = "THANG";
			this.THANG.Visible = true;
			this.THANG.VisibleIndex = 1;
			this.THANG.Width = 99;
			// 
			// NAM
			// 
			this.NAM.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.NAM.AppearanceHeader.Options.UseFont = true;
			this.NAM.Caption = "Năm";
			this.NAM.FieldName = "NAM";
			this.NAM.MinWidth = 30;
			this.NAM.Name = "NAM";
			this.NAM.Visible = true;
			this.NAM.VisibleIndex = 2;
			this.NAM.Width = 96;
			// 
			// TRANGTHAI
			// 
			this.TRANGTHAI.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.TRANGTHAI.AppearanceHeader.Options.UseFont = true;
			this.TRANGTHAI.Caption = "Trạng thái";
			this.TRANGTHAI.FieldName = "TRANGTHAI";
			this.TRANGTHAI.MinWidth = 30;
			this.TRANGTHAI.Name = "TRANGTHAI";
			this.TRANGTHAI.Visible = true;
			this.TRANGTHAI.VisibleIndex = 3;
			this.TRANGTHAI.Width = 132;
			// 
			// ckStatus
			// 
			this.ckStatus.AutoSize = true;
			this.ckStatus.Location = new System.Drawing.Point(553, 22);
			this.ckStatus.Name = "ckStatus";
			this.ckStatus.Size = new System.Drawing.Size(108, 23);
			this.ckStatus.TabIndex = 9;
			this.ckStatus.Text = "Trạng thái";
			this.ckStatus.UseVisualStyleBackColor = true;
			// 
			// bar5
			// 
			this.bar5.BarName = "Main menu";
			this.bar5.DockCol = 0;
			this.bar5.DockRow = 0;
			this.bar5.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
			this.bar5.OptionsBar.MultiLine = true;
			this.bar5.OptionsBar.UseWholeRow = true;
			this.bar5.Text = "Main menu";
			// 
			// barDockControl1
			// 
			this.barDockControl1.CausesValidation = false;
			this.barDockControl1.Dock = System.Windows.Forms.DockStyle.Left;
			this.barDockControl1.Location = new System.Drawing.Point(0, 34);
			this.barDockControl1.Manager = null;
			this.barDockControl1.Size = new System.Drawing.Size(0, 476);
			// 
			// barDockControl6
			// 
			this.barDockControl6.CausesValidation = false;
			this.barDockControl6.Dock = System.Windows.Forms.DockStyle.Right;
			this.barDockControl6.Location = new System.Drawing.Point(950, 34);
			this.barDockControl6.Manager = null;
			this.barDockControl6.Size = new System.Drawing.Size(0, 476);
			// 
			// splitContainer1
			// 
			this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new System.Drawing.Point(0, 34);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
			// 
			// splitContainer1.Panel1
			// 
			this.splitContainer1.Panel1.Controls.Add(this.ckStatus);
			this.splitContainer1.Panel1.Controls.Add(this.cobThang);
			this.splitContainer1.Panel1.Controls.Add(this.cobNam);
			this.splitContainer1.Panel1.Controls.Add(this.label1);
			this.splitContainer1.Panel1.Controls.Add(this.label2);
			this.splitContainer1.Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel1_Paint);
			// 
			// splitContainer1.Panel2
			// 
			this.splitContainer1.Panel2.Controls.Add(this.gcDanhSach);
			this.splitContainer1.Size = new System.Drawing.Size(950, 476);
			this.splitContainer1.SplitterDistance = 104;
			this.splitContainer1.TabIndex = 24;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(290, 24);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(65, 19);
			this.label1.TabIndex = 4;
			this.label1.Text = "Tháng: ";
			// 
			// barDockControl8
			// 
			this.barDockControl8.CausesValidation = false;
			this.barDockControl8.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.barDockControl8.Location = new System.Drawing.Point(0, 510);
			this.barDockControl8.Manager = null;
			this.barDockControl8.Size = new System.Drawing.Size(950, 0);
			// 
			// bar6
			// 
			this.bar6.BarName = "Main menu";
			this.bar6.DockCol = 0;
			this.bar6.DockRow = 0;
			this.bar6.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
			this.bar6.OptionsBar.MultiLine = true;
			this.bar6.OptionsBar.UseWholeRow = true;
			this.bar6.Text = "Main menu";
			// 
			// barManager1
			// 
			this.barManager1.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.bar3,
            this.bar4});
			this.barManager1.DockControls.Add(this.barDockControlTop);
			this.barManager1.DockControls.Add(this.barDockControlBottom);
			this.barManager1.DockControls.Add(this.barDockControlLeft);
			this.barManager1.DockControls.Add(this.barDockControlRight);
			this.barManager1.Form = this;
			this.barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.barButtonItem1,
            this.btn_Them,
            this.btn_Xoa,
            this.btn_Sua,
            this.btn_Luu,
            this.btn_Huy,
            this.btn_Dong,
            this.btnIn,
            this.btnView});
			this.barManager1.MainMenu = this.bar3;
			this.barManager1.MaxItemId = 9;
			this.barManager1.StatusBar = this.bar4;
			// 
			// bar3
			// 
			this.bar3.BarName = "Main menu";
			this.bar3.DockCol = 0;
			this.bar3.DockRow = 0;
			this.bar3.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
			this.bar3.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btn_Them, "", true, true, true, 0, null, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph),
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btn_Sua, "", true, true, true, 0, null, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph),
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btn_Luu, "", true, true, true, 0, null, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph),
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btn_Huy, "", true, true, true, 0, null, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph),
            new DevExpress.XtraBars.LinkPersistInfo(this.btnView, true),
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btn_Dong, "", true, true, true, 0, null, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph)});
			this.bar3.OptionsBar.MultiLine = true;
			this.bar3.OptionsBar.UseWholeRow = true;
			this.bar3.Text = "Main menu";
			// 
			// btn_Them
			// 
			this.btn_Them.Caption = "Thêm";
			this.btn_Them.Id = 1;
			this.btn_Them.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btn_Them.ImageOptions.SvgImage")));
			this.btn_Them.Name = "btn_Them";
			this.btn_Them.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btn_Them_ItemClick);
			// 
			// btn_Sua
			// 
			this.btn_Sua.Caption = "Sửa";
			this.btn_Sua.Id = 3;
			this.btn_Sua.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btn_Sua.ImageOptions.SvgImage")));
			this.btn_Sua.Name = "btn_Sua";
			this.btn_Sua.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btn_Sua_ItemClick);
			// 
			// btn_Luu
			// 
			this.btn_Luu.Caption = "Lưu";
			this.btn_Luu.Id = 4;
			this.btn_Luu.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btn_Luu.ImageOptions.SvgImage")));
			this.btn_Luu.Name = "btn_Luu";
			this.btn_Luu.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btn_Luu_ItemClick);
			// 
			// btn_Huy
			// 
			this.btn_Huy.Caption = "Hủy";
			this.btn_Huy.Id = 5;
			this.btn_Huy.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btn_Huy.ImageOptions.SvgImage")));
			this.btn_Huy.Name = "btn_Huy";
			this.btn_Huy.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btn_Huy_ItemClick);
			// 
			// btnIn
			// 
			this.btnIn.Caption = "In";
			this.btnIn.Id = 7;
			this.btnIn.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btnIn.ImageOptions.SvgImage")));
			this.btnIn.Name = "btnIn";
			this.btnIn.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
			this.btnIn.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnIn_ItemClick);
			// 
			// btnView
			// 
			this.btnView.Caption = "Xem bảng phân ca";
			this.btnView.Id = 8;
			this.btnView.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btnView.ImageOptions.SvgImage")));
			this.btnView.Name = "btnView";
			this.btnView.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
			this.btnView.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnView_ItemClick);
			// 
			// btn_Dong
			// 
			this.btn_Dong.Caption = "Đóng";
			this.btn_Dong.Id = 6;
			this.btn_Dong.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btn_Dong.ImageOptions.SvgImage")));
			this.btn_Dong.Name = "btn_Dong";
			this.btn_Dong.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btn_Dong_ItemClick);
			// 
			// bar4
			// 
			this.bar4.BarName = "Status bar";
			this.bar4.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom;
			this.bar4.DockCol = 0;
			this.bar4.DockRow = 0;
			this.bar4.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom;
			this.bar4.OptionsBar.AllowQuickCustomization = false;
			this.bar4.OptionsBar.DrawDragBorder = false;
			this.bar4.OptionsBar.UseWholeRow = true;
			this.bar4.Text = "Status bar";
			// 
			// barDockControlTop
			// 
			this.barDockControlTop.CausesValidation = false;
			this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
			this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
			this.barDockControlTop.Manager = this.barManager1;
			this.barDockControlTop.Size = new System.Drawing.Size(950, 34);
			// 
			// barDockControlBottom
			// 
			this.barDockControlBottom.CausesValidation = false;
			this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.barDockControlBottom.Location = new System.Drawing.Point(0, 510);
			this.barDockControlBottom.Manager = this.barManager1;
			this.barDockControlBottom.Size = new System.Drawing.Size(950, 20);
			// 
			// barDockControlLeft
			// 
			this.barDockControlLeft.CausesValidation = false;
			this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
			this.barDockControlLeft.Location = new System.Drawing.Point(0, 34);
			this.barDockControlLeft.Manager = this.barManager1;
			this.barDockControlLeft.Size = new System.Drawing.Size(0, 476);
			// 
			// barDockControlRight
			// 
			this.barDockControlRight.CausesValidation = false;
			this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
			this.barDockControlRight.Location = new System.Drawing.Point(950, 34);
			this.barDockControlRight.Manager = this.barManager1;
			this.barDockControlRight.Size = new System.Drawing.Size(0, 476);
			// 
			// barButtonItem1
			// 
			this.barButtonItem1.Caption = "barButtonItem1";
			this.barButtonItem1.Id = 0;
			this.barButtonItem1.Name = "barButtonItem1";
			// 
			// btn_Xoa
			// 
			this.btn_Xoa.Caption = "Xóa";
			this.btn_Xoa.Id = 2;
			this.btn_Xoa.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btn_Xoa.ImageOptions.SvgImage")));
			this.btn_Xoa.Name = "btn_Xoa";
			// 
			// frmPhanCa
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(950, 530);
			this.Controls.Add(this.splitContainer1);
			this.Controls.Add(this.barDockControl7);
			this.Controls.Add(this.barDockControl1);
			this.Controls.Add(this.barDockControl6);
			this.Controls.Add(this.barDockControl8);
			this.Controls.Add(this.barDockControlLeft);
			this.Controls.Add(this.barDockControlRight);
			this.Controls.Add(this.barDockControlBottom);
			this.Controls.Add(this.barDockControlTop);
			this.Name = "frmPhanCa";
			this.Text = "Phân ca";
			this.Load += new System.EventHandler(this.frmPhanCa_Load);
			((System.ComponentModel.ISupportInitialize)(this.gcDanhSach)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.gvDanhSach)).EndInit();
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.PerformLayout();
			this.splitContainer1.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private DevExpress.XtraBars.BarDockControl barDockControl7;
		private System.Windows.Forms.ComboBox cobThang;
		private System.Windows.Forms.ComboBox cobNam;
		private System.Windows.Forms.Label label2;
		private DevExpress.XtraGrid.GridControl gcDanhSach;
		private DevExpress.XtraGrid.Views.Grid.GridView gvDanhSach;
		private DevExpress.XtraGrid.Columns.GridColumn MAPHANCA;
		private DevExpress.XtraGrid.Columns.GridColumn THANG;
		private DevExpress.XtraGrid.Columns.GridColumn NAM;
		private DevExpress.XtraGrid.Columns.GridColumn TRANGTHAI;
		private System.Windows.Forms.CheckBox ckStatus;
		private DevExpress.XtraBars.Bar bar5;
		private DevExpress.XtraBars.BarDockControl barDockControl1;
		private DevExpress.XtraBars.BarDockControl barDockControl6;
		private System.Windows.Forms.SplitContainer splitContainer1;
		private System.Windows.Forms.Label label1;
		private DevExpress.XtraBars.BarDockControl barDockControl8;
		private DevExpress.XtraBars.Bar bar6;
		private DevExpress.XtraBars.BarManager barManager1;
		private DevExpress.XtraBars.Bar bar3;
		private DevExpress.XtraBars.BarButtonItem btn_Them;
		private DevExpress.XtraBars.BarButtonItem btn_Sua;
		private DevExpress.XtraBars.BarButtonItem btn_Luu;
		private DevExpress.XtraBars.BarButtonItem btn_Huy;
		private DevExpress.XtraBars.BarButtonItem btnIn;
		private DevExpress.XtraBars.BarButtonItem btnView;
		private DevExpress.XtraBars.BarButtonItem btn_Dong;
		private DevExpress.XtraBars.Bar bar4;
		private DevExpress.XtraBars.BarDockControl barDockControlTop;
		private DevExpress.XtraBars.BarDockControl barDockControlBottom;
		private DevExpress.XtraBars.BarDockControl barDockControlLeft;
		private DevExpress.XtraBars.BarDockControl barDockControlRight;
		private DevExpress.XtraBars.BarButtonItem barButtonItem1;
		private DevExpress.XtraBars.BarButtonItem btn_Xoa;
	}
}