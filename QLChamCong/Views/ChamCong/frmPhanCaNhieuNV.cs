using Controllers;
using Controllers.Func;
using DevExpress.XtraEditors;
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

namespace Views.ChamCong
{
    public partial class frmPhanCaNhieuNV : DevExpress.XtraEditors.XtraForm
    {
        public frmPhanCaNhieuNV()
        {
            InitializeComponent();
        }
        public int maphanca;
        QLChamCongEntities db = new QLChamCongEntities();
        LoaiCaControllers _lc;
        ChiTietPhanCaControllers _ctpc;
        PhanCa_NV_CT_Controllers _bpcct;
        frmPhanCongChiTiet frmPCCT = (frmPhanCongChiTiet)Application.OpenForms["frmPhanCongChiTiet"];
        private void frmPhanCaNhieuNV_Load(object sender, EventArgs e)
        {
            _lc = new LoaiCaControllers();
            _ctpc = new ChiTietPhanCaControllers();
            _bpcct = new PhanCa_NV_CT_Controllers();
            loadCombo();
            ColumnHeader columnHeaderMa = new ColumnHeader();
            columnHeaderMa.Text = "ID";
            columnHeaderMa.Width = 50;
            columnHeaderMa.TextAlign = HorizontalAlignment.Right;

            ColumnHeader columnHeaderTen = new ColumnHeader();
            columnHeaderTen.Text = "Tên Nhân Viên";
            columnHeaderTen.Width = 250;

            lstNV.Columns.Add(columnHeaderMa);
            lstNV.Columns.Add(columnHeaderTen);
            loadlstNV();
        }

        public void loadCombo()
        {
            cobCa.DataSource = _lc.getds();
            cobCa.DisplayMember = "TenLC";
            cobCa.ValueMember = "TenLC";
        }
        void loadlstNV()
        {
            var nvList = db.NHANVIENs.Where(x => x.Danghiviec == null).ToList();
            lstNV.Items.Clear();
            foreach (var nhanvien in nvList)
            {
                var item = new ListViewItem(nhanvien.Manv.ToString());
                item.SubItems.Add(nhanvien.Tennv);
                item.Tag = nhanvien; // Lưu trữ thông tin nhân viên trong Tag
                lstNV.Items.Add(item);
            }

            
        }

        private void BtnFind_Click(object sender, EventArgs e)
        {
            string searchText = txtID.Text.Trim().ToLower();

            foreach (ListViewItem item in lstNV.Items)
            {
                var nhanvien = (NHANVIEN)item.Tag;

                if (string.IsNullOrEmpty(searchText) || nhanvien.Tennv.ToLower().Contains(searchText))
                {
                    item.BackColor = SystemColors.Window; // Hoặc màu mặc định của ListView
                    item.ForeColor = SystemColors.WindowText; // Hoặc màu mặc định của văn bản
                }
                else
                {
                    item.BackColor = SystemColors.Control; // Hoặc màu nền ẩn
                    item.ForeColor = SystemColors.Control; // Hoặc màu văn bản ẩn
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                int nam = cal.SelectionRange.Start.Year;
                int thang = cal.SelectionRange.Start.Month;
                int ngay = cal.SelectionRange.Start.Day;
                DateTime d = DateTime.Parse(nam + "-" + thang + "-" + ngay);
                if (cobCa.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui lòng không để trống chấm công và thời gian nghỉ!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                string _value = cobCa.SelectedValue.ToString();
                string fieldname = "D" + ngay.ToString();

                if (cal.SelectionRange.Start.Year * 100 + cal.SelectionRange.Start.Month != maphanca)
                {
                    MessageBox.Show("Vui lòng thực hiện đúng kỳ công!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var nvSelect = lstNV.Items.Cast<ListViewItem>().Where(x => x.Checked).Select(x => new
                {
                    ID = int.Parse(x.SubItems[0].Text),
                    Ten = x.SubItems[1].Text,
                }).ToList();
                foreach (var item in nvSelect)
                {
                    var pcct = _ctpc.getItem(maphanca, item.ID);
                    ChamCongFunc.execQuery("UPDATE CHITIETPHANCA SET " + fieldname + " = '" + _value + "' WHERE MAPHANCA=" + maphanca + " AND MANV = " + item.ID);
                    int cngay = cal.SelectionStart.Day;
                    PHANCA_NHANVIEN_CHITIET bcctnv = _bpcct.getItem(maphanca, item.ID, cngay);
                    bcctnv.KYHIEU = _value;

                    _bpcct.Update(bcctnv);
                    _ctpc.Update(pcct);

                }
                foreach (var item in lstNV.Items.Cast<ListViewItem>().Where(x => x.Checked))
                {
                    item.Checked = false;
                }
                frmPCCT.loadBangCong();

            }
            catch (Exception)
            {
                MessageBox.Show("Vui lòng chọn ngày muốn cập nhật!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}