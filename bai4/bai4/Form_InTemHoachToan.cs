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
using System.Drawing;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraGrid.Columns;
using System.Collections.Generic;
using System.Drawing.Printing;
using DevExpress.Utils;

namespace bai4
{
    public partial class Form_InTemHoachToan : Form
    {
        public Form_InTemHoachToan()
        {
            InitializeComponent();
        }
        ThongTinHoachToanTableAdapter adt_ttht = new ThongTinHoachToanTableAdapter();
        private void Form_InTemHoachToan_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'quanLySanPham.ThongTinHoachToan' table. You can move, or remove it, as needed.
            this.thongTinHoachToanTableAdapter.Fill(this.quanLySanPham.ThongTinHoachToan);
            load_LookupEdit_XiNghiep();
            load_LookupEdit_MaHang();
            load_LookupEdit_LenhSanXuat();
            load_LookupEdit_PhieuHoachToan();
            gridView1.OptionsSelection.MultiSelect = true;
            gridView1.OptionsSelection.MultiSelectMode = GridMultiSelectMode.CellSelect;

            gridView1.OptionsClipboard.CopyColumnHeaders = DefaultBoolean.False;
            gridView1.OptionsClipboard.AllowCopy = DefaultBoolean.True;
        }

       
        private void load_LookupEdit_XiNghiep()
        {
            DataTable dt = adt_ttht.GetDataBy_XiNghiep();
            lookUpEdit_XiNghiep.Properties.DataSource = dt;
            lookUpEdit_XiNghiep.Properties.DisplayMember = "TenPhongBan";
            lookUpEdit_XiNghiep.Properties.ValueMember = "TenPhongBan";
            // Xóa cột cũ nếu có
            lookUpEdit_XiNghiep.Properties.Columns.Clear();

            // Duyệt các cột trong DataTable và ẩn hết trừ "TenPhongBan"
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName == "TenPhongBan")
                {
                    lookUpEdit_XiNghiep.Properties.Columns.Add(
                        new DevExpress.XtraEditors.Controls.LookUpColumnInfo(col.ColumnName, "Xí Nghiệp"));
                }
                else
                {
                    // Thêm cột nhưng ẩn
                    lookUpEdit_XiNghiep.Properties.Columns.Add(
                        new DevExpress.XtraEditors.Controls.LookUpColumnInfo(col.ColumnName) { Visible = false });
                }
            }
        }
        private void load_LookupEdit_MaHang()
        {
            DataTable dt = adt_ttht.GetDataBy_MaHang();
            searchLookUpEdit_MaHang.Properties.DataSource = dt;
            searchLookUpEdit_MaHang.Properties.DisplayMember = "MaHang";
            searchLookUpEdit_MaHang.Properties.ValueMember = "MaHang";

            // Xóa cột cũ nếu có
            searchLookUpEdit_MaHang.Properties.View.Columns.Clear();

            // Tạo lại cột hiển thị: chỉ cho phép hiển thị cột "MaHang"
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName == "MaHang")
                {
                    searchLookUpEdit_MaHang.Properties.View.Columns.AddVisible("MaHang", "Mã hàng");
                }
                else
                {
                    // Thêm nhưng ẩn (hoặc bỏ qua nếu không cần truy xuất ngầm)
                    var column = searchLookUpEdit_MaHang.Properties.View.Columns.AddVisible(col.ColumnName);
                    column.Visible = false;
                }
            }
        }
        private void load_LookupEdit_LenhSanXuat()
        {
            DataTable dt = adt_ttht.GetDataBy_LenhSanXuat();
            searchLookUpEdit_LenhSanXuat.Properties.DataSource = dt;
            searchLookUpEdit_LenhSanXuat.Properties.DisplayMember = "LenhSanXuat";
            searchLookUpEdit_LenhSanXuat.Properties.ValueMember = "LenhSanXuat";

            // Xóa các cột hiển thị cũ trong GridView bên trong SearchLookUpEdit
            searchLookUpEdit_LenhSanXuat.Properties.View.Columns.Clear();

            // Chỉ thêm cột "LenhSanXuat", các cột khác thêm nhưng ẩn
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName == "LenhSanXuat")
                {
                    searchLookUpEdit_LenhSanXuat.Properties.View.Columns.AddVisible("LenhSanXuat", "Lệnh sản xuất");
                }
                else
                {
                    var column = searchLookUpEdit_LenhSanXuat.Properties.View.Columns.AddVisible(col.ColumnName);
                    column.Visible = false;
                }
            }
        }
        private void load_LookupEdit_PhieuHoachToan()
        {
            DataTable dt = adt_ttht.GetDataBy_PhieuHoachToan();
            searchLookUpEdit_PhieuHoachToan.Properties.DataSource = dt;
            searchLookUpEdit_PhieuHoachToan.Properties.DisplayMember = "PhieuHoachToanId";
            searchLookUpEdit_PhieuHoachToan.Properties.ValueMember = "PhieuHoachToanId";

            // Xóa cột cũ nếu có
            searchLookUpEdit_PhieuHoachToan.Properties.View.Columns.Clear();

            // Thêm lại các cột: chỉ hiển thị cột "PhieuHoachToanId", còn lại ẩn
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName == "PhieuHoachToanId")
                {
                    searchLookUpEdit_PhieuHoachToan.Properties.View.Columns.AddVisible("PhieuHoachToanId", "Phiếu hoạch toán");
                }
                else
                {
                    var column = searchLookUpEdit_PhieuHoachToan.Properties.View.Columns.AddVisible(col.ColumnName);
                    column.Visible = false;
                }
            }
        }

        private void chk_Tang_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_TangTheoSize.Checked)
            {
                chk_GiamTheoBanMay.Checked = false;
                chk_GiamTheoSize.Checked = false;
                chk_TangTheoBanMay.Checked = false;
            }
            else
            {
                chk_TangTheoSize.Checked = false;
            }
        }

        private void chk_GiamTheoSize_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_GiamTheoSize.Checked)
            {
                chk_GiamTheoBanMay.Checked = false;
                chk_TangTheoSize.Checked = false;
                chk_TangTheoBanMay.Checked = false;
            }
            else
            {
                chk_GiamTheoSize.Checked = false;
            }
        }

        private void chk_TangTheoBanMay_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_TangTheoBanMay.Checked)
            {
                chk_GiamTheoBanMay.Checked = false;
                chk_TangTheoSize.Checked = false;
                chk_GiamTheoSize.Checked = false;
            }
            else
            {
                chk_TangTheoBanMay.Checked = false;
            }
        }

        private void chk_GiamTheoBanMay_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_GiamTheoBanMay.Checked)
            {
                chk_TangTheoBanMay.Checked = false;
                chk_TangTheoSize.Checked = false;
                chk_GiamTheoSize.Checked = false;
            }
            else
            {
                chk_GiamTheoBanMay.Checked = false;
            }
        }

        private void btn_Loc_Click(object sender, EventArgs e)
        {
            DataTable dt = adt_ttht.GetData();
            DataView dv = new DataView(dt);
            string dk = "";
            if (lookUpEdit_XiNghiep.EditValue != null)
            {
                dk += string.Format("tenphongban like '{0}'", lookUpEdit_XiNghiep.EditValue.ToString());
            }
            if (searchLookUpEdit_MaHang.EditValue != null)
            {
                if (string.IsNullOrEmpty(dk))
                {
                    dk += string.Format(" mahang like '{0}'", searchLookUpEdit_MaHang.EditValue.ToString());
                }
                else
                {
                    dk += string.Format(" and mahang like '{0}'", searchLookUpEdit_MaHang.EditValue.ToString());
                }
            }
            if (searchLookUpEdit_LenhSanXuat.EditValue != null)
            {
                if (string.IsNullOrEmpty(dk))
                {
                    dk += string.Format(" lenhsanxuat like '{0}'", searchLookUpEdit_LenhSanXuat.EditValue.ToString());
                }
                else
                {
                    dk += string.Format(" and lenhsanxuat like '{0}'", searchLookUpEdit_LenhSanXuat.EditValue.ToString());
                }
            }
            if (searchLookUpEdit_PhieuHoachToan.EditValue != null)
            {
                if (string.IsNullOrEmpty(dk))
                {
                    dk += string.Format(" phieuhoachtoanid = {0}", searchLookUpEdit_PhieuHoachToan.EditValue.ToString());
                }
                else
                {
                    dk += string.Format(" and phieuhoachtoanid = {0}", searchLookUpEdit_PhieuHoachToan.EditValue.ToString());
                }
            }
            dv.RowFilter = dk;
            if (chk_GiamTheoBanMay.Checked)
            {
                dv.Sort = "banmay DESC";
            }
            if (chk_TangTheoBanMay.Checked)
            {
                dv.Sort = "banmay ASC";
            }
            if (chk_GiamTheoSize.Checked)
            {
                dv.Sort ="tensize DESC" ;
            }
            if (chk_TangTheoSize.Checked)
            {
                dv.Sort ="TenSize ASC" ;
            }
            gridControl1.DataSource = dv;
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            searchLookUpEdit_PhieuHoachToan.EditValue = null;
            searchLookUpEdit_MaHang.EditValue = null;
            searchLookUpEdit_LenhSanXuat.EditValue = null;
            lookUpEdit_XiNghiep.EditValue = null;
            chk_TangTheoBanMay.Checked = false;
            chk_GiamTheoBanMay.Checked = false;
            chk_TangTheoSize.Checked = false;
            chk_GiamTheoSize.Checked = false;
            gridControl1.DataSource = adt_ttht.GetData();
        }

        //vThongTinPhieuHoachToanTableAdapter adt_ttpht = new vThongTinPhieuHoachToanTableAdapter();
        ThongTinHoachToanTableAdapter adt_ttpht = new ThongTinHoachToanTableAdapter();
        private void btn_In_ItemClick(object sender, ItemClickEventArgs e)
        {
            // Tạo report chính rỗng
            XtraReport mainReport = new XtraReport
            {
                PaperKind = PaperKind.Custom,
                PageHeight = 500,
                PageWidth = 400,
                Margins = new Margins(10, 10, 10, 10)
            };

            // KHÔNG gọi CreateDocument ở đây

            int[] selectedRowHandles = gridView1.GetSelectedRows();

            foreach (int rowHandle in selectedRowHandles)
            {
                if (rowHandle < 0) continue;

                int banMay = Convert.ToInt32(gridView1.GetRowCellValue(rowHandle, "BanMay"));
                int phieuHoachToanId = Convert.ToInt32(gridView1.GetRowCellValue(rowHandle, "PhieuHoachToanId"));
                int soluong= Convert.ToInt32(gridView1.GetRowCellValue(rowHandle, "SoLuong"));
                // Nếu chưa có Barcode thì tạo
                if (adt_ttpht.ScalarQuery_kt_barcodebtp(phieuHoachToanId, banMay) == 0)
                {
                    adt_ttpht.GetDataBy_createBarcodeBTP(banMay, phieuHoachToanId,soluong);
                }

                DataTable dt = adt_ttpht.GetDataBy_ThongTin(banMay, phieuHoachToanId);

                if (dt != null && dt.Rows.Count > 0)
                {
                    var childReport = new XtraReport_InTemHoachToan
                    {
                        DataSource = dt,
                        DataMember = dt.TableName,
                        PaperKind = mainReport.PaperKind,
                        PageHeight = mainReport.PageHeight,
                        PageWidth = mainReport.PageWidth,
                        Margins = mainReport.Margins
                    };

                    childReport.CreateDocument();

                    if (childReport.Pages.Count > 0)
                    {
                        mainReport.Pages.AddRange(childReport.Pages);
                    }
                }
            }

            // Cuối cùng mới gọi CreateDocument nếu cần, hoặc không cần nếu chỉ dùng ShowPreviewDialog
            if (mainReport.Pages.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để in");
                return;
            }

            ReportPrintTool printTool = new ReportPrintTool(mainReport);
            printTool.ShowPreviewDialog();
        }

        private void btn_InTemGop_ItemClick(object sender, ItemClickEventArgs e)
        {
            int[] selectedRows = gridView1.GetSelectedRows();

            if (selectedRows.Length > 1)
            {
                // Lấy giá trị của cột ở dòng đầu tiên được chọn
                int phieuhoachtoan =Convert.ToInt32(gridView1.GetRowCellValue(selectedRows[0], "PhieuHoachToanId"));
                string size = Convert.ToString(gridView1.GetRowCellValue(selectedRows[0], "TenSize"));
                bool allSame = true;
                DataTable resultTable = null;

                foreach (int rowHandle in selectedRows)
                {
                    if (rowHandle < 0) continue;

                    int cacphieuhoachtoanconlai = Convert.ToInt32(gridView1.GetRowCellValue(rowHandle, "PhieuHoachToanId"));
                    string cacsizeconlai = Convert.ToString(gridView1.GetRowCellValue(rowHandle, "TenSize"));
                    int idbanmay = Convert.ToInt32(gridView1.GetRowCellValue(rowHandle, "IdBanMay"));
                    int banmay = Convert.ToInt32(gridView1.GetRowCellValue(rowHandle, "BanMay"));

                    if (!(phieuhoachtoan == cacphieuhoachtoanconlai && size.Equals(cacsizeconlai)))
                    {
                        allSame = false;
                        break;
                    }
                    DataTable dtTemp = adt_ttpht.GetDataBy_sp_GetThongTinHoachToanVaBarcodeBTH(cacsizeconlai, cacphieuhoachtoanconlai, banmay);

                    if (dtTemp != null && dtTemp.Rows.Count > 0)
                    {
                        // Nếu là lần đầu thì clone cấu trúc từ dtTemp
                        if (resultTable == null)
                        {
                            resultTable = dtTemp.Clone();
                        }

                        foreach (DataRow row in dtTemp.Rows)
                        {
                            resultTable.ImportRow(row);
                        }
                    }
                  
                }

                if (allSame)
                {
                    var distinctRows = resultTable.AsEnumerable().GroupBy(row => row["BarcodeBTH"]).Select(g => g.First()).CopyToDataTable();
                    if (distinctRows.Rows.Count == 1)
                    {
                        string barcode = Convert.ToString(distinctRows.Rows[0]["BarcodeBTH"]);
                        if (barcode.Equals("0"))
                        {
                            string newbarcode = Convert.ToString(adt_ttpht.GetDataBy_createBarcodeBTH().Rows[0]["BarcodeBTH"]);
                            foreach(DataRow dr in resultTable.Rows)
                            {
                                string tensize = dr["TenSize"].ToString();
                                int phieuhoachtoanid = Convert.ToInt32(dr["PhieuHoachToanId"]);
                                int idbanmay = Convert.ToInt32(dr["IdBanMay"]);
                                int banmay = Convert.ToInt32(dr["BanMay"]);
                                int soluong= Convert.ToInt32(dr["SoLuong"]);
                                adt_ttpht.GetDataBy_InsertBarcodeBTH(tensize, phieuhoachtoan, idbanmay, banmay,newbarcode,soluong);
                            }
                            adt_ttpht.GetDataBy_insertBarcodeBTHGoc(newbarcode);
                            // Lấy dữ liệu in tem theo mã barcode duy nhất
                            DataTable temgop = adt_ttpht.GetDataBy_InTemHoachToanBTH(newbarcode);

                            // Tạo report
                            XtraReport_InTemGop report = new XtraReport_InTemGop();
                            report.DataSource = temgop;
                            report.DataMember = temgop.TableName;

                            // Hiển thị xem trước report
                            ReportPrintTool printTool = new ReportPrintTool(report);
                            printTool.ShowPreviewDialog();
                        }
                        else
                        {
                            // Lấy dữ liệu in tem theo mã barcode duy nhất
                            DataTable temgop = adt_ttpht.GetDataBy_InTemHoachToanBTH(barcode);

                            // Tạo report
                            XtraReport_InTemGop report = new XtraReport_InTemGop();
                            report.DataSource = temgop;
                            report.DataMember = temgop.TableName;

                            // Hiển thị xem trước report
                            ReportPrintTool printTool = new ReportPrintTool(report);
                            printTool.ShowPreviewDialog();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Mỗi phiếu chỉ có 1 tem gộp!!");
                    }

                }
                else
                    MessageBox.Show("Các dòng đã chọn không hợp lệ!");
            }
            else
            {
                MessageBox.Show("Số lượng dòng chọn không hợp lệ!");
            }

        }
    }

}
