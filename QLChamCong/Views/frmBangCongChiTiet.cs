using Controllers;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Mask;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Controllers.Func;
using Views.ChamCong;
using Models;
using Views.Reports;
using DevExpress.XtraReports.UI;
using DevExpress.Utils.Gesture;
using System.Security.Cryptography;
using System.Data.Entity.Migrations;

namespace Views
{
	public partial class frmBangCongChiTiet : DevExpress.XtraEditors.XtraForm
	{
		public frmBangCongChiTiet()
		{
			InitializeComponent();
			this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.gcBangCongChiTiet.ContextMenuStrip = this.contextMenuStrip1;
		}

		private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
		{

		}

		private void btn_Huy_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			

			loadBangCong();
		}

		NhanVienController _nv;
		KyCongControllers _kc;
		KyCongChiTietControllers _kcct;
		BangCong_NV_CT_Controllers _bcchitiet;
		PhanCa_NV_CT_Controllers _pcct;
		PhanCaControllers _pc;
		
		public int _thang, _nam, _makycong;
		private void frmBangCongChiTiet_Load(object sender, EventArgs e)
		{
			_bcchitiet = new BangCong_NV_CT_Controllers();
			_nv = new NhanVienController();
			_kc = new KyCongControllers();
			_kcct = new KyCongChiTietControllers();
			_pcct = new PhanCa_NV_CT_Controllers();
			_pc = new PhanCaControllers();
			gcBangCongChiTiet.DataSource = _kcct.getds(_makycong);
			CustomView(_thang,_nam);
			cobNam.Text = _nam.ToString();
			cobThang.Text = _thang.ToString();
			btnUpdate.Enabled = false;
			gvBangCongChiTiet.OptionsBehavior.Editable = false;
		}
		public void loadBangCong()
		{

			QLChamCongEntities db = new QLChamCongEntities();
			_kcct = new KyCongChiTietControllers();
			List<NHANVIEN> lstNV = _nv.getds();
			
			foreach (var item in lstNV)
			{
				for (int i = 1; i <= GetDayNumber(int.Parse(cobThang.Text), int.Parse(cobNam.Text)); i++)
				{
					BANGCONG_NHANVIEN_CHITIET _bcct = _bcchitiet.getItem(_makycong, item.Manv, i);

					if (_bcct == null)
					{
						// Nếu _bcct là null, tiếp tục vòng lặp
						continue;
					}
					if (_bcct.THU == "Chủ nhật"  )
					{
						if(_bcct.KYHIEU == "X" || _bcct.KYHIEU == "CT")
						{
							_bcct.CONGCHUNHAT = 1;
						}
					}

					string fieldname = "D" + i;
					
					ChamCongFunc.execQuery($"UPDATE KYCONGCHITIET SET {fieldname} = '{_bcct.KYHIEU}' WHERE MAKYCONG={_makycong} AND MANV = {_bcct.MANV}");

					double tongNgayCong = _bcchitiet.tongNgayCong(_makycong, item.Manv);
					double tongngayphep = _bcchitiet.tongNgayPhep(_makycong, item.Manv);
					double tongngaykhongphep = _bcchitiet.tongNgayKhongPhep(_makycong, item.Manv);
					double tongCongLe = _bcchitiet.tongCongLe(_makycong, item.Manv);
					double tongCongCN = _bcchitiet.tongCongCN(_makycong, item.Manv);

					var kcct = _kcct.getItem(_makycong, item.Manv);

					if (kcct != null)
					{
						kcct.TONGNGAYCONG = tongNgayCong;
						kcct.NGAYPHEP = tongngayphep;
						kcct.NGHIKHONGPHEP = tongngaykhongphep;
						kcct.CONGCHUNHAT = tongCongCN;
						kcct.CONGNGAYLE = tongCongLe;

						_kcct.Update(kcct);
					}
				}
			}
			db.SaveChanges();

			gcBangCongChiTiet.DataSource = _kcct.getds(int.Parse(cobNam.Text) * 100 + int.Parse(cobThang.Text));
			CustomView(int.Parse(cobThang.Text), int.Parse(cobNam.Text));
			gvBangCongChiTiet.OptionsBehavior.Editable = false;
		}

			private void btn_Phatsinh_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			QLChamCongEntities db = new QLChamCongEntities();
			if (_kc.CheckPhatSinh(int.Parse(cobNam.Text) * 100 + int.Parse(cobThang.Text)) == true)
			{
				MessageBox.Show("Kỳ công đã tồn tại!", "Notification");
				return;
			}

