using System;
using System.Data;
using System.IO;
using System.Text;                      
using System.Windows.Forms;            
using ExcelDataReader;                 
using DevExpress.XtraEditors;          
using DevExpress.XtraBars;            
using DevExpress.XtraGrid;            
using DevExpress.XtraGrid.Views.Grid; 
using DevExpress.XtraEditors.Repository;
using ClosedXML.Excel;
using DevExpress.XtraReports.UI;
using System.Net.Mail;
using bai4.QuanLySanPhamTableAdapters;
using System.Linq;
namespace bai4
{
    public partial class Form_import_excel : Form
    {
        public Form_import_excel()
        {
            InitializeComponent();
        }
        LICH_XUAT_HANG_W28_2025TableAdapter adt_lxh = new LICH_XUAT_HANG_W28_2025TableAdapter();
        QuanLySanPham.LICH_XUAT_HANG_W28_2025DataTable table_lxh = new QuanLySanPham.LICH_XUAT_HANG_W28_2025DataTable();
        string selectedFilePath = "";
        private DataSet excelData;
        RepositoryItemComboBox repositoryComboBox = new RepositoryItemComboBox();
        DataTable dtcopy;
        
        private void ImportExcelToGrid(string filePath)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var reader = ExcelReaderFactory.CreateReader(stream))
            {
                var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                {
                    ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                    {
                        UseHeaderRow = true
                    }
                });

