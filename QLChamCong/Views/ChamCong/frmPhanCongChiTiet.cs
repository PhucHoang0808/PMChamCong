using Controllers;
using Controllers.Func;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Mask;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraReports.UI;
using Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Views.Reports;

namespace Views.ChamCong
{
	public partial class frmPhanCongChiTiet : DevExpress.XtraEditors.XtraForm
	{
		PhanCa_NV_CT_Controllers _bpcct;
		ChiTietPhanCaControllers _ctpc;
		NhanVienController _nv;
		PhanCaControllers _pc;
		public int _maphancog;
		public int _thang;
		public int _nam;
		public frmPhanCongChiTiet()
		{
			InitializeComponent();
		}

		private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
		{

		}

		private void gcBangCongChiTiet_EmbeddedNavigator_MouseUp(object sender, MouseEventArgs e)
		{

		}

		private void frmPhanCongChiTiet_Load(object sender, EventArgs e)
		{
			_bpcct = new PhanCa_NV_CT_Controllers();
			_ctpc = new ChiTietPhanCaControllers();
			_nv = new NhanVienController();
			_pc = new PhanCaControllers();
			gcBangCongChiTiet.DataSource = _ctpc.getds(_maphancog);
			CustomView(_thang, _nam);
			cobNam.Text = _nam.ToString();
			cobThang.Text = _thang.ToString();
			btnUpdate.Enabled = false;
			gvBangCongChiTiet.OptionsBehavior.Editable = false;
		}