			List<NHANVIEN> lstNV = _nv.getds();
			_kcct.phatSinhKyCongChiTiet( int.Parse(cobThang.Text),int.Parse(cobNam.Text));
			foreach (var item in lstNV)
			{
				for (int i = 1; i <= GetDayNumber(int.Parse(cobThang.Text), int.Parse(cobNam.Text)); i++)
				{
					BANGCONG_NHANVIEN_CHITIET _bcct = new BANGCONG_NHANVIEN_CHITIET();
					_bcct.MANV = item.Manv;
					_bcct.HOTEN = item.Tennv;
					//_bcct.GIOVAO = "08:00";
					//_bcct.GIORA = "17:00";
					_bcct.NGAY = DateTime.Parse(cobNam.Text + "-" + cobThang.Text + "-" + i.ToString());
					var ca = db.PHANCA_NHANVIEN_CHITIET.FirstOrDefault(x => x.NGAY == _bcct.NGAY && x.MANV == item.Manv);
					var loaica = db.LOAICAs.ToList();
					string ngay = "D" + i;
					if (ca != null)
					{
						foreach (var a in loaica)
						{
							//var checkin = db.CHECKINs.Where(x => x.Ngay == _bcct.NGAY && x.Manv == item.Manv).ToList();

							if (ca.KYHIEU == a.TenLC)
							{


                                var checkin = db.CHECKINs.Where(x => x.Ngay == _bcct.NGAY && x.Manv == item.Manv)
                 .OrderByDescending(x => x.ID)
                 .FirstOrDefault();
                                if (checkin != null)
                                {
                                    _bcct.GIOVAO = checkin.Giovao.ToString();
                                }
                                else
                                {
                                    _bcct.GIOVAO = ""; // Hoặc giá trị mặc định bạn muốn gán
                                }

                                var checkout = db.CHECKOUTs.Where(x => x.Ngay == _bcct.NGAY && x.Manv == item.Manv)
                                                           .OrderByDescending(x => x.ID)
                                                           .FirstOrDefault();
                                if (checkout != null)
                                {
                                    _bcct.GIORA = checkout.Giora.ToString();
                                }
                                else
                                {
                                    _bcct.GIORA = ""; // Hoặc giá trị mặc định bạn muốn gán
                                }

                                if (TimeSpan.TryParse(_bcct.GIOVAO, out TimeSpan giovaoBcct) &&
                            TimeSpan.TryParse(_bcct.GIORA, out TimeSpan gioraBcct))
                                {
                                    TimeSpan giovao = a.Giovao.Value.TimeOfDay;
                                    TimeSpan giora = a.Giora.Value.TimeOfDay;
                                    bool condition1 = giovaoBcct >= giovao.Add(TimeSpan.FromMinutes(-60)) && giovaoBcct <= giovao;
                                    bool condition2 = gioraBcct <= giora.Add(TimeSpan.FromMinutes(60)) && gioraBcct >= giora;

									if (condition1 == true && condition2 == true)
                                    {
                                        
										_bcct.KYHIEU = "X";
                                        _bcct.NGAYCONG = 1;
										continue;
                                        
                                    }
                                    if (giovaoBcct > giovao.Add(TimeSpan.FromMinutes(60)) || giovaoBcct < giovao.Add(TimeSpan.FromMinutes(-60)))
                                    {
                                        _bcct.KYHIEU = "S";
                                        _bcct.NGAYCONG = 0;
                                    }
                                    else
                                    {
                                        _bcct.KYHIEU = "T";
                                        _bcct.NGAYCONG = 1;
                                    }
                                }


                            }
							
						}
					
					}
					else
					{
						_bcct.KYHIEU = " ";
						_bcct.NGAYCONG = 0;
					}
					_bcct.THU = ChamCongFunc.layThuTrongTuan(int.Parse(cobNam.Text), int.Parse(cobThang.Text), i);
					_bcct.NGAYPHEP = 0;
					_bcct.CONNGAYLE = 0;
					_bcct.CONGCHUNHAT = 0;
					
					if (_bcct.THU == "Chủ nhật")
					{
						if (_bcct.KYHIEU == "X" || _bcct.KYHIEU == "CT")
						{
							_bcct.CONGCHUNHAT = 1;
						}
						else
						{
							_bcct.KYHIEU = "CN";
							_bcct.NGAYCONG = 0;
						}
					}
					
					_bcct.MAKYCONG = _makycong;
					_bcct.CREATE_BY = 2;
					_bcct.CREATE_DAE = DateTime.Now;
					_bcchitiet.Add(_bcct);

					//string nam = _makycong.ToString().Substring(0, 4);
					//string thang = _makycong.ToString().Substring(4);

					//DateTime d = DateTime.Parse(nam + "-" + thang + "-" + i);
					//string fieldname = "D" + d.Day;
					//ChamCongFunc.execQuery("UPDATE KYCONGCHITIET SET " + fieldname + " = '" + _bcct.KYHIEU + "' WHERE MAKYCONG=" + _makycong + " AND MANV = " + _bcct.MANV);
					//double tongNgayCong = _bcchitiet.tongNgayCong(_makycong, item.Manv);
					//double tongngayphep = _bcchitiet.tongNgayPhep(_makycong, item.Manv);
					//double tongngaykhongphep = _bcchitiet.tongNgayKhongPhep(_makycong, item.Manv);
					//double tongCongLe = _bcchitiet.tongCongLe(_makycong, item.Manv);
					//double tongCongCN = _bcchitiet.tongCongCN(_makycong, item.Manv);

					//var kcct = _kcct.getItem(_makycong, item.Manv);

					//kcct.TONGNGAYCONG = tongNgayCong;
					//kcct.NGAYPHEP = tongngayphep;
					//kcct.NGHIKHONGPHEP = tongngaykhongphep;
					//kcct.CONGCHUNHAT = tongCongCN;
					//kcct.CONGNGAYLE = tongCongLe;

					//_kcct.Update(kcct);
					//loadBangCong();
				}
				db.SaveChanges();
			}


