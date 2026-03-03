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
    public partial class frmSaochepPhanca : DevExpress.XtraEditors.XtraForm
    {
        public int maphanca;
        QLChamCongEntities db = new QLChamCongEntities();
        LoaiCaControllers _lc;
        ChiTietPhanCaControllers _ctpc;
        PhanCa_NV_CT_Controllers _bpcct;
        frmPhanCongChiTiet frmPCCT = (frmPhanCongChiTiet)Application.OpenForms["frmPhanCongChiTiet"];
        public frmSaochepPhanca()
        {
            InitializeComponent();
        }


        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                int nam = cal.SelectionRange.Start.Year;
                int thang = cal.SelectionRange.Start.Month;
                DateTime startOfWeek = cal.SelectionRange.Start.AddDays(-(int)cal.SelectionRange.Start.DayOfWeek + (int)DayOfWeek.Monday);

                var nvSelect = lstNV.Items.Cast<ListViewItem>().Where(x => x.Checked).Select(x => new
                {
                    ID = int.Parse(x.SubItems[0].Text),
                    Ten = x.SubItems[1].Text,
                }).ToList();

                if (nvSelect.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn ít nhất một nhân viên.", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int weeksToCopy = (int)numWeeksToCopy.Value;
                var weeklyShiftData = new Dictionary<int, Dictionary<int, string>>();

                foreach (var item in nvSelect)
                {
                    var shiftData = new Dictionary<int, string>();

                    for (int i = 0; i < 7; i++)
                    {
                        DateTime currentDay = startOfWeek.AddDays(i);
                        string fieldname = "D" + currentDay.Day.ToString();

                        var pcct = _ctpc.getItem(maphanca, item.ID);
                        if (pcct == null)
                        {
                            MessageBox.Show($"Không tìm thấy dữ liệu phân ca cho nhân viên ID: {item.ID} vào ngày {currentDay.ToShortDateString()}.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        string shiftValue = pcct.GetType().GetProperty(fieldname)?.GetValue(pcct, null)?.ToString() ?? string.Empty;
                        shiftData[i] = shiftValue;
                    }

                    weeklyShiftData[item.ID] = shiftData;
                }

                for (int w = 1; w <= weeksToCopy; w++)
                {
                    DateTime currentWeekStart = startOfWeek.AddDays(7 * w);
                    int currentYearMonth = currentWeekStart.Year * 100 + currentWeekStart.Month;

                    foreach (var item in nvSelect)
                    {
                        var shiftData = weeklyShiftData[item.ID];

                        for (int i = 0; i < 7; i++)
                        {
                            DateTime currentDay = currentWeekStart.AddDays(i);
                            string fieldname = "D" + currentDay.Day.ToString();
                            string shiftValue = shiftData[i];

                            // Update maphanca nếu tháng hoặc năm thay đổi
                            int dayYearMonth = currentDay.Year * 100 + currentDay.Month;

                            if (dayYearMonth != maphanca)
                            {
                                maphanca = dayYearMonth; // Cập nhật maphanca nếu cần thiết
                            }

                            var pcct = _ctpc.getItem(maphanca, item.ID);
                            if (pcct == null)
                            {
                                MessageBox.Show($"Không tìm thấy dữ liệu phân ca cho nhân viên ID: {item.ID} vào tuần {currentWeekStart.ToShortDateString()}.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            ChamCongFunc.execQuery($"UPDATE CHITIETPHANCA SET {fieldname} = '{shiftValue}' WHERE MAPHANCA={maphanca} AND MANV = {item.ID}");
                            PHANCA_NHANVIEN_CHITIET bcctnv = _bpcct.getItem(maphanca, item.ID, currentDay.Day);
                            if (bcctnv == null)
                            {
                                MessageBox.Show($"Không tìm thấy dữ liệu chi tiết phân ca cho nhân viên ID: {item.ID} vào ngày {currentDay.ToShortDateString()}.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            bcctnv.KYHIEU = shiftValue;

                            _bpcct.Update(bcctnv);
                            _ctpc.Update(pcct);
                        }
                    }
                }

                foreach (var item in lstNV.Items.Cast<ListViewItem>().Where(x => x.Checked))
                {
                    item.Checked = false;
                }
                frmPCCT.loadBangCong();

                MessageBox.Show($"Ca đã được sao chép cho {weeksToCopy} tuần bắt đầu từ " + startOfWeek.ToShortDateString(), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Notification", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmSaochepPhanca_Load(object sender, EventArgs e)
        {
            _lc = new LoaiCaControllers();
            _ctpc = new ChiTietPhanCaControllers();
            _bpcct = new PhanCa_NV_CT_Controllers();
            numWeeksToCopy.Value = 1; // Mặc định là 1 tuần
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

        private void numWeeksToCopy_ValueChanged(object sender, EventArgs e)
        {
            numWeeksToCopy.Minimum = 1;
            numWeeksToCopy.Maximum = 52; // Tối đa copy lên 52 tuần
            
            numWeeksToCopy.Width = 100;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}