using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace forms_program_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            lbladd.Text = "8 + 8 = " + (8 + 8);
            lbladd.Visible = true;
            lbldivide.Visible = false;
            lblsubtract.Visible = false;
            lblmultiply.Visible = false;
            

        }

        private void btnsubtract_Click(object sender, EventArgs e)
        {
            lblsubtract.Text="8 - 8 = " + (8 - 8);
            lblsubtract.Visible = true;
            lbladd.Visible = false;
            lbldivide.Visible = false;
            lblmultiply.Visible = false;
            
        }

       

      

        private void btnmultiply_MouseHover(object sender, EventArgs e)
        {
            lblmultiply.Text = "8 X 8 = " + (8 * 8);
            lblmultiply.Visible = true;
            lbladd.Visible = false;
            lbldivide.Visible = false;
            lblsubtract.Visible = false;
            
        }

        private void btndivide_MouseHover(object sender, EventArgs e)
        {
            lbldivide.Text = "8 ÷ 8 = " + (8 / 8);
            lbldivide.Visible = true;
            lbladd.Visible = false;
            lblmultiply.Visible = false;
            lblsubtract.Visible = false;
            btnquit.Visible = true;
            
        }

        private void btnquit_Click(object sender, EventArgs e)
        {

            lbldivide.Visible = false;
            lbladd.Visible = false;
            lblmultiply.Visible = false;
            lblsubtract.Visible = false;
            btnquit.Visible = false;
            btndivide.Visible = false;
            btnmultiply.Visible = false;
            btnadd.Visible = false;
            btnsubtract.Visible = false;
            lblinstructions.Visible = false;

        }
    }
}