			var kc = _kc.getItem(int.Parse(cobNam.Text) * 100 + int.Parse(cobThang.Text));
			kc.TRANGTHAI = true;
			_kc.Update(kc);
			db.SaveChanges();



			loadBangCong();
		}


		private void btnView_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			loadBangCong();
		}

		private void btnIn_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			List<KYCONGCHITIET> lst = _kcct.getds(_makycong);
			rptBangCongTongHop rpt = new rptBangCongTongHop(lst, _makycong.ToString());
			rpt.ShowRibbonPreview();
		}

		private void btn_Dong_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			this.Close();
		}

		private void mnCapNhat_Click(object sender, EventArgs e)
		{
			
		}

		private void cậpNhậtNgàyCôngToolStripMenuItem_Click(object sender, EventArgs e)
		{
			
		}

		private void btnCapNhat_Opening(object sender, CancelEventArgs e)
		{
			frmCapNhatNgayCong frm = new frmCapNhatNgayCong();
			frm._makycong = _makycong;
			frm._manv = int.Parse(gvBangCongChiTiet.GetFocusedRowCellValue("MANV").ToString());
			frm._tennv = gvBangCongChiTiet.GetFocusedRowCellValue("TENNV").ToString();
			frm._ngay = gvBangCongChiTiet.FocusedColumn.FieldName.ToString();
			frm.ShowDialog();
		}

		private void btnCapNhat_Click(object sender, EventArgs e)
		{
			frmCapNhatNgayCong frm = new frmCapNhatNgayCong();
			frm._makycong = _makycong;
			frm._manv = int.Parse(gvBangCongChiTiet.GetFocusedRowCellValue("MANV").ToString());
			frm._tennv = gvBangCongChiTiet.GetFocusedRowCellValue("TENNV").ToString();
			frm._ngay = gvBangCongChiTiet.FocusedColumn.FieldName.ToString();
			frm.ShowDialog();
		}

		private void gcBangCongChiTiet_EmbeddedNavigator_MouseUp(object sender, MouseEventArgs e)
		{
			if(e.Button == MouseButtons.Right)
			{
				contextMenuStrip1.Show(gcBangCongChiTiet, e.Location);
			}
		}

		private void gcBangCongChiTiet_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				// Hiển thị contextmenustrip tại vị trí click chuột
				contextMenuStrip1.Show(Cursor.Position);
			}
		}

		private void gvBangCongChiTiet_MouseUp(object sender, MouseEventArgs e)
		{
			if(e.Button == MouseButtons.Right)

			{
				
				btnUpdate.Enabled = true;
				// Lấy tọa độ chuột và hiển thị ContextMenuStrip
				//contextMenuStrip1.Show(gcBangCongChiTiet, new Point(e.X, e.Y));
			}
		}

		private void btnUpdate_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
		{
			QLChamCongEntities db = new QLChamCongEntities();
			frmCapNhatNgayCong frm = new frmCapNhatNgayCong();
			frm._makycong = _makycong;
			frm._manv = int.Parse(gvBangCongChiTiet.GetFocusedRowCellValue("MANV").ToString());
			frm._tennv = gvBangCongChiTiet.GetFocusedRowCellValue("TENNV").ToString();
			frm._ngay = gvBangCongChiTiet.FocusedColumn.FieldName.ToString();
			var nv = db.NHANVIENs.Find(frm._manv);
			var pb = db.PHONGBANs.Find(nv.Mapb);
			frm._tenpb = pb.Tenpb;
			frm.ShowDialog();
			btnUpdate.Enabled = false;
		}

		private void gvBangCongChiTiet_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
		{
			if (e.CellValue == null)
			{

			}
			else
			{
				if (e.CellValue.ToString() == "P")
				{
					e.Appearance.BackColor = Color.DarkGray;
				}
				if (e.CellValue.ToString() == "V")
				{
					e.Appearance.BackColor = Color.Green;
					e.Appearance.ForeColor = Color.White;
				}
				if (e.CellValue.ToString() == "VR")
				{
					e.Appearance.BackColor = Color.Violet;
					e.Appearance.ForeColor = Color.Yellow;
				}
				if (e.CellValue.ToString() == "CT")
				{
					e.Appearance.BackColor = Color.SkyBlue;
					//e.Appearance.ForeColor = Color.Yellow;
				}
			}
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

		//private void CustomView(int thang, int nam)
		//{
		//	// gvBangCongChiTiet.RestoreLayoutFromXml(Application.StartupPath + @"\BangCong_Layout.xml");

		//	// Setup text edit for columns
		//	foreach (GridColumn gridColumn in gvBangCongChiTiet.Columns)
		//	{
		//		if (gridColumn.FieldName == "TENNV") continue;

		//		RepositoryItemTextEdit textEdit = new RepositoryItemTextEdit();
		//		textEdit.Mask.MaskType = MaskType.RegEx;
		//		textEdit.Mask.EditMask = @"\p{Lu}+";
		//		gridColumn.ColumnEdit = textEdit;
		//	}

		//	// Get the number of days in the month
		//	int soNgayTrongThang = GetDayNumber(thang, nam);
		//	if (soNgayTrongThang <= 0)
		//	{
		//		throw new ArgumentOutOfRangeException("Số ngày trong tháng không hợp lệ.");
		//	}

		//	// Loop through each day of the month
		//	for (int i = 1; i <= soNgayTrongThang; i++)
		//	{
		//		DateTime newDate = new DateTime(nam, thang, i);
		//		string fieldName = "D" + i;

		//		// Ensure the column exists, or create a new one if necessary
		//		GridColumn column = gvBangCongChiTiet.Columns[fieldName];
		//		if (column == null)
		//		{
		//			column = new GridColumn
		//			{
		//				FieldName = fieldName,
		//				Visible = true
		//			};
		//			gvBangCongChiTiet.Columns.Add(column);
		//		}

		//		// Set common properties for the column
		//		column.AppearanceHeader.Font = new Font("Tahoma", 8, FontStyle.Regular);
		//		column.OptionsColumn.AllowEdit = true;
		//		column.AppearanceCell.ForeColor = Color.Black;
		//		column.AppearanceCell.BackColor = Color.Transparent;
		//		column.OptionsColumn.AllowFocus = true;

		//		// Customize column based on the day of the week
		//		switch (newDate.DayOfWeek)
		//		{
		//			case DayOfWeek.Monday:
		//				column.Caption = "T2/" + i.ToString();
		//				column.AppearanceHeader.ForeColor = Color.Blue;
		//				column.AppearanceHeader.BackColor = Color.Transparent;
		//				break;
		//			case DayOfWeek.Tuesday:
		//				column.Caption = "T3/" + i;
		//				column.AppearanceHeader.ForeColor = Color.Blue;
		//				column.AppearanceHeader.BackColor = Color.Transparent;
		//				break;
		//			case DayOfWeek.Wednesday:
		//				column.Caption = "T4/" + i;
		//				column.AppearanceHeader.ForeColor = Color.Blue;
		//				column.AppearanceHeader.BackColor = Color.Transparent;
		//				break;
		//			case DayOfWeek.Thursday:
		//				column.Caption = "T5/" + i;
		//				column.AppearanceHeader.ForeColor = Color.Blue;
		//				column.AppearanceHeader.BackColor = Color.Transparent;
		//				break;
		//			case DayOfWeek.Friday:
		//				column.Caption = "T6/" + i;
		//				column.AppearanceHeader.ForeColor = Color.Blue;
		//				column.AppearanceHeader.BackColor = Color.Transparent;
		//				break;
		//			case DayOfWeek.Saturday:
		//				column.Caption = "T7" ;
		//				column.AppearanceHeader.ForeColor = Color.Red;
		//				column.AppearanceHeader.BackColor = Color.Violet;
		//				column.AppearanceCell.BackColor = Color.Khaki;
		//				break;
		//			case DayOfWeek.Sunday:
		//				column.Caption = "CN";
		//				column.OptionsColumn.AllowEdit = false;
		//				column.AppearanceHeader.ForeColor = Color.Red;
		//				column.AppearanceHeader.BackColor = Color.GreenYellow;
		//				column.AppearanceCell.BackColor = Color.Orange;
		//				break;
		//		}
		//	}
		//}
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
	}
}
