namespace Views.TINHLUONG
{
	partial class frmTangCa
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTangCa));
			this.bar1 = new DevExpress.XtraBars.Bar();
			this.Sogio = new DevExpress.XtraGrid.Columns.GridColumn();
			this.Ngaydk = new DevExpress.XtraGrid.Columns.GridColumn();
			this.gcDanhSach = new DevExpress.XtraGrid.GridControl();
			this.gvDanhSach = new DevExpress.XtraGrid.Views.Grid.GridView();
			this.IDTangCa = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colTennv = new DevExpress.XtraGrid.Columns.GridColumn();
			this.TenLC = new DevExpress.XtraGrid.Columns.GridColumn();
			this.Ghichu = new DevExpress.XtraGrid.Columns.GridColumn();
			this.Sotien = new DevExpress.XtraGrid.Columns.GridColumn();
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
			this.dtpNgay = new System.Windows.Forms.DateTimePicker();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.spinSogio = new DevExpress.XtraEditors.SpinEdit();
			this.cobLoaiCa = new System.Windows.Forms.ComboBox();
			this.label3 = new System.Windows.Forms.Label();
			this.searchNhanVien = new DevExpress.XtraEditors.SearchLookUpEdit();
			this.searchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
			this.Manv = new DevExpress.XtraGrid.Columns.GridColumn();
			this.Tennv = new DevExpress.XtraGrid.Columns.GridColumn();
			this.label1 = new System.Windows.Forms.Label();
			this.txtGhichu = new DevExpress.XtraEditors.TextEdit();
			this.label2 = new System.Windows.Forms.Label();
			this.barDockControl3 = new DevExpress.XtraBars.BarDockControl();
			this.bar2 = new DevExpress.XtraBars.Bar();
			this.barDockControl1 = new DevExpress.XtraBars.BarDockControl();
			this.barDockControl2 = new DevExpress.XtraBars.BarDockControl();
			this.barDockControl4 = new DevExpress.XtraBars.BarDockControl();
			((System.ComponentModel.ISupportInitialize)(this.gcDanhSach)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.gvDanhSach)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.spinSogio.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.searchNhanVien.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit1View)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.txtGhichu.Properties)).BeginInit();
			this.SuspendLayout();
			// 
			// bar1
			// 
			this.bar1.BarName = "Main menu";
			this.bar1.DockCol = 0;
			this.bar1.DockRow = 0;
			this.bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
			this.bar1.OptionsBar.MultiLine = true;
			this.bar1.OptionsBar.UseWholeRow = true;
			this.bar1.Text = "Main menu";
			// 
			// Sogio
			// 
			this.Sogio.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.Sogio.AppearanceHeader.Options.UseFont = true;
			this.Sogio.Caption = "Số giờ";
			this.Sogio.FieldName = "Sogio";
			this.Sogio.MinWidth = 30;
			this.Sogio.Name = "Sogio";
			this.Sogio.Visible = true;
			this.Sogio.VisibleIndex = 3;
			this.Sogio.Width = 85;
			// 
			// Ngaydk
			// 
			this.Ngaydk.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.Ngaydk.AppearanceHeader.Options.UseFont = true;
			this.Ngaydk.Caption = "Ngày tăng ca";
			this.Ngaydk.DisplayFormat.FormatString = "dd/MM/yyyy";
			this.Ngaydk.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			this.Ngaydk.FieldName = "Ngaydk";
			this.Ngaydk.MinWidth = 30;
			this.Ngaydk.Name = "Ngaydk";
			this.Ngaydk.Visible = true;
			this.Ngaydk.VisibleIndex = 5;
			this.Ngaydk.Width = 171;
			// 
			// gcDanhSach
			// 
			this.gcDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
			this.gcDanhSach.Location = new System.Drawing.Point(0, 0);
			this.gcDanhSach.MainView = this.gvDanhSach;
			this.gcDanhSach.MenuManager = this.barManager1;
			this.gcDanhSach.Name = "gcDanhSach";
			this.gcDanhSach.Size = new System.Drawing.Size(974, 346);
			this.gcDanhSach.TabIndex = 0;
			this.gcDanhSach.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvDanhSach});
			// 
			// gvDanhSach
			// 
			this.gvDanhSach.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.IDTangCa,
            this.colTennv,
            this.TenLC,
            this.Sogio,
            this.Ngaydk,
            this.Ghichu,
            this.Sotien});
			this.gvDanhSach.GridControl = this.gcDanhSach;
			this.gvDanhSach.Name = "gvDanhSach";
			this.gvDanhSach.OptionsView.ShowGroupPanel = false;
			this.gvDanhSach.Click += new System.EventHandler(this.gvDanhSach_Click);
			// 
			// IDTangCa
			// 
			this.IDTangCa.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.IDTangCa.AppearanceCell.Options.UseFont = true;
			this.IDTangCa.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.IDTangCa.AppearanceHeader.Options.UseFont = true;
			this.IDTangCa.Caption = "ID";
			this.IDTangCa.FieldName = "IDTangCa";
			this.IDTangCa.MinWidth = 30;
			this.IDTangCa.Name = "IDTangCa";
			this.IDTangCa.Visible = true;
			this.IDTangCa.VisibleIndex = 0;
			this.IDTangCa.Width = 114;
			// 
			// colTennv
			// 
			this.colTennv.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.colTennv.AppearanceCell.Options.UseFont = true;
			this.colTennv.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.colTennv.AppearanceHeader.Options.UseFont = true;
			this.colTennv.Caption = "Nhân viên";
			this.colTennv.FieldName = "Tennv";
			this.colTennv.MaxWidth = 200;
			this.colTennv.MinWidth = 200;
			this.colTennv.Name = "colTennv";
			this.colTennv.Visible = true;
			this.colTennv.VisibleIndex = 1;
			this.colTennv.Width = 200;
			// 
			// TenLC
			// 
			this.TenLC.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.TenLC.AppearanceHeader.Options.UseFont = true;
			this.TenLC.Caption = "Loại ca";
			this.TenLC.FieldName = "TenLC";
			this.TenLC.MinWidth = 30;
			this.TenLC.Name = "TenLC";
			this.TenLC.Visible = true;
			this.TenLC.VisibleIndex = 2;
			this.TenLC.Width = 93;
			// 
			// Ghichu
			// 
			this.Ghichu.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.Ghichu.AppearanceHeader.Options.UseFont = true;
			this.Ghichu.Caption = "Ghi chú";
			this.Ghichu.FieldName = "Ghichu";
			this.Ghichu.MinWidth = 30;
			this.Ghichu.Name = "Ghichu";
			this.Ghichu.Visible = true;
			this.Ghichu.VisibleIndex = 6;
			this.Ghichu.Width = 161;
			// 
			// Sotien
			// 
			this.Sotien.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.Sotien.AppearanceHeader.Options.UseFont = true;
			this.Sotien.Caption = "Số tiền";
			this.Sotien.DisplayFormat.FormatString = "n0";
			this.Sotien.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			this.Sotien.FieldName = "Sotien";
			this.Sotien.MinWidth = 30;
			this.Sotien.Name = "Sotien";
			this.Sotien.Visible = true;
			this.Sotien.VisibleIndex = 4;
			this.Sotien.Width = 114;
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
			this.barDockControlTop.Size = new System.Drawing.Size(974, 34);
			// 
			// barDockControlBottom
			// 
			this.barDockControlBottom.CausesValidation = false;
			this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.barDockControlBottom.Location = new System.Drawing.Point(0, 486);
			this.barDockControlBottom.Manager = this.barManager1;
			this.barDockControlBottom.Size = new System.Drawing.Size(974, 20);
			// 
			// barDockControlLeft
			// 
			this.barDockControlLeft.CausesValidation = false;
			this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
			this.barDockControlLeft.Location = new System.Drawing.Point(0, 34);
			this.barDockControlLeft.Manager = this.barManager1;
			this.barDockControlLeft.Size = new System.Drawing.Size(0, 452);
			// 
			// barDockControlRight
			// 
			this.barDockControlRight.CausesValidation = false;
			this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
			this.barDockControlRight.Location = new System.Drawing.Point(974, 34);
			this.barDockControlRight.Manager = this.barManager1;
			this.barDockControlRight.Size = new System.Drawing.Size(0, 452);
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
			this.splitContainer1.Panel1.Controls.Add(this.dtpNgay);
			this.splitContainer1.Panel1.Controls.Add(this.label5);
			this.splitContainer1.Panel1.Controls.Add(this.label4);
			this.splitContainer1.Panel1.Controls.Add(this.spinSogio);
			this.splitContainer1.Panel1.Controls.Add(this.cobLoaiCa);
			this.splitContainer1.Panel1.Controls.Add(this.label3);
			this.splitContainer1.Panel1.Controls.Add(this.searchNhanVien);
			this.splitContainer1.Panel1.Controls.Add(this.label1);
			this.splitContainer1.Panel1.Controls.Add(this.txtGhichu);
			this.splitContainer1.Panel1.Controls.Add(this.label2);
			// 
			// splitContainer1.Panel2
			// 
			this.splitContainer1.Panel2.Controls.Add(this.gcDanhSach);
			this.splitContainer1.Size = new System.Drawing.Size(974, 452);
			this.splitContainer1.SplitterDistance = 102;
			this.splitContainer1.TabIndex = 19;
			// 
			// dtpNgay
			// 
			this.dtpNgay.CustomFormat = "dd/MM/yyyy";
			this.dtpNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpNgay.Location = new System.Drawing.Point(113, 54);
			this.dtpNgay.Name = "dtpNgay";
			this.dtpNgay.Size = new System.Drawing.Size(253, 27);
			this.dtpNgay.TabIndex = 11;
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(16, 58);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(56, 19);
			this.label5.TabIndex = 10;
			this.label5.Text = "Ngày: ";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(703, 16);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(65, 19);
			this.label4.TabIndex = 9;
			this.label4.Text = "Số giờ: ";
			// 
			// spinSogio
			// 
			this.spinSogio.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
			this.spinSogio.Enabled = false;
			this.spinSogio.Location = new System.Drawing.Point(773, 11);
			this.spinSogio.MenuManager = this.barManager1;
			this.spinSogio.Name = "spinSogio";
			this.spinSogio.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
			this.spinSogio.Size = new System.Drawing.Size(118, 28);
			this.spinSogio.TabIndex = 8;
			// 
			// cobLoaiCa
			// 
			this.cobLoaiCa.FormattingEnabled = true;
			this.cobLoaiCa.Location = new System.Drawing.Point(476, 12);
			this.cobLoaiCa.Name = "cobLoaiCa";
			this.cobLoaiCa.Size = new System.Drawing.Size(197, 27);
			this.cobLoaiCa.TabIndex = 7;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(393, 16);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(69, 19);
			this.label3.TabIndex = 6;
			this.label3.Text = "Loại ca: ";
			// 
			// searchNhanVien
			// 
			this.searchNhanVien.Location = new System.Drawing.Point(113, 12);
			this.searchNhanVien.MenuManager = this.barManager1;
			this.searchNhanVien.Name = "searchNhanVien";
			this.searchNhanVien.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
			this.searchNhanVien.Properties.PopupView = this.searchLookUpEdit1View;
			this.searchNhanVien.Size = new System.Drawing.Size(253, 26);
			this.searchNhanVien.TabIndex = 5;
			// 
			// searchLookUpEdit1View
			// 
			this.searchLookUpEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.Manv,
            this.Tennv});
			this.searchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
			this.searchLookUpEdit1View.Name = "searchLookUpEdit1View";
			this.searchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
			this.searchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
			// 
			// Manv
			// 
			this.Manv.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.Manv.AppearanceCell.Options.UseFont = true;
			this.Manv.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.Manv.AppearanceHeader.Options.UseFont = true;
			this.Manv.Caption = "ID";
			this.Manv.FieldName = "Manv";
			this.Manv.MaxWidth = 50;
			this.Manv.MinWidth = 50;
			this.Manv.Name = "Manv";
			this.Manv.Visible = true;
			this.Manv.VisibleIndex = 0;
			this.Manv.Width = 50;
			// 
			// Tennv
			// 
			this.Tennv.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.Tennv.AppearanceCell.Options.UseFont = true;
			this.Tennv.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.Tennv.AppearanceHeader.Options.UseFont = true;
			this.Tennv.Caption = "Nhân viên";
			this.Tennv.FieldName = "Tennv";
			this.Tennv.Name = "Tennv";
			this.Tennv.Visible = true;
			this.Tennv.VisibleIndex = 1;
			this.Tennv.Width = 316;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(16, 16);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(91, 19);
			this.label1.TabIndex = 4;
			this.label1.Text = "Nhân viên: ";
			// 
			// txtGhichu
			// 
			this.txtGhichu.Location = new System.Drawing.Point(476, 54);
			this.txtGhichu.MenuManager = this.barManager1;
			this.txtGhichu.Name = "txtGhichu";
			this.txtGhichu.Size = new System.Drawing.Size(415, 26);
			this.txtGhichu.TabIndex = 3;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(393, 58);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(69, 19);
			this.label2.TabIndex = 2;
			this.label2.Text = "Ghi chú:";
			// 
			// barDockControl3
			// 
			this.barDockControl3.CausesValidation = false;
			this.barDockControl3.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.barDockControl3.Location = new System.Drawing.Point(0, 486);
			this.barDockControl3.Manager = this.barManager1;
			this.barDockControl3.Size = new System.Drawing.Size(974, 0);
			// 
			// bar2
			// 
			this.bar2.BarName = "Main menu";
			this.bar2.DockCol = 0;
			this.bar2.DockRow = 0;
			this.bar2.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
			this.bar2.OptionsBar.MultiLine = true;
			this.bar2.OptionsBar.UseWholeRow = true;
			this.bar2.Text = "Main menu";
			// 
			// barDockControl1
			// 
			this.barDockControl1.CausesValidation = false;
			this.barDockControl1.Dock = System.Windows.Forms.DockStyle.Left;
			this.barDockControl1.Location = new System.Drawing.Point(0, 34);
			this.barDockControl1.Manager = this.barManager1;
			this.barDockControl1.Size = new System.Drawing.Size(0, 452);
			// 
			// barDockControl2
			// 
			this.barDockControl2.CausesValidation = false;
			this.barDockControl2.Dock = System.Windows.Forms.DockStyle.Right;
			this.barDockControl2.Location = new System.Drawing.Point(974, 34);
			this.barDockControl2.Manager = this.barManager1;
			this.barDockControl2.Size = new System.Drawing.Size(0, 452);
			// 
			// barDockControl4
			// 
			this.barDockControl4.CausesValidation = false;
			this.barDockControl4.Dock = System.Windows.Forms.DockStyle.Top;
			this.barDockControl4.Location = new System.Drawing.Point(0, 34);
			this.barDockControl4.Manager = this.barManager1;
			this.barDockControl4.Size = new System.Drawing.Size(974, 0);
			// 
			// frmTangCa
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(974, 506);
			this.Controls.Add(this.splitContainer1);
			this.Controls.Add(this.barDockControl3);
			this.Controls.Add(this.barDockControl1);
			this.Controls.Add(this.barDockControl2);
			this.Controls.Add(this.barDockControl4);
			this.Controls.Add(this.barDockControlLeft);
			this.Controls.Add(this.barDockControlRight);
			this.Controls.Add(this.barDockControlBottom);
			this.Controls.Add(this.barDockControlTop);
			this.Name = "frmTangCa";
			this.Text = "Tăng ca";
			this.Load += new System.EventHandler(this.frmTangCa_Load);
			((System.ComponentModel.ISupportInitialize)(this.gcDanhSach)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.gvDanhSach)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.PerformLayout();
			this.splitContainer1.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.spinSogio.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.searchNhanVien.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit1View)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.txtGhichu.Properties)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private DevExpress.XtraBars.Bar bar1;
		private DevExpress.XtraGrid.Columns.GridColumn Sogio;
		private DevExpress.XtraGrid.Columns.GridColumn Ngaydk;
		private DevExpress.XtraGrid.GridControl gcDanhSach;
		private DevExpress.XtraGrid.Views.Grid.GridView gvDanhSach;
		private DevExpress.XtraGrid.Columns.GridColumn IDTangCa;
		private DevExpress.XtraGrid.Columns.GridColumn colTennv;
		private DevExpress.XtraGrid.Columns.GridColumn TenLC;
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
		private System.Windows.Forms.SplitContainer splitContainer1;
		private System.Windows.Forms.Label label4;
		private DevExpress.XtraEditors.SpinEdit spinSogio;
		private System.Windows.Forms.ComboBox cobLoaiCa;
		private System.Windows.Forms.Label label3;
		private DevExpress.XtraEditors.SearchLookUpEdit searchNhanVien;
		private DevExpress.XtraGrid.Views.Grid.GridView searchLookUpEdit1View;
		private DevExpress.XtraGrid.Columns.GridColumn Manv;
		private DevExpress.XtraGrid.Columns.GridColumn Tennv;
		private System.Windows.Forms.Label label1;
		private DevExpress.XtraEditors.TextEdit txtGhichu;
		private System.Windows.Forms.Label label2;
		private DevExpress.XtraBars.BarDockControl barDockControl3;
		private DevExpress.XtraBars.BarDockControl barDockControl1;
		private DevExpress.XtraBars.BarDockControl barDockControl2;
		private DevExpress.XtraBars.BarDockControl barDockControl4;
		private DevExpress.XtraBars.BarButtonItem barButtonItem1;
		private DevExpress.XtraBars.Bar bar2;
		private System.Windows.Forms.DateTimePicker dtpNgay;
		private System.Windows.Forms.Label label5;
		private DevExpress.XtraGrid.Columns.GridColumn Ghichu;
		private DevExpress.XtraGrid.Columns.GridColumn Sotien;
	}
}