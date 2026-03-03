namespace Views
{
	partial class frmNgachLuong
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNgachLuong));
			this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
			this.bar3 = new DevExpress.XtraBars.Bar();
			this.btn_Them = new DevExpress.XtraBars.BarButtonItem();
			this.btn_Xoa = new DevExpress.XtraBars.BarButtonItem();
			this.btn_Sua = new DevExpress.XtraBars.BarButtonItem();
			this.btn_Luu = new DevExpress.XtraBars.BarButtonItem();
			this.btn_Huy = new DevExpress.XtraBars.BarButtonItem();
			this.btn_Dong = new DevExpress.XtraBars.BarButtonItem();
			this.bar4 = new DevExpress.XtraBars.Bar();
			this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
			this.barButtonItem1 = new DevExpress.XtraBars.BarButtonItem();
			this.splitContainer1 = new System.Windows.Forms.SplitContainer();
			this.txtTenngach = new DevExpress.XtraEditors.TextEdit();
			this.label2 = new System.Windows.Forms.Label();
			this.gcDanhSach = new DevExpress.XtraGrid.GridControl();
			this.gvDanhSach = new DevExpress.XtraGrid.Views.Grid.GridView();
			this.Mangach = new DevExpress.XtraGrid.Columns.GridColumn();
			this.Tenngach = new DevExpress.XtraGrid.Columns.GridColumn();
			this.barDockControl1 = new DevExpress.XtraBars.BarDockControl();
			this.barDockControl2 = new DevExpress.XtraBars.BarDockControl();
			this.barDockControl3 = new DevExpress.XtraBars.BarDockControl();
			this.barDockControl4 = new DevExpress.XtraBars.BarDockControl();
			this.barDockControl5 = new DevExpress.XtraBars.BarDockControl();
			this.barDockControl6 = new DevExpress.XtraBars.BarDockControl();
			this.barDockControl7 = new DevExpress.XtraBars.BarDockControl();
			this.barDockControl8 = new DevExpress.XtraBars.BarDockControl();
			this.txtMangach = new DevExpress.XtraEditors.TextEdit();
			this.label1 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.txtTenngach.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.gcDanhSach)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.gvDanhSach)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.txtMangach.Properties)).BeginInit();
			this.SuspendLayout();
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
            this.btn_Dong});
			this.barManager1.MainMenu = this.bar3;
			this.barManager1.MaxItemId = 7;
			this.barManager1.StatusBar = this.bar4;
			// 
			// bar3
			// 
			this.bar3.BarName = "Main menu";
			this.bar3.DockCol = 0;
			this.bar3.DockRow = 0;
			this.bar3.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
			this.bar3.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btn_Them, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph),
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btn_Xoa, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph),
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btn_Sua, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph),
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btn_Luu, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph),
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btn_Huy, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph),
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btn_Dong, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph)});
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
			// btn_Xoa
			// 
			this.btn_Xoa.Caption = "Xóa";
			this.btn_Xoa.Id = 2;
			this.btn_Xoa.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btn_Xoa.ImageOptions.SvgImage")));
			this.btn_Xoa.Name = "btn_Xoa";
			this.btn_Xoa.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btn_Xoa_ItemClick);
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
			this.barDockControlTop.Size = new System.Drawing.Size(859, 34);
			// 
			// barDockControlBottom
			// 
			this.barDockControlBottom.CausesValidation = false;
			this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.barDockControlBottom.Location = new System.Drawing.Point(0, 497);
			this.barDockControlBottom.Manager = this.barManager1;
			this.barDockControlBottom.Size = new System.Drawing.Size(859, 20);
			// 
			// barDockControlLeft
			// 
			this.barDockControlLeft.CausesValidation = false;
			this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
			this.barDockControlLeft.Location = new System.Drawing.Point(0, 34);
			this.barDockControlLeft.Manager = this.barManager1;
			this.barDockControlLeft.Size = new System.Drawing.Size(0, 463);
			// 
			// barDockControlRight
			// 
			this.barDockControlRight.CausesValidation = false;
			this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
			this.barDockControlRight.Location = new System.Drawing.Point(859, 34);
			this.barDockControlRight.Manager = this.barManager1;
			this.barDockControlRight.Size = new System.Drawing.Size(0, 463);
			// 
			// barButtonItem1
			// 
			this.barButtonItem1.Caption = "barButtonItem1";
			this.barButtonItem1.Id = 0;
			this.barButtonItem1.Name = "barButtonItem1";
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
			this.splitContainer1.Panel1.Controls.Add(this.txtMangach);
			this.splitContainer1.Panel1.Controls.Add(this.label1);
			this.splitContainer1.Panel1.Controls.Add(this.txtTenngach);
			this.splitContainer1.Panel1.Controls.Add(this.label2);
			// 
			// splitContainer1.Panel2
			// 
			this.splitContainer1.Panel2.Controls.Add(this.gcDanhSach);
			this.splitContainer1.Size = new System.Drawing.Size(859, 463);
			this.splitContainer1.SplitterDistance = 82;
			this.splitContainer1.TabIndex = 18;
			// 
			// txtTenngach
			// 
			this.txtTenngach.Location = new System.Drawing.Point(411, 29);
			this.txtTenngach.MenuManager = this.barManager1;
			this.txtTenngach.Name = "txtTenngach";
			this.txtTenngach.Size = new System.Drawing.Size(406, 26);
			this.txtTenngach.TabIndex = 3;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(318, 32);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(89, 19);
			this.label2.TabIndex = 2;
			this.label2.Text = "Tên ngạch:";
			// 
			// gcDanhSach
			// 
			this.gcDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
			this.gcDanhSach.Location = new System.Drawing.Point(0, 0);
			this.gcDanhSach.MainView = this.gvDanhSach;
			this.gcDanhSach.MenuManager = this.barManager1;
			this.gcDanhSach.Name = "gcDanhSach";
			this.gcDanhSach.Size = new System.Drawing.Size(859, 377);
			this.gcDanhSach.TabIndex = 0;
			this.gcDanhSach.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvDanhSach});
			this.gcDanhSach.Click += new System.EventHandler(this.gcDanhSach_Click);
			// 
			// gvDanhSach
			// 
			this.gvDanhSach.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.Mangach,
            this.Tenngach});
			this.gvDanhSach.GridControl = this.gcDanhSach;
			this.gvDanhSach.Name = "gvDanhSach";
			this.gvDanhSach.OptionsView.ShowGroupPanel = false;
			// 
			// Mangach
			// 
			this.Mangach.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.Mangach.AppearanceCell.Options.UseFont = true;
			this.Mangach.Caption = "Mã ngạch";
			this.Mangach.FieldName = "Mangach";
			this.Mangach.MinWidth = 30;
			this.Mangach.Name = "Mangach";
			this.Mangach.Visible = true;
			this.Mangach.VisibleIndex = 0;
			this.Mangach.Width = 190;
			// 
			// Tenngach
			// 
			this.Tenngach.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.Tenngach.AppearanceCell.Options.UseFont = true;
			this.Tenngach.Caption = "Tên ngạch";
			this.Tenngach.FieldName = "Tenngach";
			this.Tenngach.MinWidth = 30;
			this.Tenngach.Name = "Tenngach";
			this.Tenngach.Visible = true;
			this.Tenngach.VisibleIndex = 1;
			this.Tenngach.Width = 633;
			// 
			// barDockControl1
			// 
			this.barDockControl1.CausesValidation = false;
			this.barDockControl1.Dock = System.Windows.Forms.DockStyle.Left;
			this.barDockControl1.Location = new System.Drawing.Point(0, 0);
			this.barDockControl1.Manager = this.barManager1;
			this.barDockControl1.Size = new System.Drawing.Size(0, 517);
			// 
			// barDockControl2
			// 
			this.barDockControl2.CausesValidation = false;
			this.barDockControl2.Dock = System.Windows.Forms.DockStyle.Right;
			this.barDockControl2.Location = new System.Drawing.Point(859, 0);
			this.barDockControl2.Manager = this.barManager1;
			this.barDockControl2.Size = new System.Drawing.Size(0, 517);
			// 
			// barDockControl3
			// 
			this.barDockControl3.CausesValidation = false;
			this.barDockControl3.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.barDockControl3.Location = new System.Drawing.Point(0, 517);
			this.barDockControl3.Manager = this.barManager1;
			this.barDockControl3.Size = new System.Drawing.Size(859, 0);
			// 
			// barDockControl4
			// 
			this.barDockControl4.CausesValidation = false;
			this.barDockControl4.Dock = System.Windows.Forms.DockStyle.Top;
			this.barDockControl4.Location = new System.Drawing.Point(0, 0);
			this.barDockControl4.Manager = this.barManager1;
			this.barDockControl4.Size = new System.Drawing.Size(859, 0);
			// 
			// barDockControl5
			// 
			this.barDockControl5.CausesValidation = false;
			this.barDockControl5.Dock = System.Windows.Forms.DockStyle.Left;
			this.barDockControl5.Location = new System.Drawing.Point(0, 0);
			this.barDockControl5.Manager = this.barManager1;
			this.barDockControl5.Size = new System.Drawing.Size(0, 517);
			// 
			// barDockControl6
			// 
			this.barDockControl6.CausesValidation = false;
			this.barDockControl6.Dock = System.Windows.Forms.DockStyle.Right;
			this.barDockControl6.Location = new System.Drawing.Point(859, 0);
			this.barDockControl6.Manager = this.barManager1;
			this.barDockControl6.Size = new System.Drawing.Size(0, 517);
			// 
			// barDockControl7
			// 
			this.barDockControl7.CausesValidation = false;
			this.barDockControl7.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.barDockControl7.Location = new System.Drawing.Point(0, 517);
			this.barDockControl7.Manager = this.barManager1;
			this.barDockControl7.Size = new System.Drawing.Size(859, 0);
			// 
			// barDockControl8
			// 
			this.barDockControl8.CausesValidation = false;
			this.barDockControl8.Dock = System.Windows.Forms.DockStyle.Top;
			this.barDockControl8.Location = new System.Drawing.Point(0, 0);
			this.barDockControl8.Manager = this.barManager1;
			this.barDockControl8.Size = new System.Drawing.Size(859, 0);
			// 
			// txtMangach
			// 
			this.txtMangach.Location = new System.Drawing.Point(108, 29);
			this.txtMangach.MenuManager = this.barManager1;
			this.txtMangach.Name = "txtMangach";
			this.txtMangach.Size = new System.Drawing.Size(156, 26);
			this.txtMangach.TabIndex = 5;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(19, 32);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(87, 19);
			this.label1.TabIndex = 4;
			this.label1.Text = "Mã ngạch: ";
			// 
			// frmNgachLuong
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(859, 517);
			this.Controls.Add(this.splitContainer1);
			this.Controls.Add(this.barDockControlLeft);
			this.Controls.Add(this.barDockControlRight);
			this.Controls.Add(this.barDockControlBottom);
			this.Controls.Add(this.barDockControlTop);
			this.Controls.Add(this.barDockControl1);
			this.Controls.Add(this.barDockControl2);
			this.Controls.Add(this.barDockControl3);
			this.Controls.Add(this.barDockControl4);
			this.Controls.Add(this.barDockControl5);
			this.Controls.Add(this.barDockControl6);
			this.Controls.Add(this.barDockControl7);
			this.Controls.Add(this.barDockControl8);
			this.Name = "frmNgachLuong";
			this.Text = "Ngạch lương";
			this.Load += new System.EventHandler(this.frmNgachLuong_Load);
			((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.PerformLayout();
			this.splitContainer1.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.txtTenngach.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.gcDanhSach)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.gvDanhSach)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.txtMangach.Properties)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private DevExpress.XtraBars.BarManager barManager1;
		private DevExpress.XtraBars.Bar bar3;
		private DevExpress.XtraBars.BarButtonItem btn_Them;
		private DevExpress.XtraBars.BarButtonItem btn_Xoa;
		private DevExpress.XtraBars.BarButtonItem btn_Sua;
		private DevExpress.XtraBars.BarButtonItem btn_Luu;
		private DevExpress.XtraBars.BarButtonItem btn_Huy;
		private DevExpress.XtraBars.BarButtonItem btn_Dong;
		private DevExpress.XtraBars.Bar bar4;
		private DevExpress.XtraBars.BarDockControl barDockControlTop;
		private DevExpress.XtraBars.BarDockControl barDockControlBottom;
		private DevExpress.XtraBars.BarDockControl barDockControlLeft;
		private DevExpress.XtraBars.BarDockControl barDockControlRight;
		private DevExpress.XtraBars.BarButtonItem barButtonItem1;
		private System.Windows.Forms.SplitContainer splitContainer1;
		private DevExpress.XtraEditors.TextEdit txtTenngach;
		private System.Windows.Forms.Label label2;
		private DevExpress.XtraGrid.GridControl gcDanhSach;
		private DevExpress.XtraGrid.Views.Grid.GridView gvDanhSach;
		private DevExpress.XtraGrid.Columns.GridColumn Mangach;
		private DevExpress.XtraGrid.Columns.GridColumn Tenngach;
		private DevExpress.XtraBars.BarDockControl barDockControl1;
		private DevExpress.XtraBars.BarDockControl barDockControl2;
		private DevExpress.XtraBars.BarDockControl barDockControl3;
		private DevExpress.XtraBars.BarDockControl barDockControl4;
		private DevExpress.XtraBars.BarDockControl barDockControl5;
		private DevExpress.XtraBars.BarDockControl barDockControl6;
		private DevExpress.XtraBars.BarDockControl barDockControl7;
		private DevExpress.XtraBars.BarDockControl barDockControl8;
		private DevExpress.XtraEditors.TextEdit txtMangach;
		private System.Windows.Forms.Label label1;
	}
}