                excelData = result;
            }

            // Cập nhật ComboBox
            comboBoxSheets.Edit = repositoryComboBox;
            repositoryComboBox.Items.Clear();

            foreach (DataTable table in excelData.Tables)
            {
                repositoryComboBox.Items.Add(table.TableName);
            }

            int sheetCount = repositoryComboBox.Items.Count;

            if (sheetCount == 1)
            {
                comboBoxSheets.EditValue = repositoryComboBox.Items[0];
                LoadSheetToGrid(excelData.Tables[0]); // ✅ dùng hàm riêng
                comboBoxSheets.Enabled = false;
            }
            else if (sheetCount > 1)
            {
                comboBoxSheets.EditValue = repositoryComboBox.Items[0];
                LoadSheetToGrid(excelData.Tables[0]);
                comboBoxSheets.Enabled = true;
            }
        }
        private void LoadSheetToGrid(DataTable sheet)
        {
            gridControl_excel.DataSource = null;
            gridView1.Columns.Clear(); // ❗ cần clear nếu cấu trúc cũ còn giữ lại

            gridControl_excel.DataSource = sheet;
            gridView1.PopulateColumns(); // tạo lại cột
        }
        private void btn_Them_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Excel files (*.xlsx;*.xls)|*.xlsx;*.xls";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedFilePath = ofd.FileName;
                    XtraMessageBox.Show("Đã chọn file: " + selectedFilePath);

                    ImportExcelToGrid(selectedFilePath);
                }
                else
                {
                    XtraMessageBox.Show("Bạn chưa chọn file Excel!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
        }

        private void comboBoxSheets_EditValueChanged(object sender, EventArgs e)
        {
            string sheetName = comboBoxSheets.EditValue?.ToString();
            if (!string.IsNullOrEmpty(sheetName) && excelData != null && excelData.Tables.Contains(sheetName))
            {
                // Tạo bản sao để người dùng sửa mà không ảnh hưởng trực tiếp sheet gốc
                dtcopy = excelData.Tables[sheetName].Copy();

                // Gán vào Grid để chỉnh sửa
                LoadSheetToGrid(dtcopy);
            }
        }
        private void barButtonItem4_ItemClick(object sender, ItemClickEventArgs e)
        {

        }

        private void btn_LamMoi_ItemClick(object sender, ItemClickEventArgs e)
        {
            string sheetName = comboBoxSheets.EditValue?.ToString();

            if (!string.IsNullOrEmpty(sheetName) && excelData != null && excelData.Tables.Contains(sheetName))
            {
                // Tạo lại bản sao từ sheet gốc trong excelData
                dtcopy = excelData.Tables[sheetName].Copy();

                // Gán lại vào GridControl
                gridControl_excel.DataSource = dtcopy;
                gridView1.RefreshData();
            }
            else
            {
                XtraMessageBox.Show("Không thể làm mới vì chưa chọn sheet hoặc dữ liệu không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_in_ItemClick(object sender, ItemClickEventArgs e)
        {
            DataTable dt = gridControl_excel.DataSource as DataTable;

            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để in!");
                return;
            }

            XtraReport_Excel1 report = new XtraReport_Excel1();
            report.DataSource = dt;
            report.DataMember = dt.TableName;  // Cần dòng này nếu có nhiều bảng

            ReportPrintTool printTool = new ReportPrintTool(report);
        }

        private void btn_Xoa_ItemClick(object sender, ItemClickEventArgs e)
        {
            GridView view = gridView1;

            if (view.SelectedRowsCount > 0)
            {
                // Xác nhận trước khi xóa
                DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa dòng đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    // Xóa tất cả các dòng đang chọn
                    view.DeleteSelectedRows();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void barButtonItem5_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFilePath))
            {
                XtraMessageBox.Show("Chưa chọn file Excel!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SaveAllSheetsToExcel(selectedFilePath, excelData);
        }
        private bool IsFileLocked(string filePath)
        {
            try
            {
                using (FileStream fs = File.Open(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                {
                    return false;
                }
            }
            catch (IOException)
            {
                return true;
            }

        }
        private void SaveAllSheetsToExcel(string filePath, DataSet excelData)
        {
            try
            {
                // Đảm bảo dữ liệu từ GridView đã được cập nhật về DataSource
                gridView1.CloseEditor();
                gridView1.UpdateCurrentRow();

                string activeSheetName = comboBoxSheets.EditValue?.ToString();

                if (string.IsNullOrEmpty(activeSheetName))
                {
                    XtraMessageBox.Show("Không xác định được sheet đang hiển thị!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Lấy dữ liệu đã chỉnh từ GridControl
                DataTable updatedTable = gridControl_excel.DataSource as DataTable;

                if (updatedTable == null)
                {
                    XtraMessageBox.Show("Không tìm thấy dữ liệu từ GridControl.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Xác nhận các thay đổi (vd: dòng xóa, chỉnh sửa)
                updatedTable.AcceptChanges();

                using (var workbook = new XLWorkbook())
                {
                    foreach (DataTable table in excelData.Tables)
                    {
                        string sheetName = table.TableName;

                        DataTable dataToWrite;

                        if (sheetName == activeSheetName)
                        {
                            dataToWrite = updatedTable;
                        }
                        else
                        {
                            dataToWrite = table;
                        }

                        // Đảm bảo sheet có dữ liệu để ghi
                        if (dataToWrite != null)
                        {
                            workbook.Worksheets.Add(dataToWrite, sheetName);
                        }
                    }

                    // Ghi đè lại file
                    workbook.SaveAs(filePath);
                    XtraMessageBox.Show("✅ Đã lưu tất cả sheet vào file Excel!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("❌ Lỗi khi lưu Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        bool KiemTraDungLuongSheet()
        {
            // 1. Lấy dữ liệu sheet đang chọn
            string selectedSheet = comboBoxSheets.EditValue?.ToString();
            if (string.IsNullOrEmpty(selectedSheet) || !excelData.Tables.Contains(selectedSheet))
            {
                MessageBox.Show("Sheet không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            DataTable dt = excelData.Tables[selectedSheet];

            // 2. Xuất sheet ra file tạm
            string tempPath = Path.Combine(Path.GetTempPath(), $"{selectedSheet}_temp.xlsx");

            using (var wb = new ClosedXML.Excel.XLWorkbook())
            {
                wb.Worksheets.Add(dt, selectedSheet);
                wb.SaveAs(tempPath);
            }

            // 3. Kiểm tra dung lượng file tạm
            FileInfo fileInfo = new FileInfo(tempPath);

            // Tính ra megabyte (MB)
            double fileSizeMB = fileInfo.Length / (1024.0 * 1024.0);

            // Hiển thị dung lượng
            MessageBox.Show($"{fileSizeMB:N2} MB");

            if (fileSizeMB > 25)
            {
                MessageBox.Show("⚠️ Sheet này lớn hơn 25MB. Không cho lưu vào CSDL!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                File.Delete(tempPath); // Xóa file tạm
                return false;
            }
            File.Delete(tempPath);
            return true;
        }
        private void btn_XacNhan_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!KiemTraDungLuongSheet())
            {
                return;
            }
            string selectedSheet = comboBoxSheets.EditValue?.ToString();
            DataTable sheet = excelData.Tables[selectedSheet];
            Form_GuiMail frm = new Form_GuiMail(selectedSheet,sheet);
            frm.FormClosed += Frm_FormClosed;
            frm.ShowDialog();
        }

        private void Frm_FormClosed(object sender, FormClosedEventArgs e)
        {
            insertCSDL();
        }

        public void insertCSDL()
        {
            // Lấy dữ liệu từ GridControl
            DataTable dt = gridControl_excel.DataSource as DataTable;

            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để thêm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Khởi tạo TableAdapter
            var adt_lxh = new LICH_XUAT_HANG_W28_2025TableAdapter();

            foreach (DataRow row in dt.Rows)
            {
                try
                {
                    // Bỏ qua dòng trống
                    if (row.ItemArray.All(field => field == null || string.IsNullOrWhiteSpace(field.ToString())))
                        continue;

                    // Ép kiểu an toàn
                    int week = int.TryParse(row["WEEK"]?.ToString(), out int tmpWeek) ? tmpWeek : 0;
                    decimal order = decimal.TryParse(row["ORDER"]?.ToString(), out decimal tmpOrder) ? tmpOrder : 0;
                    decimal iman = decimal.TryParse(row["IMAN"]?.ToString(), out decimal tmpIman) ? tmpIman : 0;
                    string spl = row["SPL"]?.ToString();
                    string brand = row["BRAND"]?.ToString();
                    decimal model = decimal.TryParse(row["MODEL"]?.ToString(), out decimal tmpModel) ? tmpModel : 0;

                    // Đổi tên đúng cột nếu cần (vd: nếu tên hiển thị là "PRODUCT NAME")
                    string productName = row.Table.Columns.Contains("PRODUCT NAME") ? row["PRODUCT NAME"]?.ToString() : row["PRODUCT_NAME"]?.ToString();

                    string destination = row["DESTINATION"]?.ToString();
                    string orderedQtyStr = row.Table.Columns.Contains("ORDERED_QTY") ? row["ORDERED_QTY"]?.ToString() : row["ORDERED QTY"]?.ToString();
                    decimal orderedQty = decimal.TryParse(orderedQtyStr, out decimal tmpQty) ? tmpQty : 0;
                    string xnXacNhan = row["XN XAC NHAN"]?.ToString();
                    string ehd = row["EHD"]?.ToString();
                    decimal ehdNew = decimal.TryParse(row["EHD NEW"]?.ToString(), out decimal tmpEhdNew) ? tmpEhdNew : 0;
                    string chd = row["CHD"]?.ToString();

                    // Cột này tên có dấu ngoặc kép
                    string ehdChdAlert = row.Table.Columns.Contains("\"EHD_CHD\"_Alert") ? row["\"EHD_CHD\"_Alert"]?.ToString() : null;

                    string chuyenMay = row["Chuyền May"]?.ToString();
                    int factorySite = int.TryParse(row["FACTORY SITE"]?.ToString(), out int tmpFactory) ? tmpFactory : 0;
                    string season = row["SEASON"]?.ToString();
                    string soLenhCap = row["Số lệnh cấp"]?.ToString();
                    string cbmh = row["CBMH"]?.ToString();
                    string ghiChu = row["Ghi chú"]?.ToString();
                    string column20 = row.Table.Columns.Contains("Column20") ? row["Column20"]?.ToString() : null;

                    adt_lxh.Insert(
                        week, order, iman, spl, brand, model, productName, destination,
                        orderedQty, xnXacNhan, ehd, ehdNew, chd, ehdChdAlert,
                        chuyenMay, factorySite, season, soLenhCap, cbmh, ghiChu, column20
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thêm dòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            MessageBox.Show("Đã thêm dữ liệu từ Excel vào CSDL thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Form_import_excel_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'quanLySanPham.LICH_XUAT_HANG_W28_2025' table. You can move, or remove it, as needed.
            this.lICH_XUAT_HANG_W28_2025TableAdapter.Fill(this.quanLySanPham.LICH_XUAT_HANG_W28_2025);

        }
    }
}
