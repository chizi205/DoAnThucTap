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
namespace bai4
{
    public partial class Form_LenhSanXuat : Form
    {
        public Form_LenhSanXuat()
        {
            InitializeComponent();
            
        }
        LenhSanXuatTableAdapter adt_lenh = new LenhSanXuatTableAdapter();
        QuanLySanPham.LenhSanXuatDataTable table_lenh = new QuanLySanPham.LenhSanXuatDataTable();
        private void Form_LenhSanXuat_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'quanLySanPham.LenhSanXuat' table. You can move, or remove it, as needed.
            this.lenhSanXuatTableAdapter.Fill(this.quanLySanPham.LenhSanXuat);
            gridView1.CustomDrawCell += GridView1_CustomDrawCell;
            fill_DuLieu();
        }
        private void GridView1_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            GridView view = sender as GridView;
            int padding = 0;

            if (e.Column.FieldName == "SoLuongDaTrai" || e.Column.FieldName == "SoLuongDaCat")
            {
                try
                {
                    int value = Convert.ToInt32(view.GetRowCellValue(e.RowHandle, e.Column));
                    int total = Convert.ToInt32(view.GetRowCellValue(e.RowHandle, "SoLuongLenh"));
                    float percent = (total == 0) ? 0f : (float)value / total;
                    if (percent > 1f) percent = 1f;

                    Brush brush = Brushes.Red;
                    Color textColor = Color.White;
                    if (percent > 0 && percent < 1)
                    {
                        brush = Brushes.Orange;
                        textColor = Color.Black;
                    }
                    else if (percent >= 1)
                    {
                        brush = Brushes.DodgerBlue;
                        textColor = Color.White;
                    }

                    e.Graphics.FillRectangle(Brushes.White, e.Bounds);

                    Rectangle barRect = new Rectangle(
                        e.Bounds.X + padding,
                        e.Bounds.Y + padding,
                        (int)((e.Bounds.Width - 2 * padding) * percent),
                        e.Bounds.Height - 2 * padding);
                    e.Graphics.FillRectangle(brush, barRect);

                    e.Graphics.DrawRectangle(Pens.Gray,
                        e.Bounds.X + padding,
                        e.Bounds.Y + padding,
                        e.Bounds.Width - 2 * padding,
                        e.Bounds.Height - 2 * padding);

                    string text = value.ToString();
                    TextRenderer.DrawText(e.Graphics, text, e.Appearance.Font, e.Bounds, textColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                    e.Handled = true;
                }
                catch { }
            }
            else if (e.Column.FieldName == "PhanTramBTPDongBo")
            {
                try
                {
                    double value = Convert.ToDouble(view.GetRowCellValue(e.RowHandle, e.Column));
                    float percent = (float)Math.Min(Math.Max(value / 100.0, 0), 1);

                    Brush brush = Brushes.Red;
                    Color textColor = Color.White;
                    if (value > 0 && value < 100)
                    {
                        brush = Brushes.Gold;
                        textColor = Color.Black;
                    }
                    else if (value >= 100)
                    {
                        brush = Brushes.LightGreen;
                        textColor = Color.Black;
                    }

                    e.Graphics.FillRectangle(Brushes.White, e.Bounds);

                    Rectangle barRect = new Rectangle(
                        e.Bounds.X + padding,
                        e.Bounds.Y + padding,
                        (int)((e.Bounds.Width - 2 * padding) * percent),
                        e.Bounds.Height - 2 * padding);
                    e.Graphics.FillRectangle(brush, barRect);

                    e.Graphics.DrawRectangle(Pens.Gray,
                        e.Bounds.X + padding,
                        e.Bounds.Y + padding,
                        e.Bounds.Width - 2 * padding,
                        e.Bounds.Height - 2 * padding);

                    string text = value.ToString("0.#") + "%";
                    TextRenderer.DrawText(e.Graphics, text, e.Appearance.Font, e.Bounds, textColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                    e.Handled = true;
                }
                catch { }
            }
        }
        private void fill_DuLieu()
        {
            gridControl_data.DataSource = adt_lenh.GetData();
            gridView1.PopulateColumns();
        }
        
    }
}
