namespace Views.TINHLUONG
{
	partial class frmBangLuong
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBangLuong));
            this.bar1 = new DevExpress.XtraBars.Bar();
            this.Ngaycongtrongthang = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Ngayphep = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gcDanhSach = new DevExpress.XtraGrid.GridControl();
            this.gvDanhSach = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.Makycong = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Tennv = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Ngayle = new DevExpress.XtraGrid.Columns.GridColumn();
            this.NgayCN = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Ngaythuong = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Tangca = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Phucap = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Khenthuong = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Kyluat = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Ungluong = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Thuclanh = new DevExpress.XtraGrid.Columns.GridColumn();
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar3 = new DevExpress.XtraBars.Bar();
            this.btn_Tinhluong = new DevExpress.XtraBars.BarButtonItem();
            this.btn_In = new DevExpress.XtraBars.BarButtonItem();
            this.btn_Dong = new DevExpress.XtraBars.BarButtonItem();
            this.bar4 = new DevExpress.XtraBars.Bar();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.barButtonItem1 = new DevExpress.XtraBars.BarButtonItem();
            this.btn_Xoa = new DevExpress.XtraBars.BarButtonItem();
            this.btn_Sua = new DevExpress.XtraBars.BarButtonItem();
            this.btn_Huy = new DevExpress.XtraBars.BarButtonItem();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.btnXemBang = new DevExpress.XtraEditors.SimpleButton();
            this.cobThang = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cobNam = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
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
            // Ngaycongtrongthang
            // 
            this.Ngaycongtrongthang.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Ngaycongtrongthang.AppearanceCell.Options.UseFont = true;
            this.Ngaycongtrongthang.AppearanceCell.Options.UseTextOptions = true;
            this.Ngaycongtrongthang.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Ngaycongtrongthang.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Ngaycongtrongthang.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Ngaycongtrongthang.AppearanceHeader.Options.UseFont = true;
            this.Ngaycongtrongthang.AppearanceHeader.Options.UseTextOptions = true;
            this.Ngaycongtrongthang.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            this.Ngaycongtrongthang.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Ngaycongtrongthang.Caption = "Công tháng";
            this.Ngaycongtrongthang.DisplayFormat.FormatString = "n0";
            this.Ngaycongtrongthang.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.Ngaycongtrongthang.FieldName = "Ngaycongtrongthang";
            this.Ngaycongtrongthang.MinWidth = 30;
            this.Ngaycongtrongthang.Name = "Ngaycongtrongthang";
            this.Ngaycongtrongthang.Visible = true;
            this.Ngaycongtrongthang.VisibleIndex = 2;
            this.Ngaycongtrongthang.Width = 88;
            // 
            // Ngayphep
            // 
            this.Ngayphep.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Ngayphep.AppearanceCell.Options.UseFont = true;
            this.Ngayphep.AppearanceCell.Options.UseTextOptions = true;
            this.Ngayphep.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Ngayphep.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Ngayphep.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Ngayphep.AppearanceHeader.Options.UseFont = true;
            this.Ngayphep.AppearanceHeader.Options.UseTextOptions = true;
            this.Ngayphep.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Ngayphep.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Ngayphep.Caption = "Phép";
            this.Ngayphep.DisplayFormat.FormatString = "n0";
            this.Ngayphep.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.Ngayphep.FieldName = "Ngayphep";
            this.Ngayphep.MinWidth = 30;
            this.Ngayphep.Name = "Ngayphep";
            this.Ngayphep.Visible = true;
            this.Ngayphep.VisibleIndex = 3;
            this.Ngayphep.Width = 81;
            // 
            // gcDanhSach
            // 
            this.gcDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcDanhSach.Location = new System.Drawing.Point(0, 0);
            this.gcDanhSach.MainView = this.gvDanhSach;
            this.gcDanhSach.MenuManager = this.barManager1;
            this.gcDanhSach.Name = "gcDanhSach";
            this.gcDanhSach.Size = new System.Drawing.Size(1253, 480);
            this.gcDanhSach.TabIndex = 0;
            this.gcDanhSach.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvDanhSach});
            this.gcDanhSach.Click += new System.EventHandler(this.gcDanhSach_Click);
            // 
            // gvDanhSach
            // 
            this.gvDanhSach.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.Makycong,
            this.Tennv,
            this.Ngaycongtrongthang,
            this.Ngayphep,
            this.Ngayle,
            this.NgayCN,
            this.Ngaythuong,
            this.Tangca,
            this.Phucap,
            this.Khenthuong,
            this.Kyluat,
            this.Ungluong,
            this.Thuclanh});
            this.gvDanhSach.GridControl = this.gcDanhSach;
            this.gvDanhSach.Name = "gvDanhSach";
            this.gvDanhSach.OptionsView.ShowGroupPanel = false;
            // 
            // Makycong
            // 
            this.Makycong.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Makycong.AppearanceCell.Options.UseFont = true;
            this.Makycong.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Makycong.AppearanceHeader.Options.UseFont = true;
            this.Makycong.Caption = "Mã kỳ công";
            this.Makycong.FieldName = "Makycong";
            this.Makycong.MaxWidth = 120;
            this.Makycong.MinWidth = 120;
            this.Makycong.Name = "Makycong";
            this.Makycong.Visible = true;
            this.Makycong.VisibleIndex = 0;
            this.Makycong.Width = 120;
            // 
            // Tennv
            // 
            this.Tennv.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Tennv.AppearanceCell.Options.UseFont = true;
            this.Tennv.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Tennv.AppearanceHeader.Options.UseFont = true;
            this.Tennv.Caption = "Nhân viên";
            this.Tennv.FieldName = "Tennv";
            this.Tennv.MinWidth = 30;
            this.Tennv.Name = "Tennv";
            this.Tennv.Visible = true;
            this.Tennv.VisibleIndex = 1;
            this.Tennv.Width = 129;
            // 
            // Ngayle
            // 
            this.Ngayle.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Ngayle.AppearanceCell.Options.UseFont = true;
            this.Ngayle.AppearanceCell.Options.UseTextOptions = true;
            this.Ngayle.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Ngayle.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Ngayle.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Ngayle.AppearanceHeader.Options.UseFont = true;
            this.Ngayle.AppearanceHeader.Options.UseTextOptions = true;
            this.Ngayle.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Ngayle.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Ngayle.Caption = "Công lễ";
            this.Ngayle.DisplayFormat.FormatString = "n0";
            this.Ngayle.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.Ngayle.FieldName = "Ngayle";
            this.Ngayle.MinWidth = 30;
            this.Ngayle.Name = "Ngayle";
            this.Ngayle.Visible = true;
            this.Ngayle.VisibleIndex = 4;
            this.Ngayle.Width = 81;
            // 
            // NgayCN
            // 
            this.NgayCN.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.NgayCN.AppearanceCell.Options.UseFont = true;
            this.NgayCN.AppearanceCell.Options.UseTextOptions = true;
            this.NgayCN.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.NgayCN.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.NgayCN.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.NgayCN.AppearanceHeader.Options.UseFont = true;
            this.NgayCN.AppearanceHeader.Options.UseTextOptions = true;
            this.NgayCN.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.NgayCN.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.NgayCN.Caption = "Công CN";
            this.NgayCN.DisplayFormat.FormatString = "n0";
            this.NgayCN.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.NgayCN.FieldName = "NgayCN";
            this.NgayCN.MinWidth = 30;
            this.NgayCN.Name = "NgayCN";
            this.NgayCN.Visible = true;
            this.NgayCN.VisibleIndex = 5;
            this.NgayCN.Width = 81;
            // 
            // Ngaythuong
            // 
            this.Ngaythuong.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Ngaythuong.AppearanceCell.Options.UseFont = true;
            this.Ngaythuong.AppearanceCell.Options.UseTextOptions = true;
            this.Ngaythuong.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Ngaythuong.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Ngaythuong.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Ngaythuong.AppearanceHeader.Options.UseFont = true;
            this.Ngaythuong.AppearanceHeader.Options.UseTextOptions = true;
            this.Ngaythuong.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Ngaythuong.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Ngaythuong.Caption = "Ngày công";
            this.Ngaythuong.DisplayFormat.FormatString = "n0";
            this.Ngaythuong.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.Ngaythuong.FieldName = "Ngaythuong";
            this.Ngaythuong.MinWidth = 30;
            this.Ngaythuong.Name = "Ngaythuong";
            this.Ngaythuong.Visible = true;
            this.Ngaythuong.VisibleIndex = 6;
            this.Ngaythuong.Width = 81;
            // 
            // Tangca
            // 
            this.Tangca.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Tangca.AppearanceCell.Options.UseFont = true;
            this.Tangca.AppearanceCell.Options.UseTextOptions = true;
            this.Tangca.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Tangca.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Tangca.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Tangca.AppearanceHeader.Options.UseFont = true;
            this.Tangca.AppearanceHeader.Options.UseTextOptions = true;
            this.Tangca.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Tangca.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Tangca.Caption = "Tăng ca";
            this.Tangca.DisplayFormat.FormatString = "n0";
            this.Tangca.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.Tangca.FieldName = "Tangca";
            this.Tangca.MinWidth = 30;
            this.Tangca.Name = "Tangca";
            this.Tangca.Visible = true;
            this.Tangca.VisibleIndex = 7;
            this.Tangca.Width = 81;
            // 
            // Phucap
            // 
            this.Phucap.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Phucap.AppearanceCell.Options.UseFont = true;
            this.Phucap.AppearanceCell.Options.UseTextOptions = true;
            this.Phucap.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Phucap.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Phucap.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Phucap.AppearanceHeader.Options.UseFont = true;
            this.Phucap.AppearanceHeader.Options.UseTextOptions = true;
            this.Phucap.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Phucap.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Phucap.Caption = "Phụ cấp";
            this.Phucap.DisplayFormat.FormatString = "n0";
            this.Phucap.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.Phucap.FieldName = "Phucap";
            this.Phucap.MinWidth = 30;
            this.Phucap.Name = "Phucap";
            this.Phucap.Visible = true;
            this.Phucap.VisibleIndex = 8;
            this.Phucap.Width = 81;
            // 
            // Khenthuong
            // 
            this.Khenthuong.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Khenthuong.AppearanceCell.Options.UseFont = true;
            this.Khenthuong.AppearanceCell.Options.UseTextOptions = true;
            this.Khenthuong.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Khenthuong.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Khenthuong.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Khenthuong.AppearanceHeader.Options.UseFont = true;
            this.Khenthuong.AppearanceHeader.Options.UseTextOptions = true;
            this.Khenthuong.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Khenthuong.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Khenthuong.Caption = "Khen thưởng";
            this.Khenthuong.DisplayFormat.FormatString = "n0";
            this.Khenthuong.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.Khenthuong.FieldName = "Khenthuong";
            this.Khenthuong.MinWidth = 30;
            this.Khenthuong.Name = "Khenthuong";
            this.Khenthuong.Visible = true;
            this.Khenthuong.VisibleIndex = 9;
            this.Khenthuong.Width = 96;
            // 
            // Kyluat
            // 
            this.Kyluat.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Kyluat.AppearanceCell.Options.UseFont = true;
            this.Kyluat.AppearanceCell.Options.UseTextOptions = true;
            this.Kyluat.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Kyluat.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Kyluat.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Kyluat.AppearanceHeader.Options.UseFont = true;
            this.Kyluat.AppearanceHeader.Options.UseTextOptions = true;
            this.Kyluat.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Kyluat.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Kyluat.Caption = "Kỷ luật";
            this.Kyluat.DisplayFormat.FormatString = "n0";
            this.Kyluat.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.Kyluat.FieldName = "Kyluat";
            this.Kyluat.MinWidth = 30;
            this.Kyluat.Name = "Kyluat";
            this.Kyluat.Visible = true;
            this.Kyluat.VisibleIndex = 10;
            this.Kyluat.Width = 96;
            // 
            // Ungluong
            // 
            this.Ungluong.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Ungluong.AppearanceCell.Options.UseFont = true;
            this.Ungluong.AppearanceCell.Options.UseTextOptions = true;
            this.Ungluong.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Ungluong.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Ungluong.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Ungluong.AppearanceHeader.Options.UseFont = true;
            this.Ungluong.AppearanceHeader.Options.UseTextOptions = true;
            this.Ungluong.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.Ungluong.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Ungluong.Caption = "Ứng lương";
            this.Ungluong.DisplayFormat.FormatString = "n0";
            this.Ungluong.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.Ungluong.FieldName = "Ungluong";
            this.Ungluong.MinWidth = 30;
            this.Ungluong.Name = "Ungluong";
            this.Ungluong.Visible = true;
            this.Ungluong.VisibleIndex = 11;
            this.Ungluong.Width = 81;
            // 
            // Thuclanh
            // 
            this.Thuclanh.AppearanceCell.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Thuclanh.AppearanceCell.Options.UseFont = true;
            this.Thuclanh.AppearanceCell.Options.UseTextOptions = true;
            this.Thuclanh.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.Thuclanh.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Thuclanh.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.Thuclanh.AppearanceHeader.Options.UseFont = true;
            this.Thuclanh.AppearanceHeader.Options.UseTextOptions = true;
            this.Thuclanh.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.Thuclanh.AppearanceHeader.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.Thuclanh.Caption = "Thực lãnh";
            this.Thuclanh.DisplayFormat.FormatString = "n0";
            this.Thuclanh.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.Thuclanh.FieldName = "Thuclanh";
            this.Thuclanh.MinWidth = 30;
            this.Thuclanh.Name = "Thuclanh";
            this.Thuclanh.Visible = true;
            this.Thuclanh.VisibleIndex = 12;
            this.Thuclanh.Width = 43;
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
            this.btn_Tinhluong,
            this.btn_Xoa,
            this.btn_Sua,
            this.btn_In,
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
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btn_Tinhluong, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph),
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btn_In, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph),
            new DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, this.btn_Dong, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph)});
            this.bar3.OptionsBar.MultiLine = true;
            this.bar3.OptionsBar.UseWholeRow = true;
            this.bar3.Text = "Main menu";
            // 
            // btn_Tinhluong
            // 
            this.btn_Tinhluong.Caption = "Tính lương";
            this.btn_Tinhluong.Id = 1;
            this.btn_Tinhluong.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btn_Tinhluong.ImageOptions.SvgImage")));
            this.btn_Tinhluong.Name = "btn_Tinhluong";
            this.btn_Tinhluong.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btn_Them_ItemClick);
            // 
            // btn_In
            // 
            this.btn_In.Caption = "In";
            this.btn_In.Id = 4;
            this.btn_In.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btn_In.ImageOptions.SvgImage")));
            this.btn_In.Name = "btn_In";
            this.btn_In.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.btn_In.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btn_In_ItemClick);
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
            this.barDockControlTop.Size = new System.Drawing.Size(1253, 34);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 606);
            this.barDockControlBottom.Manager = this.barManager1;
            this.barDockControlBottom.Size = new System.Drawing.Size(1253, 20);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 34);
            this.barDockControlLeft.Manager = this.barManager1;
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 572);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(1253, 34);
            this.barDockControlRight.Manager = this.barManager1;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 572);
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
            // btn_Sua
            // 
            this.btn_Sua.Caption = "Sửa";
            this.btn_Sua.Id = 3;
            this.btn_Sua.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btn_Sua.ImageOptions.SvgImage")));
            this.btn_Sua.Name = "btn_Sua";
            // 
            // btn_Huy
            // 
            this.btn_Huy.Caption = "Hủy";
            this.btn_Huy.Id = 5;
            this.btn_Huy.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("btn_Huy.ImageOptions.SvgImage")));
            this.btn_Huy.Name = "btn_Huy";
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
            this.splitContainer1.Panel1.Controls.Add(this.btnXemBang);
            this.splitContainer1.Panel1.Controls.Add(this.cobThang);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.cobNam);
            this.splitContainer1.Panel1.Controls.Add(this.label3);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.gcDanhSach);
            this.splitContainer1.Size = new System.Drawing.Size(1253, 572);
            this.splitContainer1.SplitterDistance = 88;
            this.splitContainer1.TabIndex = 19;
            // 
            // btnXemBang
            // 
            this.btnXemBang.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnXemBang.ImageOptions.Image")));
            this.btnXemBang.Location = new System.Drawing.Point(560, 15);
            this.btnXemBang.Name = "btnXemBang";
            this.btnXemBang.Size = new System.Drawing.Size(185, 42);
            this.btnXemBang.TabIndex = 10;
            this.btnXemBang.Text = "Xem bảng lương";
            this.btnXemBang.Click += new System.EventHandler(this.btnXemBang_Click);
            // 
            // cobThang
            // 
            this.cobThang.FormattingEnabled = true;
            this.cobThang.Location = new System.Drawing.Point(402, 23);
            this.cobThang.Name = "cobThang";
            this.cobThang.Size = new System.Drawing.Size(107, 27);
            this.cobThang.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(337, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 19);
            this.label1.TabIndex = 8;
            this.label1.Text = "Tháng: ";
            // 
            // cobNam
            // 
            this.cobNam.FormattingEnabled = true;
            this.cobNam.Location = new System.Drawing.Point(100, 23);
            this.cobNam.Name = "cobNam";
            this.cobNam.Size = new System.Drawing.Size(169, 27);
            this.cobNam.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(45, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 19);
            this.label3.TabIndex = 6;
            this.label3.Text = "Năm: ";
            // 
            // barDockControl3
            // 
            this.barDockControl3.CausesValidation = false;
            this.barDockControl3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControl3.Location = new System.Drawing.Point(0, 606);
            this.barDockControl3.Manager = this.barManager1;
            this.barDockControl3.Size = new System.Drawing.Size(1253, 0);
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
            this.barDockControl1.Size = new System.Drawing.Size(0, 572);
            // 
            // barDockControl2
            // 
            this.barDockControl2.CausesValidation = false;
            this.barDockControl2.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControl2.Location = new System.Drawing.Point(1253, 34);
            this.barDockControl2.Manager = this.barManager1;
            this.barDockControl2.Size = new System.Drawing.Size(0, 572);
            // 
            // barDockControl4
            // 
            this.barDockControl4.CausesValidation = false;
            this.barDockControl4.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControl4.Location = new System.Drawing.Point(0, 34);
            this.barDockControl4.Manager = this.barManager1;
            this.barDockControl4.Size = new System.Drawing.Size(1253, 0);
            // 
            // frmBangLuong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1253, 626);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.barDockControl3);
            this.Controls.Add(this.barDockControl1);
            this.Controls.Add(this.barDockControl2);
            this.Controls.Add(this.barDockControl4);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Name = "frmBangLuong";
            this.Text = "Bảng lương";
            this.Load += new System.EventHandler(this.frmBangLuong_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gcDanhSach)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDanhSach)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

		private DevExpress.XtraBars.Bar bar1;
		private DevExpress.XtraGrid.Columns.GridColumn Ngaycongtrongthang;
		private DevExpress.XtraGrid.Columns.GridColumn Ngayphep;
		private DevExpress.XtraGrid.GridControl gcDanhSach;
		private DevExpress.XtraGrid.Views.Grid.GridView gvDanhSach;
		private DevExpress.XtraGrid.Columns.GridColumn Makycong;
		private DevExpress.XtraGrid.Columns.GridColumn Tennv;
		private DevExpress.XtraBars.BarManager barManager1;
		private DevExpress.XtraBars.Bar bar3;
		private DevExpress.XtraBars.BarButtonItem btn_Tinhluong;
		private DevExpress.XtraBars.BarButtonItem btn_In;
		private DevExpress.XtraBars.BarButtonItem btn_Dong;
		private DevExpress.XtraBars.Bar bar4;
		private DevExpress.XtraBars.BarDockControl barDockControlTop;
		private DevExpress.XtraBars.BarDockControl barDockControlBottom;
		private DevExpress.XtraBars.BarDockControl barDockControlLeft;
		private DevExpress.XtraBars.BarDockControl barDockControlRight;
		private System.Windows.Forms.SplitContainer splitContainer1;
		private System.Windows.Forms.ComboBox cobNam;
		private System.Windows.Forms.Label label3;
		private DevExpress.XtraBars.BarDockControl barDockControl3;
		private DevExpress.XtraBars.BarDockControl barDockControl1;
		private DevExpress.XtraBars.BarDockControl barDockControl2;
		private DevExpress.XtraBars.BarDockControl barDockControl4;
		private DevExpress.XtraBars.BarButtonItem barButtonItem1;
		private DevExpress.XtraBars.BarButtonItem btn_Xoa;
		private DevExpress.XtraBars.BarButtonItem btn_Sua;
		private DevExpress.XtraBars.BarButtonItem btn_Huy;
		private DevExpress.XtraBars.Bar bar2;
		private System.Windows.Forms.ComboBox cobThang;
		private System.Windows.Forms.Label label1;
		private DevExpress.XtraEditors.SimpleButton btnXemBang;
		private DevExpress.XtraGrid.Columns.GridColumn Ngayle;
		private DevExpress.XtraGrid.Columns.GridColumn NgayCN;
		private DevExpress.XtraGrid.Columns.GridColumn Ngaythuong;
		private DevExpress.XtraGrid.Columns.GridColumn Tangca;
		private DevExpress.XtraGrid.Columns.GridColumn Phucap;
		private DevExpress.XtraGrid.Columns.GridColumn Thuclanh;
		private DevExpress.XtraGrid.Columns.GridColumn Ungluong;
		private DevExpress.XtraGrid.Columns.GridColumn Khenthuong;
		private DevExpress.XtraGrid.Columns.GridColumn Kyluat;
	}
}