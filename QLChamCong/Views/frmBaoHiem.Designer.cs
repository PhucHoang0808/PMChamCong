namespace Views
{
	partial class frmBaoHiem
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBaoHiem));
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
			this.barDockControl7 = new DevExpress.XtraBars.BarDockControl();
			this.gcDanhSach = new DevExpress.XtraGrid.GridControl();
			this.gvDanhSach = new DevExpress.XtraGrid.Views.Grid.GridView();
			this.Sobh = new DevExpress.XtraGrid.Columns.GridColumn();
			this.Ngaycap = new DevExpress.XtraGrid.Columns.GridColumn();
			this.Noicap = new DevExpress.XtraGrid.Columns.GridColumn();
			this.Noikhambenh = new DevExpress.XtraGrid.Columns.GridColumn();
			this.Tennv = new DevExpress.XtraGrid.Columns.GridColumn();
			this.barDockControl5 = new DevExpress.XtraBars.BarDockControl();
			this.barDockControl6 = new DevExpress.XtraBars.BarDockControl();
			this.barDockControl8 = new DevExpress.XtraBars.BarDockControl();
			this.barDockControl9 = new DevExpress.XtraBars.BarDockControl();
			this.barDockControl10 = new DevExpress.XtraBars.BarDockControl();
			this.barDockControl11 = new DevExpress.XtraBars.BarDockControl();
			this.barDockControl12 = new DevExpress.XtraBars.BarDockControl();
			this.splitContainer1 = new System.Windows.Forms.SplitContainer();
			this.cobNoicap = new System.Windows.Forms.ComboBox();
			this.label2 = new System.Windows.Forms.Label();
			this.txtNoikham = new DevExpress.XtraEditors.TextEdit();
			this.searchNhanVien = new DevExpress.XtraEditors.SearchLookUpEdit();
			this.searchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
			this.colManv = new DevExpress.XtraGrid.Columns.GridColumn();
			this.colHoten = new DevExpress.XtraGrid.Columns.GridColumn();
			this.dtpNgaycap = new System.Windows.Forms.DateTimePicker();
			this.label5 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.gcDanhSach)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.gvDanhSach)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.txtNoikham.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.searchNhanVien.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit1View)).BeginInit();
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
			this.barDockControlTop.Size = new System.Drawing.Size(1016, 34);
			// 
			// barDockControlBottom
			// 
			this.barDockControlBottom.CausesValidation = false;
			this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.barDockControlBottom.Location = new System.Drawing.Point(0, 401);
			this.barDockControlBottom.Manager = this.barManager1;
			this.barDockControlBottom.Size = new System.Drawing.Size(1016, 20);
			// 
			// barDockControlLeft
			// 
			this.barDockControlLeft.CausesValidation = false;
			this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
			this.barDockControlLeft.Location = new System.Drawing.Point(0, 34);
			this.barDockControlLeft.Manager = this.barManager1;
			this.barDockControlLeft.Size = new System.Drawing.Size(0, 367);
			// 
			// barDockControlRight
			// 
			this.barDockControlRight.CausesValidation = false;
			this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
			this.barDockControlRight.Location = new System.Drawing.Point(1016, 34);
			this.barDockControlRight.Manager = this.barManager1;
			this.barDockControlRight.Size = new System.Drawing.Size(0, 367);
			// 
			// barButtonItem1
			// 
			this.barButtonItem1.Caption = "barButtonItem1";
			this.barButtonItem1.Id = 0;
			this.barButtonItem1.Name = "barButtonItem1";
			// 
			// barDockControl7
			// 
			this.barDockControl7.CausesValidation = false;
			this.barDockControl7.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.barDockControl7.Location = new System.Drawing.Point(0, 401);
			this.barDockControl7.Manager = null;
			this.barDockControl7.Size = new System.Drawing.Size(1016, 0);
			// 
			// gcDanhSach
			// 
			this.gcDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
			this.gcDanhSach.Location = new System.Drawing.Point(0, 0);
			this.gcDanhSach.MainView = this.gvDanhSach;
			this.gcDanhSach.Name = "gcDanhSach";
			this.gcDanhSach.Size = new System.Drawing.Size(1016, 241);
			this.gcDanhSach.TabIndex = 0;
			this.gcDanhSach.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvDanhSach});
			this.gcDanhSach.Click += new System.EventHandler(this.gcDanhSach_Click);
			// 
			// gvDanhSach
			// 
			this.gvDanhSach.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.Sobh,
            this.Ngaycap,
            this.Noicap,
            this.Noikhambenh,
            this.Tennv});
			this.gvDanhSach.GridControl = this.gcDanhSach;
			this.gvDanhSach.Name = "gvDanhSach";
			this.gvDanhSach.OptionsView.ShowGroupPanel = false;
			// 
			// Sobh
			// 
			this.Sobh.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.Sobh.AppearanceCell.Options.UseFont = true;
			this.Sobh.Caption = "Số BH";
			this.Sobh.FieldName = "Sobh";
			this.Sobh.MinWidth = 30;
			this.Sobh.Name = "Sobh";
			this.Sobh.Visible = true;
			this.Sobh.VisibleIndex = 0;
			this.Sobh.Width = 151;
			// 
			// Ngaycap
			// 
			this.Ngaycap.Caption = "Ngày cấp";
			this.Ngaycap.DisplayFormat.FormatString = "dd/MM/yyyy";
			this.Ngaycap.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			this.Ngaycap.FieldName = "Ngaycap";
			this.Ngaycap.MinWidth = 30;
			this.Ngaycap.Name = "Ngaycap";
			this.Ngaycap.Visible = true;
			this.Ngaycap.VisibleIndex = 1;
			this.Ngaycap.Width = 161;
			// 
			// Noicap
			// 
			this.Noicap.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.Noicap.AppearanceCell.Options.UseFont = true;
			this.Noicap.Caption = "Nơi cấp";
			this.Noicap.FieldName = "Noicap";
			this.Noicap.MinWidth = 30;
			this.Noicap.Name = "Noicap";
			this.Noicap.Visible = true;
			this.Noicap.VisibleIndex = 2;
			this.Noicap.Width = 218;
			// 
			// Noikhambenh
			// 
			this.Noikhambenh.Caption = "Nơi khám bệnh";
			this.Noikhambenh.FieldName = "Noikhambenh";
			this.Noikhambenh.MinWidth = 30;
			this.Noikhambenh.Name = "Noikhambenh";
			this.Noikhambenh.Visible = true;
			this.Noikhambenh.VisibleIndex = 3;
			this.Noikhambenh.Width = 205;
			// 
			// Tennv
			// 
			this.Tennv.Caption = "Tên nhân viên";
			this.Tennv.FieldName = "Tennv";
			this.Tennv.MinWidth = 30;
			this.Tennv.Name = "Tennv";
			this.Tennv.Visible = true;
			this.Tennv.VisibleIndex = 4;
			this.Tennv.Width = 185;
			// 
			// barDockControl5
			// 
			this.barDockControl5.CausesValidation = false;
			this.barDockControl5.Dock = System.Windows.Forms.DockStyle.Left;
			this.barDockControl5.Location = new System.Drawing.Point(0, 34);
			this.barDockControl5.Manager = null;
			this.barDockControl5.Size = new System.Drawing.Size(0, 367);
			// 
			// barDockControl6
			// 
			this.barDockControl6.CausesValidation = false;
			this.barDockControl6.Dock = System.Windows.Forms.DockStyle.Right;
			this.barDockControl6.Location = new System.Drawing.Point(1016, 34);
			this.barDockControl6.Manager = null;
			this.barDockControl6.Size = new System.Drawing.Size(0, 367);
			// 
			// barDockControl8
			// 
			this.barDockControl8.CausesValidation = false;
			this.barDockControl8.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.barDockControl8.Location = new System.Drawing.Point(0, 401);
			this.barDockControl8.Manager = null;
			this.barDockControl8.Size = new System.Drawing.Size(1016, 0);
			// 
			// barDockControl9
			// 
			this.barDockControl9.CausesValidation = false;
			this.barDockControl9.Dock = System.Windows.Forms.DockStyle.Top;
			this.barDockControl9.Location = new System.Drawing.Point(0, 34);
			this.barDockControl9.Manager = null;
			this.barDockControl9.Size = new System.Drawing.Size(1016, 0);
			// 
			// barDockControl10
			// 
			this.barDockControl10.CausesValidation = false;
			this.barDockControl10.Dock = System.Windows.Forms.DockStyle.Left;
			this.barDockControl10.Location = new System.Drawing.Point(0, 34);
			this.barDockControl10.Manager = null;
			this.barDockControl10.Size = new System.Drawing.Size(0, 367);
			// 
			// barDockControl11
			// 
			this.barDockControl11.CausesValidation = false;
			this.barDockControl11.Dock = System.Windows.Forms.DockStyle.Right;
			this.barDockControl11.Location = new System.Drawing.Point(1016, 34);
			this.barDockControl11.Manager = null;
			this.barDockControl11.Size = new System.Drawing.Size(0, 367);
			// 
			// barDockControl12
			// 
			this.barDockControl12.CausesValidation = false;
			this.barDockControl12.Dock = System.Windows.Forms.DockStyle.Top;
			this.barDockControl12.Location = new System.Drawing.Point(0, 34);
			this.barDockControl12.Manager = null;
			this.barDockControl12.Size = new System.Drawing.Size(1016, 0);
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
			this.splitContainer1.Panel1.Controls.Add(this.cobNoicap);
			this.splitContainer1.Panel1.Controls.Add(this.label2);
			this.splitContainer1.Panel1.Controls.Add(this.txtNoikham);
			this.splitContainer1.Panel1.Controls.Add(this.searchNhanVien);
			this.splitContainer1.Panel1.Controls.Add(this.dtpNgaycap);
			this.splitContainer1.Panel1.Controls.Add(this.label5);
			this.splitContainer1.Panel1.Controls.Add(this.label3);
			this.splitContainer1.Panel1.Controls.Add(this.label1);
			// 
			// splitContainer1.Panel2
			// 
			this.splitContainer1.Panel2.Controls.Add(this.gcDanhSach);
			this.splitContainer1.Size = new System.Drawing.Size(1016, 367);
			this.splitContainer1.SplitterDistance = 122;
			this.splitContainer1.TabIndex = 27;
			// 
			// cobNoicap
			// 
			this.cobNoicap.FormattingEnabled = true;
			this.cobNoicap.Items.AddRange(new object[] {
            "An Giang  ",
            "Bà Rịa - Vũng Tàu  ",
            "Bạc Liêu  ",
            "Bắc Giang  ",
            "Bắc Kạn  ",
            "Bắc Ninh  ",
            "Bến Tre  ",
            "Bình Dương  ",
            "Bình Định  ",
            "Bình Phước  ",
            "Bình Thuận  ",
            "Cà Mau  ",
            "Cao Bằng  ",
            "Cần Thơ  ",
            "Đà Nẵng  ",
            "Đắk Lắk  ",
            "Đắk Nông  ",
            "Điện Biên  ",
            "Đồng Nai  ",
            "Đồng Tháp  ",
            "Gia Lai  ",
            "Hà Giang  ",
            "Hà Nam  ",
            "Hà Nội  ",
            "Hà Tĩnh  ",
            "Hải Dương  ",
            "Hải Phòng  ",
            "Hậu Giang  ",
            "Hòa Bình  ",
            "Hưng Yên  ",
            "Khánh Hòa  ",
            "Kiên Giang  ",
            "Kon Tum  ",
            "Lai Châu  ",
            "Lâm Đồng  ",
            "Lạng Sơn  ",
            "Lào Cai  ",
            "Long An  ",
            "Nam Định  ",
            "Nghệ An  ",
            "Ninh Bình  ",
            "Ninh Thuận  ",
            "Phú Thọ  ",
            "Phú Yên  ",
            "Quảng Bình  ",
            "Quảng Nam  ",
            "Quảng Ngãi  ",
            "Quảng Ninh  ",
            "Quảng Trị  ",
            "Sóc Trăng  ",
            "Sơn La  ",
            "Tây Ninh  ",
            "Thái Bình  ",
            "Thái Nguyên  ",
            "Thanh Hóa  ",
            "Thừa Thiên Huế  ",
            "Tiền Giang  ",
            "TP. Hồ Chí Minh  ",
            "Trà Vinh  ",
            "Tuyên Quang  ",
            "Vĩnh Long  ",
            "Vĩnh Phúc  ",
            "Yên Bái"});
			this.cobNoicap.Location = new System.Drawing.Point(115, 69);
			this.cobNoicap.Name = "cobNoicap";
			this.cobNoicap.Size = new System.Drawing.Size(217, 27);
			this.cobNoicap.TabIndex = 17;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(28, 73);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(73, 19);
			this.label2.TabIndex = 16;
			this.label2.Text = "Nơi cấp: ";
			// 
			// txtNoikham
			// 
			this.txtNoikham.Location = new System.Drawing.Point(455, 15);
			this.txtNoikham.MenuManager = this.barManager1;
			this.txtNoikham.Name = "txtNoikham";
			this.txtNoikham.Size = new System.Drawing.Size(252, 26);
			this.txtNoikham.TabIndex = 15;
			// 
			// searchNhanVien
			// 
			this.searchNhanVien.Location = new System.Drawing.Point(455, 69);
			this.searchNhanVien.MenuManager = this.barManager1;
			this.searchNhanVien.Name = "searchNhanVien";
			this.searchNhanVien.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
			this.searchNhanVien.Properties.PopupView = this.searchLookUpEdit1View;
			this.searchNhanVien.Size = new System.Drawing.Size(252, 26);
			this.searchNhanVien.TabIndex = 14;
			// 
			// searchLookUpEdit1View
			// 
			this.searchLookUpEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colManv,
            this.colHoten});
			this.searchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
			this.searchLookUpEdit1View.Name = "searchLookUpEdit1View";
			this.searchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
			this.searchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
			// 
			// colManv
			// 
			this.colManv.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.colManv.AppearanceCell.Options.UseFont = true;
			this.colManv.Caption = "Mã NV";
			this.colManv.FieldName = "Manv";
			this.colManv.MaxWidth = 50;
			this.colManv.MinWidth = 50;
			this.colManv.Name = "colManv";
			this.colManv.Visible = true;
			this.colManv.VisibleIndex = 0;
			this.colManv.Width = 50;
			// 
			// colHoten
			// 
			this.colHoten.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
			this.colHoten.AppearanceCell.Options.UseFont = true;
			this.colHoten.Caption = "Họ tên";
			this.colHoten.FieldName = "Tennv";
			this.colHoten.MaxWidth = 200;
			this.colHoten.MinWidth = 200;
			this.colHoten.Name = "colHoten";
			this.colHoten.Visible = true;
			this.colHoten.VisibleIndex = 1;
			this.colHoten.Width = 200;
			// 
			// dtpNgaycap
			// 
			this.dtpNgaycap.CustomFormat = "dd/MM/yyyy";
			this.dtpNgaycap.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
			this.dtpNgaycap.Location = new System.Drawing.Point(115, 15);
			this.dtpNgaycap.Name = "dtpNgaycap";
			this.dtpNgaycap.Size = new System.Drawing.Size(217, 27);
			this.dtpNgaycap.TabIndex = 13;
			this.dtpNgaycap.Value = new System.DateTime(2024, 6, 22, 23, 34, 57, 0);
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(357, 73);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(91, 19);
			this.label5.TabIndex = 12;
			this.label5.Text = "Nhân viên: ";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(357, 19);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(88, 19);
			this.label3.TabIndex = 11;
			this.label3.Text = "Nơi khám: ";
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(28, 19);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(85, 19);
			this.label1.TabIndex = 10;
			this.label1.Text = "Ngày cấp: ";
			// 
			// frmBaoHiem
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1016, 421);
			this.Controls.Add(this.splitContainer1);
			this.Controls.Add(this.barDockControl7);
			this.Controls.Add(this.barDockControl5);
			this.Controls.Add(this.barDockControl6);
			this.Controls.Add(this.barDockControl8);
			this.Controls.Add(this.barDockControl9);
			this.Controls.Add(this.barDockControl10);
			this.Controls.Add(this.barDockControl11);
			this.Controls.Add(this.barDockControl12);
			this.Controls.Add(this.barDockControlLeft);
			this.Controls.Add(this.barDockControlRight);
			this.Controls.Add(this.barDockControlBottom);
			this.Controls.Add(this.barDockControlTop);
			this.Name = "frmBaoHiem";
			this.Text = "Bảo hiểm";
			this.Load += new System.EventHandler(this.frmBaoHiem_Load);
			((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.gcDanhSach)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.gvDanhSach)).EndInit();
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.PerformLayout();
			this.splitContainer1.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
			this.splitContainer1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.txtNoikham.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.searchNhanVien.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.searchLookUpEdit1View)).EndInit();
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
		private DevExpress.XtraGrid.GridControl gcDanhSach;
		private DevExpress.XtraGrid.Views.Grid.GridView gvDanhSach;
		private DevExpress.XtraGrid.Columns.GridColumn Sobh;
		private DevExpress.XtraGrid.Columns.GridColumn Ngaycap;
		private DevExpress.XtraGrid.Columns.GridColumn Noicap;
		private DevExpress.XtraGrid.Columns.GridColumn Noikhambenh;
		private DevExpress.XtraGrid.Columns.GridColumn Tennv;
		private DevExpress.XtraBars.BarDockControl barDockControl7;
		private DevExpress.XtraBars.BarDockControl barDockControl5;
		private DevExpress.XtraBars.BarDockControl barDockControl6;
		private DevExpress.XtraBars.BarDockControl barDockControl8;
		private DevExpress.XtraBars.BarDockControl barDockControl9;
		private DevExpress.XtraBars.BarDockControl barDockControl10;
		private DevExpress.XtraBars.BarDockControl barDockControl11;
		private DevExpress.XtraBars.BarDockControl barDockControl12;
		private System.Windows.Forms.ComboBox cobNoicap;
		private System.Windows.Forms.Label label2;
		private DevExpress.XtraEditors.TextEdit txtNoikham;
		private DevExpress.XtraEditors.SearchLookUpEdit searchNhanVien;
		private DevExpress.XtraGrid.Views.Grid.GridView searchLookUpEdit1View;
		private DevExpress.XtraGrid.Columns.GridColumn colManv;
		private DevExpress.XtraGrid.Columns.GridColumn colHoten;
		private System.Windows.Forms.DateTimePicker dtpNgaycap;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label1;
	}
}