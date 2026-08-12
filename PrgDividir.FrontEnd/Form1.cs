using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrgDividir.FrontEnd
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btDividir_Click(object sender, EventArgs e)
        {
            decimal dividendo = Convert.ToDecimal(txtDividendo.Text);
            decimal divisor = Convert.ToDecimal(txtDivisor.Text);

            //if (divisor != 0 & (dividendo / divisor) <= 10) ------- ERROR
            if (divisor != 0 && (dividendo / divisor) <= 10)
            {
                decimal resultado = dividendo / divisor;
                lblResultado.Text = "Divide por " + divisor.ToString() + ": " + resultado.ToString();
            }
            else if (divisor != 0)
            {
                decimal resultado = dividendo / (divisor * 2);
                lblResultado.Text = "Divisor por dos: " + resultado.ToString();
            }
            else
            {
                lblResultado.Text = "No se puede dividir por 0";
            }
        }
    }
}