		public void loadBangCong()
		{
			_ctpc = new ChiTietPhanCaControllers();
			gcBangCongChiTiet.DataSource = _ctpc.getds(int.Parse(cobNam.Text) * 100 + int.Parse(cobThang.Text));
			CustomView(int.Parse(cobThang.Text), int.Parse(cobNam.Text));
			gvBangCongChiTiet.OptionsBehavior.Editable = false;
			gcBangCongChiTiet.RefreshDataSource();
		}
		private void CustomView(int thang, int nam)
		{
			gvBangCongChiTiet.RestoreLayoutFromXml(Application.StartupPath + @"\BangCong_Layout.xml");
			int i;
			foreach (GridColumn gridColumn in gvBangCongChiTiet.Columns)
			{
				if (gridColumn.FieldName == "Tennv") continue;

				RepositoryItemTextEdit textEdit = new RepositoryItemTextEdit();
				textEdit.Mask.MaskType = MaskType.RegEx;
				textEdit.Mask.EditMask = @"\p{Lu}+";
				gridColumn.ColumnEdit = textEdit;
			}

			for (i = 1; i <= ChamCongFunc.laySoNgayCuaThang(thang, nam); i++)
			{
				DateTime newDate = new DateTime(nam, thang, i);

				GridColumn column = new GridColumn();
				column.AppearanceHeader.Font = new Font("Tahoma", 5, FontStyle.Regular);
				string fieldName = "D" + i;
				switch (newDate.DayOfWeek.ToString())
				{
					case "Monday":
						column = gvBangCongChiTiet.Columns[fieldName];
						column.Caption = "T2/" + i;
						column.OptionsColumn.AllowEdit = true;
						column.AppearanceHeader.ForeColor = Color.Blue;
						column.AppearanceHeader.BackColor = Color.Transparent;
						column.AppearanceHeader.BackColor2 = Color.Transparent;
						column.AppearanceCell.ForeColor = Color.Black;
						column.AppearanceCell.BackColor = Color.Transparent;
						column.OptionsColumn.AllowFocus = true;
						//column.Width = 30;
						//column.AppearanceHeader.Font = new Font("Tahoma", 8, FontStyle.Regular);
						break;

					case "Tuesday":
						column = gvBangCongChiTiet.Columns[fieldName];
						column.Caption = "T3/" + i;
						column.OptionsColumn.AllowEdit = true;
						column.AppearanceHeader.ForeColor = Color.Blue;
						column.AppearanceHeader.BackColor = Color.Transparent;
						column.AppearanceHeader.BackColor2 = Color.Transparent;
						column.AppearanceCell.ForeColor = Color.Black;
						column.AppearanceCell.BackColor = Color.Transparent;
						column.OptionsColumn.AllowFocus = true;
						//column.AppearanceHeader.Font = new Font("Tahoma", 8, FontStyle.Regular);
						//column.Width = 30;
						break;

					case "Wednesday":
						column = gvBangCongChiTiet.Columns[fieldName];
						column.Caption = "T4/" + i;
						column.OptionsColumn.AllowEdit = true;
						column.AppearanceHeader.ForeColor = Color.Blue;
						column.AppearanceHeader.BackColor = Color.Transparent;
						column.AppearanceHeader.BackColor2 = Color.Transparent;
						column.AppearanceCell.ForeColor = Color.Black;
						column.AppearanceCell.BackColor = Color.Transparent;
						column.OptionsColumn.AllowFocus = true;
						//column.AppearanceHeader.Font = new Font("Tahoma", 8, FontStyle.Regular);
						//column.Width = 30;
						break;
					case "Thursday":
						column = gvBangCongChiTiet.Columns[fieldName];
						column.Caption = "T5/" + i;
						column.OptionsColumn.AllowEdit = true;
						column.AppearanceHeader.ForeColor = Color.Blue;
						column.AppearanceHeader.BackColor = Color.Transparent;
						column.AppearanceHeader.BackColor2 = Color.Transparent;
						column.AppearanceCell.ForeColor = Color.Black;
						column.AppearanceCell.BackColor = Color.Transparent;
						column.OptionsColumn.AllowFocus = true;
						//column.AppearanceHeader.Font = new Font("Tahoma", 8, FontStyle.Regular);
						//column.Width = 30;
						break;
					case "Friday":
						column = gvBangCongChiTiet.Columns[fieldName];
						column.Caption = "T6/" + i;
						column.OptionsColumn.AllowEdit = true;
						column.AppearanceHeader.ForeColor = Color.Blue;
						column.AppearanceHeader.BackColor = Color.Transparent;
						column.AppearanceHeader.BackColor2 = Color.Transparent;
						column.AppearanceCell.ForeColor = Color.Black;
						column.AppearanceCell.BackColor = Color.Transparent;
						column.OptionsColumn.AllowFocus = true;
						//column.AppearanceHeader.Font = new Font("Tahoma", 8, FontStyle.Regular);
						//column.Width = 30;
						break;
					case "Saturday":
						column = gvBangCongChiTiet.Columns[fieldName];
						column.Caption = "T7/" + i;
						column.OptionsColumn.AllowEdit = true;
						column.AppearanceHeader.ForeColor = Color.Blue;
						column.AppearanceHeader.BackColor = Color.Transparent;
						column.AppearanceHeader.BackColor2 = Color.Transparent;
						column.AppearanceCell.ForeColor = Color.Black;
						column.AppearanceCell.BackColor = Color.Transparent;
						column.OptionsColumn.AllowFocus = true;
						//column.AppearanceHeader.Font = new Font("Tahoma", 8, FontStyle.Regular);
						//column.Width = 30;
						break;
					case "Sunday":
						column = gvBangCongChiTiet.Columns[fieldName];
						column.Caption = "CN";
						column.OptionsColumn.AllowEdit = false;
						column.AppearanceHeader.ForeColor = Color.Red;
						column.AppearanceHeader.BackColor = Color.GreenYellow;
						column.AppearanceHeader.BackColor2 = Color.GreenYellow;
						column.AppearanceCell.ForeColor = Color.Black;
						column.AppearanceCell.BackColor = Color.Orange;
						//column.AppearanceHeader.Font = new Font("Tahoma", 8, FontStyle.Regular);
						//column.Width = 30;
						//column.OptionsColumn.AllowFocus = false;
						break;
				}
			}

			while (i <= 31)
			{
				gvBangCongChiTiet.Columns[i + 1].Visible = false;
				i++;
			}

		}

