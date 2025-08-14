using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculadoraSimples
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCumprimentar_Click(object sender, EventArgs e)
        {
            
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double n1 = double.Parse(txb1.Text);
            double n2 = double.Parse(txb2.Text);
            double resultado = 0;

            if (cmbOperacao.Text == "Adição")
            {
                resultado = n1 + n2;
            }
            else if (cmbOperacao.Text == "Subtração")
            {
                resultado = n1 - n2;
            }
            else if (cmbOperacao.Text == "Multiplicação")
            {
                resultado = n1 * n2;
            }
            else if (cmbOperacao.Text == "Divisão")
            {
                resultado = n1 / n2;
            }
            else
            {
                MessageBox.Show("Opção inválida");
            }
            // Mostrar o resultado:
            lblResultado.Text = resultado.ToString();
            

        }
    }
}
