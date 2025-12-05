using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.DataAccess.Excel;
namespace importExcel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void labelControl2_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Excel(*.xlsx)|*.xlsx";
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                textEdit1.Text = openFile.FileName;
                ExcelDataSource excel = new ExcelDataSource();
                excel.FileName = textEdit1.Text;
                ExcelWorksheetSettings ews = new ExcelWorksheetSettings("MyData", "A1:F11");
                excel.SourceOptions = new ExcelSourceOptions(ews);
                excel.SourceOptions = new CsvSourceOptions() { CellRange = "A1:F11" };
                excel.SourceOptions.SkipEmptyRows = false;
                excel.SourceOptions.UseFirstRowAsHeader = true;
                excel.Fill();
                gridControl1.DataSource = excel;
            }
        }
    }
}