		private void btn_Phatsinh_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			if (_pc.CheckPhatSinh(int.Parse(cobNam.Text) * 100 + int.Parse(cobThang.Text)) == true)
			{
				MessageBox.Show("Bảng phân ca đã tồn tại!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			List<NHANVIEN> lstNV = _nv.getds();
			_ctpc.phatSinhCHITIETPHANCA(int.Parse(cobThang.Text), int.Parse(cobNam.Text));
			foreach (var item in lstNV)
			{
				for (int i = 1; i <= GetDayNumber(int.Parse(cobThang.Text), int.Parse(cobNam.Text)); i++)
				{
					PHANCA_NHANVIEN_CHITIET _pcct = new PHANCA_NHANVIEN_CHITIET();
					_pcct.MANV = item.Manv;
					_pcct.TENNV = item.Tennv;
					_pcct.NGAY = DateTime.Parse(cobNam.Text + "-" + cobThang.Text + "-" + i.ToString());
					_pcct.THU = ChamCongFunc.layThuTrongTuan(int.Parse(cobNam.Text), int.Parse(cobThang.Text), i);
					
					if (_pcct.THU == "Chủ nhật")
					{
						_pcct.KYHIEU = "CN";
					}
					else
					{
						_pcct.KYHIEU = "_";
						
					}
					_pcct.MAPHANCA = _maphancog;
					_pcct.CREATE_BY = 2;
					_pcct.CREATE_DAE = DateTime.Now;
					_bpcct.Add(_pcct);
				}
			}

			var kc = _pc.getItem(int.Parse(cobNam.Text) * 100 + int.Parse(cobThang.Text));
			kc.TRANGTHAI = true;
			_pc.Update(kc);
			loadBangCong();
		}

		public int GetDayNumber(int thang, int nam)
		{
			int dayNumber = 0;
			switch (thang)
			{
				case 2:
					dayNumber = (nam % 4 == 0 && nam % 100 != 0) || nam % 400 == 0 ? 29 : 28;
					break;

				case 4:
				case 6:
				case 9:
				case 11:
					dayNumber = 30;
					break;

				case 1:
				case 3:
				case 5:
				case 7:
				case 8:
				case 10:
				case 12:
					dayNumber = 31;
					break;
			}

			return dayNumber;
		}

		private void btnView_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			loadBangCong();
		}

		private void btn_Refresh_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			loadBangCong();
		}

		private void btn_Dong_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			this.Close();
		}

		private void btnUpdate_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			QLChamCongEntities db = new QLChamCongEntities();
			frmCapNhatPhanCa frm = new frmCapNhatPhanCa();
			frm._maphanca = _maphancog;
			frm._manv = int.Parse(gvBangCongChiTiet.GetFocusedRowCellValue("Manv").ToString());
			frm._tennv = gvBangCongChiTiet.GetFocusedRowCellValue("Tennv").ToString();
			frm._ngay = gvBangCongChiTiet.FocusedColumn.FieldName.ToString();
			var nv = db.NHANVIENs.Find(frm._manv);
			var pb = db.PHONGBANs.Find(nv.Mapb);
			frm._tenpb = pb.Tenpb;
			frm.ShowDialog();
			btnUpdate.Enabled = false;
		}

		private void btnIn_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			List<CHITIETPHANCA> lst = _ctpc.getds(_maphancog);
			rptPhanCaTongHop rpt = new rptPhanCaTongHop(lst, _maphancog.ToString());
			rpt.ShowRibbonPreview();
		}

		private void gvBangCongChiTiet_MouseUp(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)

			{

				btnUpdate.Enabled = true;
				// Lấy tọa độ chuột và hiển thị ContextMenuStrip
				//contextMenuStrip1.Show(gcBangCongChiTiet, new Point(e.X, e.Y));
			}
		}

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
			frmPhanCaNhieuNV frm = new frmPhanCaNhieuNV();
            frm.maphanca = _maphancog;
            frm.ShowDialog();
        }

        private void barButtonItem2_ItemClick_1(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
			frmSaochepPhanca frm = new frmSaochepPhanca();
			frm.maphanca = _maphancog;
			frm.ShowDialog();
        }
    }
}