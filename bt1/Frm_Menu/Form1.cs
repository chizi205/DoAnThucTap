using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
namespace Frm_Menu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            stepProgressBarItem2.State =StepProgressBarItemState.Active;
            stepProgressBar1.ItemOptions.Indicator.ActiveStateImageOptions.SvgImage = svgImageCollection1[0];
            stepProgressBar1.Items[0].ContentBlock2.Caption = "Đã xác nhận";    
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            stepProgressBarItem3.State = StepProgressBarItemState.Active;
            stepProgressBar1.ItemOptions.Indicator.ActiveStateImageOptions.SvgImage = svgImageCollection1[0];
            stepProgressBar1.Items[1].ContentBlock2.Caption = "Đã gia hàng";
        }

        private void simpleButton3_Click(object sender, EventArgs e)
        {
            stepProgressBarItem1.State = StepProgressBarItemState.Active;
            stepProgressBar1.ItemOptions.Indicator.ActiveStateImageOptions.SvgImage = svgImageCollection1[0];
            stepProgressBar1.Items[2].ContentBlock2.Caption = "Đã nhận hàng";
        }

        private void simpleButton4_Click(object sender, EventArgs e)
        {
            stepProgressBar1.SelectPrevious();
        }
    }
}
